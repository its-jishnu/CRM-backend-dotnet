using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.DTOs.Common
{
    public class ErrorResponse
    {
        public bool Success => false;
        public string Message { get; set; }
        public IEnumerable<string>? Errors { get; set; }

        public ErrorResponse(string message)
        {
            Message = message;
        }

        public ErrorResponse(IEnumerable<string> errors)
        {
            Errors = errors;
        }
    }
}
