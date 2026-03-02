// See https://aka.ms/new-console-template for more information
Console.BackgroundColor = ConsoleColor.Gray;
Console.ForegroundColor = ConsoleColor.Black;
Console.WriteLine("APRENDIZAGEM DE PROGRAMACAO COM C#");
Console.ResetColor();

var numeros = new Aprendizagem.Dominio.Entidades.Numeros
{
    NumeroInt = 42,
    NumeroLong = 1234567890123456789
};

numeros.ExemploOperacoes();


var textos = new Aprendizagem.Dominio.Entidades.Textos
{
    Nome = "Exemplo de texto"
};  

textos.DemonstraOperacoesComStrings();

Console.WriteLine("Utilizando valores do tipo Data e hora");

var datas = new Aprendizagem.Dominio.Entidades.Datas();
datas.ExemploDate();
datas.ExemploDateTime();
datas.ExemploTimeSpan();
datas.OperacoesComDatas();