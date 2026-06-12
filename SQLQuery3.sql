CREATE TABLE LostItems (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Title NVARCHAR(100) NOT NULL,
    Description NVARCHAR(MAX),
    CategoryId INT NOT NULL,
    DateLost DATE NOT NULL,
    Location NVARCHAR(150),
    ImagePath NVARCHAR(255),
    Status NVARCHAR(20) DEFAULT 'Open',
    DateReported DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_LostItems_UsersLF FOREIGN KEY (UserId) REFERENCES UsersLF(Id),
    CONSTRAINT FK_LostItems_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
);