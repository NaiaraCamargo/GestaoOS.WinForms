using System.IO;

namespace GestaoOS.WinForms.Utils
{
    public static class FileUtils
    {
        public static string LimparNomeArquivo(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return "NaoInformado";

            foreach (var caractere in Path.GetInvalidFileNameChars())
                valor = valor.Replace(caractere.ToString(), "");

            valor = valor
                .Replace(" ", "_")
                .Replace("/", "_")
                .Replace("\\", "_")
                .Replace(":", "_");

            return valor;
        }
    }
}