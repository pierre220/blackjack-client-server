using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Schema;

namespace Assignment7  
{
    public partial class Form1 : Form
    {
        private delegate void clDelegate(object temp);
        private Thread TalkThread = null;
        NetworkStream clientStream = null;
        private static BinaryFormatter formatter = new BinaryFormatter();
        private PictureBox[][] playerCardBoxes;
        private PictureBox[] playerCardBox; // for the seprate array method
        private PictureBox[] dealerCardBoxes;
        int height = 200; // seperate array method
        private int plyCardCount;
        private int dlrCardCount;
        private Label label;
        private Card[] deck;
        private Card[][] playerHands;
        private Card[] dealerHand;
        private Random random;
        private int currentDeckIndex;
        private static string cardDeckPath = "Card_Deck";
        private const int NUM_PLAYERS = 5;
        private const int MAX_CARDS = 5;
        private const int CARD_WIDTH = 71;  // Standard playing card width
        private const int CARD_HEIGHT = 96; // Standard playing card height
        private const int CARD_SPACING = 10; // Space between cards
        public Form1()
        {
            InitializeComponent();
            StartGame();
            
           
        }

       private void StartGame()
        {
            panel2.Hide();
            currentDeckIndex = 0;
            plyCardCount = 0;
            dlrCardCount = 0;
            deck = Card.CreateStandardDeck();
            random = new Random();
            ShuffleCards();
            DealersCardBoxes();
            DealersHands();
            PlayersHands();

            PlayersCardBoxes();

            for (int player = 0; player < 1; player++)
            {
                for (int card = 0; card < 2; card++)
                {
                    DealCardToPlayer(player);
                }
            }

            for (int card = 0; card < 2; card++)
            {
                DealCardToDealer();
                plyCardCount++;
            }

        }

        private void AceCard()
        {
            int TempVal;
            for (int playerindex = 0; playerindex < 1; playerindex++) // assuming just one player
            {
                for (int card = 0; card < plyCardCount; card++)   // assuming two cards per player
                {

                    TempVal = playerHands[playerindex][card].CardVal;

                    if (TempVal == 10)
                    {
                        panel2.Show();
                    }

                }

            }
        }
        
        private void CheckGameState()
        {

            int total = 0;

            for (int playerindex = 0; playerindex < 1; playerindex++) // assuming just one player
            {
                for (int card = 0; card < plyCardCount; card++)   // assuming two cards per player
                {
                   
                   total += playerHands[playerindex][card].CardVal;
                    
                }
                
            }

            MessageBox.Show("Total: " + total);


            if (total > 21) 
            {
                MessageBox.Show("You Busted");
            }
            else if (total == 21)
            {
                MessageBox.Show("You won the round");
            }

        }

        private void DealersTurn()
        {
            int total = 0;


            for (int card = 0; card < dlrCardCount; card++)   // assuming two cards per player
            {
              
                    total += dealerHand[card].CardVal;
            }
            

            MessageBox.Show("Total: " + total);

            if (total <= 16) // dealerHit
            {
                DealCardToDealer();
            }
            else if (total > 16 && total < 21)
            {
                MessageBox.Show("DealerStand");
            }
        }

        private void ShuffleCards()
        {
            deck = deck.OrderBy(card => random.Next()).ToArray();
        }

        private void DealCardToDealer()
        {
            if (currentDeckIndex >= deck.Length)
            {
                throw new Exception("Deck is empty");
            }

            // Find first empty slot in dealer's hand
            for (int i = 0; i < dealerHand.Length; i++)
            {
                if (dealerHand[i] == null)
                {
                    // Get card from deck
                    Card card = deck[currentDeckIndex];
                   

                    // Add card to dealer's hand
                    dealerHand[i] = card;

                    dealerCardBoxes[i].Image = deck[currentDeckIndex].CardImage;

                    // Mark card as out of deck
                    card.InDeck = false;
                    currentDeckIndex++;
                    dlrCardCount++;

                    return;
                }
            }

            throw new Exception("Dealer's hand is full");
        }

        // Deal a card to a specific player
        private void DealCardToPlayer(int playerIndex)
        {
            if (playerIndex < 0 || playerIndex >= NUM_PLAYERS)
            {
                throw new Exception("Invalid player index");
            }

            if (currentDeckIndex >= deck.Length)
            {
                throw new Exception("Deck is empty");
            }

            // Find first empty slot in player's hand
            for (int i = 0; i < playerHands[playerIndex].Length; i++)
            {
                if (playerHands[playerIndex][i] == null)
                {
                    // Get card from deck
                    Card card = deck[currentDeckIndex];
                  

                    // Add card to player's hand
                    playerHands[playerIndex][i] = card;
                    playerCardBoxes[playerIndex][i].Image = deck[currentDeckIndex].CardImage;

                   

                    // Mark card as out of deck
                    card.InDeck = false;
                    currentDeckIndex++;
                    return;
                }
            }

            throw new Exception("Player's hand is full");
        }


        private void DealersCardBoxes()
        {
            // Initialize dealer's card boxes
            dealerCardBoxes = new PictureBox[MAX_CARDS];
            label = new Label();
            this.label.AutoSize = true;
            this.label.Location = new System.Drawing.Point(50, 23);
            this.label.Name = "label1";
            this.label.Size = new System.Drawing.Size(75, 20);
            this.label.TabIndex = 0;
            this.label.Text = "DEALER";
            Controls.Add(label);


            for (int i = 0; i < MAX_CARDS; i++)
            {
                dealerCardBoxes[i] = new PictureBox
                {
                    Size = new Size(CARD_WIDTH, CARD_HEIGHT),
                    Location = new Point(50 + (i * (CARD_WIDTH + CARD_SPACING)), 50),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BorderStyle = BorderStyle.FixedSingle
                };
                this.Controls.Add(dealerCardBoxes[i]);
            }

        }

