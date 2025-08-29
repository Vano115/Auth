using Auth.Models.Entityes;
using Auth.Models.Entityes.ViewModels;
using AutoMapper;

namespace Auth.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserViewModel>()
                .ConstructUsing(
                v => new UserViewModel(v));
        }
    }
}
