using GestaoOS.WinForms.Entities;
using GestaoOS.WinForms.Infra;
using Npgsql;
using System;
using System.Collections.Generic;

namespace GestaoOS.WinForms.Repositories
{
    public class ClienteRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ClienteRepository()
        {
            _connectionFactory = new DbConnectionFactory();
        }

        public List<Cliente> Pesquisar(string nome, string documento, bool? ativo, int pagina, int tamanhoPagina)
        {
            var clientes = new List<Cliente>();

            var sql = @"
                SELECT 
                    id,
                    nome,
                    documento,
                    tipo,
                    email,
                    telefone,
                    data_cadastro,
                    ativo
                FROM clientes
                WHERE 1 = 1
            ";

            if (!string.IsNullOrWhiteSpace(nome))
                sql += " AND nome ILIKE @nome ";

            if (!string.IsNullOrWhiteSpace(documento))
                sql += " AND documento ILIKE @documento ";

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

                    if (!string.IsNullOrWhiteSpace(documento))
                        command.Parameters.AddWithValue("@documento", "%" + documento + "%");

                    if (ativo.HasValue)
                        command.Parameters.AddWithValue("@ativo", ativo.Value);

                    command.Parameters.AddWithValue("@limit", tamanhoPagina);
                    command.Parameters.AddWithValue("@offset", (pagina - 1) * tamanhoPagina);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            clientes.Add(new Cliente
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id")),
                                Nome = reader.GetString(reader.GetOrdinal("nome")),
                                Documento = reader.GetString(reader.GetOrdinal("documento")),
                                Tipo = reader.GetString(reader.GetOrdinal("tipo")),
                                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString(reader.GetOrdinal("email")),
                                Telefone = reader.IsDBNull(reader.GetOrdinal("telefone")) ? null : reader.GetString(reader.GetOrdinal("telefone")),
                                DataCadastro = reader.GetDateTime(reader.GetOrdinal("data_cadastro")),
                                Ativo = reader.GetBoolean(reader.GetOrdinal("ativo"))
                            });
                        }
                    }
                }
            }

            return clientes;
        }

        public Cliente ObterPorId(int id)
        {
            var sql = @"
                SELECT 
                    id,
                    nome,
                    documento,
                    tipo,
                    email,
                    telefone,
                    data_cadastro,
                    ativo
                FROM clientes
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
                            return new Cliente
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id")),
                                Nome = reader.GetString(reader.GetOrdinal("nome")),
                                Documento = reader.GetString(reader.GetOrdinal("documento")),
                                Tipo = reader.GetString(reader.GetOrdinal("tipo")),
                                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString(reader.GetOrdinal("email")),
                                Telefone = reader.IsDBNull(reader.GetOrdinal("telefone")) ? null : reader.GetString(reader.GetOrdinal("telefone")),
                                DataCadastro = reader.GetDateTime(reader.GetOrdinal("data_cadastro")),
                                Ativo = reader.GetBoolean(reader.GetOrdinal("ativo"))
                            };
                        }
                    }
                }
            }

            return null;
        }

        public void Inserir(Cliente cliente)
        {
            var sql = @"
                INSERT INTO clientes
                (nome, documento, tipo, email, telefone, data_cadastro, ativo)
                VALUES
                (@nome, @documento, @tipo, @email, @telefone, NOW(), @ativo );
            ";

            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@nome", cliente.Nome);
                    command.Parameters.AddWithValue("@documento", cliente.Documento);
                    command.Parameters.AddWithValue("@tipo", cliente.Tipo);
                    command.Parameters.AddWithValue("@email", (object)cliente.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@telefone", (object)cliente.Telefone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ativo", cliente.Ativo);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void Atualizar(Cliente cliente)
        {
            var sql = @"
                UPDATE clientes
                SET
                    nome = @nome,
                    documento = @documento,
                    tipo = @tipo,
                    email = @email,
                    telefone = @telefone,
                    ativo = @ativo
                WHERE id = @id;
            ";

            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", cliente.Id);
                    command.Parameters.AddWithValue("@nome", cliente.Nome);
                    command.Parameters.AddWithValue("@documento", cliente.Documento);
                    command.Parameters.AddWithValue("@tipo", cliente.Tipo);
                    command.Parameters.AddWithValue("@email", (object)cliente.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@telefone", (object)cliente.Telefone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ativo", cliente.Ativo);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void Excluir(int id)
        {
            var sql = @"
                DELETE FROM clientes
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

        public bool ExisteOrdemServicoVinculada(int clienteId)
        {
            var sql = @"
                SELECT COUNT(1)
                FROM ordens_servico
                WHERE cliente_id = @cliente_id;
            ";

            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                using (var command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@cliente_id", clienteId);

                    var quantidade = Convert.ToInt32(command.ExecuteScalar());
                    return quantidade > 0;
                }
            }
        }
    }
}