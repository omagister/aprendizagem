using System;
using System.Collections.Generic;
using System.Linq;

namespace Aprendizagem.Dominio.Entidades
{
    /// <summary>
    /// Classe educativa sobre Collections, Lists, IEnumerables e LINQ
    /// </summary>
    public class Colecoes
    {
        public class Produto
        {
            public int Id { get; set; }
            public string Nome { get; set; }
            public decimal Preco { get; set; }
            public int Estoque { get; set; }
        }

        public static void ExemploColecoesBasico()
        {
            // List - Coleção genérica mutável
            List<string> frutas = new List<string> { "Maçã", "Banana", "Laranja" };
            frutas.Add("Uva");
            frutas.Remove("Banana");
            
            foreach (var fruta in frutas)
                Console.WriteLine(fruta);
        }

        public static void ExemploIEnumerable()
        {
            // IEnumerable - Interface para iteração
            IEnumerable<int> numeros = new List<int> { 1, 2, 3, 4, 5 };
            
            foreach (var numero in numeros)
                Console.WriteLine(numero);
        }

        public static void ExemploLinqBasico()
        {
            List<Produto> produtos = new List<Produto>
            {
                new Produto { Id = 1, Nome = "Notebook", Preco = 3000, Estoque = 5 },
                new Produto { Id = 2, Nome = "Mouse", Preco = 50, Estoque = 20 },
                new Produto { Id = 3, Nome = "Teclado", Preco = 150, Estoque = 10 }
            };

            // Where - Filtrar
            var caros = produtos.Where(p => p.Preco > 100).ToList();

            // Select - Projetar/Transformar
            var nomes = produtos.Select(p => p.Nome).ToList();

            // OrderBy - Ordenar
            var ordenados = produtos.OrderBy(p => p.Preco).ToList();

            // Count - Contar
            int total = produtos.Count();

            // First/FirstOrDefault
            var primeiro = produtos.FirstOrDefault(p => p.Id == 1);

            // Any - Verificar existência
            bool temEstoque = produtos.Any(p => p.Estoque > 15);

            // Sum - Somar
            decimal precoTotal = produtos.Sum(p => p.Preco);

            // GroupBy - Agrupar
            var agrupado = produtos.GroupBy(p => p.Estoque).ToList();

            // Join - Unir coleções
            var resultado = produtos
                .Where(p => p.Estoque > 5)
                .OrderByDescending(p => p.Preco)
                .Select(p => new { p.Nome, p.Preco })
                .ToList();
        }

        public static void ExemploLinqComplexo()
        {
            List<Produto> produtos = new List<Produto>
            {
                new Produto { Id = 1, Nome = "Notebook", Preco = 3000, Estoque = 5 },
                new Produto { Id = 2, Nome = "Mouse", Preco = 50, Estoque = 0 },
                new Produto { Id = 3, Nome = "Teclado", Preco = 150, Estoque = 10 }
            };

            // Filtrar, ordenar e projetar em uma única expressão
            var resultado = produtos
                .Where(p => p.Estoque > 0)              // Filtrar com estoque
                .OrderByDescending(p => p.Preco)       // Ordernar por preço (maior)
                .Select(p => new                        // Criar novo objeto anônimo
                {
                    p.Nome,
                    p.Preco,
                    EmEstoque = p.Estoque > 0 ? "Sim" : "Não"
                })
                .ToList();
        }
    }
}