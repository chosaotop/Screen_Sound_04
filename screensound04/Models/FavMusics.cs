using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;

namespace ScreenSound_04.Models
{
    //Lista de favoritos 
    internal class FavMusics
    {
        public string Name { get; set; }
        public List<Music> FavMusicsList;

        public FavMusics(string name)
        {
            Name = name;
            FavMusicsList = new List<Music>();
        }

        public void AddFavMusic(Music music)
        {
            FavMusicsList.Add(music);
        }
        public void ShowFavMusic()
        {
            Console.WriteLine($"Exibindo musicas favoritas do(a) {Name}:");
            foreach (var music in FavMusicsList)
            {
                Console.WriteLine($"- {music.Name} de {music.Artist}");
            }
            Console.WriteLine();
        }
        public void NewJsonArchive()
        {
            string json = JsonSerializer.Serialize(new
            {
                name = Name,
                FavMusics = FavMusicsList
            });
            string archName = $"musicas-favoritas-{Name}.Json";

            File.WriteAllText(archName, json);
            Console.WriteLine($"O arquivo Json foi criado com sucesso.{Path.GetFullPath(archName)}");
        }
    }
}