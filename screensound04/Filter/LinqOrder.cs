using ScreenSound_04.Models;

namespace ScreenSound_04.Filter
{
    internal class LinqOrder
    {
        public static void ShowArtistListOrder(List<Music> musics)
        {
            var OrderArtist = musics.OrderBy(music => music.Artist).Select
                (music => music.Artist).Distinct().ToList();
            Console.WriteLine("Lista de artistas ordenados\n");
            foreach (var artist in OrderArtist)
            {
                Console.WriteLine($"- {artist}");
            }
        }

    }
}
