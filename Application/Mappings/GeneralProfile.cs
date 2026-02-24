using Application.DTOs;
using Application.Features.Regions.commandas.CreateRegionCommand;
using AutoMapper;
using Domain.Entities;

namespace Application.Mappings
{
    public class GeneralProfile:Profile
    {
        public GeneralProfile()
        {
            #region DTOs
            CreateMap<Region,RegionDTO>().ReverseMap();
            #endregion

            #region Commands
            CreateMap<CreateRegionCommand, Region>();
            #endregion
        }
    }
}
