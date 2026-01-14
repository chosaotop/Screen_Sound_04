using ScreenSound_04.Models;


namespace ScreenSound_04.Filter
{
    internal class LinqFilter
    {
        //Filtro que mostra todos os generos:
        public static void AllGenFilter(List<Music> musics)
        {
            var allMusicalGen = musics.Select(genres =>
            genres.Genre).Distinct().ToList();
            Console.WriteLine("Exibindo todos os generos musicais: ");
            foreach (var genre in allMusicalGen)
            {
                Console.WriteLine($"- {genre}");
            }
        }
        //Filtro de artista por genero:
        public static void ArtistPerGenFilter(List<Music> musics, string genre)
        {
            var artistPerGen = musics.Where(music => music.Genre!.Contains(genre)).Select(music => music.Artist).Distinct().ToList();
            Console.WriteLine($"Exibindo artistas pelo genero musical {genre}:");
            foreach (var artist in artistPerGen)
            {
                Console.WriteLine($"- {artist}");
            }

        }
        //Filtro de musica por artista:
        public static void MusicPerArtistFilter(List<Music> musics, string artistName)
        {
            var artistMusics = musics.Where(music => music.Artist!.Equals(artistName)).Distinct().ToList();
            Console.WriteLine(artistName);
            foreach (var music in artistMusics)
            {
                Console.WriteLine($"- {music.Name}");
            }
        }
        //Filtro de tonalidade:
        public static void UseKey(List<Music> musics)
        {
            Console.WriteLine("Digite a tonalidade que deseja buscar:\n");
            string currentTone = Console.ReadLine()!;
            var musicByKey = musics.Where(music => music.Tone.Equals(currentTone))!.Select(musica => musica.Name).ToList();
            Console.Clear();
            Console.WriteLine($"Exibindo todas as musicas com a tonalidade {currentTone}:\n");
            foreach (var music in musicByKey)
            {
                Console.WriteLine($"- {music}");
            }

        }

    }
}
