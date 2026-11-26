namespace RetoInterfaces;

/// <summary>Contrato que deben cumplir los reproductores multimedia.</summary>
public interface IMediaPlayer
{
    void Play();
    void Pause();
    void Stop();
    string GetCurrentTrack();
}

/// <summary>Implementación sencilla de un reproductor de música por consola.</summary>
public class MusicPlayer : IMediaPlayer
{
    private string current_track = string.Empty;
    private bool isPlaying;

    public void LoadTrack(string track_name)
    {
        if (string.IsNullOrWhiteSpace(track_name))
        {
            throw new ArgumentException("El nombre de la pista no puede estar vacío.", nameof(track_name));
        }

        current_track = track_name.Trim();
        isPlaying = false;
        Console.WriteLine($"Pista cargada: {current_track}");
    }

    public void Play()
    {
        if (string.IsNullOrWhiteSpace(current_track))
        {
            Console.WriteLine("No hay una pista cargada. Carga una pista antes de reproducir.");
            return;
        }

        isPlaying = true;
        Console.WriteLine($"Reproduciendo: {current_track}");
    }

    public void Pause()
    {
        if (!isPlaying)
        {
            Console.WriteLine("No hay una pista en reproducción para pausar.");
            return;
        }

        isPlaying = false;
        Console.WriteLine($"Pausada: {current_track}");
    }

    public void Stop()
    {
        if (string.IsNullOrWhiteSpace(current_track))
        {
            Console.WriteLine("No hay una pista cargada para detener.");
            return;
        }

        isPlaying = false;
        Console.WriteLine($"Detenida: {current_track}");
    }

    public string GetCurrentTrack()
    {
        return string.IsNullOrWhiteSpace(current_track) ? "No hay pista cargada." : current_track;
    }
}
