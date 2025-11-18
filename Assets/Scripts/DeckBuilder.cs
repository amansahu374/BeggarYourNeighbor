using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class DeckBuilder
{
    private CardData m_CardObject;
    private List<Card> m_cards = new List<Card>();
    public DeckBuilder(CardData cards)
    {
        m_CardObject = cards;
    }

    public List<Card> GetDeck()
    {
        m_cards.Clear();

        foreach (var item in m_CardObject.AllCards)
        {
            m_cards.Add(item);
        }

        m_cards = ShuffleCards(m_cards.ToArray());

        return m_cards;
    }

    public List<Card> ShuffleCards(Card[] cardArray)
    {
        Random rand = new Random();

        for (int i = 0; i < cardArray.Length; i++)
        {
            int r = Random.Range(0, m_cards.Count - 1);

            //swapping the elements
            Card temp = cardArray[r];
            cardArray[r] = cardArray[i];
            cardArray[i] = temp;
        }

        return new List<Card>(cardArray); 
    }
}
