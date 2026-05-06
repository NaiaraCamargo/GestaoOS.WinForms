using System;

namespace GestaoOS.WinForms.Entities
{
    public class RelatorioOrdemServicoDto
    {
        public int OrdemServicoId { get; set; }

        public string Cliente { get; set; }

        public DateTime DataAbertura { get; set; }

        public string Status { get; set; }

        public decimal ValorTotal { get; set; }

        public decimal ValorImpostos { get; set; }
    }
}