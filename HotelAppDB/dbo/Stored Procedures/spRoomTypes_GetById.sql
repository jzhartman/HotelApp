CREATE PROCEDURE [dbo].[spRoomTypes_GetById]
	@Id int
AS
begin
	set nocount on;

	select [Id], [Title], [Description], [Price]
	from RoomTypes
	where Id = @Id

end
