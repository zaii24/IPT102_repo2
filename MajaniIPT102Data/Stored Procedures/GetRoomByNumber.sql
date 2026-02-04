CREATE PROCEDURE [dbo].[GetRoomByNumber]
	@RoomNumber NVARCHAR(10) = NULL
AS
	BEGIN
	SELECT r.[RoomID] AS ID,
		   r.[RoomNumber] AS Number,
		   r.[Capacity] AS Capacity,
		   r.[IsAvailable] AS IsAvailable
		   FROM [dbo].[Room] AS r
		   WHERE r.[RoomNumber] = @RoomNumber
	END
