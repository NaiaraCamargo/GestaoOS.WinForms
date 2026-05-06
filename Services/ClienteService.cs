using GestaoOS.WinForms.Entities;
using GestaoOS.WinForms.Exceptions;
using GestaoOS.WinForms.Repositories;
using System.Collections.Generic;
using GestaoOS.WinForms.Utils;

namespace GestaoOS.WinForms.Services
{
    public class ClienteService
    {
        private readonly ClienteRepository _clienteRepository;

        public ClienteService()
        {
            _clienteRepository = new ClienteRepository();
        }

        public List<Cliente> Pesquisar(string nome, string documento, bool? ativo, int pagina, int tamanhoPagina)
        {
            if (pagina <= 0)
                pagina = 1;

            if (tamanhoPagina <= 0)
                tamanhoPagina = 20;

            return _clienteRepository.Pesquisar(nome, documento, ativo, pagina, tamanhoPagina);
        }

        public Cliente ObterPorId(int id)
        {
            if (id <= 0)
                throw new RegraNegocioException("Cliente inválido.");

            return _clienteRepository.ObterPorId(id);
        }

        public void Salvar(Cliente cliente)
        {
            Validar(cliente);

            if (cliente.Id == 0)
                _clienteRepository.Inserir(cliente);
            else
                _clienteRepository.Atualizar(cliente);
        }

        public void Excluir(int id)
        {
            if (id <= 0)
                throw new RegraNegocioException("Cliente inválido.");

            if (_clienteRepository.ExisteOrdemServicoVinculada(id))
                throw new RegraNegocioException("Não é possível excluir o cliente, pois existem ordens de serviço vinculadas.");

            _clienteRepository.Excluir(id);
        }

        private void Validar(Cliente cliente)
        {
            if (cliente == null)
                throw new RegraNegocioException("Cliente não informado.");

            if (string.IsNullOrWhiteSpace(cliente.Nome))
                throw new RegraNegocioException("O nome do cliente é obrigatório.");

            if (string.IsNullOrWhiteSpace(cliente.Documento))
                throw new RegraNegocioException("O documento do cliente é obrigatório.");

            if (string.IsNullOrWhiteSpace(cliente.Tipo))
                throw new RegraNegocioException("O tipo do cliente é obrigatório.");

            if (cliente.Tipo != "Física" && cliente.Tipo != "Jurídica")
                throw new RegraNegocioException("O tipo do cliente deve ser Física ou Jurídica.");

            if (!ValidationUtils.DocumentoValido(cliente.Documento, cliente.Tipo))
            {
                if (cliente.Tipo == "Física")
                    throw new RegraNegocioException("O CPF informado é inválido.");

                if (cliente.Tipo == "Jurídica")
                    throw new RegraNegocioException("O CNPJ informado é inválido.");

                throw new RegraNegocioException("O documento informado é inválido.");
            }

            if (!ValidationUtils.EmailValido(cliente.Email))
                throw new RegraNegocioException("O e-mail informado é inválido.");

            if (!string.IsNullOrWhiteSpace(cliente.Telefone) && !ValidationUtils.TelefoneCompleto(cliente.Telefone))
                throw new RegraNegocioException("O telefone deve estar completo no formato (DD) 99999-9999.");
        }
    }
}