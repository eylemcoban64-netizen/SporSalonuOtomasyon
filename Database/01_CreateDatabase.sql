/* ============================================================
   Spor Salonu Otomasyonu - 01 Veritabani Olusturma
   Sunucu : .\SQLEXPRESS
   Veritabani : SporSalonuOtomasyonDB
   Not : GymOtomasyonDB veritabanina dokunulmaz.
   ============================================================ */
USE master;
GO

IF DB_ID(N'SporSalonuOtomasyonDB') IS NULL
BEGIN
    CREATE DATABASE [SporSalonuOtomasyonDB];
    PRINT N'SporSalonuOtomasyonDB veritabani olusturuldu.';
END
ELSE
BEGIN
    PRINT N'SporSalonuOtomasyonDB veritabani zaten mevcut.';
END
GO

USE [SporSalonuOtomasyonDB];
GO
