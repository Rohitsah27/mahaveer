#!/bin/bash
set -e

# 2. sudo apt update && sudo apt upgrade -y 
sudo apt update && sudo apt upgrade -y 

# Install .NET 9 SDK 
wget https://packages.microsoft.com/config/ubuntu/24.04/packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb
sudo apt update
sudo apt install dotnet-sdk-9.0 -y

# 7.wget https://dot.net/v1/dotnet-install.sh
# 8.chmod +x dotnet-install.sh 
# 9. ./dotnet-install.sh --channel 9.0 
wget https://dot.net/v1/dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 9.0
rm dotnet-install.sh

# sql server 
# SQL Server install needs ~2GB temporary memory 
if [ ! -f /swapfile ]; then
    sudo fallocate -l 2G /swapfile
    sudo chmod 600 /swapfile
    sudo mkswap /swapfile
    sudo swapon /swapfile
    echo '/swapfile none swap sw 0 0' | sudo tee -a /etc/fstab
fi

# 16.sudo curl -o /etc/apt/sources.list.d/mssql-server.list https://packages.microsoft.com/config/ubuntu/22.04/mssql-server-2022.list
sudo curl -o /etc/apt/sources.list.d/mssql-server.list https://packages.microsoft.com/config/ubuntu/22.04/mssql-server-2022.list
sudo apt update
sudo apt install mssql-server -y

# Setup SQL Server non-interactively
sudo MSSQL_SA_PASSWORD='Rohit@sql2026' MSSQL_PID='Developer' /opt/mssql/bin/mssql-conf -n setup accept-eula

# Install mssql-tools for command line access
sudo curl https://packages.microsoft.com/config/ubuntu/22.04/prod.list | sudo tee /etc/apt/sources.list.d/msprod.list
sudo apt update
sudo ACCEPT_EULA=Y apt-get install -y mssql-tools unixodbc-dev

echo "Setup completed successfully"
