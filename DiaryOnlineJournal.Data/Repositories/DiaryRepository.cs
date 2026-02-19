using DiaryOnlineJournal.Data.Entities;
using DiaryOnlineJournal.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiaryOnlineJournal.Data.Repositories
{
    public class DiaryRepository: IDiaryRepository
    {
        private DiaryDbContext _context;

        public DiaryRepository(DiaryDbContext context)
        {
            _context = context;
        }

        public async Task AddSubjectToDiary(Diary diary, Subject subject)
        {
            if (diary is not null && subject is not null)
            {
                diary.Subject = subject;
                diary.SubjectId = subject.Id;
            }
            await _context.SaveChangesAsync();
        }

        public async Task<Diary> CreateDiary(Diary diary)
        {
            await _context.SaveChangesAsync();
            return diary;
        }

        public async Task DeleteDiary(Guid id)
        {
            var diary = _context.Diaries.FirstOrDefaultAsync(d => d.Id == id);
            var entry = _context.Entry(diary);
            if (entry.State == EntityState.Detached)
                _context.Remove(entry);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Diary>> GetAllDiaries()
        {
            var diaries = _context.Diaries.ToListAsync();

            return await diaries;
        }

        public async Task<Diary> GetDiaryById(Guid id)
        {
            var diary = await _context.Diaries.FirstOrDefaultAsync(d => d.Id == id);
            if(diary != null)
            {
                return diary;
            }

            return null;
        }

        public async Task<Diary> UpdateDiary(Diary diary)
        {
            if (diary != null)
            {
                var entry = _context.Entry(diary);
                if (entry.State == EntityState.Detached)
                    _context.Update(entry);
            }
        
            await _context.SaveChangesAsync();
            return null;
        }
    }
}
