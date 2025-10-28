using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace Task7;

//1. GamePlayer class yarat :
//• PlayerName (string) → oyunçunun adı
//• Score (int) → oyunçunun xal sayı
//• PlayerID (int) → oyunçunun unikal ID-si

//2. Static memberlər əlavə et:
//• TotalPlayers(int) → yaradılmış ümumi oyunçu sayı
//• HighestScore(int) → bütün oyunçular arasında ən yüksək xal
//• NextID(int) → yeni oyunçu üçün avtomatik ID
internal class GamePlayer
{
    public string PlayerName;
    public int Score;
    public int PlayerId;
    public static int TotalPlayers = 0;
    public static int HighestScore = 0;
    public static int NextID = 1;

    public object Name { get; private set; }

    public GamePlayer(string name,int score)//id-ni guidlede yaza bilerdik praktikada kecmisdik
    {
        PlayerName = name;
        Score = score;
        PlayerId = NextID;
        NextID++;
        TotalPlayers++;
        if (score>HighestScore)
        {
            HighestScore=score;
        }
    }
    public void UpdateScore(int newScore)
    {
        Score = newScore;
        if (HighestScore<newScore)
        {
            HighestScore = newScore;
        }
    }
    public static void RemovePlayer(GamePlayer p)
    {
        //if (GamePlayer.g!= null)
        if (p!=null)
        {
            TotalPlayers--;
            if (p.Score==HighestScore)
            {
                HighestScore = 0;
            }
        }

    }

    public void ShowInfo()
    {
        Console.WriteLine($"{PlayerId} - {PlayerName} - {Score}");
    }
}
