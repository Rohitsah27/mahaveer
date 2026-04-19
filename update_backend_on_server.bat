@echo off
set SSH_CMD=ssh -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" ubuntu@35.154.66.159

echo 1. Stopping service...
%SSH_CMD% "sudo systemctl stop mahaveer-relief.service"

echo 2. Uploading local backend changes...
:: scp the Program.cs and Controller
scp -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" "MahaveerRelief v4\MahaveerReliefAPI\Program.cs" ubuntu@35.154.66.159:/home/ubuntu/Program.cs
scp -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" "MahaveerRelief v4\MahaveerReliefAPI\Controllers\ProductController.cs" ubuntu@35.154.66.159:/home/ubuntu/ProductController.cs

echo 3. Rebuilding backend on server...
:: Note: The server has dotnet 9 SDK installed
%SSH_CMD% "mkdir -p /home/ubuntu/mahaveer-relief/backend/Controllers && cp /home/ubuntu/Program.cs /home/ubuntu/mahaveer-relief/backend/ && cp /home/ubuntu/ProductController.cs /home/ubuntu/mahaveer-relief/backend/Controllers/"
%SSH_CMD% "cd /home/ubuntu/mahaveer-relief/backend && /home/ubuntu/.dotnet/dotnet build -c Release && /home/ubuntu/.dotnet/dotnet publish -c Release -o publish"

echo 4. Restarting service...
%SSH_CMD% "sudo systemctl start mahaveer-relief.service"
%SSH_CMD% "sudo systemctl status mahaveer-relief.service | head -n 10"
