using System;
using System.Threading;
using NAudio.Wave;

public static class AudioService
{
    public static void PlayGreetingSound()
    {
        string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Voicegreeting.wav");
        Console.WriteLine("DEBUG - Looking for audio at: " + path);

        try
        {
            using (var audioFile = new WaveFileReader(path))
            using (var outputDevice = new WaveOutEvent())
            {
                outputDevice.Init(audioFile);
                outputDevice.Play();
                while (outputDevice.PlaybackState == PlaybackState.Playing)
                {
                    Thread.Sleep(100);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[!] Audio error: {ex.Message}");
        }
    }
}