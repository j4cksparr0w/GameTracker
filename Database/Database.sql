CREATE TABLE GameType (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);
ALTER TABLE GameType ADD CONSTRAINT UQ_GameType_Name UNIQUE (Name);

CREATE TABLE Genre (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);
ALTER TABLE Genre ADD CONSTRAINT UQ_Genre_Name UNIQUE (Name);

CREATE TABLE Game (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(2000) NOT NULL,
    Developer NVARCHAR(150) NOT NULL,
    ReleaseDate DATE NULL,
    MetacriticScore INT NULL,
    CoverImageUrl NVARCHAR(500) NULL,
    GameTypeId INT NOT NULL
);
ALTER TABLE Game ADD CONSTRAINT UQ_Game_Name UNIQUE (Name);
ALTER TABLE Game ADD CONSTRAINT CK_Game_MetacriticScore CHECK (MetacriticScore IS NULL OR (MetacriticScore >= 0 AND MetacriticScore <= 100));
ALTER TABLE Game ADD CONSTRAINT FK_Game_GameType FOREIGN KEY (GameTypeId) REFERENCES GameType(Id);

CREATE TABLE GameGenre (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL CONSTRAINT DF_GameGenre_Name DEFAULT(N''),
    GameId INT NOT NULL,
    GenreId INT NOT NULL
);
ALTER TABLE GameGenre ADD CONSTRAINT FK_GameGenre_Game FOREIGN KEY (GameId) REFERENCES Game(Id) ON DELETE CASCADE;
ALTER TABLE GameGenre ADD CONSTRAINT FK_GameGenre_Genre FOREIGN KEY (GenreId) REFERENCES Genre(Id) ON DELETE CASCADE;
ALTER TABLE GameGenre ADD CONSTRAINT UQ_GameGenre_Game_Genre UNIQUE (GameId, GenreId);

CREATE TABLE [User] (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL CONSTRAINT DF_User_Name DEFAULT(N''),
    Username NVARCHAR(50) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    PasswordHash NVARCHAR(64) NOT NULL,
    [Role] NVARCHAR(20) NOT NULL CONSTRAINT DF_User_Role DEFAULT('Admin'),
    FirstName NVARCHAR(80) NULL,
    LastName NVARCHAR(80) NULL,
    Phone NVARCHAR(30) NULL
);
ALTER TABLE [User] ADD CONSTRAINT UQ_User_Username UNIQUE (Username);

CREATE TABLE UserGame (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL CONSTRAINT DF_UserGame_Name DEFAULT(N''),
    UserId INT NOT NULL,
    GameId INT NOT NULL,
    [Status] NVARCHAR(20) NOT NULL CONSTRAINT DF_UserGame_Status DEFAULT('Playing'),
    Rating INT NULL,
    ReviewText NVARCHAR(2000) NULL,
    IsApproved BIT NOT NULL CONSTRAINT DF_UserGame_IsApproved DEFAULT(0),
    ReviewedAt DATETIME2 NULL,
    ApprovedAt DATETIME2 NULL
);
ALTER TABLE UserGame ADD CONSTRAINT FK_UserGame_User FOREIGN KEY (UserId) REFERENCES [User](Id) ON DELETE CASCADE;
ALTER TABLE UserGame ADD CONSTRAINT FK_UserGame_Game FOREIGN KEY (GameId) REFERENCES Game(Id) ON DELETE CASCADE;
ALTER TABLE UserGame ADD CONSTRAINT CK_UserGame_Rating CHECK (Rating IS NULL OR (Rating >= 1 AND Rating <= 10));
ALTER TABLE UserGame ADD CONSTRAINT UQ_UserGame_User_Game UNIQUE (UserId, GameId);

CREATE TABLE [Log] (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL CONSTRAINT DF_Log_Name DEFAULT(N''),
    [Timestamp] DATETIME2 NOT NULL CONSTRAINT DF_Log_Timestamp DEFAULT SYSUTCDATETIME(),
    [Level] NVARCHAR(20) NOT NULL,
    [Message] NVARCHAR(1000) NOT NULL
);

INSERT INTO GameType (Name) VALUES (N'Action'), (N'RPG'), (N'Strategy');
INSERT INTO Genre (Name) VALUES (N'Shooter'), (N'Fantasy'), (N'Adventure'), (N'Puzzle');

INSERT INTO [User] (Name, Username, Email, PasswordHash, [Role], FirstName, LastName, Phone)
VALUES (N'admin', N'admin', N'admin@gametracker.local',
        N'3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121',
        N'Admin', N'Admin', N'User', N'');

