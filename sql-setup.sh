#!/bin/bash
sudo LD_PRELOAD=/usr/local/lib/fake-mem.so MSSQL_SA_PASSWORD='Rohit@sql2026' MSSQL_PID='Developer' /opt/mssql/bin/mssql-conf -n setup accept-eula
