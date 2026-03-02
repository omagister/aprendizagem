using System;

namespace Aprendizagem.Dominio.Entidades
{
    /// <summary>
    /// Classe que ensina a usar variáveis do tipo string em C#
    /// </summary>
    public class Textos
    {
        // Declaração simples de uma string
        public string Nome { get; set; }

        // String com valor padrão
        public string Descricao { get; set; } = "Descrição padrão";

        // Método que demonstra operações com strings
        public void DemonstraOperacoesComStrings()
        {
            Console.WriteLine("Manipulando strings (cadeia de caracteres)");

            // Declaração e inicialização
            string saudacao = "Olá";
            string nome = "Mundo";

            // Concatenação
            string mensagem = saudacao + ", " + nome;
            Console.WriteLine(mensagem);

            // Interpolação de strings
            string interpolada = $"{saudacao}, {nome}!";
            Console.WriteLine(interpolada);

            // Comprimento da string
            int comprimento = saudacao.Length;
            Console.WriteLine($"Comprimento: {comprimento}");

            // Conversão para maiúscula/minúscula
            string maiuscula = saudacao.ToUpper();
            string minuscula = saudacao.ToLower();

            // Verificar se contém texto
            bool contem = mensagem.Contains("Mundo");

            // Substituir texto
            string substituida = mensagem.Replace("Mundo", "C#");

            // Remover espaços
            string semEspacos = "  espaços  ".Trim();
        }

        // Método para concatenar múltiplas strings
        public string ConcatenarTextos(params string[] textos)
        {
            return string.Join(", ", textos);
        }

        // Método para validar se string está vazia
        public bool EstaVazio(string texto)
        {
            return string.IsNullOrEmpty(texto);
        }
    }
}