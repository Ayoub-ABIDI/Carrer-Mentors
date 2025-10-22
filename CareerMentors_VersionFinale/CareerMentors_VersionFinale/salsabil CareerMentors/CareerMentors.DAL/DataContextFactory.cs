using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CareerMentors.DAL
{
    public class DataContextFactory : IDesignTimeDbContextFactory<CareerMentorsDbContext>

    {
        public CareerMentorsDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<CareerMentorsDbContext>();

            optionsBuilder.UseSqlServer("server=(LocalDB)\\MSSQLLocalDB;Database=CareerMentorsDB;Trusted_Connection=True;MultipleActiveResultSets=true");
            return new CareerMentorsDbContext(optionsBuilder.Options);
        }
    }
}
