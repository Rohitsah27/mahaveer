@echo off
set SSH_CMD=ssh -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" ubuntu@35.154.66.159

echo Syncing images to server...
scp -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" "MahaveerRelief v4\client\attached_assets\*.webp" ubuntu@35.154.66.159:/home/ubuntu/
scp -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" "MahaveerRelief v4\client\attached_assets\*.jpg" ubuntu@35.154.66.159:/home/ubuntu/
scp -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" "MahaveerRelief v4\client\attached_assets\*.png" ubuntu@35.154.66.159:/home/ubuntu/

echo Moving to web directory and fixing permissions...
%SSH_CMD% "sudo mkdir -p /var/www/mahaveer-relief/frontend/attached_assets && sudo mv /home/ubuntu/*.webp /var/www/mahaveer-relief/frontend/attached_assets/ 2>/dev/null; sudo mv /home/ubuntu/*.jpg /var/www/mahaveer-relief/frontend/attached_assets/ 2>/dev/null; sudo mv /home/ubuntu/*.png /var/www/mahaveer-relief/frontend/attached_assets/ 2>/dev/null; sudo chown -R www-data:www-data /var/www/mahaveer-relief/frontend/attached_assets && sudo chmod -R 755 /var/www/mahaveer-relief/frontend/attached_assets"

echo Verifying directory content...
%SSH_CMD% "ls -l /var/www/mahaveer-relief/frontend/attached_assets/ | head -n 20"
