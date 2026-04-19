@echo off
ssh -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" ubuntu@35.154.66.159 "ls -la /var/www/mahaveer-relief/frontend/attached_assets/default-product.jpg"
