using System;
using System.Threading;

//Created by : Janmir

class mahalMagmahal
{
    // Method to display song lyrics with delays using for loop
    static void SongLyrics(string lyrics, int textDelay, int lineDelay)
    {
        for (int i = 0; i < lyrics.Length; i++)
        {
            Console.Write(lyrics[i]);
            Thread.Sleep(textDelay);
        }
        Console.WriteLine();
        Thread.Sleep(lineDelay);
    }

    //lyrics
    static void Main()
    {
        SongLyrics("Mahal na ang bigas", 150, 750);
        SongLyrics("Pati lata ng sardinas", 90, 1200);
        SongLyrics("Kung mamahalin kita ngayon", 100, 1400);
        SongLyrics("Sabay tayong magugutom", 60, 1800);
        SongLyrics("'Di sapat ang sahod ko", 90, 1000);
        SongLyrics("Kahit tapat ako sa 'yo", 60, 1000);
        SongLyrics("Anong silbi nitong pagmamahal", 60, 1530);
        SongLyrics("Kung lahat din ay nagmamahal?", 60, 1200);

        Console.ReadKey();
    }
}