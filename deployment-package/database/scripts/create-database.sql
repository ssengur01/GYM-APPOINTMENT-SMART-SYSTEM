-- Create Database for Spor Salonu Randevu Sistemi
-- This script creates the production database with Turkish collation

USE master;
GO

-- Check if database already exists
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'SporSalonuRandevuDB')
BEGIN
    PRINT 'Database SporSalonuRandevuDB already exists.'
    PRINT 'If you want to recreate it, please drop it manually first.'
    -- Uncomment the following lines to drop and recreate
    -- ALTER DATABASE SporSalonuRandevuDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    -- DROP DATABASE SporSalonuRandevuDB;
    -- PRINT 'Existing database dropped.'
END
ELSE
BEGIN
    -- Create database with Turkish collation
    CREATE DATABASE SporSalonuRandevuDB
    COLLATE Turkish_CI_AS;
    
    PRINT 'Database SporSalonuRandevuDB created successfully.'
END
GO

-- Set database options
ALTER DATABASE SporSalonuRandevuDB 
SET RECOVERY SIMPLE,
    ANSI_NULL_DEFAULT OFF,
    ANSI_NULLS OFF,
    ANSI_PADDING OFF,
    ANSI_WARNINGS OFF,
    ARITHABORT OFF,
    AUTO_CLOSE OFF,
    AUTO_SHRINK OFF,
    AUTO_CREATE_STATISTICS ON,
    AUTO_UPDATE_STATISTICS ON;
GO

PRINT 'Database configuration completed.'
PRINT ''
PRINT 'Next steps:'
PRINT '1. Run create-user.sql to create the application user'
PRINT '2. Run migrations using run-migrations.ps1'
GO
