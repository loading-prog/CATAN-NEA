using System;
using System.Collections.Generic;

namespace catan
{
    public class Player
    {
        public int PlayerID { get; set; }
        public string Username { get; set; }
        public Color PlayerColour { get; set; }
        public int TotalGamesPlayed { get; set; }
        public int TotalWins { get; set; }
        public int TotalLosses { get; set; }
        public int TotalVictoryPoints { get; set; }
        public DateTime CreationDate { get; set; }

        // Player Resources
        public int Brick = 0;
        public int Wood = 0;
        public int Sheep = 0;
        public int Wheat = 0;
        public int Ore = 0;

        public List<DevelopmentCard> DevelopmentCards = new List<DevelopmentCard>();
      
        public Player(string username)
        {
            Username = username;
            TotalGamesPlayed = 0;
            TotalWins = 0;
            TotalLosses = 0;
            TotalVictoryPoints = 0;
            CreationDate = DateTime.Now;
        }
        public Player(int playerId, string username, int totalGames, int totalWins, int totalLosses, int TVP, DateTime creationDate)
        {
            PlayerID = playerId;
            Username = username;
            TotalGamesPlayed = totalGames;
            TotalWins = totalWins;
            TotalLosses = totalLosses;
            TotalVictoryPoints = TVP;
            CreationDate = creationDate;
        }
        public void AddResource(string resource, int amount)
        {
            if(resource == "Brick")
            {
                Brick += amount;
            }
            if(resource == "Ore")
            {
                Ore += amount;
            }
            if(resource == "Wheat")
            {
                Wheat += amount;
            }
            if(resource == "Sheep")
            {
                Sheep += amount;
            }
            if(resource == "Wood")
            {
                Wood += amount;
            }
        }
        public int GetResourceAmount(string resource)
        {
            if (resource == "Brick")
                return Brick;
        
            if (resource == "Wood")
                return Wood;
        
            if (resource == "Sheep")
                return Sheep;
        
            if (resource == "Wheat")
                return Wheat;
        
            if (resource == "Ore")
                return Ore;
        
            return 0;
        }
        public int GetTotalResources ()
        {
            int total = Brick + Wood + Sheep + Wheat + Ore;
            return total;
        }
    }
}
