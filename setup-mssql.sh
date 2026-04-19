#!/bin/bash
set -e

# Default settings
SA_PASSWORD="${SA_PASSWORD:-Rohit@sql2026}"
MSSQL_PID="${MSSQL_PID:-Developer}"

echo "Starting SQL Server setup for Linux (Ubuntu 22.04+)..."

# 1. System Update
echo "Updating system..."
sudo apt update && sudo apt upgrade -y
sudo apt install -y wget curl gnupg2 software-properties-common build-essential

# 2. Setup Swap (Crucial for low-RAM AWS instances like t2.micro)
echo "Creating 2GB swap file..."
sudo swapoff -a || true
sudo rm -f /swapfile
sudo fallocate -l 2G /swapfile
sudo chmod 600 /swapfile
sudo mkswap /swapfile
sudo swapon /swapfile
echo '/swapfile none swap sw 0 0' | sudo tee -a /etc/fstab
free -h

# 3. Install Legacy Libraries (for Ubuntu 22.04 and 24.04)
echo "Installing legacy libraries (libssl1.1 and libldap-2.5-0)..."
# libldap-2.5-0 from Jammy
echo "deb http://archive.ubuntu.com/ubuntu/ jammy main" | sudo tee /etc/apt/sources.list.d/jammy-main.list
sudo apt update
sudo apt install -y libldap-2.5-0
sudo rm /etc/apt/sources.list.d/jammy-main.list

# libssl1.1 from Focal (20.04)
wget http://security.ubuntu.com/ubuntu/pool/main/o/openssl/libssl1.1_1.1.1f-1ubuntu2_amd64.deb
sudo dpkg -i libssl1.1_1.1.1f-1ubuntu2_amd64.deb || true
sudo apt --fix-broken install -y
rm libssl1.1_1.1.1f-1ubuntu2_amd64.deb
sudo apt update

# 4. Install SQL Server 2022
echo "Installing SQL Server 2022..."
wget -qO- https://packages.microsoft.com/keys/microsoft.asc | sudo gpg --dearmor -o /usr/share/keyrings/microsoft-archive-keyring.gpg
echo "deb [arch=amd64,arm64,armhf signed-by=/usr/share/keyrings/microsoft-archive-keyring.gpg] https://packages.microsoft.com/ubuntu/22.04/mssql-server-2022 main" | sudo tee /etc/apt/sources.list.d/mssql-server-2022.list
sudo apt update
sudo apt install -y mssql-server

# 5. Memory Override (Trick SQL Server into thinking there's 4GB RAM)
echo "Setting up memory override (fake-mem.so)..."
cat <<EOF > fake-mem.c
#include <unistd.h>
#include <sys/sysinfo.h>

int sysinfo(struct sysinfo *info) {
    info->totalram = 4294967296ULL; // 4GB
    info->freeram = 2147483648ULL; // 2GB
    info->procs = 1;
    info->uptime = 1000;
    info->loads[0] = 0;
    info->loads[1] = 0;
    info->loads[2] = 0;
    info->sharedram = 0;
    info->bufferram = 0;
    info->totalswap = 4294967296ULL;
    info->freeswap = 4294967296ULL;
    info->totalhigh = 0;
    info->freehigh = 0;
    info->mem_unit = 1;
    return 0;
}
EOF

gcc -shared -fPIC -o /usr/local/lib/fake-mem.so fake-mem.c
rm fake-mem.c

# Configure systemd to use the fake-mem library
sudo mkdir -p /etc/systemd/system/mssql-server.service.d
echo "[Service]
Environment=\"LD_PRELOAD=/usr/local/lib/fake-mem.so\"" | sudo tee /etc/systemd/system/mssql-server.service.d/override.conf
sudo systemctl daemon-reload

# 6. Configure SQL Server
echo "Configuring SQL Server..."
sudo MSSQL_SA_PASSWORD="$SA_PASSWORD" MSSQL_PID="$MSSQL_PID" /opt/mssql/bin/mssql-conf -n setup accept-eula

# 7. Install Command Line Tools (sqlcmd)
echo "Installing SQL Server command-line tools..."
curl https://packages.microsoft.com/keys/microsoft.asc | sudo gpg --dearmor -o /usr/share/keyrings/microsoft-archive-keyring.gpg
curl https://packages.microsoft.com/config/ubuntu/22.04/prod.list | sudo tee /etc/apt/sources.list.d/msprod.list
sudo apt update
sudo ACCEPT_EULA=Y apt install -y mssql-tools18 unixodbc-dev

# Add to PATH
echo 'export PATH="$PATH:/opt/mssql-tools18/bin"' >> ~/.bashrc
export PATH="$PATH:/opt/mssql-tools18/bin"

# 8. Firewall (ufw)
if command -v ufw > /dev/null; then
    echo "Allowing SQL Server (1433) in ufw..."
    sudo ufw allow 1433/tcp
fi

# 9. Restart and Verify
echo "Restarting SQL Server..."
sudo systemctl restart mssql-server
sudo systemctl status mssql-server --no-pager

echo "--------------------------------------------------------"
echo "SQL Server setup complete!"
echo "SA Password: $SA_PASSWORD"
echo "Edition: $MSSQL_PID"
echo "Internal IP: $(hostname -I | awk '{print $1}')"
echo "You can connect using: sqlcmd -S localhost -U sa -P '$SA_PASSWORD' -C"
echo "--------------------------------------------------------"
echo "AWS CRITICAL STEP: Ensure Security Group allows Port 1433 (TCP) from your IP."
echo "--------------------------------------------------------"
