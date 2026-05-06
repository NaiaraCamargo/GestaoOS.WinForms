using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoOS.WinForms.Entities
{
    public class OrdemServico
    {
        public OrdemServico()
        {
            Itens = new List<OrdemServicoItem>();
        }

        public int Id { get; set; }

        public int ClienteId { get; set; }

        public string ClienteNome { get; set; }

        public DateTime DataAbertura { get; set; }

        public DateTime? DataConclusao { get; set; }

        public string Status { get; set; }

        public string Observacao { get; set; }

        public decimal ValorTotal { get; set; }

        public int Versao { get; set; }

        public List<OrdemServicoItem> Itens { get; set; }
    }
}
