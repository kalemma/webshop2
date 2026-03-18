
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrongPassword!1" -p 1433:1433 -d --name sqlserver mcr.microsoft.com/mssql/server:2019-latest   