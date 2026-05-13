using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace LB5_Prok.FolderforModel
{
    public partial class ModelDB : DbContext
    {
        public ModelDB()
            : base("name=ModelDB1")
        {
        }

        public virtual DbSet<Table_Motorbike> Bikes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}
