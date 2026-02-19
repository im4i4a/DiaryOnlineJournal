using DiaryOnlineJournal.Data.Entities.Enum;

namespace DiaryOnlineJournal.Data.Entities
{
    public class Diary
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? Homework { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public Grade? Grade { get; set; }

        // подключение к предмету
        public Guid? SubjectId { get; set; }
        public Subject? Subject { get; set; }
    }
}