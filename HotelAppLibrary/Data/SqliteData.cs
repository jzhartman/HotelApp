using HotelAppLibrary.Databases;
using HotelAppLibrary.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelAppLibrary.Data
{
    public class SqliteData : IDatabaseData
    {
        private readonly ISqliteDataAccess _db;
        private readonly string connectionStringName = "SQLiteDb";

        public SqliteData(ISqliteDataAccess db)
        {
            _db = db;
        }
        public void BookGuest(string firstName, string lastName, DateTime startDate, DateTime endDate, int roomTypeId)
        {
            string sql = @"select 1 from Guests where FirstName = @firstName and LastName = @lastName";
            int results = _db.LoadData<dynamic, dynamic>(sql,
                                                        new { firstName, lastName },
                                                        connectionStringName).Count();

            if (results == 0)
            {
                sql = @"insert into Guests (FirstName, LastName)
		                values (@firstName, @lastName)";

                _db.SaveData(sql,
                            new { firstName, lastName },
                            connectionStringName);
            }

            sql = @"select [Id], [FirstName], [LastName]
	                from Guests
	                where FirstName = @firstName and LastName = @lastName limit 1";


            GuestModel guest = _db.LoadData<GuestModel, dynamic>(sql,
                                                                 new { firstName, lastName },
                                                                 connectionStringName).First();

            RoomTypeModel roomType = _db.LoadData<RoomTypeModel, dynamic>("select * from RoomTypes where Id = @Id",
                                                                          new { Id = roomTypeId },
                                                                          connectionStringName).First();

            TimeSpan timeStaying = endDate.Date.Subtract(startDate.Date);

            sql = @"select r.*
	                from Rooms r
	                INNER JOIN RoomTypes t on t.Id = r.RoomTypeId
	                where r.RoomTypeId = @roomTypeId and r.Id not in
	                (
		                select b.RoomId
		                from Bookings b
		                where	(@startDate < b.StartDate and @endDate > b.EndDate)
			                or	(b.StartDate <= @endDate and @endDate < b.EndDate)
			                or	(b.StartDate <= @startDate and @startDate < b.EndDate)
	                )";


            List<RoomModel> availableRooms = _db.LoadData<RoomModel, dynamic>(sql,
                                                                              new { startDate, endDate, roomTypeId },
                                                                              connectionStringName);

            sql = @"insert into Bookings (RoomId, GuestId, StartDate, EndDate, TotalPrice)
	                values (@roomId, @guestId, @startDate, @endDate, @totalPrice)";

            _db.SaveData(sql,
                         new
                         {
                             roomId = availableRooms.First().Id,
                             guestId = guest.Id,
                             startDate = startDate,
                             endDate = endDate,
                             totalPrice = timeStaying.Days * roomType.Price
                         },
                         connectionStringName);
        }

        public void CheckInGuest(int bookingId)
        {
            string sql = @"	update Bookings
	                        set CheckedIn = 1
	                        where Id = @Id";

            _db.SaveData(sql,
                new { Id = bookingId },
                connectionStringName);
        }

        public List<RoomTypeModel> GetAvailableRoomTypes(DateTime startDate, DateTime endDate)
        {
            string sql = @"	select t.Id, t.Title, T.Description, t.Price
	                        from Rooms r
	                        INNER JOIN RoomTypes t on t.Id = r.RoomTypeId
	                        where r.Id not in (
		                        select b.RoomId
		                        from Bookings b
		                        where	(@startDate < b.StartDate and @endDate > b.EndDate)
			                        or	(b.StartDate <= @endDate and @endDate < b.EndDate)
			                        or	(b.StartDate <= @startDate and @startDate < b.EndDate)
	                        )
	                        group by t.Id, t.Title, T.Description, t.Price";

            var output = _db.LoadData<RoomTypeModel, dynamic>(sql,
                                                            new { startDate, endDate },
                                                            connectionStringName);

            foreach (var row in output)
            {
                row.Price = row.Price / 100M;
            }

            return output;
        }

        public RoomTypeModel GetRoomTypeById(int id)
        {
            string sql = $@"select [Id], [Title], [Description], [Price]
	                        from RoomTypes
	                        where Id = @Id";

            return _db.LoadData<RoomTypeModel, dynamic>(sql,
                                            new { Id = id },
                                            connectionStringName).FirstOrDefault();
        }

        public List<BookingFullModel> SearchBookings(string lastName)
        {
            string sql = @"	select	[b].[Id], [b].[RoomId], [b].[GuestId], [b].[StartDate], [b].[EndDate], [b].[CheckedIn], [b].[TotalPrice],
			                        [g].[FirstName], [g].[LastName],
			                        [r].[RoomNumber], [r].[RoomTypeId],
			                        [rt].[Title], [rt].[Description], [rt].[Price]
	                        from Bookings b
	                        inner join Guests g on g.Id = b.GuestId
	                        inner join Rooms r on r.Id = r.RoomTypeId
	                        inner join RoomTypes rt on rt.Id = r.RoomTypeId
	                        where @lastName = g.LastName
		                        and @date >= b.StartDate
		                        and @date < b.EndDate";

            var bookings = _db.LoadData<BookingFullModel, dynamic>(sql,
                                                            new { lastName, date = DateTime.Now.Date },
                                                            connectionStringName);
            foreach (var booking in bookings)
            {
                booking.TotalPrice = booking.TotalPrice / 100M;
            }

            return bookings;
        }
    }
}
