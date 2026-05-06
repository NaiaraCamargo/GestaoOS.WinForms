using System;
using System.IO;

namespace GestaoOS.WinForms.Infra
{
    public static class AppLogger
    {
        private static readonly string PastaLogs = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "logs"
        );

        public static void Error(Exception ex)
        {
            try
            {
                GarantirPastaLogs();

                var arquivo = ObterArquivoLog();

                var texto = string.Join(Environment.NewLine, new[]
                {
                    "==================================================",
                    "Data/Hora: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                    "Tipo: " + ex.GetType().FullName,
                    "Mensagem: " + ex.Message,
                    "StackTrace:",
                    ex.StackTrace ?? string.Empty,
                    "InnerException:",
                    ex.InnerException != null ? ex.InnerException.ToString() : string.Empty,
                    "==================================================",
                    string.Empty
                });

                File.AppendAllText(arquivo, texto + Environment.NewLine);
            }
            catch
            {
              
            }
        }

        public static void Info(string mensagem)
        {
            try
            {
                GarantirPastaLogs();

                var arquivo = ObterArquivoLog();

                var texto = string.Join(Environment.NewLine, new[]
                {
                    "==================================================",
                    "Data/Hora: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                    "INFO: " + mensagem,
                    "==================================================",
                    string.Empty
                });

                File.AppendAllText(arquivo, texto + Environment.NewLine);
            }
            catch
            {
                
            }
        }

        private static void GarantirPastaLogs()
        {
            if (!Directory.Exists(PastaLogs))
                Directory.CreateDirectory(PastaLogs);
        }

        private static string ObterArquivoLog()
        {
            return Path.Combine(
                PastaLogs,
                "log-" + DateTime.Now.ToString("yyyy-MM-dd") + ".txt"
            );
        }
    }
}