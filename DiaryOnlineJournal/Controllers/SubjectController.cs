using AutoMapper;
using DiaryOnlineJournal.Contracts.Models.SubjectDTO.Request;
using DiaryOnlineJournal.Contracts.Models.SubjectDTO.Response;
using DiaryOnlineJournal.Contracts.Models.SubjectDTO.View;
using DiaryOnlineJournal.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DiaryOnlineJournal.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private ISubjectRepository _subjectRepo;
        private IMapper _mapper;
        public SubjectController(ISubjectRepository subjectRepository, IMapper mapper) 
        {
            _subjectRepo = subjectRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("/subjects")]
        public async Task<IActionResult> Get()
        {
            var subjects = await _subjectRepo.GetAllSubjects();
            var response = _mapper.Map<GetSubjectsResponse>(subjects);
            return StatusCode(200, response);
        }

        [HttpPost]
        [Route("/addSubject")]
        public async Task<IActionResult> Add(SubjectView subjectView)
        {
            if(subjectView == null) 
                throw new ArgumentNullException(nameof(subjectView));

            var searchSubject = await _subjectRepo.GetSubjectByName(subjectView.Name);

            if (searchSubject != null)
                return StatusCode(401, "Такой предмет уже есть");

            var addSubject = _subjectRepo.CreateSubject(subjectView.Name);

            return StatusCode(200, addSubject);
        }

        [HttpPatch]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] EditSubjectRequest editSubjectRequest)
        {
            var searchSubject = await _subjectRepo.GetSubjectById(id);
            if (searchSubject == null)
                return StatusCode(400, "Запись не найдена!");

            //эта строчка заменяет прошлое имя предмета на новое
            var changeName = await _subjectRepo.UpdateSubject(searchSubject.Name, editSubjectRequest.Name);
            if(changeName != null)
                return StatusCode(201, editSubjectRequest);

            return StatusCode(401, "Произошла не предвиденная ошибка!");
        }
    }
}
