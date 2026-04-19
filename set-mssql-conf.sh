#!/bin/bash
sudo mkdir -p /var/opt/mssql
echo "[memory]
memorylimitmb = 512" | sudo tee /var/opt/mssql/mssql.conf
