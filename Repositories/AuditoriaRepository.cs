using GestaoOS.WinForms.Infra;
using Newtonsoft.Json;
using Npgsql;
using System;

namespace GestaoOS.WinForms.Repositories
{
    public class AuditoriaRepository
    {
        public void Registrar(
            string entidade,
            int idRegistro,
            string operacao,
            string usuario,
            object snapshot,
            NpgsqlConnection connection,
            NpgsqlTransaction transaction)
        {
            var sql = @"
                INSERT INTO auditoria
                (
                    entidade,
                    id_registro,
                    operacao,
                    data_hora,
                    usuario,
                    snapshot_json
                )
                VALUES
                (
                    @entidade,
                    @id_registro,
                    @operacao,
                    NOW(),
                    @usuario,
                    @snapshot_json
                );
            ";

            var snapshotJson = JsonConvert.SerializeObject(snapshot);

            using (var command = new NpgsqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@entidade", entidade);
                command.Parameters.AddWithValue("@id_registro", idRegistro);
                command.Parameters.AddWithValue("@operacao", operacao);
                command.Parameters.AddWithValue("@usuario", usuario);
                command.Parameters.AddWithValue("@snapshot_json", snapshotJson ?? string.Empty);

                command.ExecuteNonQuery();
            }
        }
    }
}