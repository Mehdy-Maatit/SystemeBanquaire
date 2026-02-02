CREATE TABLE [dbo].[LoginTable] (
    [id]       INT           IDENTITY (1, 1) NOT NULL,
    [username] NVARCHAR (50) NULL,
    [password] NVARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);

