namespace Aprendizagem.Dominio.Entidades
{
    /// <summary>
    /// Classe que demonstra o uso de variáveis com tipos inteiros em C#
    /// </summary>
    public class Numeros
    {
        // Tipos inteiros disponíveis em C#
        
        /// <summary>
        /// sbyte: inteiro com sinal de -128 a 127
        /// </summary>
        public sbyte NumeroSbyte { get; set; }

        /// <summary>
        /// byte: inteiro sem sinal de 0 a 255
        /// </summary>
        public byte NumeroByte { get; set; }

        /// <summary>
        /// short: inteiro com sinal de -32.768 a 32.767
        /// </summary>
        public short NumeroShort { get; set; }

        /// <summary>
        /// ushort: inteiro sem sinal de 0 a 65.535
        /// </summary>
        public ushort NumeroUshort { get; set; }

        /// <summary>
        /// int: inteiro com sinal de -2.147.483.648 a 2.147.483.647 (mais comum)
        /// </summary>
        public int NumeroInt { get; set; }

        /// <summary>
        /// uint: inteiro sem sinal de 0 a 4.294.967.295
        /// </summary>
        public uint NumeroUint { get; set; }

        /// <summary>
        /// long: inteiro com sinal de -9.223.372.036.854.775.808 a 9.223.372.036.854.775.807
        /// </summary>
        public long NumeroLong { get; set; }

        /// <summary>
        /// ulong: inteiro sem sinal de 0 a 18.446.744.073.709.551.615
        /// </summary>
        public ulong NumeroUlong { get; set; }

        // Exemplo de método demonstrando operações com inteiros
        public void ExemploOperacoes()
        {
            int a = 10;
            int b = 3;

            int soma = a + b;           // 13
            int subtracao = a - b;      // 7
            int multiplicacao = a * b;  // 30
            int divisao = a / b;        // 3
            int resto = a % b;          // 1

            Console.WriteLine($"Operações com inteiros (a = {a}, b = {b}):");
            Console.WriteLine($"Soma: {a} + {b} = {soma}");
            Console.WriteLine($"Subtração: {a} - {b} = {subtracao}");
            Console.WriteLine($"Multiplicação: {a} * {b} = {multiplicacao}");
            Console.WriteLine($"Divisão: {a} / {b} = {divisao}");
            Console.WriteLine($"Resto: {a} % {b} = {resto}");
        }
    }
}