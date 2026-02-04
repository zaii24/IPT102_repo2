CREATE PROCEDURE [dbo].[CreateRoom]
	@RoomID NVARCHAR(50) = NULL,
	@RoomNumber NVARCHAR(10) = NULL,
	@Capacity INT = NULL,
	@IsAvailable BIT = NULL
AS
BEGIN
	INSERT INTO [dbo].[Room] (RoomID, RoomNumber, Capacity, IsAvailable)
	VALUES (@RoomID, @RoomNumber, @Capacity, @IsAvailable)
END

