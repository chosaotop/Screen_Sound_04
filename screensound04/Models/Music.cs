using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ScreenSound_04.Models
{
    //Formato de deserealizacão:
    internal class Music
    {
        private string[] tones = { "C", "C#", "D", "Eb", "E", "F", "F#", "G", "Ab", "A", "Bb", "B" };

        [JsonPropertyName("song")]
        public string? Name { get; set; }

        [JsonPropertyName("artist")]
        public string? Artist { get; set; }

        [JsonPropertyName("duration_ms")]
        public int Duration { get; set; }

        [JsonPropertyName("genre")]
        public string? Genre { get; set; }

        [JsonPropertyName("key")]
        public int Key { get; set; }

        public string Tone 
        {
            get
            {
                return tones[Key];
            }
        }

        public void ShowMusicDesc()
        {
            Console.WriteLine($"Artista: {Artist}");
            Console.WriteLine($"Música: {Name}");
            Console.WriteLine($"Duracao em segundos: {Duration /1000}");
            Console.WriteLine($"Genero musical: {Genre}");
            Console.WriteLine($"Tonalidade: {Tone}");
        }
    }

}
