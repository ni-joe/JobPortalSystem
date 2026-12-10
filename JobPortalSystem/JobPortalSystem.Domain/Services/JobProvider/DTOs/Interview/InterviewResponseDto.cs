using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobProvider.DTOs.Interview
{
    public class InterviewResponseDto
    {
        public Guid Id { get; set; }
        public Guid? JobId { get; set; }
        public Guid? Interviewee { get; set; }
        public Guid? ApplicationId { get; set; }
        public DateTime? Date { get; set; }
        public Guid? ScheduledBy { get; set; }
        public Guid CompanyId { get; set; }
        public string? MeetingLink { get; set; }
        public string? Notes { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
