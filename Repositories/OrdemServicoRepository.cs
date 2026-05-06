using GestaoOS.WinForms.Entities;
using GestaoOS.WinForms.Infra;
using Npgsql;
using System;
using System.Collections.Generic;

namespace GestaoOS.WinForms.Repositories
{
    public class OrdemServicoRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public OrdemServicoRepository()
        {
            _connectionFactory = new DbConnectionFactory();
        }

        public NpgsqlConnection CriarConexao()
        {
            return _connectionFactory.CreateConnection();
        }

        public List<OrdemServico> Pesquisar(
            DateTime? dataInicial,
            DateTime? dataFinal,
            int? clienteId,
            string status,
            int pagina,
            int tamanhoPagina)
        {
            var ordens = new List<OrdemServico>();

            var sql = @"
                SELECT
                    os.id,
                    os.cliente_id,
                    c.nome AS cliente_nome,
                    os.data_abertura,
                    os.data_conclusao,
                    os.status,
                    os.observacao,
                    os.valor_total,
                    os.versao
                FROM ordens_servico os
                INNER JOIN clientes c ON c.id = os.cliente_id
                WHERE 1 = 1
            ";

            if (dataInicial.HasValue)
                sql += " AND os.data_abertura >= @data_inicial ";

            if (dataFinal.HasValue)
                sql += " AND os.data_abertura <= @data_final ";

            if (clienteId.HasValue)
                sql += " AND os.cliente_id = @cliente_id ";

            if (!string.IsNullOrWhiteSpace(status))
                sql += " AND os.status = @status ";

            sql += " ORDER BY os.data_abertura DESC LIMIT @limit OFFSET @offset; ";

            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    if (dataInicial.HasValue)
                        command.Parameters.AddWithValue("@data_inicial", dataInicial.Value);

                    if (dataFinal.HasValue)
                        command.Parameters.AddWithValue("@data_final", dataFinal.Value);

                    if (clienteId.HasValue)
                        command.Parameters.AddWithValue("@cliente_id", clienteId.Value);

                    if (!string.IsNullOrWhiteSpace(status))
                        command.Parameters.AddWithValue("@status", status);

                    command.Parameters.AddWithValue("@limit", tamanhoPagina);
                    command.Parameters.AddWithValue("@offset", (pagina - 1) * tamanhoPagina);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ordens.Add(MapearOrdemServico(reader));
                        }
                    }
                }
            }

            return ordens;
        }

        public OrdemServico ObterPorId(int id)
        {
            var sql = @"
                SELECT
                    os.id,
                    os.cliente_id,
                    c.nome AS cliente_nome,
                    os.data_abertura,
                    os.data_conclusao,
                    os.status,
                    os.observacao,
                    os.valor_total,
                    os.versao
                FROM ordens_servico os
                INNER JOIN clientes c ON c.id = os.cliente_id
                WHERE os.id = @id;
            ";

            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapearOrdemServico(reader);
                        }
                    }
                }
            }

            return null;
        }

        public List<OrdemServicoItem> ListarItens(int ordemServicoId)
        {
            var itens = new List<OrdemServicoItem>();

            var sql = @"
                SELECT
                    i.id,
                    i.ordem_servico_id,
                    i.servico_id,
                    s.nome AS servico_nome,
                    i.quantidade,
                    i.valor_unitario,
                    i.percentual_imposto_aplicado,
                    i.valor_total_item
                FROM ordens_servico_itens i
                INNER JOIN servicos s ON s.id = i.servico_id
                WHERE i.ordem_servico_id = @ordem_servico_id
                ORDER BY i.id;
            ";

            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ordem_servico_id", ordemServicoId);
                    
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            itens.Add(new OrdemServicoItem
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id")),
                                OrdemServicoId = reader.GetInt32(reader.GetOrdinal("ordem_servico_id")),
                                ServicoId = reader.GetInt32(reader.GetOrdinal("servico_id")),
                                ServicoNome = reader.GetString(reader.GetOrdinal("servico_nome")),
                                Quantidade = reader.GetDecimal(reader.GetOrdinal("quantidade")),
                                ValorUnitario = reader.GetDecimal(reader.GetOrdinal("valor_unitario")),
                                PercentualImpostoAplicado = reader.GetDecimal(reader.GetOrdinal("percentual_imposto_aplicado")),
                                ValorTotalItem = reader.GetDecimal(reader.GetOrdinal("valor_total_item"))
                            });
                        }
                    }
                }
            }

            return itens;
        }

        public int Inserir(OrdemServico ordem, NpgsqlConnection connection, NpgsqlTransaction transaction)
        {
            var sql = @"
                INSERT INTO ordens_servico
                (
                    cliente_id,
                    data_abertura,
                    data_conclusao,
                    status,
                    observacao,
                    valor_total,
                    versao
                )
                VALUES
                (
                    @cliente_id,
                    @data_abertura,
                    @data_conclusao,
                    @status,
                    @observacao,
                    @valor_total,
                    1
                )
                RETURNING id;
            ";

            using (var command = new NpgsqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@cliente_id", ordem.ClienteId);
                command.Parameters.AddWithValue("@data_abertura", ordem.DataAbertura);
                command.Parameters.AddWithValue("@data_conclusao", (object)ordem.DataConclusao ?? DBNull.Value);
                command.Parameters.AddWithValue("@status", ordem.Status);
                command.Parameters.AddWithValue("@observacao", (object)ordem.Observacao ?? DBNull.Value);
                command.Parameters.AddWithValue("@valor_total", ordem.ValorTotal);

                var id = Convert.ToInt32(command.ExecuteScalar());
                ordem.Id = id;
                ordem.Versao = 1;

                return id;
            }
        }

        public int AtualizarComConcorrencia(OrdemServico ordem, NpgsqlConnection connection, NpgsqlTransaction transaction)
        {
            var sql = @"
                UPDATE ordens_servico
                SET
                    cliente_id = @cliente_id,
                    data_conclusao = @data_conclusao,
                    status = @status,
                    observacao = @observacao,
                    valor_total = @valor_total,
                    versao = versao + 1
                WHERE id = @id
                AND versao = @versao;
            ";

            using (var command = new NpgsqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@id", ordem.Id);
                command.Parameters.AddWithValue("@cliente_id", ordem.ClienteId);
                command.Parameters.AddWithValue("@data_conclusao", (object)ordem.DataConclusao ?? DBNull.Value);
                command.Parameters.AddWithValue("@status", ordem.Status);
                command.Parameters.AddWithValue("@observacao", (object)ordem.Observacao ?? DBNull.Value);
                command.Parameters.AddWithValue("@valor_total", ordem.ValorTotal);
                command.Parameters.AddWithValue("@versao", ordem.Versao);

                return command.ExecuteNonQuery();
            }
        }

        public void ExcluirItens(int ordemServicoId, NpgsqlConnection connection, NpgsqlTransaction transaction)
        {
            var sql = @"
                DELETE FROM ordens_servico_itens
                WHERE ordem_servico_id = @ordem_servico_id;
            ";

            using (var command = new NpgsqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@ordem_servico_id", ordemServicoId);
                command.ExecuteNonQuery();
            }
        }

        public void InserirItens(int ordemServicoId, List<OrdemServicoItem> itens, NpgsqlConnection connection, NpgsqlTransaction transaction)
        {
            var sql = @"
                INSERT INTO ordens_servico_itens
                (
                    ordem_servico_id,
                    servico_id,
                    quantidade,
                    valor_unitario,
                    percentual_imposto_aplicado,
                    valor_total_item
                )
                VALUES
                (
                    @ordem_servico_id,
                    @servico_id,
                    @quantidade,
                    @valor_unitario,
                    @percentual_imposto_aplicado,
                    @valor_total_item
                );
            ";

            foreach (var item in itens)
            {
                using (var command = new NpgsqlCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@ordem_servico_id", ordemServicoId);
                    command.Parameters.AddWithValue("@servico_id", item.ServicoId);
                    command.Parameters.AddWithValue("@quantidade", item.Quantidade);
                    command.Parameters.AddWithValue("@valor_unitario", item.ValorUnitario);
                    command.Parameters.AddWithValue("@percentual_imposto_aplicado", item.PercentualImpostoAplicado);
                    command.Parameters.AddWithValue("@valor_total_item", item.ValorTotalItem);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void InserirHistoricoStatus(
            int ordemServicoId,
            string statusAnterior,
            string statusNovo,
            string usuario,
            NpgsqlConnection connection,
            NpgsqlTransaction transaction)
        {
            var sql = @"
                INSERT INTO historico_status_os
                (
                    ordem_servico_id,
                    status_anterior,
                    status_novo,
                    data_hora,
                    usuario
                )
                VALUES
                (
                    @ordem_servico_id,
                    @status_anterior,
                    @status_novo,
                    NOW(),
                    @usuario
                );
            ";

            using (var command = new NpgsqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@ordem_servico_id", ordemServicoId);
                command.Parameters.AddWithValue("@status_anterior", (object)statusAnterior ?? DBNull.Value);
                command.Parameters.AddWithValue("@status_novo", statusNovo);
                command.Parameters.AddWithValue("@usuario", usuario);

                command.ExecuteNonQuery();
            }
        }

        private OrdemServico MapearOrdemServico(NpgsqlDataReader reader)
        {
            return new OrdemServico
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                ClienteId = reader.GetInt32(reader.GetOrdinal("cliente_id")),
                ClienteNome = reader.IsDBNull(reader.GetOrdinal("cliente_nome")) ? null : reader.GetString(reader.GetOrdinal("cliente_nome")),
                DataAbertura = reader.GetDateTime(reader.GetOrdinal("data_abertura")),
                DataConclusao = reader.IsDBNull(reader.GetOrdinal("data_conclusao")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("data_conclusao")),
                Status = reader.GetString(reader.GetOrdinal("status")),
                Observacao = reader.IsDBNull(reader.GetOrdinal("observacao")) ? null : reader.GetString(reader.GetOrdinal("observacao")),
                ValorTotal = reader.GetDecimal(reader.GetOrdinal("valor_total")),
                Versao = reader.GetInt32(reader.GetOrdinal("versao"))
            };
        }
    }
}