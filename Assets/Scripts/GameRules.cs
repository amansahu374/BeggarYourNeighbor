using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameRules : MonoBehaviour
{
    public static int GetNumberOfChance(Card card)
    {
        switch (card.Name)
        {
            case CardName.A:
                return 4;
            case CardName.Jack:
                return 1;
            case CardName.Queen:
                return 2;
            case CardName.King:
                return 3;
            default:
                return 0;
        }
    }

    public static bool IsFaceCard(Card card)
    {
        if (card.Name == CardName.A || card.Name == CardName.Jack
            || card.Name == CardName.Queen || card.Name == CardName.King)
        {
            return true;
        }
        return false;
    }
}
