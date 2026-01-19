using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Repo.EF.Models;

namespace Repo.EF.Database
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext():base("myconn")
        {

        }

        public DbSet<Students> students { get; set; }
    }
}
