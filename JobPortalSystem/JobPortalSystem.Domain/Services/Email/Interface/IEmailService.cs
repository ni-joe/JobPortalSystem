using JobPortalSystem.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Email.Interface
{
  public interface IEmailService
    {
        Task SendEmailAsync(MailRequest mailRequest);
    }
}
