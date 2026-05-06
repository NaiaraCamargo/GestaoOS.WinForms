using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoOS.WinForms.Entities
{
    public class OrdemServicoItem
    {
        public int Id { get; set; }

        public int OrdemServicoId { get; set; }

        public int ServicoId { get; set; }

        public string ServicoNome { get; set; }

        public decimal Quantidade { get; set; }

        public decimal ValorUnitario { get; set; }

        public decimal PercentualImpostoAplicado { get; set; }

        public decimal ValorTotalItem { get; set; }
    }
}