INSERT INTO [User] (Name, Username, Email, PasswordHash, [Role], FirstName, LastName, Phone)
VALUES (N'user', N'user', N'user@gametracker.local',
        N'bc5848f227cc161eb5f68dfe98cb13110a9c843ce69e953a88107d865583d397',
        N'User', N'User', N'Account', N'');



INSERT INTO Game (Name, Description, Developer, ReleaseDate, MetacriticScore, CoverImageUrl, GameTypeId)
VALUES
(N'Doom Eternal', N'Fast-paced FPS with intense combat and mobility.', N'id Software', '2020-03-20', 88, N'https://example.com/doom-eternal.jpg', (SELECT Id FROM GameType WHERE Name = N'Action')),
(N'The Witcher 3', N'Open-world RPG focused on story, exploration and quests.', N'CD Projekt Red', '2015-05-19', 93, N'https://example.com/witcher3.jpg', (SELECT Id FROM GameType WHERE Name = N'RPG')),
(N'Civilization VI', N'Turn-based strategy where you build an empire through the ages.', N'Firaxis Games', '2016-10-21', 88, N'https://example.com/civ6.jpg', (SELECT Id FROM GameType WHERE Name = N'Strategy'));




INSERT INTO GameGenre (GameId, GenreId)
SELECT g.Id, ge.Id
FROM Game g, Genre ge
WHERE g.Name = N'Doom Eternal' AND ge.Name = N'Shooter';

INSERT INTO GameGenre (GameId, GenreId)
SELECT g.Id, ge.Id
FROM Game g, Genre ge
WHERE g.Name = N'Doom Eternal' AND ge.Name = N'Adventure';

INSERT INTO GameGenre (GameId, GenreId)
SELECT g.Id, ge.Id
FROM Game g, Genre ge
WHERE g.Name = N'The Witcher 3' AND ge.Name = N'Fantasy';

INSERT INTO GameGenre (GameId, GenreId)
SELECT g.Id, ge.Id
FROM Game g, Genre ge
WHERE g.Name = N'The Witcher 3' AND ge.Name = N'Adventure';



IF NOT EXISTS (SELECT 1 FROM GameType WHERE Name = N'Horror')
    INSERT INTO GameType (Name) VALUES (N'Horror');

IF NOT EXISTS (SELECT 1 FROM GameType WHERE Name = N'Racing')
    INSERT INTO GameType (Name) VALUES (N'Racing');

IF NOT EXISTS (SELECT 1 FROM GameType WHERE Name = N'Simulation')
    INSERT INTO GameType (Name) VALUES (N'Simulation');

IF NOT EXISTS (SELECT 1 FROM GameType WHERE Name = N'Platformer')
    INSERT INTO GameType (Name) VALUES (N'Platformer');


IF NOT EXISTS (SELECT 1 FROM Genre WHERE Name = N'Open World')
    INSERT INTO Genre (Name) VALUES (N'Open World');

IF NOT EXISTS (SELECT 1 FROM Genre WHERE Name = N'Horror')
    INSERT INTO Genre (Name) VALUES (N'Horror');

IF NOT EXISTS (SELECT 1 FROM Genre WHERE Name = N'Racing')
    INSERT INTO Genre (Name) VALUES (N'Racing');

IF NOT EXISTS (SELECT 1 FROM Genre WHERE Name = N'Sci-Fi')
    INSERT INTO Genre (Name) VALUES (N'Sci-Fi');

IF NOT EXISTS (SELECT 1 FROM Genre WHERE Name = N'Indie')
    INSERT INTO Genre (Name) VALUES (N'Indie');


IF NOT EXISTS (SELECT 1 FROM Game WHERE Name = N'Baldur''s Gate 3')
    INSERT INTO Game (Name, Description, Developer, ReleaseDate, MetacriticScore, CoverImageUrl, GameTypeId)
    VALUES (N'Baldur''s Gate 3', N'Fantasy role-playing game with turn-based combat and a large story campaign.', N'Larian Studios', '2023-08-03', 98, N'', (SELECT Id FROM GameType WHERE Name = N'RPG'));

IF NOT EXISTS (SELECT 1 FROM Game WHERE Name = N'Elden Ring')
    INSERT INTO Game (Name, Description, Developer, ReleaseDate, MetacriticScore, CoverImageUrl, GameTypeId)
    VALUES (N'Elden Ring', N'Open world action RPG focused on exploration, bosses and character builds.', N'FromSoftware', '2022-02-25', 96, N'', (SELECT Id FROM GameType WHERE Name = N'RPG'));

