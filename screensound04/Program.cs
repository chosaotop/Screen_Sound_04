using System.Text.Json;
using ScreenSound_04.Models;
using ScreenSound_04.Filter;
using (HttpClient client = new HttpClient())
{
    try
    {
        string response = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");
        var musics = JsonSerializer.Deserialize<List<Music>>(response)!;

        //Filtros:

        //LinqFilter.AllGenFilter(musics);
        //LinqFilter.ArtistPerGenFilter(musics, "rock");
        //LinqFilter.MusicPerArtistFilter(musics, "Michael Jackson");
        LinqFilter.UseKey(musics);

        //Organizador:

        //LinqOrder.ShowArtistListOrder(musics);

        //Favorito:

        //var favMusicForMika = new FavMusics("Mikazittas");
        //favMusicForMika.AddFavMusic(musics[19]);
        //favMusicForMika.AddFavMusic(musics[20]);
        //favMusicForMika.AddFavMusic(musics[4]);
        //favMusicForMika.AddFavMusic(musics[30]);
        //favMusicForMika.AddFavMusic(musics[29]);
        //favMusicForMika.ShowFavMusic();
        //favMusicForMika.NewJsonArchive();

        //var favMusicForAlune = new FavMusics("Alune");
        //favMusicForAlune.AddFavMusic(musics[870]);
        //favMusicForAlune.AddFavMusic(musics[53]);
        //favMusicForAlune.AddFavMusic(musics[565]);
        //favMusicForAlune.AddFavMusic(musics[398]);
        //favMusicForAlune.AddFavMusic(musics[685]);
        //favMusicForAlune.ShowFavMusic();
        //musics[2].ShowMusicDesc();
    }
    catch (Exception ex) 
    {
        Console.WriteLine($"Ocorreu um erro: {ex.Message}");
    }
}