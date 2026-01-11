CREATE PROCEDURE [dbo].[spBookings_Search]
	@lastName nvarchar(50),
	@date date
AS
begin
	set nocount on

	select	[b].[Id], [b].[RoomId], [b].[GuestId], [b].[StartDate], [b].[EndDate], [b].[CheckedIn], [b].[TotalPrice],
			[g].[FirstName], [g].[LastName],
			[r].[RoomNumber], [r].[RoomTypeId],
			[rt].[Title], [rt].[Description], [rt].[Price]
	from dbo.Bookings b
	inner join dbo.Guests g on g.Id = b.GuestId
	inner join dbo.Rooms r on r.Id = r.RoomTypeId
	inner join dbo.RoomTypes rt on rt.Id = r.RoomTypeId
	where @lastName = g.LastName
		and @date >= b.StartDate
		and @date < b.EndDate

end