using System;

namespace Aprendizagem.Dominio.Entidades
{
    /// <summary>
    /// Classe para ensinar o uso de Date, DateTime e TimeSpan em C#
    /// </summary>
    public class Datas
    {
        // Date (DateTime com hora zerada)
        public void ExemploDate()
        {
            DateTime hoje = DateTime.Now.Date; // Apenas a data, sem hora
            DateTime dataCriacao = new DateTime(2024, 1, 15); // Criar data específica
            
            Console.WriteLine($"Hoje: {hoje:dd/MM/yyyy}");
            Console.WriteLine($"Data de Criação: {dataCriacao:dd/MM/yyyy}");
        }

        // DateTime (data e hora)
        public void ExemploDateTime()
        {
            DateTime agora = DateTime.Now; // Data e hora atual
            DateTime dataHora = new DateTime(2024, 1, 15, 14, 30, 0); // Data e hora específicas
            
            Console.WriteLine($"Agora: {agora:dd/MM/yyyy HH:mm:ss}");
            Console.WriteLine($"Data e Hora: {dataHora:dd/MM/yyyy HH:mm:ss}");
            
            // Propriedades úteis
            int dia = agora.Day;
            int mes = agora.Month;
            int ano = agora.Year;
        }

        // TimeSpan (intervalo de tempo)
        public void ExemploTimeSpan()
        {
            TimeSpan duracao = new TimeSpan(5, 30, 15); // 5 horas, 30 minutos, 15 segundos
            TimeSpan dias = TimeSpan.FromDays(7); // 7 dias
            
            Console.WriteLine($"Duração: {duracao}");
            Console.WriteLine($"Dias: {dias.TotalDays}");
            
            // Diferença entre duas datas
            DateTime dataInicío = new DateTime(2024, 1, 1);
            DateTime dataFim = new DateTime(2024, 1, 15);
            TimeSpan diferenca = dataFim - dataInicío;
            
            Console.WriteLine($"Diferença em dias: {diferenca.Days}");
        }

        // Operações com datas
        public void OperacoesComDatas()
        {
            DateTime data = DateTime.Now;
            
            // Adicionar tempo
            DateTime proxiaMes = data.AddMonths(1);
            DateTime proximaSemana = data.AddDays(7);
            DateTime proximaHora = data.AddHours(1);
            
            // Comparar datas
            int comparacao = DateTime.Compare(data, proxiaMes); // -1, 0 ou 1
        }
    }
}