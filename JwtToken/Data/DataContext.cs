using System;
using JwtToken.Entities;
using Microsoft.EntityFrameworkCore;

namespace JwtToken.Data;

public class DataContext(DbContextOptions<DataContext> option) : DbContext(option)
{
    public DbSet<User> Users {get;set;}
}
