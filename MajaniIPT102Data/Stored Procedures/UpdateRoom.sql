CREATE PROCEDURE [dbo].[UpdateRoom]
	@RoomID NVARCHAR(50) = NULL,
	@RoomNumber NVARCHAR(10) = NULL,
	@Capacity INT = NULL,
	@IsAvailable BIT = NULL
AS
	BEGIN
	Update [dbo].[Room]
	SET [RoomNumber] = @RoomNumber,
		[Capacity] = @Capacity,
		[IsAvailable] = @IsAvailable
  WHERE	[RoomID] = @RoomID

	END
