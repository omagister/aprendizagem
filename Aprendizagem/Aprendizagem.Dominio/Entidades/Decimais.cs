using System;

namespace Aprendizagem.Dominio.Entidades
{
    /// <summary>
    /// Classe que demonstra o uso de variáveis do tipo decimal em C#
    /// </summary>
    public class Decimais
    {
        /// <summary>
        /// Demonstra declaração e inicialização de decimais
        /// </summary>
        public void DemonstraDeclaracao()
        {
            // Declaração simples
            decimal preco = 19.99m;
            
            // Declaração com sufixo 'm' obrigatório
            decimal salario = 3500.50m;
            
            // Conversão de double para decimal
            double valor = 100.25;
            decimal valorConvertido = (decimal)valor;
            
            Console.WriteLine($"Preço: {preco}");
            Console.WriteLine($"Salário: {salario}");
            Console.WriteLine($"Valor convertido: {valorConvertido}");
        }

        /// <summary>
        /// Demonstra operações aritméticas com decimais
        /// </summary>
        public void DemonstraOperacoes()
        {
            decimal preco = 100m;
            decimal desconto = 10m;
            
            decimal soma = preco + desconto;
            decimal subtracao = preco - desconto;
            decimal multiplicacao = preco * 2m;
            decimal divisao = preco / 2m;
            
            Console.WriteLine($"Soma: {soma}");
            Console.WriteLine($"Subtração: {subtracao}");
            Console.WriteLine($"Multiplicação: {multiplicacao}");
            Console.WriteLine($"Divisão: {divisao}");
        }

        /// <summary>
        /// Demonstra formatação de decimais
        /// </summary>
        public void DemonstraFormatacao()
        {
            decimal valor = 1234.5678m;
            
            // Formato moeda
            Console.WriteLine($"Moeda: {valor:C}");
            
            // Duas casas decimais
            Console.WriteLine($"2 casas: {valor:F2}");
            
            // Porcentagem
            Console.WriteLine($"Percentual: {valor:P2}");
        }

        /// <summary>
        /// Demonstra comparação de decimais
        /// </summary>
        public void DemonstraComparacao()
        {
            decimal valor1 = 10.5m;
            decimal valor2 = 10.50m;
            decimal valor3 = 10.6m;
            
            Console.WriteLine($"valor1 == valor2: {valor1 == valor2}"); // true
            Console.WriteLine($"valor1 < valor3: {valor1 < valor3}");   // true
            Console.WriteLine($"valor1 > valor3: {valor1 > valor3}");   // false
        }
    }
}