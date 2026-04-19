@echo off
ssh -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" ubuntu@35.154.66.159 "cd ~/app && /home/ubuntu/.dotnet/dotnet 'dotnet smrs web app.dll' --urls 'http://0.0.0.0:5000'"
