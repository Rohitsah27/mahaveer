@echo off
set SERVER_IP=13.233.41.51
set SSH_KEY=aws-dotnet-key.pem
set SSH_USER=ubuntu
set SSH_CMD=ssh -o StrictHostKeyChecking=no -i "%SSH_KEY%" %SSH_USER%@%SERVER_IP%

echo 🚀 Starting Deployment for Dotnet CRM...

echo 📦 1/3 Publishing CRM App...
cd "dotnet crm 1.0v"
dotnet publish "dotnet smrs web app.csproj" -c Release -r linux-x64 --self-contained false -o publish_crm
if %errorlevel% neq 0 (
    echo ❌ CRM publish failed!
    cd ..
    exit /b %errorlevel%
)

echo 📦 Preparing CRM archive...
tar -czf crm_app.tar.gz -C publish_crm .
cd ..

echo 📤 2/3 Uploading CRM App...
%SSH_CMD% "sudo systemctl stop dotnet-crm.service"
%SSH_CMD% "mkdir -p /home/ubuntu/app"
scp -o StrictHostKeyChecking=no -i "%SSH_KEY%" "dotnet crm 1.0v\crm_app.tar.gz" %SSH_USER%@%SERVER_IP%:/home/ubuntu/

echo 🔄 Extracting CRM App on server...
%SSH_CMD% "sudo rm -rf /home/ubuntu/app/* && sudo tar -xzf /home/ubuntu/crm_app.tar.gz -C /home/ubuntu/app/ && rm /home/ubuntu/crm_app.tar.gz"

echo 🔄 3/3 Restarting CRM Service...
%SSH_CMD% "sudo systemctl start dotnet-crm.service"
echo 📝 Checking CRM Service logs (last 50 lines)...
%SSH_CMD% "sudo journalctl -u dotnet-crm.service -n 50 --no-pager"

echo 🧹 Cleaning up local archive...
del "dotnet crm 1.0v\crm_app.tar.gz"

echo ✅ Dotnet CRM Deployment Complete!
pause
