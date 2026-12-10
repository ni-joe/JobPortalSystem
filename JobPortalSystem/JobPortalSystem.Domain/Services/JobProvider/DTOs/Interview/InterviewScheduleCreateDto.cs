using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobProvider.DTOs.Interview
{
    public class InterviewScheduleCreateDto
    {
        public Guid? JobId { get; set; }

        public Guid? Interviewee { get; set; }

        public Guid? ApplicationId { get; set; }

        public DateTime? Date { get; set; }

        public Guid? ScheduledBy { get; set; }

        [Required]
        public Guid CompanyId { get; set; }

        [MaxLength(500)]
        public string? MeetingLink { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        public string? Status { get; set; }
    }
}
