using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aprendizagem.Dominio.Entidades
{
    /// <summary>
    /// Classe educativa para aprender a manipular objetos JSON em C#
    /// </summary>
    public class ObjetosJson
    {
        // Exemplo de modelo para serialização
        public class Pessoa
        {
            [JsonPropertyName("id")]
            public int Id { get; set; }

            [JsonPropertyName("nome")]
            public string Nome { get; set; }

            [JsonPropertyName("email")]
            public string Email { get; set; }

            [JsonPropertyName("idade")]
            public int Idade { get; set; }
        }

        // 1. Serializar objeto para JSON
        public static string SerializarParaJson(Pessoa pessoa)
        {
            var opcoes = new JsonSerializerOptions { WriteIndented = true };
            return JsonSerializer.Serialize(pessoa, opcoes);
        }

        // 2. Desserializar JSON para objeto
        public static Pessoa DesserializarDeJson(string json)
        {
            return JsonSerializer.Deserialize<Pessoa>(json);
        }

        // 3. Trabalhar com arrays JSON
        public static string SerializarLista(List<Pessoa> pessoas)
        {
            var opcoes = new JsonSerializerOptions { WriteIndented = true };
            return JsonSerializer.Serialize(pessoas, opcoes);
        }

        // 4. Desserializar array JSON
        public static List<Pessoa> DesserializarLista(string json)
        {
            return JsonSerializer.Deserialize<List<Pessoa>>(json);
        }

        // 5. Trabalhar com JsonElement (sem tipo definido)
        public static void LerJsonDinamico(string json)
        {
            using var documento = JsonDocument.Parse(json);
            var root = documento.RootElement;

            foreach (var propriedade in root.EnumerateObject())
            {
                Console.WriteLine($"{propriedade.Name}: {propriedade.Value}");
            }
        }

        // 6. Criar JSON manualmente
        public static string CriarJsonManual()
        {
            using var stream = new System.IO.MemoryStream();
            using var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true });

            writer.WriteStartObject();
            writer.WriteNumber("id", 1);
            writer.WriteString("nome", "João Silva");
            writer.WriteString("email", "joao@example.com");
            writer.WriteNumber("idade", 30);
            writer.WriteEndObject();
            writer.Flush();

            return System.Text.Encoding.UTF8.GetString(stream.ToArray());
        }
    }
}