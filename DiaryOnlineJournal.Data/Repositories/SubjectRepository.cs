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
    public class SubjectRepository : ISubjectRepository
    {
        private DiaryDbContext _context;

        public SubjectRepository(DiaryDbContext context)
        {
            _context = context;
        }

        public async Task CreateSubject(string name)
        {
            Subject subject = new Subject
            {
                Name = name
            };

            var entry = _context.Entry(subject);
            if (entry.State == EntityState.Detached)
                await _context.Subjects.AddAsync(subject);
            
            _context.SaveChanges();
        }

        public async Task DeleteSubject(string name)
        {
            
            var subject = _context.Subjects.FirstOrDefault(s => s.Name == name);
            if (subject != null)
            {
                _context.Subjects.Remove(subject);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Subject>> GetAllSubjects()
        {
            var subjects = await _context.Subjects.ToListAsync();
            return subjects;
        }

        public async Task<Subject> GetSubjectById(Guid id)
        {
            var searchedSubject = await _context.Subjects.FirstOrDefaultAsync(x => x.Id == id);
            if(searchedSubject != null)
                return searchedSubject;

            return null;
        }

        public async Task<Subject> GetSubjectByName(string name)
        {
            var subject = await _context.Subjects.FirstOrDefaultAsync(s => s.Name == name);
            if (subject != null)
            {
                return subject;
            }
            return null; // создать кастомную ошибку
        }

        public async Task<Subject> UpdateSubject(string name, string newName)
        {
            var subject =  await _context.Subjects.FirstOrDefaultAsync(s => s.Name == name);
            if (subject != null)
            {
                subject.Name = newName;

                await _context.SaveChangesAsync();
            } else return null;

            return subject;
        }
    }
}
