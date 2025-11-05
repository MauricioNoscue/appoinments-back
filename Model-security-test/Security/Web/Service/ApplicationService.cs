using Business.Custom;
using Business.Interfaces.IBusinessImplements;
using Business.Interfaces.IBusinessImplements.appoinmentes;
using Business.Interfaces.IBusinessImplements.Auth;
using Business.Services;
using Business.Services.appoinements;
using Business.Services.Auth;
using Data.Interfaces.DataBasic;
using Data.Interfaces.IDataImplement;
using Data.Interfaces.IDataImplement.Appoinments;
using Data.Interfaces.IDataImplement.Auth;
using Data.Repositoy;
using Data.Services;
using Data.Services.appoinments;
using Data.Services.Auth;
using Helpers.AutoMapper;
using ModelSecurity.Infrastructure.Cookies.Implements;

namespace Web.Service
{
    public static class ApplicationService
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(AutoMapperProfile));

            services.AddScoped<IUserService, UserService>();
            
            services.AddScoped<IRolService, RolService>();
            services.AddScoped<IFormService, FormService>();
            services.AddScoped<IRolUserService, RolUserService>();
            services.AddScoped<IModuleService, ModuleService>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<IPersonService, PersonService>();
            services.AddScoped<IFormModuleService, FormModuleService>();
            services.AddScoped<IRolFormPermissionService, RolFormPermissionService>();

            //Jwt
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IToken, TokenBusiness>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IAuthCookieFactory, AuthCookieFactory>();


            services.AddHttpContextAccessor(); 

            // Data genérica y repositorios
            services.AddScoped(typeof(IData<>), typeof(DataGeneric<>));
            services.AddScoped<IRolUserRepository, RolUserRepository>();
            services.AddScoped<IFormModuleRepository, FormModuleRepository>();
            services.AddScoped<IRolFormPermissionRepository, RolFormPermissionRepository>();


            services.AddScoped<IUserRepository, UserRepository>();



            services.AddScoped<IConsultingRoomService, ConsultingRoomService>();
            services.AddScoped<IDoctorService, DoctorService>();
            services.AddScoped<IScheduleService, ScheduleService>();
            services.AddScoped<IScheduleHourService, ScheduleHourService>();
            services.AddScoped<ISpecialtyService, SpecialtyService>();
            services.AddScoped<ITypeCitationService, TypeCitationService>();
            services.AddScoped<ICitationService, CitationService>();


            services.AddScoped<IConsultoringRoomRepository, ConsultingRoomRepository>();
            services.AddScoped<IDoctorRepository, DoctorRepository>();
            services.AddScoped<ISheduleHourRepository, SheduleHourRepository>();
            services.AddScoped<ISheduleHourRepository, SheduleHourRepository>();
            services.AddScoped<ISpecialtyRepository, SpecialtyRepository>();
            services.AddScoped<ITypeCitationRepository, TypeCitationRepository>();
            services.AddScoped<ICitationRepository, CitationRepository>();

            return services;
        }
    }
}
