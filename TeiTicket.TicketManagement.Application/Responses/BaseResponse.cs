using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeiTicket.TicketManagement.Application.Responses
{
    public class BaseResponse
    {
        public BaseResponse()
        {
            Success = true;

        }
       
        public BaseResponse(string message = null)
        {
            Success = true;
            message = message;
        }

        public BaseResponse(string message, bool success)
        {
            Success = true;
            message = message;
        }

        public bool Success { get; set; }
        public string Message { get; set; }
        public List<string> ValidationErrors { get; set; }

    }
}
