using Npgsql;

namespace GestaoOS.WinForms.Infra
{
    public static class DatabaseExceptionHandler
    {
        public static string ObterMensagemAmigavel(PostgresException ex)
        {
            switch (ex.SqlState)
            {
                case "23505":
                    return "Já existe um registro cadastrado com essas informações.";

                case "23503":
                    return "Não é possível concluir a operação, pois existem registros vinculados.";

                case "23514":
                    return "Algum valor informado não atende às regras de validação.";

                case "23502":
                    return "Existem campos obrigatórios que não foram preenchidos.";

                default:
                    return "Ocorreu um erro ao acessar o banco de dados.";
            }
        }
    }
}
