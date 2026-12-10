using JobPortalSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobPortal.Dto
{
public class InterviewScheduleDto
    {
        public Guid Id { get; set; }
        public Guid? JobId { get; set; }
        public string? JobTitle { get; set; }

        public Guid? ApplicationId { get; set; }
        public DateTime? Date { get; set; }

        public string? CompanyName { get; set; }
        public string? MeetingLink { get; set; }
        public string? Notes { get; set; }

        //public Status Status { get; set; }
    }
}
