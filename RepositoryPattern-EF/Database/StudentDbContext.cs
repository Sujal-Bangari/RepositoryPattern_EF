using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using RepositoryPattern_EF.Models;

namespace RepositoryPattern_EF.Database
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext() : base("RepoPatt")
        { }
        public DbSet<Students> Students { get; set; }
        

        
    }
}