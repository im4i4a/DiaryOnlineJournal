using DiaryOnlineJournal.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiaryOnlineJournal.Data.Repositories.Interfaces
{
    public interface IDiaryRepository
    {
        Task<Diary> CreateDiary(Diary diary);

        // Получить все записи дневника
        Task<List<Diary>> GetAllDiaries();

        // Получить запись по Id
        Task<Diary> GetDiaryById(Guid id);

        // добавление предмета в дневник
        Task AddSubjectToDiary(Diary diary, Subject subject);

        Task<Diary> UpdateDiary(Diary diary);

        Task DeleteDiary(Guid id);
    }
}
