using System;
using System.Drawing;
using System.IO;

public class Card
{
    private bool inDeck;
    private Image cardImage;
    private int cardNum;
    private int cardVal;
    private static string cardDeckPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Card_Deck");

    // Constructor
    public Card(bool inDeck, Image cardImage, int cardNum, int cardVal) 
    {
        this.inDeck = inDeck;
        this.cardImage = cardImage;
        this.cardNum = cardNum;
        this.cardVal = cardVal; 

    }

    // Default constructor
    public Card()
    {
        this.inDeck = true;
        this.cardImage = null;
        this.cardNum = 0;
        this.cardVal = 0;
    }

    // Property for inDeck with getter and setter
    public bool InDeck
    {
        get { return inDeck; }
        set { inDeck = value; }
    }

    public int CardVal 
    {
        get { return cardVal; }
        set { cardVal = value; }
    }

    // Property for cardImage with getter and setter
    public Image CardImage
    {
        get { return cardImage; }
        set { cardImage = value; }
    }

    // Property for cardNum with getter and setter
    public int CardNum
    {
        get { return cardNum; }
        set { cardNum = value; }
    }

    // Load a card image by its number
    public static Image LoadCardImage(int cardNumber)
    {
       
            string imagePath = Path.Combine(cardDeckPath, $"card_{cardNumber}.png");
           
            
                return Image.FromFile(imagePath);
            
        
    }

    // Create a standard deck of 52 cards with actual images
    public static Card[] CreateStandardDeck()
    {
        Card[] deck = new Card[52];

        // Create 52 cards with sequential numbers and load their images
        for (int i = 0; i < 52; i++)
        {
            int cardNumber = i + 1;
            Image cardImage = LoadCardImage(cardNumber);
            int cardVal = CardValue(cardNumber); 
            deck[i] = new Card(true, cardImage, cardNumber, cardVal); 
        }

        return deck;
    }
       
    public static int CardValue(int CN)
    {

        if (CN == 1)
        {
            return 10;
        }
        else if (CN == 2)
        {
            return 10;
        }
        else if (CN == 3)
        {
            return 10;
        }
        else if (CN == 4)
        {
            return 10;
        }
        else if (CN == 5)
        {
            return 9;
        }
        else if (CN == 6)
        {
            return 8;
        }
        else if (CN == 7)
        {
            return 7;
        }
        else if (CN == 8)
        {
            return 6;
        }
        else if (CN == 9)
        {
            return 5;
        }
        else if (CN == 10)
        {
            return 4;
        }
        else if (CN == 11)
        {
            return 3;
        }
        else if (CN == 12)
        {
            return 2;
        }
        else if (CN == 13)
        {
            return 1;
        }
        else if (CN == 14)
        {
            return 10;
        }
        else if (CN == 15)
        {
            return 10;
        }
        else if (CN == 16)
        {
            return 10;
        }
        else if (CN == 17)
        {
            return 10;
        }
        else if (CN == 18)
        {
            return 9;
        }
        else if (CN == 19)
        {
            return 8;
        }
        else if (CN == 20)
        {
            return 7;
        }
        else if (CN == 21)
        {
            return 6;
        }
        else if (CN == 22)
        {
            return 5;
        }
        else if (CN == 23)
        {
            return 4;
        }
        else if (CN == 24)
        {
            return 3;
        }
        else if (CN == 25)
        {
            return 2;
        }
        else if (CN == 26)
        {
            return 1;
        }
        else if (CN == 27)
        {
            return 10;
        }
        else if (CN == 28)
        {
            return 10;
        }
        else if (CN == 29)
        {
            return 10;
        }
        else if (CN == 30)
        {
            return 10;
        }
        else if (CN == 31)
        {
            return 9;
        }
        else if (CN == 32)
        {
            return 8;
        }
        else if (CN == 33)
        {
            return 7;
        }
        else if (CN == 34)
        {
            return 6;
        }
        else if (CN == 35)
        {
            return 5;
        }
        else if (CN == 36)
        {
            return 4;
        }
        else if (CN == 37)
        {
            return 3;
        }
        else if (CN == 38)
        {
            return 2;
        }
        else if (CN == 39)
        {
            return 1;
        }
        else if (CN == 40)
        {
            return 10;
        }
        else if (CN == 41)
        {
            return 10;
        }
        else if (CN == 42)
        {
            return 10;
        }
        else if (CN == 43)
        {
            return 10;
        }
        else if (CN == 44)
        {
            return 9;
        }
        else if (CN == 45)
        {
            return 8;
        }
        else if (CN == 46)
        {
            return 7;
        }
        else if (CN == 47)
        {
            return 6;
        }
        else if (CN == 48)
        {
            return 5;
        }
        else if (CN == 49)
        {
            return 4;
        }
        else if (CN == 50)
        {
            return 3;
        }
        else if (CN == 51)
        {
            return 2;
        }
        else if (CN == 52)
        {
            return 1;
        }


        return 0;
    }

}
