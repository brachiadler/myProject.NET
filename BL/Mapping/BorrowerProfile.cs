using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using DAL;
using DTO;
using Entities.Models;

namespace BL.Mapping;

public class BorrowerProfile : Profile
{
    public BorrowerProfile()
    {
        CreateMap<Borrower, BorrowerDto>().ForMember(
                dest => dest.DisplayText,
                opt => opt.MapFrom(
                    src => src.FullName + " - " + src.City));
        CreateMap<CreateBorrowerDto, Borrower>();
    }

}