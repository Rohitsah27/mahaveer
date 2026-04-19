@echo off
set SSH_CMD=ssh -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" ubuntu@13.233.41.51

echo 📜 1. Listing contents of frontend directory:
%SSH_CMD% "sudo ls -la /var/www/mahaveer-relief/frontend"

echo 📜 2. Checking directory path permissions:
%SSH_CMD% "namei -l /var/www/mahaveer-relief/frontend/index.html"

echo 📜 3. Checking Nginx error logs for 403:
%SSH_CMD% "sudo tail -n 20 /var/log/nginx/error.log | grep 403"
if %errorlevel% neq 0 (
    echo No 403 found in last 20 lines, showing all last 20 lines:
    %SSH_CMD% "sudo tail -n 20 /var/log/nginx/error.log"
)
