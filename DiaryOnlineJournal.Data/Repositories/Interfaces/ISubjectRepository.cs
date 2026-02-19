using DiaryOnlineJournal.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiaryOnlineJournal.Data.Repositories.Interfaces
{
    public interface ISubjectRepository
    {
        Task CreateSubject(string name);
        Task<List<Subject>> GetAllSubjects();
        Task<Subject> GetSubjectByName(string name);
        Task<Subject> GetSubjectById(Guid id);
        Task<Subject> UpdateSubject(string name, string newName);
        Task DeleteSubject(string name);
        
    }
}
