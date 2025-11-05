using AutoMapper;
using Entity.Domain.Models;
using Entity.Domain.Models.Implements;
using Entity.Domain.Models.Implements.appoinments;
using Entity.DTOs.Auth;
using Entity.DTOs.Create;
using Entity.DTOs.Default;
using Entity.DTOs.Default.appoinments;
using Entity.DTOs.Select;
using Entity.DTOs.Select.appointments;

namespace Helpers.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Rol, RolSelectDto>().ReverseMap();
            CreateMap<Rol, RolDto>().ReverseMap();

            CreateMap<User, UserSelectDto>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();


            CreateMap<RolUser, RolUserDto>().ReverseMap();
            CreateMap<RolUser, RolUserSelectDto>().ReverseMap();

            CreateMap<Form, FormSelectDto>().ReverseMap();
            CreateMap<Form, FormDto>().ReverseMap();


            CreateMap<Module, ModuleSelectDto>().ReverseMap();
            CreateMap<Module, ModuleDto>().ReverseMap();


            CreateMap<Permission, PermissionSelectDto>().ReverseMap();
            CreateMap<Permission, PermissionDto>().ReverseMap();


            CreateMap<Person, PersonSelectDto>().ReverseMap();
            CreateMap<Person, PersonDto>().ReverseMap();

            CreateMap<FormModule, FormModuleSelectDto>().ReverseMap();
            CreateMap<FormModule, FormModuleDto>().ReverseMap();

            CreateMap<RolFormPermission, RolFormPermissionDto>().ReverseMap();
            CreateMap<RolFormPermission, RolFormPermissionSelectDto>().ReverseMap();

            CreateMap<FormModule, FormModuleDto>().ReverseMap();
            CreateMap<FormModule, FormModuleSelectDto>().ReverseMap();

            CreateMap<RegisterUserDto, User>();
            CreateMap<RegisterUserDto, Person>();



            // 🏥 ConsultingRoom
            CreateMap<ConsultingRoomCreateDto, ConsultingRoom>().ReverseMap();
            CreateMap<ConsultingRoomEditDto, ConsultingRoom>().ReverseMap();
            CreateMap<ConsultingRoomListDto, ConsultingRoom>().ReverseMap();

            // 👨‍⚕️ Doctor
            CreateMap<DoctorCreateDto, Doctor>().ReverseMap();
            CreateMap<DoctorEditDto, Doctor>().ReverseMap();
            CreateMap<DoctorListDto, Doctor>().ReverseMap();

            // 🗓️ Schedule
            CreateMap<SheduleCreateDto, Shedule>().ReverseMap();
            CreateMap<SheduleEditDto, Shedule>().ReverseMap();
            CreateMap<SheduleListDto, Shedule>().ReverseMap();

            // ⏰ ScheduleHour
            CreateMap<ScheduleHourCreateDto, ScheduleHour>().ReverseMap();
            CreateMap<ScheduleHourEditDto, ScheduleHour>().ReverseMap();
            CreateMap<ScheduleHourListDto, ScheduleHour>().ReverseMap();

            // 🧬 Specialty
            CreateMap<SpecialtyCreatedDto, Specialty>().ReverseMap();
            CreateMap<SpecialtyEditDto, Specialty>().ReverseMap();
            CreateMap<SpecialtyListDto, Specialty>().ReverseMap();

            // 🩺 TypeCitation
            CreateMap<TypeCitationCreateDto, TypeCitation>().ReverseMap();
            CreateMap<TypeCitationEditDto, TypeCitation>().ReverseMap();
            CreateMap<TypeCitationListDto, TypeCitation>().ReverseMap();

            // 📋 Citation
            CreateMap<CitationCreateDto, Citation>().ReverseMap();
            CreateMap<CitationEditDto, Citation>().ReverseMap();
            CreateMap<CitationListDto, Citation>().ReverseMap();

            //CreateMap<TouristicAttraction, TouristicAttractionApiDto>().ReverseMap();
        }

    }
}
