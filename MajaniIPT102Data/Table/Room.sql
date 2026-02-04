CREATE TABLE [dbo].[Room]
(
	[RoomID] NVARCHAR(50) NOT NULL PRIMARY KEY,
	[RoomNumber] NVARCHAR(10),
	[Capacity] INT,
	[IsAvailable] BIT
)
