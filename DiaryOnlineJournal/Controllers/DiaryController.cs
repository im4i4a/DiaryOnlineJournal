using AutoMapper;
using DiaryOnlineJournal.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DiaryOnlineJournal.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class DiaryController : ControllerBase
    {
        private IDiaryRepository _diaryRepository;
        private IMapper _mapper;
        public DiaryController(IDiaryRepository diaryRepository, IMapper mapper) 
        {
            _diaryRepository = diaryRepository;
            _mapper = mapper;
        }


        [HttpPost]
        [Route("/diary")]
        public async Task<IActionResult> Add()
        {
            return StatusCode(200, "ДНЕВНИК ДОБАЛЕН");
        }

    }
}
