@echo off
set SSH_CMD=ssh -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" ubuntu@35.154.66.159

:: 1. Fix Nginx Config to serve attached_assets explicitly and fix the cycle
%SSH_CMD% "sudo bash -c 'cat > /etc/nginx/sites-available/mahaveer-relief <<EOF
server {
    listen 8000;
    server_name 35.154.66.159;

    root /var/www/mahaveer-relief/frontend;
    index index.html;

    location /attached_assets/ {
        alias /var/www/mahaveer-relief/frontend/attached_assets/;
        autoindex on;
        access_log on;
    }

    location /api/ {
        proxy_pass         http://localhost:5001;
        proxy_http_version 1.1;
        proxy_set_header   Upgrade \$http_upgrade;
        proxy_set_header   Connection keep-alive;
        proxy_set_header   Host \$host;
        proxy_cache_bypass \$http_upgrade;
        proxy_set_header   X-Forwarded-For \$proxy_add_x_forwarded_for;     
        proxy_set_header   X-Forwarded-Proto \$scheme;
    }

    location / {
        try_files \$uri \$uri/ /index.html;
    }
}
EOF'"

:: 2. Test and Reload
%SSH_CMD% "sudo nginx -t && sudo systemctl reload nginx"

:: 3. Check for any new errors
%SSH_CMD% "sudo tail -n 10 /var/log/nginx/error.log"
