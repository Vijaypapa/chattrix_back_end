using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TLAB.Infrastructure.Common.Models
{
    public class ErrorDescriptor
    {
        public string Code { get; }
        public string Message { get; }

        public ErrorDescriptor(string code, string message)
        {
            Code = code;
            Message = message;
        }
    }
}
