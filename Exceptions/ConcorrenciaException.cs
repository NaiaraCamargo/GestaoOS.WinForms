using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoOS.WinForms.Exceptions
{
    public class ConcorrenciaException : Exception
    {
        public ConcorrenciaException(string message) : base(message)
        {
        }
    }

}
