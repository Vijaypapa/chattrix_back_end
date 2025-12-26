using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TLAB.Domain.Models.RequestModel
{
    public class PasswordChangeRequest
    {
        /// <summary>
        /// 
        /// </summary>
        public string OldPassword { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string NewPassword { get; set; }
    }
}
