@echo off
set SSH_CMD=ssh -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" ubuntu@35.154.66.159

echo 1. Stopping service...
%SSH_CMD% "sudo systemctl stop mahaveer-relief.service"

echo 2. Uploading local backend files...
scp -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" "MahaveerRelief v4\MahaveerReliefAPI\Program.cs" ubuntu@35.154.66.159:/home/ubuntu/
scp -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" "MahaveerRelief v4\MahaveerReliefAPI\MahaveerReliefAPI.csproj" ubuntu@35.154.66.159:/home/ubuntu/
scp -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" "MahaveerRelief v4\MahaveerReliefAPI\Controllers\ProductController.cs" ubuntu@35.154.66.159:/home/ubuntu/

echo 3. Preparing directory and moving files...
%SSH_CMD% "sudo chown -R ubuntu:ubuntu /home/ubuntu/mahaveer-relief/backend && mkdir -p /home/ubuntu/mahaveer-relief/backend/Controllers && cp /home/ubuntu/Program.cs /home/ubuntu/mahaveer-relief/backend/ && cp /home/ubuntu/MahaveerReliefAPI.csproj /home/ubuntu/mahaveer-relief/backend/ && cp /home/ubuntu/ProductController.cs /home/ubuntu/mahaveer-relief/backend/Controllers/"

echo 4. Publishing backend on server...
%SSH_CMD% "cd /home/ubuntu/mahaveer-relief/backend && /home/ubuntu/.dotnet/dotnet publish -c Release -o /home/ubuntu/mahaveer-relief/backend/publish /p:EnableDefaultItems=true /p:EnableDefaultContentItems=true"

echo 5. Moving published files to execution directory...
%SSH_CMD% "cp -r /home/ubuntu/mahaveer-relief/backend/publish/* /home/ubuntu/mahaveer-relief/backend/"

echo 6. Restarting service...
%SSH_CMD% "sudo systemctl start mahaveer-relief.service"
%SSH_CMD% "sudo systemctl status mahaveer-relief.service | head -n 10"
