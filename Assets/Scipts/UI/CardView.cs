using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardView : MonoBehaviour
{
    [Header("Main Objects")]
    public GameObject front;
    public GameObject back;

    [Header("UI References")]
    public Image suitTop;
    public Image suitCenter;
    public TextMeshProUGUI rankText;

    [Header("Suit Sprites")]
    public Sprite heartsSprite;
    public Sprite diamondsSprite;
    public Sprite clubsSprite;
    public Sprite spadesSprite;

    public void Setup(Card card, bool faceUp)
    {
        if (card == null)
            return;

        if (faceUp)
        {
            front.SetActive(true);
            back.SetActive(false);

            rankText.text = GetRankText(card.Rank);

            Sprite suitSprite = GetSuitSprite(card.Suit);
            suitTop.sprite = suitSprite;
            suitCenter.sprite = suitSprite;

            Color suitColor = GetSuitColor(card.Suit);
            rankText.color = suitColor;
        }
        else
        {
            front.SetActive(false);
            back.SetActive(true);
        }
    }

    private string GetRankText(Rank rank)
    {
        switch (rank)
        {
            case Rank.Ace: return "A";
            case Rank.King: return "K";
            case Rank.Queen: return "Q";
            case Rank.Jack: return "J";
            default: return ((int)rank).ToString();
        }
    }

    private Sprite GetSuitSprite(Suit suit)
    {
        switch (suit)
        {
            case Suit.Hearts: return heartsSprite;
            case Suit.Diamonds: return diamondsSprite;
            case Suit.Clubs: return clubsSprite;
            case Suit.Spades: return spadesSprite;
            default: return null;
        }
    }

    private Color GetSuitColor(Suit suit)
    {
        if (suit == Suit.Hearts || suit == Suit.Diamonds)
            return Color.red;

        return Color.black;
    }

    public void SetHighlight(bool highlight)
    {
        Image bg = front.GetComponent<Image>();

        if (bg != null)
        {
            if (highlight)
                bg.color = Color.white;
            else
                bg.color = new Color(0.55f, 0.55f, 0.55f, 1f);
        }
    }

    public void SetNormal()
    {
        Image bg = front.GetComponent<Image>();

        if (bg != null)
        {
            bg.color = Color.white;
        }
    }
}
