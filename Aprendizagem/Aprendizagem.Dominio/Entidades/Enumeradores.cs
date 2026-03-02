using System;
using System.Collections.Generic;

namespace Aprendizagem.Dominio.Entidades
{
    /// <summary>
    /// Classe educativa para ensinar o uso de enumeradores em C#
    /// </summary>
    public class GuiaEnumeradores
    {
        // Exemplo 1: Enum básico
        public enum Status
        {
            Ativo = 1,
            Inativo = 2,
            Pendente = 3
        }

        // Exemplo 2: Enum com strings
        public enum DiaSemana
        {
            Segunda,
            Terça,
            Quarta,
            Quinta,
            Sexta,
            Sábado,
            Domingo
        }

        // Exemplo 3: Usando enumeradores com List
        public static void ExemploIteracaoLista()
        {
            var statuses = new List<Status> { Status.Ativo, Status.Inativo, Status.Pendente };
            
            foreach (var status in statuses)
            {
                Console.WriteLine($"Status: {status}");
            }
        }

        // Exemplo 4: Usando enumerador customizado
        public class ColecaoCustomizada : IEnumerable<int>
        {
            private int[] numeros = { 1, 2, 3, 4, 5 };

            public IEnumerator<int> GetEnumerator()
            {
                foreach (var numero in numeros)
                {
                    yield return numero;
                }
            }

            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }
        }

        // Exemplo 5: Usando yield
        public static IEnumerable<int> GerarNumeros(int quantidade)
        {
            for (int i = 1; i <= quantidade; i++)
            {
                yield return i * 2;
            }
        }
    }
}