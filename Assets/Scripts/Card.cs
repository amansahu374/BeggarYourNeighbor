using UnityEngine;

public enum CardSymbol{ Hearts, Clover, Diamond, Spade}
public enum CardName { A = 1, Two = 2,Three = 3, Four = 4, Five = 5, 
    Six = 6, Seven = 7, Eight = 8, Nine = 9, Ten = 10, Jack = 11, Queen = 12, King = 13}

[System.Serializable]
public class Card 
{
    public CardName Name;
    public CardSymbol Symbol;
    public Sprite Image;
}
