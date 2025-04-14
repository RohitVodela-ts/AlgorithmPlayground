using static SpecialProjects.SingleteonDesignPattern;

Console.WriteLine("**** DECK OF CARDS ****");
CardDeck deck = new CardDeck();
Console.WriteLine(deck.ShowDeck());
Card drawnCard = deck.DrawCard();
Console.WriteLine("**** DRAWN CARD ****");
Console.WriteLine(drawnCard.ShowCard());


Console.WriteLine("**** SHUFFLED DECK ****");
deck.Shuffle();
Console.WriteLine(deck.ShowDeck());

Circle circle = new Circle();
circle.radius = 10;

Func<double, double> del = r => 2 * Math.PI * r;

// Calculate the circumference by passing the function to Calculate method
double circumference = circle.Calculate(del);

Console.WriteLine($"Circumference of the circle: {circumference}");

public enum Suite
{
    SPADE,
    HEART,
    CLUB,
    DIAMOND
}

public class Card
{
    public string rank; // faceValue
    public Suite suite;

    public Card(Suite suite, string rank)
    {
        this.rank = rank;
        this.suite = suite;
    }

    public string ShowCard()
    {
        return $"{rank} of {suite}";
    }
}

public class CardDeck
{
    private List<Card> cards;
    private static readonly string[] Ranks =
    {
        "A","2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K"
    };

    public CardDeck()
    {
        cards = new List<Card>();
        foreach (var suite in Enum.GetValues(typeof(Suite)).Cast<Suite>())
        {
            foreach (var rank in Ranks)
            {
                cards.Add(new Card(suite, rank));
            }
        }
    }

    public void Shuffle()
    {
        Random rng = new Random();
        cards = cards.OrderBy(c => rng.Next()).ToList();
    }

    public Card DrawCard()
    {
        if (cards.Count == 0)
            throw new InvalidOperationException("The deck is empty!");

        Card drawnCard = cards[0];
        cards.RemoveAt(0);
        return drawnCard;
    }

    public void ResetDeck()
    {
        cards.Clear();
        foreach (var suite in Enum.GetValues(typeof(Suite)).Cast<Suite>())
        {
            foreach (var rank in Ranks)
            {
                cards.Add(new Card(suite, rank));
            }
        }
    }

    public string ShowDeck()
    {
        string avlCards = string.Empty;
        foreach(var card in cards)
        {
            avlCards += $"{card.ShowCard()}{Environment.NewLine}";
        }
        return avlCards;
    }
}