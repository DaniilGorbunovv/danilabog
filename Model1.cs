using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace gorbunovgemo2
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=Model1")
        {
        }

        public virtual DbSet<categori> categori { get; set; }
        public virtual DbSet<manufacturer> manufacturer { get; set; }
        public virtual DbSet<order> order { get; set; }
        public virtual DbSet<postuppoint> postuppoint { get; set; }
        public virtual DbSet<product> product { get; set; }
        public virtual DbSet<product_in_order> product_in_order { get; set; }
        public virtual DbSet<provider> provider { get; set; }
        public virtual DbSet<role> role { get; set; }
        public virtual DbSet<status> status { get; set; }
        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }
        public virtual DbSet<unit> unit { get; set; }
        public virtual DbSet<users> users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<postuppoint>()
                .HasMany(e => e.order)
                .WithOptional(e => e.postuppoint)
                .HasForeignKey(e => e.pickuppoint_id);

            modelBuilder.Entity<product>()
                .Property(e => e.price)
                .HasPrecision(19, 4);

            modelBuilder.Entity<product>()
                .Property(e => e.count)
                .HasPrecision(6, 2);

            modelBuilder.Entity<product>()
                .Property(e => e.sale)
                .HasPrecision(4, 2);

            modelBuilder.Entity<role>()
                .Property(e => e.role1)
                .IsFixedLength();

            modelBuilder.Entity<status>()
                .HasMany(e => e.order)
                .WithRequired(e => e.status)
                .HasForeignKey(e => e.status_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<users>()
                .HasMany(e => e.order)
                .WithRequired(e => e.users)
                .HasForeignKey(e => e.user_id)
                .WillCascadeOnDelete(false);
        }
    }
}
