using UnityEngine;

[CreateAssetMenu(fileName = "Cards", menuName = "ScriptableObjects/GenerateDeck", order = 1)]
public class CardData : ScriptableObject
{
    public Card[] AllCards;
}
