using System;
using System.Collections.Generic;

class TV
{
    public void On() => Console.WriteLine("TV ON");
    public void Off() => Console.WriteLine("TV OFF");
    public void SetChannel(int ch) => Console.WriteLine("Channel: " + ch);
}

class AudioSystem
{
    public void On() => Console.WriteLine("Audio ON");
    public void Off() => Console.WriteLine("Audio OFF");
    public void SetVolume(int v) => Console.WriteLine("Volume: " + v);
}

class DVDPlayer
{
    public void Play() => Console.WriteLine("DVD Playing");
    public void Pause() => Console.WriteLine("DVD Paused");
    public void Stop() => Console.WriteLine("DVD Stopped");
}

class GameConsole
{
    public void On() => Console.WriteLine("Game Console ON");
    public void PlayGame() => Console.WriteLine("Game Started");
}

class HomeTheaterFacade
{
    private TV tv = new TV();
    private AudioSystem audio = new AudioSystem();
    private DVDPlayer dvd = new DVDPlayer();
    private GameConsole game = new GameConsole();

    public void WatchMovie()
    {
        tv.On();
        audio.On();
        audio.SetVolume(10);
        dvd.Play();
    }

    public void PlayGame()
    {
        tv.On();
        game.On();
        game.PlayGame();
    }

    public void ListenMusic()
    {
        tv.On();
        audio.On();
        audio.SetVolume(5);
    }

    public void SetVolume(int v)
    {
        audio.SetVolume(v);
    }

    public void TurnOffAll()
    {
        dvd.Stop();
        audio.Off();
        tv.Off();
    }
}

abstract class FileSystemComponent
{
    public abstract void Display();
    public abstract int GetSize();
}

class File : FileSystemComponent
{
    private string name;
    private int size;

    public File(string name, int size)
    {
        this.name = name;
        this.size = size;
    }

    public override void Display()
    {
        Console.WriteLine($"File: {name}, Size: {size}");
    }

    public override int GetSize()
    {
        return size;
    }
}

class Directory : FileSystemComponent
{
    private string name;
    private List<FileSystemComponent> items = new List<FileSystemComponent>();

    public Directory(string name)
    {
        this.name = name;
    }

    public void Add(FileSystemComponent item)
    {
        if (!items.Contains(item))
            items.Add(item);
    }

    public void Remove(FileSystemComponent item)
    {
        if (items.Contains(item))
            items.Remove(item);
    }

    public override void Display()
    {
        Console.WriteLine("Directory: " + name);
        foreach (var item in items)
            item.Display();
    }

    public override int GetSize()
    {
        int total = 0;
        foreach (var item in items)
            total += item.GetSize();
        return total;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== FACADE ===");

        HomeTheaterFacade home = new HomeTheaterFacade();
        home.WatchMovie();
        home.SetVolume(15);
        home.PlayGame();
        home.TurnOffAll();

        Console.WriteLine("\n=== COMPOSITE ===");

        File f1 = new File("file1.txt", 100);
        File f2 = new File("file2.txt", 200);

        Directory folder = new Directory("MyFolder");
        folder.Add(f1);
        folder.Add(f2);

        folder.Display();
        Console.WriteLine("Total Size: " + folder.GetSize());
    }
}