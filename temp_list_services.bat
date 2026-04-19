@echo off
ssh -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" ubuntu@35.154.66.159 "systemctl list-units --type=service | grep mahaveer"
