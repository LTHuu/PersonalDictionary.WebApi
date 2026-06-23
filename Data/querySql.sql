-- 1. Tạo Database
CREATE DATABASE PersonalDictionary;
GO

USE PersonalDictionary;
GO

-- 2. Tạo bảng Words
CREATE TABLE Words (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Text NVARCHAR(100) NOT NULL UNIQUE,
    Pronunciation NVARCHAR(100) NULL,
    CreatedAt DATETIME DEFAULT GETDATE() NOT NULL
);
GO

-- 3. Tạo bảng Meanings
CREATE TABLE Meanings (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    WordId INT NOT NULL,
    PartOfSpeech NVARCHAR(50) NOT NULL,
    VietnameseMeaning NVARCHAR(500) NOT NULL,
    ExampleEnglish NVARCHAR(1000) NULL,
    ExampleVietnamese NVARCHAR(1000) NULL,
    CONSTRAINT FK_Meanings_Words FOREIGN KEY (WordId) REFERENCES Words(Id) ON DELETE CASCADE
);
GO