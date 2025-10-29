using Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Entity.Context
{

    public class SecurityContext : DbContext
    {
        private readonly IConfiguration _configuration;

        public SecurityContext(DbContextOptions<SecurityContext> options, IConfiguration configuration)
            : base(options)
        {
            _configuration = configuration;
        }

        #region DbSets
        public DbSet<User> users { get; set; }
        public DbSet<Person> persons { get; set; }
        public DbSet<Rol> rols { get; set; }
        public DbSet<RolUser> rolUsers { get; set; }
        public DbSet<Module> modules { get; set; }
        public DbSet<Form> forms { get; set; }
        public DbSet<FormModule> formModules { get; set; }
        public DbSet<Permission> permissions { get; set; }
        public DbSet<RolFormPermission> rolFormPermissions { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Person)
                .WithOne(p => p.User)
                .HasForeignKey<User>(u => u.PersonId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasMany(u => u.RolUsers)
                .WithOne(ru => ru.User)
                .HasForeignKey(ru => ru.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Rol>()
                .HasMany(r => r.RolUsers)
                .WithOne(ru => ru.Rol)
                .HasForeignKey(ru => ru.RolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Module>()
                .HasMany(m => m.ModuleForms)
                .WithOne(fm => fm.Module)
                .HasForeignKey(fm => fm.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Form>()
                .HasMany(f => f.ModuleForms)
                .WithOne(fm => fm.Form)
                .HasForeignKey(fm => fm.FormId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Rol>()
                .HasMany(r => r.RolFormPermissions)
                .WithOne(rp => rp.Rol)
                .HasForeignKey(rp => rp.RolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Form>()
                .HasMany(f => f.RolFormPermissions)
                .WithOne(rp => rp.Form)
                .HasForeignKey(rp => rp.FormId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Permission>()
                .HasMany(p => p.RolFormPermissions)
                .WithOne(rp => rp.Permission)
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>().ToTable("User");
            modelBuilder.Entity<Person>().ToTable("Person");
            modelBuilder.Entity<Rol>().ToTable("Rol");
            modelBuilder.Entity<RolUser>().ToTable("RolUser");
            modelBuilder.Entity<Module>().ToTable("Module");
            modelBuilder.Entity<Form>().ToTable("Form");
            modelBuilder.Entity<FormModule>().ToTable("FormModule");
            modelBuilder.Entity<Permission>().ToTable("Permission");
            modelBuilder.Entity<RolFormPermission>().ToTable("RolFormPermission");
        }
    }
}