IF NOT EXISTS (SELECT 1 FROM Game WHERE Name = N'Red Dead Redemption 2')
    INSERT INTO Game (Name, Description, Developer, ReleaseDate, MetacriticScore, CoverImageUrl, GameTypeId)
    VALUES (N'Red Dead Redemption 2', N'Open world western adventure with story missions and exploration.', N'Rockstar Games', '2018-10-26', 97, N'', (SELECT Id FROM GameType WHERE Name = N'Action'));

IF NOT EXISTS (SELECT 1 FROM Game WHERE Name = N'Hades')
    INSERT INTO Game (Name, Description, Developer, ReleaseDate, MetacriticScore, CoverImageUrl, GameTypeId)
    VALUES (N'Hades', N'Action roguelike game about escaping the underworld.', N'Supergiant Games', '2020-09-17', 93, N'', (SELECT Id FROM GameType WHERE Name = N'Action'));

IF NOT EXISTS (SELECT 1 FROM Game WHERE Name = N'Portal 2')
    INSERT INTO Game (Name, Description, Developer, ReleaseDate, MetacriticScore, CoverImageUrl, GameTypeId)
    VALUES (N'Portal 2', N'Puzzle game with portals, physics and dark humor.', N'Valve', '2011-04-19', 95, N'', (SELECT Id FROM GameType WHERE Name = N'Strategy'));

IF NOT EXISTS (SELECT 1 FROM Game WHERE Name = N'Resident Evil 2')
    INSERT INTO Game (Name, Description, Developer, ReleaseDate, MetacriticScore, CoverImageUrl, GameTypeId)
    VALUES (N'Resident Evil 2', N'Survival horror remake with puzzles, exploration and zombies.', N'Capcom', '2019-01-25', 91, N'', (SELECT Id FROM GameType WHERE Name = N'Horror'));

IF NOT EXISTS (SELECT 1 FROM Game WHERE Name = N'Forza Horizon 5')
    INSERT INTO Game (Name, Description, Developer, ReleaseDate, MetacriticScore, CoverImageUrl, GameTypeId)
    VALUES (N'Forza Horizon 5', N'Open world racing game with cars, events and exploration.', N'Playground Games', '2021-11-09', 92, N'', (SELECT Id FROM GameType WHERE Name = N'Racing'));

IF NOT EXISTS (SELECT 1 FROM Game WHERE Name = N'Minecraft')
    INSERT INTO Game (Name, Description, Developer, ReleaseDate, MetacriticScore, CoverImageUrl, GameTypeId)
    VALUES (N'Minecraft', N'Sandbox game focused on building, survival and exploration.', N'Mojang Studios', '2011-11-18', 93, N'', (SELECT Id FROM GameType WHERE Name = N'Simulation'));

IF NOT EXISTS (SELECT 1 FROM Game WHERE Name = N'Stardew Valley')
    INSERT INTO Game (Name, Description, Developer, ReleaseDate, MetacriticScore, CoverImageUrl, GameTypeId)
    VALUES (N'Stardew Valley', N'Farming simulation game with relationships, mining and crafting.', N'ConcernedApe', '2016-02-26', 89, N'', (SELECT Id FROM GameType WHERE Name = N'Simulation'));

IF NOT EXISTS (SELECT 1 FROM Game WHERE Name = N'Hollow Knight')
    INSERT INTO Game (Name, Description, Developer, ReleaseDate, MetacriticScore, CoverImageUrl, GameTypeId)
    VALUES (N'Hollow Knight', N'Indie platform adventure game set in an underground kingdom.', N'Team Cherry', '2017-02-24', 90, N'', (SELECT Id FROM GameType WHERE Name = N'Platformer'));

IF NOT EXISTS (SELECT 1 FROM Game WHERE Name = N'Cyberpunk 2077')
    INSERT INTO Game (Name, Description, Developer, ReleaseDate, MetacriticScore, CoverImageUrl, GameTypeId)
    VALUES (N'Cyberpunk 2077', N'Sci-fi open world RPG set in Night City.', N'CD Projekt Red', '2020-12-10', 86, N'', (SELECT Id FROM GameType WHERE Name = N'RPG'));

IF NOT EXISTS (SELECT 1 FROM Game WHERE Name = N'Mass Effect 2')
    INSERT INTO Game (Name, Description, Developer, ReleaseDate, MetacriticScore, CoverImageUrl, GameTypeId)
    VALUES (N'Mass Effect 2', N'Sci-fi RPG about building a crew and completing a dangerous mission.', N'BioWare', '2010-01-26', 94, N'', (SELECT Id FROM GameType WHERE Name = N'RPG'));


