using Entity.Domain.Interfaces;
using Entity.Domain.Models;
using Entity.Domain.Models.Auth;
using Entity.Domain.Models.Implements;
using Entity.Domain.Models.Implements.appoinments;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Reflection;

namespace Entity.Infrastructure.Contexts
{
    public class    ApplicationDbContext : DbContext
    {
        protected readonly IConfiguration _configuration;
        private readonly IAuditService _auditService;
        private readonly IHttpContextAccessor _http;

        public ApplicationDbContext(
             DbContextOptions<ApplicationDbContext> options,
             IConfiguration configuration,
             IHttpContextAccessor httpContextAccessor
         ) : base(options)
        {
            _configuration = configuration;
            _http = httpContextAccessor;
        }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        ///<summary>
        ///Implementación DBSet
        ///</summary>

        public DbSet<User> Users {  get; set; }
        public DbSet<Person> Persons {  get; set; }
        public DbSet<Rol> Rols { get; set; }
        public DbSet<RolUser> RolUsers { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }


        public DbSet<Form> Forms { get; set; }
        public DbSet<Domain.Models.Implements.Module> Modules { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolFormPermission> RolFormPermissions { get; set; }
        public DbSet<FormModule> FormModules { get; set; }


        // 🏥 Consultorios
        public DbSet<ConsultingRoom> ConsultingRooms { get; set; }

        // 👨‍⚕️ Doctores
        public DbSet<Doctor> Doctors { get; set; }

        // 🗓️ Horarios generales
        public DbSet<Shedule> Schedules { get; set; }

        // ⏰ Bloques horarios específicos
        public DbSet<ScheduleHour> ScheduleHours { get; set; }

        // 🧬 Especialidades médicas
        public DbSet<Specialty> Specialties { get; set; }

        // 🩺 Tipos de cita
        public DbSet<TypeCitation> TypeCitations { get; set; }

        // 📋 Citas médicas registradas
        public DbSet<Citation> Citations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasOne(u => u.Person)
                .WithOne(p => p.User)
                .HasForeignKey<User>(u => u.PersonId)
                .OnDelete(DeleteBehavior.Cascade); // o Restrict, según lo que desees

            modelBuilder.Entity<Citation>()
       .HasOne(c => c.User)
       .WithMany()
       .HasForeignKey(c => c.UserId)
       .OnDelete(DeleteBehavior.Restrict);


            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }


    }
}
