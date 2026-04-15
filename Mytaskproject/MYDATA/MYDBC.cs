using Microsoft.EntityFrameworkCore;
using Mytaskproject.Data;

namespace Mytaskproject.MYDATA
{
    public class MYDBC: DbContext
    {
        public MYDBC(DbContextOptions options) : base(options)
        {
        }

       public DbSet<PROJECT> PROJECTS { get; set; }
        public DbSet<Resource> Resources { get; set; }
    }
}