IF NOT EXISTS (
    SELECT 1 FROM GameGenre gg
    JOIN Game g ON gg.GameId = g.Id
    JOIN Genre ge ON gg.GenreId = ge.Id
    WHERE g.Name = N'Baldur''s Gate 3' AND ge.Name = N'Fantasy'
)
INSERT INTO GameGenre (GameId, GenreId)
SELECT g.Id, ge.Id FROM Game g, Genre ge
WHERE g.Name = N'Baldur''s Gate 3' AND ge.Name = N'Fantasy';

IF NOT EXISTS (
    SELECT 1 FROM GameGenre gg
    JOIN Game g ON gg.GameId = g.Id
    JOIN Genre ge ON gg.GenreId = ge.Id
    WHERE g.Name = N'Elden Ring' AND ge.Name = N'Open World'
)
INSERT INTO GameGenre (GameId, GenreId)
SELECT g.Id, ge.Id FROM Game g, Genre ge
WHERE g.Name = N'Elden Ring' AND ge.Name = N'Open World';

IF NOT EXISTS (
    SELECT 1 FROM GameGenre gg
    JOIN Game g ON gg.GameId = g.Id
    JOIN Genre ge ON gg.GenreId = ge.Id
    WHERE g.Name = N'Red Dead Redemption 2' AND ge.Name = N'Open World'
)
BEGIN
    INSERT INTO GameGenre (GameId, GenreId)
    SELECT g.Id, ge.Id FROM Game g, Genre ge
    WHERE g.Name = N'Red Dead Redemption 2' AND ge.Name = N'Open World';
END

IF NOT EXISTS (
    SELECT 1 FROM GameGenre gg
    JOIN Game g ON gg.GameId = g.Id
    JOIN Genre ge ON gg.GenreId = ge.Id
    WHERE g.Name = N'Resident Evil 2' AND ge.Name = N'Horror'
)
INSERT INTO GameGenre (GameId, GenreId)
SELECT g.Id, ge.Id FROM Game g, Genre ge
WHERE g.Name = N'Resident Evil 2' AND ge.Name = N'Horror';

IF NOT EXISTS (
    SELECT 1 FROM GameGenre gg
    JOIN Game g ON gg.GameId = g.Id
    JOIN Genre ge ON gg.GenreId = ge.Id
    WHERE g.Name = N'Forza Horizon 5' AND ge.Name = N'Racing'
)
INSERT INTO GameGenre (GameId, GenreId)
SELECT g.Id, ge.Id FROM Game g, Genre ge
WHERE g.Name = N'Forza Horizon 5' AND ge.Name = N'Racing';

IF NOT EXISTS (
    SELECT 1 FROM GameGenre gg
    JOIN Game g ON gg.GameId = g.Id
    JOIN Genre ge ON gg.GenreId = ge.Id
    WHERE g.Name = N'Hollow Knight' AND ge.Name = N'Indie'
)
INSERT INTO GameGenre (GameId, GenreId)
SELECT g.Id, ge.Id FROM Game g, Genre ge
WHERE g.Name = N'Hollow Knight' AND ge.Name = N'Indie';

IF NOT EXISTS (
    SELECT 1 FROM GameGenre gg
    JOIN Game g ON gg.GameId = g.Id
    JOIN Genre ge ON gg.GenreId = ge.Id
    WHERE g.Name = N'Cyberpunk 2077' AND ge.Name = N'Sci-Fi'
)
INSERT INTO GameGenre (GameId, GenreId)
SELECT g.Id, ge.Id FROM Game g, Genre ge
WHERE g.Name = N'Cyberpunk 2077' AND ge.Name = N'Sci-Fi';

IF NOT EXISTS (
    SELECT 1 FROM GameGenre gg
    JOIN Game g ON gg.GameId = g.Id
    JOIN Genre ge ON gg.GenreId = ge.Id
    WHERE g.Name = N'Mass Effect 2' AND ge.Name = N'Sci-Fi'
)
INSERT INTO GameGenre (GameId, GenreId)
SELECT g.Id, ge.Id FROM Game g, Genre ge
WHERE g.Name = N'Mass Effect 2' AND ge.Name = N'Sci-Fi';


IF NOT EXISTS (SELECT 1 FROM [Log] WHERE [Message] = N'Sample data inserted.')
    INSERT INTO [Log] ([Level], [Message])
    VALUES (N'Info', N'Sample data inserted.');

IF NOT EXISTS (SELECT 1 FROM [Log] WHERE [Message] = N'Application started for demo.')
    INSERT INTO [Log] ([Level], [Message])
    VALUES (N'Info', N'Application started for demo.');




SELECT COUNT(*) AS GamesCount FROM Game;
SELECT COUNT(*) AS GameTypesCount FROM GameType;
SELECT COUNT(*) AS GenresCount FROM Genre;
SELECT COUNT(*) AS GameGenresCount FROM GameGenre;