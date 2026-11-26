using RetoInterfaces;

Console.WriteLine("=== Reto de interfaces: reproductor de música ===");

IMediaPlayer player = new MusicPlayer();
player.Play(); // Escenario sin pista cargada.

((MusicPlayer)player).LoadTrack("Imagine - John Lennon");
player.Play();
Console.WriteLine($"Pista actual: {player.GetCurrentTrack()}");
player.Pause();
player.Stop();

Console.WriteLine("\nDemostración finalizada.");
