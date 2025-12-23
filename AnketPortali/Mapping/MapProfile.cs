using AnketPortali.Models;
using AnketPortali.ViewModels;
using AutoMapper;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AnketPortali.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Survey, SurveyModel>().ReverseMap();
            CreateMap<Question, QuestionModel>().ReverseMap();
        }
    }
}