CREATE TABLE dbo.WechatSourceConfig (
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    WechatId NVARCHAR(100) NOT NULL,
    IsEnabled BIT NOT NULL DEFAULT(1),
    Weight INT NOT NULL DEFAULT(1),
    CreatedDate DATETIME2 NOT NULL,
    UpdatedDate DATETIME2 NOT NULL
);

CREATE TABLE dbo.NewsArticle (
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    Title NVARCHAR(500) NOT NULL,
    PublishDate DATETIME2 NULL,
    Location VARCHAR(200) NULL,
    ContentText NVARCHAR(MAX) NOT NULL,
    SourceUrl NVARCHAR(1000) NOT NULL,
    IsMajor BIT NOT NULL DEFAULT(0),
    SourceWechat NVARCHAR(200) NOT NULL,
    SimHash VARCHAR(64) NULL,
    IsDuplicate BIT NOT NULL DEFAULT(0),
    CreatedDate DATETIME2 NOT NULL,
    UpdatedDate DATETIME2 NOT NULL
);

CREATE UNIQUE INDEX IX_NewsArticle_SourceUrl ON dbo.NewsArticle(SourceUrl);
CREATE INDEX IX_NewsArticle_PublishDate ON dbo.NewsArticle(PublishDate);
CREATE INDEX IX_NewsArticle_IsDuplicate ON dbo.NewsArticle(IsDuplicate);
