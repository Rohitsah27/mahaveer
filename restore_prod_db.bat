@echo off
set SERVER_IP=13.233.41.51
set SSH_KEY=aws-dotnet-key.pem
set SSH_USER=ubuntu
set SSH_CMD=ssh -o StrictHostKeyChecking=no -i "%SSH_KEY%" %SSH_USER%@%SERVER_IP%
set BACKUP_FILE_LOCAL="backup\DBSMRS2.bak"
set BACKUP_FILE_REMOTE="/home/ubuntu/DBSMRS2.bak"

echo.
echo =======================================================
echo           DATABASE RESTORE SCRIPT FOR DOTNET CRM
echo =======================================================
echo.
echo This script will:
echo   1. Upload your local backup file (%BACKUP_FILE_LOCAL%) to the server.
echo   2. Stop the CRM application service.
echo   3. Restore the database, OVERWRITING the existing one.
echo   4. Restart the CRM application service.
echo   5. Clean up the backup file from the server.
echo.

:confirm
set /p "response=ARE YOU SURE YOU WANT TO PROCEED? (y/n): "
if /i "%response%"=="y" goto :main
if /i "%response%"=="n" goto :exit
echo Invalid choice. Please enter 'y' or 'n'.
goto :confirm

:main
echo. 
echo 📤 1/5 - Uploading Database Backup...
scp -o StrictHostKeyChecking=no -i "%SSH_KEY%" %BACKUP_FILE_LOCAL% %SSH_USER%@%SERVER_IP%:/home/ubuntu/
if %errorlevel% neq 0 (
    echo ❌ Backup upload failed!
    goto :exit
)

echo. 
echo 🛑 2/5 - Stopping CRM Service...
%SSH_CMD% "sudo systemctl stop dotnet-crm.service"

echo. 
echo 🔄 3/5 - Restoring Database...
rem Move backup to /tmp and set permissions so mssql user can read it
%SSH_CMD% "sudo mv /home/ubuntu/DBSMRS2.bak /tmp/DBSMRS2.bak && sudo chmod 666 /tmp/DBSMRS2.bak"

rem Note: This assumes the logical names in the backup are 'DBSMRS2' and 'DBSMRS2_log'.
rem The WITH REPLACE option will overwrite the current database.
%SSH_CMD% "sudo /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P MahaveerRelief@123 -C -Q \"RESTORE DATABASE DBSMRS2 FROM DISK = N'/tmp/DBSMRS2.bak' WITH FILE = 1, MOVE N'DBSMRS2' TO N'/var/opt/mssql/data/DBSMRS2.mdf', MOVE N'DBSMRS2_log' TO N'/var/opt/mssql/data/DBSMRS2_log.ldf', NOUNLOAD, REPLACE, STATS = 5\""
if %errorlevel% neq 0 (
    %SSH_CMD% "sudo /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P MahaveerRelief@123 -C -Q \"RESTORE DATABASE DBSMRS2 FROM DISK = N'/tmp/DBSMRS2.bak' WITH FILE = 1, MOVE N'DBSMRS2' TO N'/var/opt/mssql/data/DBSMRS2.mdf', MOVE N'DBSMRS2_log' TO N'/var/opt/mssql/data/DBSMRS2_log.ldf', NOUNLOAD, REPLACE, STATS = 5\""
)
if %errorlevel% neq 0 (
    echo ❌ Database restore failed! Check the output above for SQL errors.
    echo 💡 You may need to manually start the service using: %SSH_CMD% \"sudo systemctl start dotnet-crm.service\"
    goto :exit
)

echo. 
echo ▶️ 4/5 - Starting CRM Service...
%SSH_CMD% "sudo systemctl start dotnet-crm.service"

echo. 
echo 🧹 5/5 - Cleaning up remote backup file...
%SSH_CMD% "sudo rm /tmp/DBSMRS2.bak"

echo. 
echo ✅ Database Restore Complete!

:exit
pause
