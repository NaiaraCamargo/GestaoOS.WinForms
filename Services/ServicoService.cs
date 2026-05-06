using GestaoOS.WinForms.Entities;
using GestaoOS.WinForms.Exceptions;
using GestaoOS.WinForms.Repositories;
using System.Collections.Generic;

namespace GestaoOS.WinForms.Services
{
    public class ServicoService
    {
        private readonly ServicoRepository _servicoRepository;

        public ServicoService()
        {
            _servicoRepository = new ServicoRepository();
        }

        public List<Servico> Pesquisar(string nome, bool? ativo, int pagina, int tamanhoPagina)
        {
            if (pagina <= 0)
                pagina = 1;

            if (tamanhoPagina <= 0)
                tamanhoPagina = 20;

            return _servicoRepository.Pesquisar(nome, ativo, pagina, tamanhoPagina);
        }

        public List<Servico> ListarAtivos()
        {
            return _servicoRepository.ListarAtivos();
        }

        public Servico ObterPorId(int id)
        {
            if (id <= 0)
                throw new RegraNegocioException("Serviço inválido.");

            return _servicoRepository.ObterPorId(id);
        }

        public void Salvar(Servico servico)
        {
            Validar(servico);

            if (servico.Id == 0)
                _servicoRepository.Inserir(servico);
            else
                _servicoRepository.Atualizar(servico);
        }

        public void Excluir(int id)
        {
            if (id <= 0)
                throw new RegraNegocioException("Serviço inválido.");

            if (_servicoRepository.ExisteOrdemServicoItemVinculado(id))
                throw new RegraNegocioException("Não é possível excluir o serviço, pois existem ordens de serviço vinculadas.");

            _servicoRepository.Excluir(id);
        }

        private void Validar(Servico servico)
        {
            if (servico == null)
                throw new RegraNegocioException("Serviço não informado.");

            if (string.IsNullOrWhiteSpace(servico.Nome))
                throw new RegraNegocioException("O nome do serviço é obrigatório.");

            if (servico.ValorBase <= 0)
                throw new RegraNegocioException("O valor base do serviço deve ser maior que zero.");

            if (servico.PercentualImposto < 0 || servico.PercentualImposto > 100)
                throw new RegraNegocioException("O percentual de imposto deve estar entre 0 e 100.");
        }
    }
}