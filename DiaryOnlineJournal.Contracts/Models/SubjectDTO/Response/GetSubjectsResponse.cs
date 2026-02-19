using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DiaryOnlineJournal.Contracts.Models.SubjectDTO.View;
using DiaryOnlineJournal.Data.Entities;

namespace DiaryOnlineJournal.Contracts.Models.SubjectDTO.Response
{
    public class GetSubjectsResponse
    {
        public SubjectView[] Subjects { get; set; }
    }
}
