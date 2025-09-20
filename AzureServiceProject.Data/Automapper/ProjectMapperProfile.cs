using AutoMapper;
using AzureServiceProject.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzureServiceProject.Data.Automapper
{
    public class ProjectMapperProfile : Profile
    {

        public ProjectMapperProfile()
        {
            // CreateMap<Source, Destination>();
            CreateMap<Student, CosmosStudent>()
                .ForMember(dest => dest.Id , opt => opt.MapFrom(src => src.StudentId.ToString()))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName));
            CreateMap<Branch, Branch>().ReverseMap();
            CreateMap<Address, Address>().ReverseMap(); 
            CreateMap<Course, Course>().ReverseMap();
        }
    }
}
