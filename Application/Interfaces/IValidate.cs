using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Interfaces
{
    public interface IValidate
    {
        bool IsValidEmail(string email);
        bool IsPasswordStrong(string password);
    }
}
