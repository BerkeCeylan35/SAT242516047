
BACKUP DATABASE [OgretmenPerformansDB]
TO DISK = '/var/opt/mssql/data/OgretmenPerformansDB.bak'
WITH FORMAT,
     MEDIANAME = 'OgretmenSQLBackup',
     NAME = 'Full Backup of OgretmenPerformansDB';
GO

USE [master];
GO
ALTER DATABASE [OgretmenPerformansDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO
RESTORE DATABASE [OgretmenPerformansDB]
FROM DISK = '/var/opt/mssql/data/OgretmenPerformansDB.bak'
WITH REPLACE;
GO
ALTER DATABASE [OgretmenPerformansDB] SET MULTI_USER;
GO