        private void PlayersCardBoxes()
        {
            playerCardBoxes = new PictureBox[NUM_PLAYERS][];
            label = new Label();
            this.label.AutoSize = true;
            this.label.Location = new System.Drawing.Point(50, 180);
            this.label.Name = "label2";
            this.label.Size = new System.Drawing.Size(73, 20);
            this.label.TabIndex = 1;
            this.label.Text = "PLAYERS";

            Controls.Add(label);
            for (int player = 0; player < NUM_PLAYERS; player++)
            {
                playerCardBoxes[player] = new PictureBox[MAX_CARDS];
                for (int card = 0; card < MAX_CARDS; card++)
                {
                    playerCardBoxes[player][card] = new PictureBox
                    {
                        Size = new Size(CARD_WIDTH, CARD_HEIGHT),
                        Location = new Point(50 + (card * (CARD_WIDTH + CARD_SPACING)),
                                           200 + (player * (CARD_HEIGHT + CARD_SPACING * 2))),
                        SizeMode = PictureBoxSizeMode.StretchImage,
                        BorderStyle = BorderStyle.FixedSingle
                    };
                    this.Controls.Add(playerCardBoxes[player][card]);
                
                }
            }
        }



        private void PlayersHands()
        {

            playerHands = new Card[NUM_PLAYERS][];
            for (int i = 0; i < NUM_PLAYERS; i++)
            {
                playerHands[i] = new Card[5]; // Max 5 cards per player
            }



        }

        private void DealersHands()
        {

            dealerHand = new Card[5]; // Max 5 cards for dealer

        }

        private void Hit_Click(object sender, EventArgs e)
        {

            try
            {
                if (clientStream != null && clientStream.CanWrite)
                {
                    Packet.HitRequest h = new Packet.HitRequest();
                    h.hitRequest = "RequestingToHit";
                    formatter.Serialize(clientStream, h); //send data
                }
            }
            catch (System.IO.IOException)
            {

            }


        }

        private void HitRequest()
        {

            for (int player = 0; player < 1; player++)
            {
                for (int card = 0; card < 1; card++)
                {
                    DealCardToPlayer(player);
                    plyCardCount++;
                }
            }
        }

        private void SplitHands_Click(object sender, EventArgs e)
        {
            CheckGameState();
        }

        private void DoubleDown_Click(object sender, EventArgs e)
        {
        

        }

        private void Stand_Click(object sender, EventArgs e)
        {
            DealersTurn();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (textBox1.Text == "1" || textBox1.Text == "11")
                    playerHands[0][0].CardVal = int.Parse(textBox1.Text);
                else
                {
                    MessageBox.Show("Enter 1 or 11");
                    textBox1.Clear();
                }
            }
           
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (TalkThread == null || !TalkThread.IsAlive)
            {
                TcpClient client = new TcpClient();
                try
                {
                    client.Connect(txtIPAddress.Text, 3005);
                    clientStream = client.GetStream();

                    TalkThread = new Thread(new ThreadStart(TalkProcedure));
                    TalkThread.Start();
                }
                catch (SocketException)
                {
                    MessageBox.Show("Cannot connect to server");
                }

            }
        }

        public void TalkProcedure()
        {
            object temp;
            try
            {
                while (true)
                {
                    MessageBox.Show("Waiting");
                    temp = formatter.Deserialize(clientStream); //blocking call

                    if (listBox1.InvokeRequired)
                    {
                        BeginInvoke(new clDelegate(SendToListbox), temp);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Lost Connection");
            }
        }

        private void SendToListbox(object obj)
        {
            if (obj is Packet.Message)
            {
                Packet.Message m = (Packet.Message)obj;
                listBox1.Items.Add(m.message);
            }
            else if (obj is Packet.Question)
            {
                Packet.Question q = (Packet.Question)obj;
                listBox1.Items.Add(q.Operand1.ToString() + q.Operator + q.Operand2.ToString());
            }
            else if (obj is Packet.HitRequest)
            {
                HitRequest();
            }
            else if (obj is string)
            {
                listBox1.Items.Add((string)obj);
            }
        }

        private void btnSendMessage_Click(object sender, EventArgs e)
        {
            try
            {
                if (clientStream != null && clientStream.CanWrite)
                {
                    Packet.Message m = new Packet.Message();
                    m.message = txtMessage.Text;
                    formatter.Serialize(clientStream, m); //send data
                }
            }
            catch (System.IO.IOException)
            {

            }
        }

        private void btnSendQuestion_Click(object sender, EventArgs e)
        {
            try
            {
                if (clientStream != null && clientStream.CanWrite)
                {
                    Packet.Question q = new Packet.Question();
                    q.Operator = "+";
                    q.Operand1 = 12;
                    q.Operand2 = 21;

                    formatter.Serialize(clientStream, q); //send data
                }
            }
            catch (System.IO.IOException)
            {

            }
        }

    }
}













//    playerCardBox = new PictureBox[MAX_CARDS];


//    for (int i = 0; i < MAX_CARDS; i++)
//    {
//        playerCardBox[i] = new PictureBox 
//        {
//            Size = new Size(CARD_WIDTH, CARD_HEIGHT),
//            Location = new Point(50 + (i * (CARD_WIDTH + CARD_SPACING)), height),
//            SizeMode = PictureBoxSizeMode.StretchImage,
//            BorderStyle = BorderStyle.FixedSingle
//        };
//        this.Controls.Add(playerCardBox[i]);

//    }
//    height += 100;