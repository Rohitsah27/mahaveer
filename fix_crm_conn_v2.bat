@echo off
set NEW_CONN="\"Server=127.0.0.1;Database=DBSMRS2;User Id=sa;Password=MahaveerRelief@123;TrustServerCertificate=True;\""
ssh -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" ubuntu@35.154.66.159 "sudo sed -i 's|\"MyCon\": .*|\"MyCon\": %NEW_CONN%|' /home/ubuntu/app/appsettings.json && sudo sed -i 's|\"MyCon\": .*|\"MyCon\": %NEW_CONN%|' /home/ubuntu/app/appsettings.Production.json && pkill -f 'dotnet smrs web app.dll' || true"
