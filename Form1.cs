using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Diagnostics.CodeAnalysis;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Security.Policy;
using static System.Windows.Forms.AxHost;

namespace catan
{
    public partial class Form1 : Form
    {
        //if you see this you have the latest versiom - 17.12.2026 - 15:08

        //CHEAT CODE. - 20 resources to all. Auto placed settlements. - Player 1 / Dave = Has 1 of every Development card already. - Easy to test wether each work independently and when added.

        private void TestDevelopmentCards()
        {
            // automatically complete the setup phase
            //MessageBox.Show("GamePhase: "+ gameManager.GamePhase);
            Random random = new Random();
            while (gameManager.GamePhase == "Setup")
            {
                Player player = gameManager.Players[gameManager.CurrentPlayerIndex];
                bool placed = false;


                int settlements = 0;
                int roads = 0;
                foreach (BuildingPoint point in gameManager.Board.BuildingPoints)
                {
                    if (point.Owner != null)
                    {
                        settlements++;
                    }

                }
                foreach (Edge edge in gameManager.Board.Edges)
                {
                    if (edge.RoadOwner != null)
                    {
                        roads++;
                    }

                }

                //MessageBox.Show("Settlements: " + settlements + "\nRoads: " + roads + "\nPhase:" + gameManager.GamePhase);

                //GEN 1 - Just place them (Fixed point) =   foreach (BuildingPoint point in gameManager.Board.BuildingPoints) 
                
                //GEN 2 - Randomise Place them = foreach (BuildingPoint point in gameManager.Board.BuildingPoints.OrderBy(p => random.Next())) 

                //Gen 3 - Randomly place them. Keep them tight to the centre. away from edges. Place where a settlement touches the MOST tiles.
                //foreach (BuildingPoint point in gameManager.Board.BuildingPoints.OrderByDescending(p => gameManager.Board.Tiles.Count(t => t.Corners.Contains(p))).ThenBy(p => random.Next()))
                
                /*Development of GEN 4 - randomly place. Place as tight to the centre. Away from edges. Settlements touch the most tiles. Aims for a high probabilty tile - 6/8
                foreach (BuildingPoint point in gameManager.Board.BuildingPoints
                    .OrderByDescending(p => gameManager.Board.Tiles
                    .Count(t => t.Corners.Contains(p)))
                    .ThenBy(j => Gameboard.Probabilty.Contains("6"))
                    .ThenBy(c => Gameboard.Probabilty.Contains("8"))
                    .ThenBy(pjc => random.Next()))*/


                //Development of GEN 5 - randomly place. Place as tight to the centre. Away from edges. Settlements touch the most tiles. Aims for a high probabilty tile - 6/8. Excludes desert tile.
                foreach (BuildingPoint point in gameManager.Board.BuildingPoints
                        .OrderByDescending(p => gameManager.Board.Tiles
                        .Count(t => t.Corners.Contains(p) && t.Type != "desert"))
                        .ThenByDescending(p => gameManager.Board.Tiles.Count(t => t.Corners.Contains(p) && (t.Probability == "6" || t.Probability == "8")))
                        .ThenBy(pjc => random.Next()))

                /*record of success:
                    5/6     4/6     
                    6/6     5/6     
                    3/6     4/6     
                    5/6     6/6     
                    3/6     4/6 
                    4/6     4/6
                    5/6     4/6   
                    3/6     4/6
                    3/6     4/6
                    5/6     4/6

                 */

                {
                    if (gameManager.PlaceSetupSettlement(player, point))
                    {
                        //gen 1 - Place them. (Fixed Point) = foreach(Edge edge in point.Edges)

                        //Gen 2 - Place the roads on any vertice Randomy.
                        foreach (Edge edge in point.Edges.OrderBy(p => random.Next()))
                        {
                            if (gameManager.PlaceSetupRoad(player, edge))
                            {
                                placed = true;
                                break;
                            }
                        }
                        break;
                    }
                }
                if (placed == false)
                {
                    MessageBox.Show("Test Setup Failed");
                    return;
                }
            }
            foreach (Player player in gameManager.Players)
            {
                player.Brick = 20;
                player.Wood = 20;
                player.Sheep = 20;
                player.Wheat = 20;
                player.Ore = 20;
            }
            Player testplayer = gameManager.Players[0];
            gameManager.CurrentPlayerIndex = 0;
            gameManager.HasRolledDice = true;
            gameManager.KnightsPlayed[0] = 2;
            testplayer.DevelopmentCards.Add (new DevelopmentCard("Knight", "Knight", 0));
            testplayer.DevelopmentCards.Add (new DevelopmentCard("Road Building", "Progress", 0));
            testplayer.DevelopmentCards.Add (new DevelopmentCard("Year of Plenty", "Progress", 0));
            testplayer.DevelopmentCards.Add (new DevelopmentCard("Monopoly", "Progress", 0));

            RefreshDevelopmentCards();
            this.Invalidate();

            MessageBox.Show ("Development Card test Ready");
        }
             



        //This is here to state that The commit shall be worked.
        private System.Windows.Forms.Timer updateTimer;
        public int hexesToDraw = 0;
        public int maxHexes = 0;
        public int CountSystem = 0;
        public bool MenuCheck = false;
        public bool Dicecheck = false;
        public bool checkrolling = false;
        public bool startbutton = false;
        Button MenuButton;
        Button NextTurnButton;
        Button ResetButton;

        Button BuyDevelopmentCardButton;
        ListBox DevelopmentCardList;
        Button PlayDevelopmentCardButton;


        MasterPaint.Utils utils;
        MasterPaint.Menu Menu;
        Theif Theif;


        CatanGameManager gameManager;

        Image BrickImage;
        Image WoodImage;
        Image WheatImage;
        Image SheepImage;
        Image OreImage;
        Image KnightImage;
        Image MonopolyImage;
        Image RoadBuildingImage;
        Image YearOfPlentyImage;
        Image ChapelImage;
        Image LibraryImage;
        Image MarketImage;
        Image GreatHallImage;
        Image UniImage;
        Image DevCardShieldImage;


