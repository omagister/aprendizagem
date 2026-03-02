using System;

namespace Aprendizagem.Dominio.Entidades
{
    /// <summary>
    /// Classe que demonstra o uso de variáveis do tipo bool em C#
    /// </summary>
    public class VariaveisLogicos
    {
        // Declaração de variáveis booleanas
        private bool estaAtivo;
        private bool temPermissao;
        private bool estaConectado;

        public VariaveisLogicos()
        {
            estaAtivo = true;
            temPermissao = false;
            estaConectado = false;
        }

        /// <summary>
        /// Demonstra operações básicas com bool
        /// </summary>
        public void DemonstrarOperacoesBasicas()
        {
            bool resultado = true;
            Console.WriteLine($"Valor inicial: {resultado}");

            resultado = !resultado; // Negação (NOT)
            Console.WriteLine($"Após negação: {resultado}");
        }

        /// <summary>
        /// Demonstra operadores lógicos: AND (&&), OR (||)
        /// </summary>
        public void DemonstrarOperadoresLogicos()
        {
            bool condicao1 = true;
            bool condicao2 = false;

            bool resultadoAnd = condicao1 && condicao2; // AND - ambas precisam ser true
            bool resultadoOr = condicao1 || condicao2;  // OR - uma precisa ser true

            Console.WriteLine($"AND (&&): {resultadoAnd}");
            Console.WriteLine($"OR (||): {resultadoOr}");
        }

        /// <summary>
        /// Demonstra uso em estruturas condicionais
        /// </summary>
        public void VerificarPermissoes()
        {
            if (estaAtivo && temPermissao)
            {
                Console.WriteLine("Acesso permitido!");
            }
            else
            {
                Console.WriteLine("Acesso negado!");
            }
        }

        /// <summary>
        /// Demonstra uso em loops
        /// </summary>
        public void ProcessarEnquanto()
        {
            int contador = 0;
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine($"Iteração: {contador}");
                contador++;

                if (contador >= 5)
                {
                    continuar = false; // Alterar bool para parar o loop
                }
            }
        }

        // Propriedades
        public bool EstaAtivo
        {
            get { return estaAtivo; }
            set { estaAtivo = value; }
        }

        public bool TemPermissao
        {
            get { return temPermissao; }
            set { temPermissao = value; }
        }
    }
}