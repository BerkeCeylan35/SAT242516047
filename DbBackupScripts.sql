-- MADDE 15: YEDEKLEME VE GERİ YÜKLEME SCRIPTLERI

-- 1. YEDEK ALMA (BACKUP)
BACKUP DATABASE [OgretmenPerformansDB]
TO DISK = 'C:\Backups\OgretmenPerformansDB.bak'
WITH FORMAT,
     MEDIANAME = 'OgretmenSQLBackup',
     NAME = 'Full Backup of OgretmenPerformansDB';
GO

-- 2. GERİ YÜKLEME (RESTORE)
USE [master];
GO
ALTER DATABASE [OgretmenPerformansDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO
RESTORE DATABASE [OgretmenPerformansDB]
FROM DISK = 'C:\Backups\OgretmenPerformansDB.bak'
WITH REPLACE;
GO
ALTER DATABASE [OgretmenPerformansDB] SET MULTI_USER;
GO