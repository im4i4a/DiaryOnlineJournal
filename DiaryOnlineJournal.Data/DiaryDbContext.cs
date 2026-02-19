using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DiaryOnlineJournal.Data.Entities;

namespace DiaryOnlineJournal.Data
{
    public class DiaryDbContext: DbContext
    {
        public DiaryDbContext(DbContextOptions<DiaryDbContext> options) : base(options)
        {
            Database.EnsureCreated();
        }
        public DbSet<Diary> Diaries { get; set; }
        public DbSet<Subject> Subjects { get; set; }
    }
}
