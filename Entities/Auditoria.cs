using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoOS.WinForms.Entities
{
    public class Auditoria
    {
        public int Id { get; set; }

        public string Entidade { get; set; }

        public int IdRegistro { get; set; }

        public string Operacao { get; set; }

        public DateTime DataHora { get; set; }

        public string Usuario { get; set; }

        public string SnapshotJson { get; set; }
    }
}
