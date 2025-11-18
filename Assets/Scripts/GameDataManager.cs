using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public CardData Deck;
    private List<Card> Cards;
    public List<Player> Players{ get; } = new List<Player>();
    public List<Card> TableCards { get; } = new List<Card>();

    public void InitGame()
    {
        DeckBuilder deckBuilder = new DeckBuilder(Deck);
        Cards = deckBuilder.GetDeck();

        Players.Add(new Player("Player", 1, Player.PlayerCategory.Human));
        Players.Add(new Player("Computer", 2, Player.PlayerCategory.AI));

        //divide the cards between players 
        int cardCounts = Cards.Count / Players.Count;
        int playerCount = 0;
        List<Card> cardListForPlayer = new List<Card>();

        for (int i = 0; i < Cards.Count; i++)
        {
            cardListForPlayer.Add(Cards[i]);

            if(i == (playerCount + 1) * cardCounts - 1)
            {
                Players[playerCount].AddCardsToTheBottom(cardListForPlayer);
                cardListForPlayer.Clear();
                playerCount++;
            }
        }
    }

    public void AddCardOnTheTable(Card card)
    {
        TableCards.Add(card);
    }

    public List<Card> GetAllTheTableCard()
    {
        List<Card> newList = new List<Card>(TableCards);
        TableCards.Clear();
        return newList;
    }
}
