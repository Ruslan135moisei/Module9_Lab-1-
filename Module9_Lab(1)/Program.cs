using System;
public class AudioSystem
{
    public void TurnOn() { Console.WriteLine("Аудиосистема включена."); }
    public void SetVolume(int level) { Console.WriteLine($"Громкость установлена на {level}."); }
    public void TurnOff() { Console.WriteLine("Аудиосистема выключена."); }
}
public class VideoProjector
{
    public void TurnOn() { Console.WriteLine("Видеопроектор включён."); }
    public void SetResolution(string resolution) { Console.WriteLine($"Разрешение установлено: {resolution}."); }
    public void TurnOff() { Console.WriteLine("Видеопроектор выключен."); }
}
public class LightingSystem
{
    public void TurnOn() { Console.WriteLine("Освещение включено."); }
    public void SetBrightness(int level) { Console.WriteLine($"Яркость света установлена на {level}."); }
    public void TurnOff() { Console.WriteLine("Освещение выключено."); }
}
public class HomeTheaterFacade
{
    private AudioSystem audioSystem;
    private VideoProjector videoProjector;
    private LightingSystem lightingSystem;
    public HomeTheaterFacade(AudioSystem audioSystem, VideoProjector videoProjector, LightingSystem lightingSystem)
    {
        this.audioSystem = audioSystem;
        this.videoProjector = videoProjector;
        this.lightingSystem = lightingSystem;
    }
    public void StartMovie()
    {
        Console.WriteLine("Подготовка к просмотру фильма...");
        lightingSystem.TurnOn();
        lightingSystem.SetBrightness(4);
        audioSystem.TurnOn();
        audioSystem.SetVolume(8);
        videoProjector.TurnOn();
        videoProjector.SetResolution("1080p");
        Console.WriteLine("Фильм запущен! Приятного просмотра.");
    }
    public void EndMovie()
    {
        Console.WriteLine("Выключение домашнего кинотеатра...");
        videoProjector.TurnOff();
        audioSystem.TurnOff();
        lightingSystem.TurnOff();
        Console.WriteLine("Домашний кинотеатр выключен.");
    }
    public void ListenToMusic()
    {
        Console.WriteLine("Подготовка к прослушиванию музыки...");
        lightingSystem.TurnOn();
        lightingSystem.SetBrightness(6);
        audioSystem.TurnOn();
        audioSystem.SetVolume(7);
        Console.WriteLine("Музыка включена. Наслаждайтесь звуком!");
    }
}
class Program
{
    static void Main()
    {
        AudioSystem audio = new AudioSystem();
        VideoProjector video = new VideoProjector();
        LightingSystem lights = new LightingSystem();

        HomeTheaterFacade homeTheater = new HomeTheaterFacade(audio, video, lights);

        homeTheater.StartMovie();
        Console.WriteLine();
        homeTheater.EndMovie();
        Console.WriteLine();
        homeTheater.ListenToMusic();
    }
}