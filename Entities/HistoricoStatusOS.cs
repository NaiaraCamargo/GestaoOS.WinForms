using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoOS.WinForms.Entities
{
    public class HistoricoStatusOS
    {
        public int Id { get; set; }

        public int OrdemServicoId { get; set; }

        public string StatusAnterior { get; set; }

        public string StatusNovo { get; set; }

        public DateTime DataHora { get; set; }

        public string Usuario { get; set; }
    }
}
