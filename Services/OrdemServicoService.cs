using GestaoOS.WinForms.Entities;
using GestaoOS.WinForms.Exceptions;
using GestaoOS.WinForms.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GestaoOS.WinForms.Services
{
    public class OrdemServicoService
    {
        private readonly OrdemServicoRepository _ordemServicoRepository;
        private readonly AuditoriaRepository _auditoriaRepository;

        public OrdemServicoService()
        {
            _ordemServicoRepository = new OrdemServicoRepository();
            _auditoriaRepository = new AuditoriaRepository();
        }

        public List<OrdemServico> Pesquisar(
            DateTime? dataInicial,
            DateTime? dataFinal,
            int? clienteId,
            string status,
            int pagina,
            int tamanhoPagina)
        {
            if (pagina <= 0)
                pagina = 1;

            if (tamanhoPagina <= 0)
                tamanhoPagina = 20;

            return _ordemServicoRepository.Pesquisar(
                dataInicial,
                dataFinal,
                clienteId,
                status,
                pagina,
                tamanhoPagina
            );
        }

        public OrdemServico ObterPorId(int id)
        {
            if (id <= 0)
                throw new RegraNegocioException("Ordem de serviço inválida.");

            var ordem = _ordemServicoRepository.ObterPorId(id);

            if (ordem != null)
                ordem.Itens = _ordemServicoRepository.ListarItens(id);

            return ordem;
        }

        public void Salvar(OrdemServico ordem, string usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario))
                usuario = Environment.UserName;

            ValidarOrdemServico(ordem);

            var novaOrdem = ordem.Id == 0;

            OrdemServico ordemAtualBanco = null;

            if (ordem.Id > 0)
                ordemAtualBanco = _ordemServicoRepository.ObterPorId(ordem.Id);

            if (ordemAtualBanco != null)
                ValidarEdicaoPorStatus(ordemAtualBanco);

            RecalcularItens(ordem);
            ordem.ValorTotal = CalcularValorTotal(ordem.Itens);

            ValidarConclusao(ordem);

            using (var connection = _ordemServicoRepository.CriarConexao())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        if (ordem.Id == 0)
                        {
                            if (ordem.DataAbertura == DateTime.MinValue)
                                ordem.DataAbertura = DateTime.Now;

                            if (string.IsNullOrWhiteSpace(ordem.Status))
                                ordem.Status = "Aberta";

                            _ordemServicoRepository.Inserir(ordem, connection, transaction);
                            _ordemServicoRepository.InserirItens(ordem.Id, ordem.Itens, connection, transaction);

                            _ordemServicoRepository.InserirHistoricoStatus(
                                ordem.Id,
                                null,
                                ordem.Status,
                                usuario,
                                connection,
                                transaction
                            );

                            _auditoriaRepository.Registrar(
                                "ordens_servico",
                                ordem.Id,
                                "INSERT",
                                usuario,
                                ordem,
                                connection,
                                transaction
                            );
                        }
                        else
                        {
                            var linhasAfetadas = _ordemServicoRepository.AtualizarComConcorrencia(
                                ordem,
                                connection,
                                transaction
                            );

                            if (linhasAfetadas == 0)
                                throw new ConcorrenciaException("Esta ordem de serviço foi alterada por outro usuário. Recarregue os dados antes de salvar novamente.");

                            _ordemServicoRepository.ExcluirItens(ordem.Id, connection, transaction);
                            _ordemServicoRepository.InserirItens(ordem.Id, ordem.Itens, connection, transaction);

                            if (ordemAtualBanco != null && ordemAtualBanco.Status != ordem.Status)
                            {
                                _ordemServicoRepository.InserirHistoricoStatus(
                                    ordem.Id,
                                    ordemAtualBanco.Status,
                                    ordem.Status,
                                    usuario,
                                    connection,
                                    transaction
                                );
                            }

                            _auditoriaRepository.Registrar(
                                "ordens_servico",
                                ordem.Id,
                                "UPDATE",
                                usuario,
                                ordem,
                                connection,
                                transaction
                            );
                        }

                        _auditoriaRepository.Registrar(
                            "ordens_servico_itens",
                            ordem.Id,
                            novaOrdem ? "INSERT" : "UPDATE",
                            usuario,
                            ordem.Itens,
                            connection,
                            transaction
                        );

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private void ValidarOrdemServico(OrdemServico ordem)
        {
            if (ordem == null)
                throw new RegraNegocioException("Ordem de serviço não informada.");

            if (ordem.ClienteId <= 0)
                throw new RegraNegocioException("O cliente da ordem de serviço é obrigatório.");

            if (ordem.Itens == null)
                ordem.Itens = new List<OrdemServicoItem>();

            if (string.IsNullOrWhiteSpace(ordem.Status))
                ordem.Status = "Aberta";

            if (ordem.Status != "Aberta" &&
                ordem.Status != "Em Andamento" &&
                ordem.Status != "Concluída" &&
                ordem.Status != "Cancelada")
            {
                throw new RegraNegocioException("Status da ordem de serviço inválido.");
            }
        }

        private void ValidarEdicaoPorStatus(OrdemServico ordemAtualBanco)
        {
            if (ordemAtualBanco.Status == "Concluída" || ordemAtualBanco.Status == "Cancelada")
                throw new RegraNegocioException("Não é permitido editar uma ordem de serviço concluída ou cancelada.");
        }

        private void ValidarConclusao(OrdemServico ordem)
        {
            if (ordem.Status == "Concluída" && ordem.ValorTotal <= 0)
                throw new RegraNegocioException("Não é permitido concluir uma ordem de serviço com valor total igual a zero.");

            if (ordem.Status == "Concluída" && !ordem.DataConclusao.HasValue)
                ordem.DataConclusao = DateTime.Now;
        }

        private void RecalcularItens(OrdemServico ordem)
        {
            foreach (var item in ordem.Itens)
            {
                if (item.ServicoId <= 0)
                    throw new RegraNegocioException("Existe item sem serviço informado.");

                if (item.Quantidade <= 0)
                    throw new RegraNegocioException("A quantidade do item deve ser maior que zero.");

                if (item.ValorUnitario <= 0)
                    throw new RegraNegocioException("O valor unitário do item deve ser maior que zero.");

                if (item.PercentualImpostoAplicado < 0 || item.PercentualImpostoAplicado > 100)
                    throw new RegraNegocioException("O percentual de imposto do item deve estar entre 0 e 100.");

                var subtotal = item.Quantidade * item.ValorUnitario;
                var imposto = subtotal * (item.PercentualImpostoAplicado / 100);

                item.ValorTotalItem = subtotal + imposto;
            }
        }

        private decimal CalcularValorTotal(List<OrdemServicoItem> itens)
        {
            if (itens == null || itens.Count == 0)
                return 0;

            return itens.Sum(x => x.ValorTotalItem);
        }
    }
}