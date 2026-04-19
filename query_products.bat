@echo off
ssh -o StrictHostKeyChecking=no -i "aws-dotnet-key.pem" ubuntu@35.154.66.159 "sudo /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'MahaveerRelief@123' -C -Q \"SELECT TOP 10 Name, ImageUrl FROM MahaveerReliefDb.dbo.Products\""
