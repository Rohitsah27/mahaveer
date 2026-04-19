@echo off
set SERVER_IP=13.233.41.51
set SSH_KEY=aws-dotnet-key.pem
set SSH_USER=ubuntu
set SSH_CMD=ssh -o StrictHostKeyChecking=no -i "%SSH_KEY%" %SSH_USER%@%SERVER_IP%

echo 🚀 Starting Deployment for MahaveerRelief (React + Dotnet)...

echo 📦 1/4 Building React Frontend...
cd "MahaveerRelief v4\client"
call npm run build:prod
if %errorlevel% neq 0 (
    echo ❌ Frontend build failed!
    cd ..\..
    exit /b %errorlevel%
)

echo 📦 Preparing frontend archive...
tar -czf frontend.tar.gz -C dist .
cd ..\..

echo 📦 2/4 Publishing Dotnet API...
dotnet publish "MahaveerRelief v4\MahaveerReliefAPI\MahaveerReliefAPI.csproj" -c Release -r linux-x64 --self-contained false -o publish_mahaveer_api
if %errorlevel% neq 0 (
    echo ❌ API publish failed!
    exit /b %errorlevel%
)

echo 📤 3/4 Uploading files to AWS Server...
echo    - Uploading Frontend (tar.gz)...
scp -o StrictHostKeyChecking=no -i "%SSH_KEY%" "MahaveerRelief v4\client\frontend.tar.gz" %SSH_USER%@%SERVER_IP%:/home/ubuntu/

echo    - Extracting frontend on server (preserving attached_assets)...
%SSH_CMD% "sudo mkdir -p /var/www/mahaveer-relief/frontend/attached_assets && sudo rm -rf /var/www/mahaveer-relief/frontend/assets /var/www/mahaveer-relief/frontend/index.html && sudo tar -xzf /home/ubuntu/frontend.tar.gz -C /var/www/mahaveer-relief/frontend/ && rm /home/ubuntu/frontend.tar.gz"

echo    - Fixing directory structure and permissions...
%SSH_CMD% "sudo chown -R ubuntu:www-data /var/www/mahaveer-relief/frontend && sudo find /var/www/mahaveer-relief/frontend -type d -exec chmod 775 {} + && sudo find /var/www/mahaveer-relief/frontend -type f -exec chmod 664 {} +"

echo    - Uploading API...
%SSH_CMD% "sudo systemctl stop mahaveer-relief.service"
%SSH_CMD% "mkdir -p /home/ubuntu/mahaveer-relief/backend"
scp -o StrictHostKeyChecking=no -i "%SSH_KEY%" -r publish_mahaveer_api/* %SSH_USER%@%SERVER_IP%:/home/ubuntu/mahaveer-relief/backend/

echo 🔄 4/4 Restarting Mahaveer Relief Service...
%SSH_CMD% "sudo systemctl start mahaveer-relief.service"
%SSH_CMD% "sudo systemctl status mahaveer-relief.service | head -n 10"

echo 🧹 Cleaning up local archives...
del "MahaveerRelief v4\client\frontend.tar.gz"

echo ✅ MahaveerRelief Deployment Complete!
echo 💡 Note: Images in 'attached_assets' on the server were preserved and NOT overwritten.
