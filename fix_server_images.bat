@echo off
set SSH_CMD=ssh -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" ubuntu@35.154.66.159

:: 1. Create default-product.jpg if missing
%SSH_CMD% "if [ ! -f /var/www/mahaveer-relief/frontend/attached_assets/default-product.jpg ]; then cp /var/www/mahaveer-relief/frontend/attached_assets/3b9c800b-5080-450e-af34-f1d264213ce4.jpg /var/www/mahaveer-relief/frontend/attached_assets/default-product.jpg; fi"

:: 2. Ensure permissions are correct
%SSH_CMD% "sudo chown -R www-data:www-data /var/www/mahaveer-relief/frontend && sudo chmod -R 755 /var/www/mahaveer-relief/frontend"

:: 3. Test Nginx config
%SSH_CMD% "sudo nginx -t"

:: 4. Reload Nginx
%SSH_CMD% "sudo systemctl reload nginx"

:: 5. Check if it's still trying to access /home/ubuntu
%SSH_CMD% "sudo tail -n 5 /var/log/nginx/error.log"
