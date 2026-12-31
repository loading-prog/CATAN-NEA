using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace catan
{
    class CatanGameManager
    {
        public Gameboard Board;
        public Dice Dice;
        public Theif Theif;
        public DevelopmentCardDeck DevelopmentDeck;
        public bool WaitingForTheif = false;
        public List<Player> Players;
        public int CurrentPlayerIndex = 0;
        public string GameMode = "Catan";
        public string GamePhase = "Setup";
        public int SetupPlacementNumber = 0;
        public bool WaitingForRoad = false;
        public BuildingPoint? LastPlacedSettlement = null;
        public bool HasRolledDice = false;
        public bool HasPlayedDevelopmentCard = false;
        public int[] KnightsPlayed = new int[3];
        public int LargestArmyPlayerIndex = -1;
        public int FreeRoadsRemaining = 0;
        public int FreeResourcesRemaining = 0;
        public bool WaitingForMonopoly = false;
        public CatanGameManager()
        {

            Board = new Gameboard();
            Dice = new Dice();
            DevelopmentDeck = new DevelopmentCardDeck();
            Theif = new Theif(Board);
            Players = new List<Player>();
            Players.Add(new Player(1, "dave", 0, 0, 0, 0, DateTime.Now)); //, Color.Red));

            Players.Add(new Player(2, "bob", 0, 0, 0, 0, DateTime.Now)); // , Color.Green));

            Players.Add(new Player(3, "alice", 0, 0, 0, 0, DateTime.Now)); //, Color.Blue));

            Players[0].PlayerColour = Color.Red;
            Players[1].PlayerColour = Color.Blue;
            Players[2].PlayerColour = Color.Orange;
        }

        public void AdvanceSetupTurn()
        {
            SetupPlacementNumber++;
        
            if(SetupPlacementNumber >= 6)
            {
                GamePhase = "Normal";
                CurrentPlayerIndex = 0;
                return;
            }
        
            if(SetupPlacementNumber == 0 || SetupPlacementNumber == 5)
            {
                CurrentPlayerIndex = 0;
            }
        
            if(SetupPlacementNumber == 1 || SetupPlacementNumber == 4)
            {
                 CurrentPlayerIndex = 1;
            }
        
            if(SetupPlacementNumber == 2 || SetupPlacementNumber == 3)
            {
                CurrentPlayerIndex = 2;
            }
        } 
        public void NextTurn()
        {
            if(GameOver == true)
            {
                return;
            }
            if(GameMode == "Catan" && GamePhase == "Setup")
            {
                   return;
            }
            if(WaitingForTheif == true)
            {
                return;
            }
            if (FreeResourcesRemaining > 0)
            {
                return;
            }
            if (WaitingForMonopoly == true)
            {
                return;
            }
            if(GameMode == "Catan" && GamePhase == "Normal" &&  HasRolledDice == false)
            {
                return;
            }
            
            Player currentPlayer = Players[CurrentPlayerIndex];
            foreach(DevelopmentCard card in currentPlayer.DevelopmentCards)
            {
                card.BoughtThisTurn = false;
            }
            
            CurrentPlayerIndex++;
            HasRolledDice = false;
            HasPlayedDevelopmentCard = false;
            FreeRoadsRemaining = 0;
            
            if(CurrentPlayerIndex >= Players.Count)
            {
                CurrentPlayerIndex = 0;
            }
        }
        public void FinishTheif()
        {
            WaitingForTheif = false;
        }
        public void CheckTheif()
        {
            if(Dice.total == 7)
            {
                WaitingForTheif = true;
            }
        }
        public bool CanPlaceSetupSettlement(Player player, BuildingPoint point)
        { 
            if(GameMode != "Catan" || GamePhase != "Setup")
            {
                return false;
            }
            if(WaitingForRoad == true)
            {
                return false;
            }
            if(player != Players[CurrentPlayerIndex])
            {
                return false;
            }
            return CanPlaceSettlement(point);
        }
        public bool PlaceSetupSettlement(Player player, BuildingPoint point)
        {
            if(CanPlaceSetupSettlement(player,point) == false)
            {
                return false;
            }
            if(PlaceSettlement(player,point) == false)
            {
                return false;
            }
            if(SetupPlacementNumber >= Players.Count)
            {
                foreach( Tile tile in Board.Tiles)
                {
                    if (tile.Corners.Contains(point))
                    {
                        if (tile.Type == "brick")
                        {
                            player.AddResource("Brick",1);
                        }
                        if (tile.Type == "tree")
                        {
                            player.AddResource("Wood", 1);
                        }
                        if (tile.Type == "sheep")
                        {
                            player.AddResource("Sheep", 1);
                        }
                        if (tile.Type == "wheat")
                        {
                            player.AddResource("Wheat", 1);
                        }
                        if (tile.Type == "rock")
                        {
                            player.AddResource("Ore", 1);
                        }
                    }
                }
            }
            LastPlacedSettlement = point;
            WaitingForRoad = true;

            return true;
        }
        
        public bool CanPlaceSettlement(BuildingPoint point)
        {
            //check for building already there
            if (point.Owner != null || point.BuildingType != "None")
            {
                return false;
            }

            //checl each edge connected to this building if true
            foreach (Edge edge in point.Edges)
            {
                BuildingPoint neighbour = null;

                if (edge.Point1 == point)
                {
                    neighbour = edge.Point2;
                }
                if (edge.Point2 == point)
                {
                    neighbour = edge.Point1;
                }
                if (neighbour != null)
                {
                    if (neighbour.Owner != null || neighbour.BuildingType != "None")
                    {
                        return false;
                    }
                }     
            }
            return true;
        }
        public bool PlaceSettlement(Player player, BuildingPoint point)
        {
            if(GameOver == true)
            {
                return false;                                                  
            }
            if (player != Players[CurrentPlayerIndex])

            {
                return false;
            }
            if ( WaitingForTheif == true)
            {
                return false;
            }
            if (CanPlaceSettlement(point) == false)
            {
                return false;
            }
            if (GameMode == "Catan" && GamePhase == "Normal" && HasRolledDice == false)
            {
                return false;
            }
            if (FreeResourcesRemaining > 0 || WaitingForMonopoly == true)
            {
                return false;    
            }
            if(GamePhase == "Normal")
            {
                bool ConnectedRoad = false;
                foreach (Edge edge in point.Edges)
                {
                    if(edge.RoadOwner == player)
                    {
                        ConnectedRoad = true;
                    }
                }
                if (ConnectedRoad == false)
                {
                    return false;
                }
            
                if(player.Brick < 1 || player.Wood < 1 || player.Sheep < 1 || player.Wheat < 1)
                {
                    return false;
                }
            
                player.Brick -= 1;
                player.Wood -= 1;
                player.Sheep -= 1;
                player.Wheat -= 1;
            }
            point.Owner = player;
            point.BuildingType = "Settlement";
            player.TotalVictoryPoints += 1;
            return true;
        } 

        public bool CanPlaceSetupRoad(Player player,Edge edgeClicked)
        {
            if(GameMode != "Catan" || GamePhase != "Setup")
            {
                return false;
            }
            if(WaitingForRoad == false)
            {
                return false;
            }
            if(player != Players[CurrentPlayerIndex])
            {
                return false;
            }
            if(LastPlacedSettlement == null)
            {
                return false;
            }
            if(edgeClicked.RoadOwner != null)
            {
                return false;
            }
            if(edgeClicked.Point1 != LastPlacedSettlement && edgeClicked.Point2 != LastPlacedSettlement)
            {
                return false;
            }
            return true;
        }
                   
        public bool PlaceSetupRoad(Player player, Edge edgeClicked)
        {
            if(CanPlaceSetupRoad(player, edgeClicked) == false)
            {
                   return false;
            }
            edgeClicked.RoadOwner = player;
            WaitingForRoad = false;
            LastPlacedSettlement = null; 
            AdvanceSetupTurn();
            return true;
        }
        
        public bool CanPlaceRoad(Player player, Edge edgeClicked)
        {
           // a road cannot be placed on an occupied edge.
            if(edgeClicked.RoadOwner != null)
            {
                return false;
            }
            BuildingPoint[] endpoints = 
            {
                edgeClicked.Point1,
                edgeClicked.Point2
            };

            foreach(BuildingPoint point in endpoints)
            {
                if(point.Owner == player)
                {
                    return true;
                }
                if(point.Owner != null)
                {
                    continue;
                }
                foreach(Edge connectedEdge in point.Edges)
                {
                    if(connectedEdge.RoadOwner == player)
                    {
                        return true;
                    }
                }
             }
             return false;
        }

        public bool BuildRoad(Player player, Edge edgeClicked)
        {
            if(GameOver == true)
            {
                return false;
            }
            if (player != Players[CurrentPlayerIndex])
            {
                return false;
            }
            if ( WaitingForTheif == true)
            {
                return false;
            }

            if (CanPlaceRoad(player,edgeClicked) == false)
               {
                   return false;
               }
            if (GameMode == "Catan" && GamePhase == "Normal" && HasRolledDice == false)
            {
                return false;
            }
            if (FreeResourcesRemaining > 0 || WaitingForMonopoly == true)
            {
                return false;
            }
            if (FreeRoadsRemaining > 0)
            {
                FreeRoadsRemaining--;
            }
            else
            {
                if(player.Brick < 1 || player.Wood < 1)
                {
                    return false;
                }
                player.Brick -= 1;
                player.Wood -= 1;
            }
            edgeClicked.RoadOwner = player;
            return true;
        }
        public bool UpgradeCity(Player player, BuildingPoint point)
        {
            if (GameOver == true)
            {
                return false;
            }
            if (player != Players[CurrentPlayerIndex])
            {
                return false;
            }

            if ( WaitingForTheif == true)
            {
                return false;
            }

            if(point.Owner != player)
            {
                return false;
            }
            if(point.BuildingType != "Settlement")
            {
                return false;
            }
            if(player.Ore < 3 || player.Wheat < 2)
            {
                return false;
            }
            if (GameMode == "Catan" && GamePhase == "Normal" && HasRolledDice == false)
            {
                return false;
            }
            if (FreeResourcesRemaining > 0 || WaitingForMonopoly == true)
            {
                return false;
            }
            player.Ore -= 3;
            player.Wheat -= 2;
            
            point.BuildingType = "City";
            player.TotalVictoryPoints += 1;
            return true;
        }

        public bool CanPlayDevelopmentCard(Player player,DevelopmentCard card)
        {
            if (GameOver ==  true)
            {
                return false; 
            }
            if (GamePhase != "Normal")
            {
                return false;
            }
            if (WaitingForTheif == true)
            {
                return false;
            }
            if(HasRolledDice == false)
            {
                return false;
            }
            if (player != Players[CurrentPlayerIndex])
            {
                return false;
            }
            if (player.DevelopmentCards.Contains(card) == false)
            {
                return false;
            }
            if (card.BoughtThisTurn == true)
            {
                return false;
            }
            if (HasPlayedDevelopmentCard == true)
            {
                return false;
            }
            if (card.CardType == "VictoryPoint")
            {
                return false;
            }
            return true;
        }
        public bool PlayDevelopmentCard (Player player, DevelopmentCard card)
        {
            if (CanPlayDevelopmentCard(player, card) == false)
            {
                return false;
            }
            if(card.CardType == "Knight")
            {
                KnightsPlayed[CurrentPlayerIndex]++;
                CheckLargestArmy();
                WaitingForTheif = true;
            }
            if (card.Name == "Road Building")
            {
                FreeRoadsRemaining = 2;
            }
            
            if (card.Name == "Year of Plenty")
            {
                FreeResourcesRemaining = 2;
            }
            if (card.Name == "Monopoly")
            {
                WaitingForMonopoly =     true;
            }
            HasPlayedDevelopmentCard = true;
            player.DevelopmentCards.Remove(card);
            return true;
        }
        public bool ClaimFreeResources( Player player, string resource)
        {
            if (player != Players[CurrentPlayerIndex])
            {
                return false;
            }
            if (FreeResourcesRemaining == 0)
            {
                return false;
            }
            if( resource != "Brick" && resource != "Wood" && resource != "Sheep" && resource != "Wheat" && resource != "Ore")
            {
                return false;
            }

            player.AddResource(resource, 1);
            FreeResourcesRemaining--;
            return true;
        }
        public bool ClaimMonopoly(Player player, string resource)
        {
            if (player != Players[CurrentPlayerIndex])
            {
                return false;
            }
            if (WaitingForMonopoly == false)
            {
                return false;
            }
            if (resource != "Brick" && resource != "Wood" && resource != "Sheep" && resource != "Wheat" && resource != "Ore")
            {
                return false;
            }
            foreach(Player otherPlayer in Players)
            {
                if (otherPlayer != player)
                {
                    if (resource == "Brick")
                    {
                        player.Brick += otherPlayer.Brick;
                        otherPlayer.Brick = 0;
                    }
                    if (resource == "Wood")
                    {
                        player.Wood += otherPlayer.Wood;
                        otherPlayer.Wood = 0;
                    }
                    if (resource == "Sheep")
                    {
                        player.Sheep += otherPlayer.Sheep;
                        otherPlayer.Sheep = 0;
                    }
                    if (resource == "Wheat")
                    {

                        player.Wheat += otherPlayer.Wheat;
                        otherPlayer.Wheat = 0;
                    }
                    if (resource == "Ore")
                    {
                        player.Ore += otherPlayer.Ore;
                        otherPlayer.Ore = 0;
                    }
                }
            }
            WaitingForMonopoly = false;
            return true;
        }
        public void CheckLargestArmy()
        {
            int playerIndex = CurrentPlayerIndex;
            if (KnightsPlayed[playerIndex] < 3)
            {
                return;
            }
            if(LargestArmyPlayerIndex == -1)
            {
                LargestArmyPlayerIndex = playerIndex;
                Players[playerIndex].TotalVictoryPoints += 2;
                return;
            }
            if(KnightsPlayed[playerIndex] > KnightsPlayed[LargestArmyPlayerIndex])
            {
                Players[LargestArmyPlayerIndex].TotalVictoryPoints -= 2;
                LargestArmyPlayerIndex = playerIndex;
                Players[playerIndex].TotalVictoryPoints += 2;
            }
        }
        private bool IsValidResource(string resource)
        {
            return resource == "Brick" ||
                   resource == "Wood" ||
                   resource == "Sheep" ||
                   resource == "Wheat" ||
                   resource == "Ore";
        }
        private bool CanSupplyResources(Player player, Dictionary<string, int> resources)
        {
            if (resources.Count == 0)
                return false;
        
            foreach (KeyValuePair<string, int> resource in resources)
            {
                if (IsValidResource(resource.Key) == false)
                    return false;
        
                if (resource.Value <= 0)
                    return false;
        
                if (player.GetResourceAmount(resource.Key) < resource.Value)
                    return false;
            }
        
            return true;
        }
        public bool CanExecuteTrade(TradeOffer offer)
        {
            if (CanTrade(offer.OfferingPlayer) == false)
                return false;
        
            if (Players.Contains(offer.ReceivingPlayer) == false)
                return false;
        
            if (offer.OfferingPlayer == offer.ReceivingPlayer)
                return false;
        
            if (CanSupplyResources(offer.OfferingPlayer, offer.OfferedResources) == false)
                return false;
        
            if (CanSupplyResources(offer.ReceivingPlayer, offer.RequestedResources) == false)
                return false;
        
            return true;
        }
        public bool ExecuteTrade(TradeOffer offer)
        {
            if (CanExecuteTrade(offer) == false)
                return false;
        
            foreach (KeyValuePair<string, int> resource in offer.OfferedResources)
            {
                offer.OfferingPlayer.AddResource(resource.Key, -resource.Value);
                offer.ReceivingPlayer.AddResource(resource.Key, resource.Value);
            }
        
            foreach (KeyValuePair<string, int> resource in offer.RequestedResources)
            {
                offer.ReceivingPlayer.AddResource(resource.Key, -resource.Value);
                offer.OfferingPlayer.AddResource(resource.Key, resource.Value);
            }
        
            return true;
        }
        public bool CanTrade(Player player)
        {
            if (GameOver == true || GamePhase != "Normal")
                return false;
        
            if (player != Players[CurrentPlayerIndex])
                return false;
        
            if (HasRolledDice == false || WaitingForTheif == true)
                return false;
        
            if (FreeResourcesRemaining > 0 || WaitingForMonopoly == true)
                return false;
        
            return true;
        }
        public bool BankTrade(Player player, string offeredResource, string requestedResource)
        {
            if (CanTrade(player) == false)
                return false;
        
            if (IsValidResource(offeredResource) == false ||
                IsValidResource(requestedResource) == false)
                return false;
        
            if (offeredResource == requestedResource)
                return false;
        
            if (player.GetResourceAmount(offeredResource) < 4)
                return false;
        
            player.AddResource(offeredResource, -4);
            player.AddResource(requestedResource, 1);
        
            return true;
        }
        public bool BuyDevelopmentCard(Player player)
        {
            if( GameOver == true)
            {
                return false; 
            }
            if (GamePhase != "Normal")
            {
                return false;
            }
            if (WaitingForTheif == true || WaitingForMonopoly == true || FreeResourcesRemaining > 0)
            {
                return false; 
            }
            if (HasRolledDice == false)
            {
                return false;
            }
            if (player != Players[CurrentPlayerIndex])
            {
                return false;
            }
            if (player.Ore < 1 || player.Sheep <1 || player.Wheat < 1)
            {
                return false;
            }
            if(DevelopmentDeck.Cards.Count == 0)
            {
                return false;
            }
            DevelopmentCard? card = DevelopmentDeck.DrawCard();

            if(card == null)
            {
                return false;
            }
            player.Ore -=1;
            player.Sheep -= 1;
            player.Wheat -= 1;
            
            card.BoughtThisTurn = true;
            player.DevelopmentCards.Add(card);
            if(card.CardType == "VictoryPoint")
            {
                player.TotalVictoryPoints += card.VictoryPoints;
            }
            return true;
        }
        public bool GameOver = false;
        public bool CheckWin(Player player)
        {
            if(player.TotalVictoryPoints >= 10 && GameOver == false)
            {
                GameOver = true;
                return true;
            }
            return false;
        }
    }
}
