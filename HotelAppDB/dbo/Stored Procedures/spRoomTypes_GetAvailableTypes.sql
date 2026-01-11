CREATE PROCEDURE [dbo].[spRoomTypes_GetAvailableTypes]
	@startDate date,
	@endDate date
AS
BEGIN
	SET NOCOUNT ON;

	select t.Id, t.Title, T.Description, t.Price
	from dbo.Rooms r
	INNER JOIN dbo.RoomTypes t on t.Id = r.RoomTypeId
	where r.Id not in (

		select b.RoomId
		from dbo.Bookings b
		where	(@startDate < b.StartDate and @endDate > b.EndDate)
			or	(b.StartDate <= @endDate and @endDate < b.EndDate)
			or	(b.StartDate <= @startDate and @startDate < b.EndDate)
	)
	group by t.Id, t.Title, T.Description, t.Price


END
