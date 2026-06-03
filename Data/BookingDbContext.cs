namespace BookingApi.Data;

using BookingApi.Models;
using Microsoft.EntityFrameworkCore;

public class BookingDbContext : DbContext
{
    public DbSet<Room> Rooms => Set<Room>();

    public BookingDbContext(DbContextOptions<BookingDbContext> options) : base(options)
    {
    }
}