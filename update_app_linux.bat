@echo off
scp -i "aws-dotnet-key.pem" deploy_linux.zip ubuntu@35.154.66.159:~/
ssh -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" ubuntu@35.154.66.159 "unzip -o ~/deploy_linux.zip -d ~/app && sudo systemctl restart dotnet-crm"