        private Edge? hoveredEdge = null;
        private BuildingPoint? hoveredPoint = null;
        public Form1 (bool isLoading)
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            
            //resources
            BrickImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "Brick.PNG"));
            WoodImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "Wood.PNG"));
            SheepImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "Sheep.PNG"));
            WheatImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "Wheat.PNG"));
            OreImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "Ore.PNG"));

            //DevCards
            KnightImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "Knight.png"));
            MonopolyImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "Monopoly.png"));
            RoadBuildingImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "Road Buidling.png"));
            YearOfPlentyImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "Year Of Plenty.png"));
            ChapelImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "Chapel.png"));
            LibraryImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "Library.png"));
            MarketImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "Market.png"));
            GreatHallImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "The Great Hall.png"));
            UniImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "Uni.png"));
            DevCardShieldImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", "Dev Card Shield.png"));


            this.Paint += form1_paint;
            this.MouseClick += Form1_Click;
            this.MouseMove += Form1_MouseMove;

            utils = new MasterPaint.Utils();
            Menu = new MasterPaint.Menu();

            //generating the Board
            
            gameManager = new CatanGameManager();
            /*if (startbutton != false)
            {
                gameManager.Board.DrawBoard();
                gameManager.Dice.roll();
            }*/
            gameManager.Board.DrawBoard();
            gameManager.Theif = new Theif(gameManager.Board);
            gameManager.Dice.roll();
            gameManager.Board.FindingNeighbour();
            gameManager.Board.FindingBuildingPoints();
            gameManager.Board.FindingEdges();
            int errors = gameManager.Board.CheckBoard();
            //MessageBox.Show("Board Errors: " + errors);
            



            /*// Testing whether BuildingPoint And Edges can locate Neighbour and validate Placement
            BuildingPoint testPoint = gameManager.Board.BuildingPoints[0];
            Player testPlayer = gameManager.Players[0];

            bool firstPlacement = gameManager.PlaceSettlement(testPlayer, testPoint);
            BuildingPoint neighbour = null;

            foreach (Edge edge in testPoint.Edges)
            {
                if (edge.Point1 == testPoint)
                {
                    neighbour = edge.Point2;
                    break;
                }
                if (edge.Point2 == testPoint)
                {
                    neighbour = edge.Point1;
                    break;
                }
            }
            bool neighbourPlacement = false;
            if (neighbour != null)
            {
                neighbourPlacement = gameManager.PlaceSettlement(testPlayer, neighbour);
            }

            MessageBox.Show("First Settlement Placed: " + firstPlacement + "\nFirst Point Owner correct: " + (testPoint.Owner == testPlayer) + "\nFirst Point Type: " + testPoint.BuildingType + "\nNeighbour Placement Allowed: " + neighbourPlacement);



            //testing if OccupiedPoints & OccupiedEdges work.
            int OccupiedPoints = 0;
            int OccupiedEdges = 0;

            BuildingPoint firstPoint = gameManager.Board.BuildingPoints[0];
            MessageBox.Show("Owner: " + (firstPoint.Owner == null ? "null" : "assigned") + "\nBuildingTypee: [" + (firstPoint.BuildingType ?? "null") + "]");

            foreach (BuildingPoint Point in gameManager.Board.BuildingPoints)
            {
                if (Point.Owner != null || Point.BuildingType != "None")
                {
                    OccupiedPoints++;
                    MessageBox.Show("Point " + Point.ID + "\nOwner: " + (Point.Owner == null ? "null" : "assaigned") + "\nBuildingType: [" + (Point.BuildingType ?? "null") + "]");
                }
            }
            foreach (Edge edge in gameManager.Board.Edges)
            {
                if (edge.RoadOwner != null)
                {
                    OccupiedEdges++;
                }
            }
            MessageBox.Show("Occupied Points: " + OccupiedPoints + "\n Occupied Edges: " + OccupiedEdges);



            //Testing BuidlingPoints & if it finds all intersections
            MessageBox.Show("Building locations found: " + gameManager.Board.BuildingPoints.Count); //= Success / Expected Outcome




            //Testing if the Turn System works
            string TurnTest = "";
            for (int i = 0; i < 3; i++)
            {
                TurnTest += gameManager.Players[gameManager.CurrentPlayerIndex].Username + "\n";
                gameManager.NextTurn();
            }
            TurnTest += gameManager.Players[gameManager.CurrentPlayerIndex].Username;
            MessageBox.Show(TurnTest); // = Success / Expected Outcome



            //Testing If Tile.FindNeighours actually works

            string results = "";
            foreach (Tile tile in gameManager.Board.Tiles)
            {
                results += tile.Id + ":" + tile.Neighbours.Count + "Neighbours\n";
            }
            MessageBox.Show(results);

            int Errors = 0;
            foreach (Tile tile in gameManager.Board.Tiles)
            {
                for (int i = 0; i < tile.Neighbours.Count; i++)
                {
                    if (!tile.Neighbours[i].Neighbours.Contains(tile))
                    {
                        errors++;
                    }
                    if (tile.Neighbours[i] == tile)
                    {
                        errors++;
                    }
                }
            }
            MessageBox.Show("Neighbour errors" + errors); //= Success / Expected Outcome*/


            maxHexes = gameManager.Board.Tiles.Count;
            InitialiseButtons();
            TestDevelopmentCards();
        }
        public void InitialiseButtons()
        {
            

            MenuButton = new Button();
            MenuButton.Location = new Point(10, 10);
            MenuButton.Size = new Size(75, 75);
            MenuButton.Text = "Menu";
            MenuButton.Click += MenuButton_Click;
            this.Controls.Add(MenuButton);

            NextTurnButton = new Button();
            NextTurnButton.Location = new Point(20, 375);
            NextTurnButton.Size = new Size(350, 60);
            NextTurnButton.Text = "Next Turn";
            NextTurnButton.Font = new Font("Georgia", 15, FontStyle.Bold);
            NextTurnButton.BackColor = Color.Bisque;
            NextTurnButton.Click += NextTurnButton_Click;
            this.Controls.Add(NextTurnButton);


            ResetButton = new Button();
            ResetButton.Location = new Point(20, 450);
            ResetButton.Size = new Size(350, 60);
            ResetButton.Text = "Reset Board";
            ResetButton.Font = new Font("Georgia", 15, FontStyle.Bold);
            ResetButton.BackColor = Color.Bisque;
            ResetButton.Click += ResetButton_Click;
            this.Controls.Add(ResetButton);

            BuyDevelopmentCardButton = new Button();
            BuyDevelopmentCardButton.Location = new Point(20, 525);
            BuyDevelopmentCardButton.Size = new Size(350, 60);
            BuyDevelopmentCardButton.Text = "Buy Development Card";
            BuyDevelopmentCardButton.Font = new Font("Georgia", 15, FontStyle.Bold);
            BuyDevelopmentCardButton.BackColor = Color.Bisque;
            BuyDevelopmentCardButton.Click += BuyDevelopmentCardButton_Click;
            this.Controls.Add(BuyDevelopmentCardButton);

            DevelopmentCardList = new ListBox();
            DevelopmentCardList.DrawMode = DrawMode.OwnerDrawFixed;
            DevelopmentCardList.ItemHeight = 100;
            DevelopmentCardList.DrawItem += DevelopmentCardList_DrawItem;
            DevelopmentCardList.Location = new Point(20, 600);
            DevelopmentCardList.Size = new Size(350, 120);
            DevelopmentCardList.Font = new Font("Georgia", 12, FontStyle.Bold);
            DevelopmentCardList.DisplayMember = "Name";
            this.Controls.Add(DevelopmentCardList);

            PlayDevelopmentCardButton = new Button();
            PlayDevelopmentCardButton.Location = new Point(20, 735);
            PlayDevelopmentCardButton.Size = new Size(350, 60);
            PlayDevelopmentCardButton.Text = "Play development Card";
            PlayDevelopmentCardButton.Font = new Font("Georgia",15, FontStyle.Bold);
            PlayDevelopmentCardButton.BackColor = Color.Bisque;
            PlayDevelopmentCardButton.Click += PlayDevelopmentCardButton_Click;
            this.Controls.Add(PlayDevelopmentCardButton);

            Button BankTradeButton = new Button();
            BankTradeButton.Location = new Point(20, 810);
            BankTradeButton.Size = new Size(350, 60);
            BankTradeButton.Text = "Bank Trade (4:1)";
            BankTradeButton.Font = new Font("Georgia", 15, FontStyle.Bold);
            BankTradeButton.BackColor = Color.Bisque;
            BankTradeButton.Click += BankTradeButton_Click;
            
            this.Controls.Add(BankTradeButton);
        }

        private string SelectResource(string title = "Select resource")
        {
            using (Form ResourceSelection = new Form())
            {
                ResourceSelection.Text = title;
                ResourceSelection.Size = new Size(300, 200);
                ResourceSelection.StartPosition = FormStartPosition.CenterParent;

                ComboBox ResourceList = new ComboBox();
                ResourceList.Location = new Point(25, 25);
                ResourceList.Size = new Size(230, 30);
                ResourceList.DropDownStyle = ComboBoxStyle.DropDownList;

                ResourceList.Items.AddRange (new string[]
                {
                    "Brick", "Wood", "Sheep", "Wheat", "Ore"
                });

                ResourceList.SelectedIndex = 0;
                ResourceSelection.Controls.Add (ResourceList);

                Button ConfirmButton = new Button();
                ConfirmButton.Text = "Confirm";
                ConfirmButton.Location = new Point(75, 75);
                ConfirmButton.Size = new Size(130, 40);
                ConfirmButton.DialogResult = DialogResult.OK;
                ResourceSelection.Controls.Add(ConfirmButton);

                if(ResourceSelection.ShowDialog(this) == DialogResult.OK)
                {
                    return ResourceList.Text;
                }

                return "";
            }
        }
        private void BankTradeButton_Click(object? sender, EventArgs e)
        {
            Player currentPlayer = gameManager.Players[gameManager.CurrentPlayerIndex];
        
            if (gameManager.CanTrade(currentPlayer) == false)
            {
                MessageBox.Show("You cannot trade right now.");
                return;
            }
        
            string offeredResource = SelectResource("Choose 4 resources to offer");
        
            if (offeredResource == "")
                return;
        
            string requestedResource = SelectResource("Choose 1 resource to receive");
        
            if (requestedResource == "")
                return;
        
            if (gameManager.BankTrade(currentPlayer, offeredResource, requestedResource))
            {
                MessageBox.Show("Trade successful!");
                this.Invalidate();
            }
            else
            {
                MessageBox.Show("Invalid trade.");
            }
        }
        private void PlayDevelopmentCardButton_Click(object? sender, EventArgs e)
        {
            Player currentPlayer = gameManager.Players[gameManager.CurrentPlayerIndex];
            DevelopmentCard? selectedCard = DevelopmentCardList.SelectedItem as DevelopmentCard;
            if (selectedCard == null)
            {
                MessageBox.Show ("Please select a development Card");
                return;
            }
            if (gameManager.PlayDevelopmentCard(currentPlayer, selectedCard) == true)
            {
                if (selectedCard.CardType == "Knight")
                {
                    MessageBox.Show("Knight played! Move the robber to another tile before continuing.");
                }
                else
                {
                    MessageBox.Show(selectedCard.Name + " Played");
                }
                if (selectedCard.Name == "Year of Plenty")
                {
                    while (gameManager.FreeResourcesRemaining > 0)
                    {
                        string rescourse = SelectResource();
                        if (rescourse != "")
                        {
                            gameManager.ClaimFreeResources(currentPlayer, rescourse);
                        }
                    }

                }
                if (selectedCard.Name == "Monopoly")
                {
                    while (gameManager.WaitingForMonopoly == true)
                    {
                        string resource = SelectResource();
                        if (resource != "")
                        {
                            gameManager.ClaimMonopoly(currentPlayer, resource);
                        }
                    }
                }
                RefreshDevelopmentCards();
                if (gameManager.CheckWin(currentPlayer) == true)
                {
                    MessageBox.Show (currentPlayer.Username + "Wins!");
                }
                this.Invalidate();
            }
            else
            {
                MessageBox.Show ("Unable to play Development Card");
            }
        }
        private void DevelopmentCardList_DrawItem( object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }
            e.DrawBackground();
            DevelopmentCard card = (DevelopmentCard)DevelopmentCardList.Items[e.Index];
            Image cardImage = GetDevelopmentCardImage(card);
            e.Graphics.DrawImage(cardImage, e.Bounds.X + 5, e.Bounds.Y + 5, 60, 90);
            e.DrawFocusRectangle();
        }
        private Image GetDevelopmentCardImage(DevelopmentCard card)
        {
            if(card.Name == "Knight")
            {
                return KnightImage;
            }
            if (card.Name == "Monopoly")
            {
                return MonopolyImage;
            }
            if (card.Name == "Road Building")
            {
                return RoadBuildingImage;
            }
            if (card.Name == "Year of Plenty")
            {
                return YearOfPlentyImage;
            }
            if (card.Name == "Chapel")
            {
                return ChapelImage;
            }
            if(card.Name == "Library")
            {
                return LibraryImage;
            }
            if(card.Name == "Market")
            {
                return MarketImage;
            }
            if(card.Name == "Palace")
            {
                return GreatHallImage;
            }
            if(card.Name == "University")
            {
                return UniImage;
            }
            if(card.Name == "DevCardShield")
            {
                return DevCardShieldImage;
            }
            return DevCardShieldImage;
        }
        private void RefreshDevelopmentCards()
        {
            Player currentPlayer = gameManager.Players[gameManager.CurrentPlayerIndex];
            DevelopmentCardList.Items.Clear();
            foreach (DevelopmentCard card in currentPlayer.DevelopmentCards)
            {
                DevelopmentCardList.Items.Add (card);
            }
        }
        private void BuyDevelopmentCardButton_Click(object? sender, EventArgs e)
        {
            Player currentPlayer = gameManager.Players[gameManager.CurrentPlayerIndex];
            if (gameManager.BuyDevelopmentCard(currentPlayer) == true)
            {
                MessageBox.Show ("Development Card Purchased");
                RefreshDevelopmentCards();
                if (gameManager.CheckWin(currentPlayer) == true)
                {
                    MessageBox.Show (currentPlayer.Username + "Wins!");
                }
                this.Invalidate();
            }
            else
            {
                MessageBox.Show ("Unable to Purchase Development Card");
            }
        }
        private void ResetButton_Click(object? sender, EventArgs e)
        {
            foreach (BuildingPoint point in gameManager.Board.BuildingPoints)
            {
                point.Owner = null;
                point.BuildingType = "None";
            }
            foreach (Edge edge in gameManager.Board.Edges)
            {
                edge.RoadOwner = null;
            }

            gameManager.CurrentPlayerIndex = 0;
            gameManager.SetupPlacementNumber = 0;
            gameManager.WaitingForRoad = false;
            gameManager.LastPlacedSettlement = null;
            gameManager.HasRolledDice = false;
            gameManager.WaitingForTheif = false;
            gameManager.Theif = new Theif (gameManager.Board);
            gameManager.GameOver = false;

            gameManager.DevelopmentDeck = new DevelopmentCardDeck();
            gameManager.HasPlayedDevelopmentCard = false;
            gameManager.FreeRoadsRemaining = 0;
            gameManager.FreeResourcesRemaining = 0;
            gameManager.WaitingForMonopoly = false;
            gameManager.LargestArmyPlayerIndex = -1;
            gameManager.KnightsPlayed = new int[gameManager.Players.Count];

            foreach (Player player in gameManager.Players)
            {
            player.Brick = 0;
            player.Wood = 0;
            player.Sheep = 0;
            player.Wheat = 0;
            player.Ore = 0;
            player.TotalVictoryPoints = 0;
            player.DevelopmentCards.Clear();
            }
            
            if (gameManager.GameMode == "Catan")
            {
                gameManager.GamePhase = "Setup";
            }
            else
            {
                gameManager.GamePhase = "Normal";
            }
            hoveredEdge = null;
            hoveredPoint = null;
            RefreshDevelopmentCards();
            this.Invalidate();
        }

        
        
        private void NextTurnButton_Click(object? sender, EventArgs e)
        {
            /*if (gameManager.Dice.DiceHold() = true)
            {

            }*/
            gameManager.NextTurn();
            RefreshDevelopmentCards();
            hoveredEdge = null;
            hoveredPoint = null;
            this.Invalidate();
        }

        private void MenuButton_Click(object? sender, EventArgs e)
        {

        }

        private void Form1_MouseMove(object? sender, MouseEventArgs e)
        {
            BuildingPoint? newHoveredPoint = null;
            Edge? newHoveredEdge = null;

            foreach (BuildingPoint point in gameManager.Board.BuildingPoints)
            {
                int dx = e.X - point.Position.X;
                int dy = e.Y - point.Position.Y;
                if (dx * dx + dy * dy <= 15 * 15)
                {
                    newHoveredPoint = point;
                    break;
                }
            }

            if (newHoveredPoint == null)
            {
                double closestDistance = 8;
                foreach (Edge edge in gameManager.Board.Edges)
                {
                    Point a = edge.Point1.Position;
                    Point b = edge.Point2.Position;  

                    double dx = b.X - a.X;
                    double dy = b.Y - a.Y;

                    double lengthSquared = dx * dx + dy * dy;

                    if (lengthSquared == 0)
                    {
                        continue;
                    }
                    double t = ((e.X - a.X) * dx + (e.Y - a.Y) * dy) / lengthSquared;
                    t = Math.Max(0, Math.Min(1, t));
                    double closestX = a.X + t * dx;
                    double closestY = a.Y + t * dy;
                    double distanceX = e.X - closestX;
                    double distanceY = e.Y - closestY;

                    double distance = Math.Sqrt(distanceX * distanceX + distanceY * distanceY);

                    if (distance <= closestDistance)
                    {
                        closestDistance = distance;
                        newHoveredEdge = edge;
                    }
                }
            }
            if (hoveredPoint != newHoveredPoint || hoveredEdge != newHoveredEdge)
            {
                hoveredPoint = newHoveredPoint;
                hoveredEdge = newHoveredEdge;

                this.Invalidate();
            }
        }


        private void Form1_Click(object? sender, EventArgs e)
        {
            MouseEventArgs mouse = (MouseEventArgs)e;
            if (gameManager.GameOver == true)
            {
                return;
            }
            
            if (gameManager.WaitingForTheif == true)
            {
                foreach (Tile tile in gameManager.Board.Tiles)
                {
                    int distanceX = mouse.X - (tile.Center.X + 61);
                    int distanceY = mouse.Y - (tile.Center.Y - 29);
            
                    if (distanceX * distanceX + distanceY * distanceY <= 2500)
                    {
                        if (gameManager.Theif.MoveTheif(tile) == true)
                        {
                            MessageBox.Show("The robber has been moved!");
                            this.Invalidate();
                        
                            Player currentPlayer = gameManager.Players[gameManager.CurrentPlayerIndex];
                            List<Player> possibleVictims = new List<Player>();
                        
                            foreach (BuildingPoint point in tile.Corners)
                            {
                                if (point.Owner != null && point.Owner != currentPlayer)
                                {
                                    if (possibleVictims.Contains(point.Owner) == false)
                                    {
                                        possibleVictims.Add(point.Owner);
                                    }
                                }
                            }
                        
                            List<Player> playersWithResources = new List<Player>();
                        
                            foreach (Player victim in possibleVictims)
                            {
                                int totalResources = victim.Brick + victim.Wood + victim.Sheep
                                                   + victim.Wheat + victim.Ore;
                        
                                if (totalResources > 0)
                                {
                                    playersWithResources.Add(victim);
                                }
                            }
                            if (playersWithResources.Count == 0)
                            {
                                MessageBox.Show("There are no players to steal from.");
                                gameManager.FinishTheif();
                            }
                            else
                            {
                                using RobberSelectionForm selectionForm = new RobberSelectionForm(playersWithResources);
                                selectionForm.ShowDialog(this);
                            
                                Player victim = selectionForm.SelectedVictim;
                            
                                if (victim != null)
                                {
                                    int victimCardsBefore = victim.GetTotalResources();
                                    int currentPlayerCardsBefore = currentPlayer.GetTotalResources();
                            
                                    string stolenResource = gameManager.Theif.StealResource(victim, currentPlayer);
                            
                                    MessageBox.Show ("You stole " + stolenResource + " from " + victim.Username + "!"+ "\n\n" + victim.Username + ": " + victimCardsBefore + " → " + victim.GetTotalResources() + " cards" + "\n" + currentPlayer.Username + ": " + currentPlayerCardsBefore + " → " + currentPlayer.GetTotalResources() + " cards","Resource Stolen!");
                                    gameManager.FinishTheif();
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show ("Choose a different tile");
                        }
                        return;
                    }
                }
            
                return;
            }
            int i = 0;
            while (i < gameManager.Board.BuildingPoints.Count)
            {
                BuildingPoint point = gameManager.Board.BuildingPoints[i];
                Point p = point.Position;
                int radius = 15;

                if (mouse.X >= p.X - radius && mouse.X <= p.X + radius && mouse.Y >= p.Y - radius && mouse.Y <= p.Y + radius)
                {
                    Player currentPlayer = gameManager.Players[gameManager.CurrentPlayerIndex];
                    bool placed = false;
                    if (gameManager.GameMode == "Catan" && gameManager.GamePhase == "Setup")
                    {
                        placed = gameManager.PlaceSetupSettlement (currentPlayer, point);
                    }
                    else
                    {
                        if(gameManager.GameMode == "Catan" && gameManager.GamePhase == "Normal" && gameManager.HasRolledDice == false)
                        {
                            MessageBox.Show ("You must roll the dice before building");
                            return;
                        }
                        else
                        {
                            if (point.Owner == currentPlayer && point.BuildingType == "Settlement")
                            {
                                placed = gameManager.UpgradeCity (currentPlayer, point);
                            }
                            else if (point.Owner == null)
                            {
                                placed = gameManager.PlaceSettlement (currentPlayer, point);
                            }
                        }
                    }

                    if (placed == true)
                    {
                        this.Invalidate();
                        if (gameManager.GamePhase == "Normal" && gameManager.CheckWin (currentPlayer) == true)
                        {
                            MessageBox.Show (currentPlayer.Username + " has won the game with " + currentPlayer.TotalVictoryPoints + " Victory Points!", "Game Over!");
                        }
                    }
                    break;
                }
                i++;
            }


            bool clickedBuildingPoint = false;
            foreach (BuildingPoint point in gameManager.Board.BuildingPoints)
            {
                int dx = mouse.X - point.Position.X;
                int dy = mouse.Y - point.Position.Y;

                if (dx * dx + dy * dy <= 15 * 15)
                {
                    clickedBuildingPoint = true;
                    break;
                }
            }
            if (clickedBuildingPoint == false)
            {
                Edge? closestEdge = null;
                double closestDistance = 8;
                foreach (Edge edge in gameManager.Board.Edges)
                {
                    Point a = edge.Point1.Position;
                    Point b = edge.Point2.Position;

                    double dx = b.X - a.X;
                    double dy = b.Y - a.Y;

                    double lengthSquared = dx * dx + dy * dy;

                    if (lengthSquared == 0)
                    {
                        continue;
                    }

                    double t = ((mouse.X - a.X) * dx + (mouse.Y - a.Y) * dy) / lengthSquared;
                    t = Math.Max(0, Math.Min(1, t));

                    double closestX = a.X + t * dx;
                    double closestY = a.Y + t * dy;

                    double distanceX = mouse.X - closestX;
                    double distanceY = mouse.Y - closestY;

                    double distance = Math.Sqrt(distanceX * distanceX + distanceY * distanceY);

                    if (distance <= closestDistance)
                    {
                        closestDistance = distance;
                        closestEdge = edge;
                    }
                }

                if (closestEdge != null)
                {
                    Player currentPlayer = gameManager.Players[gameManager.CurrentPlayerIndex];
                    bool placed = false;
                    
                    if (gameManager.GameMode == "Catan" && gameManager.GamePhase == "Setup")
                    {
                        placed = gameManager.PlaceSetupRoad(currentPlayer, closestEdge);
                    }
                    else
                    {
                        if (gameManager.GameMode == "Catan" && gameManager.GamePhase == "Normal" && gameManager.HasRolledDice == false)
                        {
                            MessageBox.Show("You must roll the dice before building.");
                        }
                        else
                        {
                            placed = gameManager.BuildRoad(currentPlayer, closestEdge);
                        }
                    }
                    if (placed == true)
                    {
                        this.Invalidate();
                    }
                }
            }
            //Menu click 
            if (mouse.X >= 10 && mouse.X <= 85 && mouse.Y >= 10 && mouse.Y <= 85)
            {
                CountSystem += 1;

                if (CountSystem == 1)
                {
                    MenuCheck = true;
                    this.Invalidate();

                }
                if (CountSystem == 2)
                {
                    MenuCheck = false;
                    this.Invalidate();
                    CountSystem = 0;
                }

            }

            //Dice click
            if (mouse.X >= 1800 && mouse.X <= 1900 && mouse.Y >= 800 && mouse.Y <= 900)
            {
                if(gameManager.GameMode == "Catan" && gameManager.GamePhase == "Setup")
                {
                    MessageBox.Show("Finish placing your settlements and roads first");
                    return;
                }
                if(gameManager.HasRolledDice == true)
                {
                    MessageBox.Show("You have already rolled  this turn");
                    return;
                }
                Dicecheck = true;
                if (gameManager.Dice == null)
                {
                    MessageBox.Show("ERROR : Dice object is NULL!");
                }
                else
                {
                    gameManager.Dice.roll();
                    gameManager.HasRolledDice = true;
                    gameManager.CheckTheif();
                    if(gameManager.Dice.total == 7)
                    {
                        MessageBox.Show("You just rolled a 7! Players with more than 7 cards must discard half!");
                        foreach(Player player in gameManager.Players)
                        {
                            if (gameManager.Theif.GetDiscardedAmount(player) > 0)
                            {
                                using ResourceDiscardForm discardForm = new ResourceDiscardForm(player, gameManager.Theif);
                                discardForm.ShowDialog(this);
                            }
                        }
                        MessageBox.Show("All discarding is complete! Move the Robber!");
                    }
                    else
                    {
                        GiveResources();
                    }
                }
                
                this.Invalidate();
            }



            if (mouse.X >= 870 && mouse.X <= 970 && mouse.Y >= 10 && mouse.Y <= 110)
            {
                 startbutton = true;
            }

            this.Invalidate();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;


            updateTimer = new System.Windows.Forms.Timer();
            updateTimer.Interval = 40;
            updateTimer.Tick += UpdateTimer_Tick;
            updateTimer.Start();
        }

        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            if (hexesToDraw < maxHexes)
            {
                hexesToDraw++;
                this.Invalidate();
            }
            else
            {
                updateTimer.Stop();
            }
        }
        // Change the form1_paint method signature to match PaintEventHandler
        private void form1_paint(object sender, PaintEventArgs e)
        {
            // Use the existing 'utils' field as the drawingUtils argument
            Graphics g = e.Graphics;
            this.Text = $"Catan | GameOver: {gameManager.GameOver} | Robber: {gameManager.WaitingForTheif} | Rolled: {gameManager.HasRolledDice} | Phase: {gameManager.GamePhase} | Free Resources: {gameManager.FreeResourcesRemaining} | Monopoly: {gameManager.WaitingForMonopoly}";
            //Background:
            using Brush bushSea = new SolidBrush(Color.CadetBlue);
            using Brush brushBoard = new SolidBrush(Color.BurlyWood);
            using Brush brushWhite = new SolidBrush(Color.White);
            
            g.FillRectangle(brushWhite, 0, 0, 3000, 3000);
            g.FillRectangle(brushBoard, 400, 90, 1050, 730);
            g.FillRectangle(bushSea, 415, 105, 1020, 700);

            for (int i = 0; i < gameManager.Players.Count; i++)
            {
                int Panelx = 1500;
                int Panely = 100 + (i * 150);
                int panelWidth = 350;
                int PanelHight = 135;

                using Brush Parchment = new SolidBrush(Color.Bisque);
                using Brush PlayerBrush = new SolidBrush(gameManager.Players[i].PlayerColour);
                using Font PlayerFont = new Font("Georgia", 15, FontStyle.Bold);

                Color BorderColour = Color.SaddleBrown;
                int BorderWidth = 3;

                if (i == gameManager.CurrentPlayerIndex)
                {
                    BorderColour = Color.Goldenrod;
                    BorderWidth = 3;
                }

                using Pen Border = new Pen(BorderColour, BorderWidth);

                g.FillRectangle(Parchment, Panelx, Panely, panelWidth, PanelHight);
                g.DrawRectangle(Border, Panelx, Panely, panelWidth, PanelHight);

                g.FillRectangle(PlayerBrush, Panelx + 12, Panely + 12, 20, 60);

                g.DrawString(gameManager.Players[i].Username, PlayerFont, Brushes.SaddleBrown, Panelx + 45, Panely + 24);
                g.DrawString("VP: " + gameManager.Players[i].TotalVictoryPoints, PlayerFont, Brushes.SaddleBrown, Panelx + 245, Panely + 24);

                if (i != gameManager.CurrentPlayerIndex)
                {
                    g.DrawString("Resource cards: " + gameManager.Players[i].GetTotalResources(),
                        PlayerFont, Brushes.SaddleBrown, Panelx + 15, Panely + 80);
                
                    continue;
                }
                int CardY = Panely + 65;
                int CardWidth = 40;
                int CardHeight = 48;
                int CardGap = 23;

                g.DrawImage(BrickImage, Panelx + 15, CardY, CardWidth, CardHeight);
                g.DrawImage(WoodImage, Panelx + 15 + (CardWidth + CardGap), CardY, CardWidth, CardHeight);
                g.DrawImage(WheatImage, Panelx + 15 + (CardWidth + CardGap) * 2, CardY, CardWidth, CardHeight);
                g.DrawImage(OreImage, Panelx + 15 + (CardWidth + CardGap) * 3, CardY, CardWidth, CardHeight);
                g.DrawImage(SheepImage, Panelx + 15 + (CardWidth + CardGap) * 4, CardY, CardWidth, CardHeight);

                using Font ResourceFont = new Font("Georgia", 11, FontStyle.Bold);

                g.DrawString(gameManager.Players[i].Brick.ToString(), ResourceFont, Brushes.SaddleBrown, Panelx + 55, CardY + 15);
                g.DrawString(gameManager.Players[i].Wood.ToString(), ResourceFont, Brushes.SaddleBrown, Panelx + 55 + (CardWidth + CardGap), CardY + 15);
                g.DrawString(gameManager.Players[i].Wheat.ToString(), ResourceFont, Brushes.SaddleBrown, Panelx + 55 + (CardWidth + CardGap) * 2, CardY + 15);
                g.DrawString(gameManager.Players[i].Ore.ToString(), ResourceFont, Brushes.SaddleBrown, Panelx + 55 + (CardWidth + CardGap) * 3, CardY + 15);
                g.DrawString(gameManager.Players[i].Sheep.ToString(), ResourceFont, Brushes.SaddleBrown, Panelx + 55 + (CardWidth + CardGap) * 4, CardY + 15);
            }
            if (gameManager.Board == null) return;

            for (int i = 0; i < hexesToDraw; i++)
            {
                gameManager.Board.Tiles[i].Paint(e,utils: utils);
            }

            if (gameManager.Theif.CurrentTile != null)
            {
                Tile robberTile = gameManager.Theif.CurrentTile;

                int x = robberTile.Center.X + 61;
                int y = robberTile.Center.Y - 29;

                using Brush robberBrush = new SolidBrush(Color.Black);
                using Pen robberBorder = new Pen(Color.White, 2);

                g.FillEllipse(robberBrush, x - 12, y - 12, 24, 24);
                g.DrawEllipse(robberBorder, x - 12, y - 12, 24, 24);
            }
            
            foreach(Edge edge in gameManager.Board.Edges)
            {
                if(edge.RoadOwner != null)
                { 
                    using Pen roadPen = new Pen(edge.RoadOwner.PlayerColour, 7);
                    g.DrawLine( roadPen, edge.Point1.Position, edge.Point2.Position);
                }
            }
            if(hoveredEdge != null && hoveredPoint == null)
            {
                Player currentPlayer = gameManager.Players[gameManager.CurrentPlayerIndex];
                bool canPlaceRoad = false;
                if(gameManager.GameMode == "Catan" && gameManager.GamePhase == "Setup")
                    {
                        canPlaceRoad = gameManager.CanPlaceSetupRoad(currentPlayer, hoveredEdge);
                    }
                else
                {
                    canPlaceRoad = gameManager.CanPlaceRoad(currentPlayer, hoveredEdge);
                }
                if (canPlaceRoad == true)
                {
                    Color playerColour = currentPlayer.PlayerColour;
                    Color ghostColour = Color.FromArgb(110, playerColour.R, playerColour.G, playerColour.B);
                    using Pen ghostPen = new Pen(ghostColour, 7);
                    g.DrawLine(ghostPen, hoveredEdge.Point1.Position, hoveredEdge.Point2.Position);
                }
            }

            
            foreach (BuildingPoint point in gameManager.Board.BuildingPoints)
            {
                if (point.Owner != null && point.BuildingType == "Settlement")
                {
                    int x = point.Position.X;
                    int y = point.Position.Y;
            
                    Color playerColour = point.Owner.PlayerColour;
            
                    using Brush settlementBrush = new SolidBrush(playerColour);
                    using Pen settlementBorder = new Pen(Color.Black, 2);
            
                    Point[] houseShape =
                    {
                        new Point(x - 9, y - 2),
                        new Point(x, y - 11),
                        new Point(x + 9, y - 2),
                        new Point(x + 9, y + 9),
                        new Point(x - 9, y + 9)
                    };
            
                    g.FillPolygon(settlementBrush, houseShape);
                    g.DrawPolygon(settlementBorder, houseShape);
                }
            }

            foreach(BuildingPoint point in gameManager.Board.BuildingPoints)
            {
                if(point.Owner != null && point.BuildingType == "City")
                {
                    int x = point.Position.X;
                    int y = point.Position.Y;

                    using Brush cityBrush = new SolidBrush(point.Owner.PlayerColour);
                    using Pen cityBorder = new Pen(Color.Black, 2);

                    g.FillRectangle(cityBrush, x-12, y-10, 24, 20);
                    g.DrawRectangle(cityBorder, x-12, y-10, 24,20);

                    g.FillRectangle(cityBrush, x-6, y-17, 12, 7);
                    g.DrawRectangle(cityBorder, x-6, y-17, 12, 7);
                }
            }

            if(hoveredPoint != null)
            {
                Player currentPlayer = gameManager.Players[gameManager.CurrentPlayerIndex];
                int x = hoveredPoint.Position.X;
                int y = hoveredPoint.Position.Y;

                Color playerColour = currentPlayer.PlayerColour;
                Color ghostColour = Color.FromArgb(110, playerColour.R, playerColour.G, playerColour.B);
                using Brush ghostBrush = new SolidBrush(ghostColour);
                using Pen ghostBorder = new Pen(ghostColour, 2);

                bool canPlaceSettlement = false;
                if(gameManager.GameMode == "Catan" && gameManager.GamePhase == "Setup")
                {
                    canPlaceSettlement = gameManager.CanPlaceSetupSettlement(currentPlayer, hoveredPoint);
                }
                else
                {
                    canPlaceSettlement = gameManager.CanPlaceSettlement(hoveredPoint);
                    bool ConnectedRoad = false;
                    foreach ( Edge edge in hoveredPoint.Edges)
                    {
                        if  (edge.RoadOwner == currentPlayer)
                        {
                            ConnectedRoad = true;
                        }
                    }
                    if (ConnectedRoad == false)
                    {
                        canPlaceSettlement = false;
                    }
                }
                if (hoveredPoint.Owner == null && canPlaceSettlement == true)
                {
                    Point[] houseShape =
                    {
                        new Point(x-9, y-2),
                        new Point(x,y-11),
                        new Point(x+9,y-2),
                        new Point(x+9,y+9),
                        new Point(x-9,y+9)
                    };

                    g.FillPolygon(ghostBrush, houseShape);
                    g.DrawPolygon(ghostBorder, houseShape);
                }
                else if (hoveredPoint.Owner == currentPlayer && hoveredPoint.BuildingType == "Settlement" && gameManager.GamePhase == "Normal")
                {
                    g.FillRectangle(ghostBrush, x - 12, y - 10, 24, 20);
                    g.DrawRectangle(ghostBorder, x - 12, y - 10, 24, 20);
                    g.FillRectangle(ghostBrush, x - 6, y - 17, 12, 7);
                    g.DrawRectangle(ghostBorder, x - 6, y - 17, 12, 7);
                }
            }
            // Drawing Denied Placements across the map.

            foreach(BuildingPoint point in gameManager.Board.BuildingPoints)
            {
                if(point.Owner == null && point.BuildingType == "None")
                {
                    bool blocked = false;
                    foreach(Edge edge in point.Edges)
                    {
                        BuildingPoint neighbour = null;
                        if(edge.Point1 == point)
                        {
                            neighbour = edge.Point2;
                        }
                        if(edge.Point2 == point)
                        {
                            neighbour = edge.Point1;
                        }
                        if (neighbour != null)
                        {
                            if(neighbour.Owner != null && (neighbour.BuildingType == "Settlement" || neighbour.BuildingType == "City"))
                            {
                                blocked = true;
                                break;
                            }
                        }
                    }
                    if(blocked == true)
                    { 
                        int x = point.Position.X;
                        int y = point.Position.Y;
                        using Pen redPen = new Pen(Color.Red, 3);

                        g.DrawLine(redPen, x-7, y-7, x+7, y+7);
                        g.DrawLine(redPen, x+7, y-7, x-7, y+7);
                    }
                }
            }

            
            //Menu 
            
            if (MenuCheck == true)
            {
                Menu.DrawMenu(g);
                Menu.DrawReferenceBox(g);
                Menu.DrawIndexBox(g);
            }
            //Dice

            //gameManager.Dice.StartButton(sender, e);
            gameManager.Dice.YourTurn(sender, e);

            if (maxHexes == hexesToDraw)
            {
                //gameManager.Dice.StartButton(sender, e);
                gameManager.Dice.DiceFace(sender, e);
                gameManager.Dice.ActualDiceResult(sender, e);
            }

            if (Dicecheck == true && MenuCheck == false)
            {
                checkrolling = true;
                gameManager.Dice.MidRoll(sender, e);
                //Dice.roll();
                gameManager.Dice.DiceFace(sender, e);
                for (int i = 0; i < 3; i++)
                {
                    gameManager.Dice.ActualDiceResult(sender, e);
                }
                Dicecheck = false;
                checkrolling = false;
                
            }
        }
        private void GiveResources()
        {
            foreach(Tile tile in gameManager.Board.Tiles)
            {
                if(gameManager.Theif.IsTileBlocked(tile) == true)
                {
                    continue;
                }
                if(tile.Probability == gameManager.Dice.total.ToString())
                {
                    foreach(BuildingPoint point in tile.Corners)
                    {
                        if(point.Owner != null)
                        {
                            int amount = 0;
            
                            if(point.BuildingType == "Settlement")
                            {
                                amount = 1;
                            }
                            else if(point.BuildingType == "City")
                            {
                                amount = 2;
                            }
            
                            if(amount > 0)
                            {
                                string resource = "";
                                if(tile.Type == "wheat")
                                {
                                    resource = "Wheat";
                                }
                                if(tile.Type == "rock")
                                {
                                    resource = "Ore";
                                }
                                if(tile.Type == "brick")
                                {
                                    resource = "Brick";
                                }
                                if(tile.Type == "sheep")
                                {
                                    resource = "Sheep";
                                }
                                if(tile.Type == "tree")
                                {
                                    resource = "Wood";
                                }
                                if(resource != "")
                                {
                                    point.Owner.AddResource(resource, amount);
                                    MessageBox.Show(point.Owner.Username + " receives " + amount + " " + resource);
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
