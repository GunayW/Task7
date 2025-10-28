namespace Task7;

internal class Program
{
    static void Main(string[] args)
    {
        GamePlayer[] players = new GamePlayer[0];


        //Asiman muellimin task izahindaki kimi yazmaga calismisam

      restart:
        Console.WriteLine("1.Create player");
        Console.WriteLine("2.Delete player");
        Console.WriteLine("3.Change player score");
        Console.WriteLine("4.Show all players");

        string input= Console.ReadLine();

        switch (input)
        {
            case "1":
                Console.WriteLine("Enter player name");
                string name= Console.ReadLine();
                Console.WriteLine("Enter player score");
                int score= Convert.ToInt32( Console.ReadLine());
                GamePlayer newPlayer= new GamePlayer(name,score);
                Array.Resize(ref players, players.Length + 1);
                players[players.Length - 1] = newPlayer;
                break;
            case "2":
                Console.Write("Enter player ID : ");
                int Id = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < players.Length; i++)
                {
                    if (players[i] != null&& players[i].PlayerId == Id)
                    {
                        GamePlayer.RemovePlayer(players[i]); 
                        players[i] = null;//gpt bu setir
                    }
                    
                }
                break;
            case "3":
                Console.Write("Enter player ID");
                int id = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < players.Length; i++)
                {
                    if (players[i] != null && players[i].PlayerId == id)
                    {
                        Console.Write("Enter new score: ");
                        int newScore = Convert.ToInt32(Console.ReadLine());
                        players[i].UpdateScore(newScore); // HighestScore yenilənir
                        Console.WriteLine("Score updated!");
                    }
                }
                break;
                case "4":
                foreach (var player in players)
                    {
                        player.ShowInfo();
                    Console.WriteLine($"Total players;{GamePlayer.TotalPlayers}");
                    Console.WriteLine($"High scoe={GamePlayer.HighestScore}");
                }
                break;
            default:
                Console.WriteLine("Invalid input");
                break;
        }
        goto restart;
    }
}
