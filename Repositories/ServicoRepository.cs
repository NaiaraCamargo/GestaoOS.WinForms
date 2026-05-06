using GestaoOS.WinForms.Entities;
using GestaoOS.WinForms.Infra;
using Npgsql;
using System;
using System.Collections.Generic;

namespace GestaoOS.WinForms.Repositories
{
    public class ServicoRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ServicoRepository()
        {
            _connectionFactory = new DbConnectionFactory();
        }

        public List<Servico> Pesquisar(string nome, bool? ativo, int pagina, int tamanhoPagina)
        {
            var servicos = new List<Servico>();

            var sql = @"
                SELECT
                    id,
                    nome,
                    valor_base,
                    percentual_imposto,
                    ativo
                FROM servicos
                WHERE 1 = 1
            ";

            if (!string.IsNullOrWhiteSpace(nome))
                sql += " AND nome ILIKE @nome ";

            if (ativo.HasValue)
                sql += " AND ativo = @ativo ";

            sql += " ORDER BY nome LIMIT @limit OFFSET @offset; ";

            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    if (!string.IsNullOrWhiteSpace(nome))
                        command.Parameters.AddWithValue("@nome", "%" + nome + "%");

                    if (ativo.HasValue)
                        command.Parameters.AddWithValue("@ativo", ativo.Value);

                    command.Parameters.AddWithValue("@limit", tamanhoPagina);
                    command.Parameters.AddWithValue("@offset", (pagina - 1) * tamanhoPagina);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            servicos.Add(new Servico
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id")),
                                Nome = reader.GetString(reader.GetOrdinal("nome")),
                                ValorBase = reader.GetDecimal(reader.GetOrdinal("valor_base")),
                                PercentualImposto = reader.GetDecimal(reader.GetOrdinal("percentual_imposto")),
                                Ativo = reader.GetBoolean(reader.GetOrdinal("ativo"))
                            });
                        }
                    }
                }
            }

            return servicos;
        }

        public List<Servico> ListarAtivos()
        {
            var servicos = new List<Servico>();

            var sql = @"
                SELECT
                    id,
                    nome,
                    valor_base,
                    percentual_imposto,
                    ativo
                FROM servicos
                WHERE ativo = TRUE
                ORDER BY nome;
            ";

            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                using (var command = new NpgsqlCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        servicos.Add(new Servico
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id")),
                            Nome = reader.GetString(reader.GetOrdinal("nome")),
                            ValorBase = reader.GetDecimal(reader.GetOrdinal("valor_base")),
                            PercentualImposto = reader.GetDecimal(reader.GetOrdinal("percentual_imposto")),
                            Ativo = reader.GetBoolean(reader.GetOrdinal("ativo"))
                        });
                    }
                }
            }

            return servicos;
        }

        public Servico ObterPorId(int id)
        {
            var sql = @"
                SELECT
                    id,
                    nome,
                    valor_base,
                    percentual_imposto,
                    ativo
                FROM servicos
                WHERE id = @id;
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
                            return new Servico
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id")),
                                Nome = reader.GetString(reader.GetOrdinal("nome")),
                                ValorBase = reader.GetDecimal(reader.GetOrdinal("valor_base")),
                                PercentualImposto = reader.GetDecimal(reader.GetOrdinal("percentual_imposto")),
                                Ativo = reader.GetBoolean(reader.GetOrdinal("ativo"))
                            };
                        }
                    }
                }
            }

            return null;
        }

        public void Inserir(Servico servico)
        {
            var sql = @"
                INSERT INTO servicos
                (
                    nome,
                    valor_base,
                    percentual_imposto,
                    ativo
                )
                VALUES
                (
                    @nome,
                    @valor_base,
                    @percentual_imposto,
                    @ativo
                );
            ";

            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@nome", servico.Nome);
                    command.Parameters.AddWithValue("@valor_base", servico.ValorBase);
                    command.Parameters.AddWithValue("@percentual_imposto", servico.PercentualImposto);
                    command.Parameters.AddWithValue("@ativo", servico.Ativo);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void Atualizar(Servico servico)
        {
            var sql = @"
                UPDATE servicos
                SET
                    nome = @nome,
                    valor_base = @valor_base,
                    percentual_imposto = @percentual_imposto,
                    ativo = @ativo
                WHERE id = @id;
            ";

            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", servico.Id);
                    command.Parameters.AddWithValue("@nome", servico.Nome);
                    command.Parameters.AddWithValue("@valor_base", servico.ValorBase);
                    command.Parameters.AddWithValue("@percentual_imposto", servico.PercentualImposto);
                    command.Parameters.AddWithValue("@ativo", servico.Ativo);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void Excluir(int id)
        {
            var sql = @"
                DELETE FROM servicos
                WHERE id = @id;
            ";

            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public bool ExisteOrdemServicoItemVinculado(int servicoId)
        {
            var sql = @"
                SELECT COUNT(1)
                FROM ordens_servico_itens
                WHERE servico_id = @servico_id;
            ";

            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@servico_id", servicoId);

                    var quantidade = Convert.ToInt32(command.ExecuteScalar());
                    return quantidade > 0;
                }
            }
        }
    }
}