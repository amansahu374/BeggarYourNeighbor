using System;
using System.Collections.Generic;

public class Player
{
    public string PlayerName;
    public int PlayerId;
    public Queue<Card> Cards = new Queue<Card>();
    public PlayerCategory PlayerType;
    public enum PlayerCategory { Human, AI}
    public Player(string name, int id, PlayerCategory category)
    {
        PlayerName = name;
        PlayerId = id;
        PlayerType = category;
    }

    public void AddCardsToTheBottom(List<Card> tableCards)
    {
        foreach (var item in tableCards)
        {
            Cards.Enqueue(item);
        }
    }

    public Card GetTopCard()
    {
        return Cards.Dequeue();
    }

    public Card PeekCard()
    {
        return Cards.Peek();
    }
}
