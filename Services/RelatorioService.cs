using GestaoOS.WinForms.Entities;
using GestaoOS.WinForms.Exceptions;
using GestaoOS.WinForms.Repositories;
using System;
using System.Collections.Generic;

namespace GestaoOS.WinForms.Services
{
    public class RelatorioService
    {
        private readonly RelatorioRepository _relatorioRepository;

        public RelatorioService()
        {
            _relatorioRepository = new RelatorioRepository();
        }

        public List<RelatorioOrdemServicoDto> GerarRelatorioOrdensServico(
            DateTime dataInicial,
            DateTime dataFinal,
            int? clienteId,
            string status)
        {
            if (dataInicial == DateTime.MinValue)
                throw new RegraNegocioException("A data inicial é obrigatória.");

            if (dataFinal == DateTime.MinValue)
                throw new RegraNegocioException("A data final é obrigatória.");

            if (dataFinal < dataInicial)
                throw new RegraNegocioException("A data final não pode ser menor que a data inicial.");

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status != "Aberta" &&
                    status != "Em Andamento" &&
                    status != "Concluída" &&
                    status != "Cancelada")
                {
                    throw new RegraNegocioException("Status inválido para o relatório.");
                }
            }

            return _relatorioRepository.GerarRelatorioOrdensServico(
                dataInicial,
                dataFinal,
                clienteId,
                status
            );
        }
    }
}