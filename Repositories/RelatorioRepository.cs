using GestaoOS.WinForms.Entities;
using GestaoOS.WinForms.Infra;
using Npgsql;
using System;
using System.Collections.Generic;

namespace GestaoOS.WinForms.Repositories
{
    public class RelatorioRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public RelatorioRepository()
        {
            _connectionFactory = new DbConnectionFactory();
        }

        public List<RelatorioOrdemServicoDto> GerarRelatorioOrdensServico(DateTime dataInicial, DateTime dataFinal, int? clienteId,string status)
        {
            var dados = new List<RelatorioOrdemServicoDto>();

            var sql = @"
                SELECT 
                    os.id AS ordem_servico_id,
                    c.nome AS cliente,
                    os.data_abertura,
                    os.status,
                    os.valor_total,
                    COALESCE(SUM(
                        (i.quantidade * i.valor_unitario) * (i.percentual_imposto_aplicado / 100)
                    ), 0) AS valor_impostos
                FROM ordens_servico os
                INNER JOIN clientes c ON c.id = os.cliente_id
                LEFT JOIN ordens_servico_itens i ON i.ordem_servico_id = os.id
                WHERE os.data_abertura BETWEEN @data_inicial AND @data_final
            ";

            if (clienteId.HasValue)
                sql += " AND os.cliente_id = @cliente_id ";

            if (!string.IsNullOrWhiteSpace(status))
                sql += " AND os.status = @status ";

            sql += @"
                GROUP BY 
                    os.id,
                    c.nome,
                    os.data_abertura,
                    os.status,
                    os.valor_total
                ORDER BY 
                    c.nome,
                    os.data_abertura;
            ";

            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@data_inicial", dataInicial);
                    command.Parameters.AddWithValue("@data_final", dataFinal);

                    if (clienteId.HasValue)
                        command.Parameters.AddWithValue("@cliente_id", clienteId.Value);

                    if (!string.IsNullOrWhiteSpace(status))
                        command.Parameters.AddWithValue("@status", status);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dados.Add(new RelatorioOrdemServicoDto
                            {
                                OrdemServicoId = reader.GetInt32(reader.GetOrdinal("ordem_servico_id")),
                                Cliente = reader.GetString(reader.GetOrdinal("cliente")),
                                DataAbertura = reader.GetDateTime(reader.GetOrdinal("data_abertura")),
                                Status = reader.GetString(reader.GetOrdinal("status")),
                                ValorTotal = reader.GetDecimal(reader.GetOrdinal("valor_total")),
                                ValorImpostos = reader.GetDecimal(reader.GetOrdinal("valor_impostos"))
                            });
                        }
                    }
                }
            }

            return dados;
        }
    }
}