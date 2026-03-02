using System;
using System.IO;
using System.Text;

namespace Aprendizagem.Dominio.Entidades
{
    /// <summary>
    /// Classe para ensinar manipulação de arquivos e diretórios
    /// </summary>
    public class Arquivos
    {
        /// <summary>
        /// Cria um novo diretório
        /// </summary>
        public static void CriarDiretorio(string caminho)
        {
            Directory.CreateDirectory(caminho);
            Console.WriteLine($"Diretório criado: {caminho}");
        }

        /// <summary>
        /// Cria um novo arquivo e salva conteúdo
        /// </summary>
        public static void CriarArquivo(string caminho, string conteudo)
        {
            File.WriteAllText(caminho, conteudo, Encoding.UTF8);
            Console.WriteLine($"Arquivo criado: {caminho}");
        }

        /// <summary>
        /// Carrega o conteúdo de um arquivo
        /// </summary>
        public static string CarregarArquivo(string caminho)
        {
            if (!File.Exists(caminho))
                throw new FileNotFoundException($"Arquivo não encontrado: {caminho}");

            return File.ReadAllText(caminho, Encoding.UTF8);
        }

        /// <summary>
        /// Salva conteúdo em um arquivo
        /// </summary>
        public static void SalvarArquivo(string caminho, string conteudo)
        {
            File.WriteAllText(caminho, conteudo, Encoding.UTF8);
            Console.WriteLine($"Arquivo salvo: {caminho}");
        }

        /// <summary>
        /// Deleta um arquivo
        /// </summary>
        public static void DeletarArquivo(string caminho)
        {
            if (File.Exists(caminho))
            {
                File.Delete(caminho);
                Console.WriteLine($"Arquivo deletado: {caminho}");
            }
        }

        /// <summary>
        /// Lista todos os arquivos de um diretório
        /// </summary>
        public static string[] ListarArquivos(string caminho)
        {
            if (!Directory.Exists(caminho))
                throw new DirectoryNotFoundException($"Diretório não encontrado: {caminho}");

            return Directory.GetFiles(caminho);
        }
    }
}