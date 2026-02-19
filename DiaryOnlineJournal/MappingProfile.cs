using AutoMapper;
using DiaryOnlineJournal.Contracts.Models.SubjectDTO.Request;
using DiaryOnlineJournal.Contracts.Models.SubjectDTO.Response;
using DiaryOnlineJournal.Contracts.Models.SubjectDTO.View;
using DiaryOnlineJournal.Data.Entities;

namespace DiaryOnlineJournal
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<Subject, SubjectView>();
            CreateMap<IEnumerable<Subject>, GetSubjectsResponse>()
                .ForMember(dest => dest.Subjects,
                    opt => opt.MapFrom(src => src));
            CreateMap<Subject, EditSubjectRequest>();
        }
    }
}
