@echo off
ssh -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" ubuntu@35.154.66.159 "sudo /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'MahaveerRelief@123' -d DBSMRS2 -C -Q \"SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'\""
