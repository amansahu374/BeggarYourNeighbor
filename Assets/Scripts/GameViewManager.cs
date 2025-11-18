using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameViewManager : MonoBehaviour
{
    public GameObject PlayerPrefab;
    public Image Table;
    public Text CardCounter;
    public GameObject GameEnd;
    public GameObject TurnDisplay;
    public Transform PlayerHolder;

    List<GameObject> Players = new List<GameObject>();

    public void InitGame(List<Player> gamePlayers)
    {
        for (int i = 0; i < gamePlayers.Count; i++)
        {
            GameObject obj = Instantiate(PlayerPrefab, PlayerHolder);
            obj.name = gamePlayers[i].PlayerId.ToString();
            obj.transform.GetChild(0).GetComponent<Text>().text = gamePlayers[i].PlayerName;
            obj.transform.GetChild(1).GetComponentInChildren<Text>().text = gamePlayers[i].Cards.Count.ToString();
            Players.Add(obj);
        }
    }

    public void AddCardOnTheTable(Card card, int totalCards)
    {
        Table.enabled = true;
        Table.sprite = card.Image;
        CardCounter.text = totalCards.ToString();
    }

    public void ClearTable()
    {
        Table.enabled = false;
        CardCounter.text = "0";
    }

    public void EnableTurnDisplay(bool show, string message)
    {
        TurnDisplay.SetActive(show);
        TurnDisplay.GetComponentInChildren<Text>().text = message;
    }

    public void EnableGameEndDisplay(string message)
    {
        GameEnd.SetActive(true);
        GameEnd.GetComponentInChildren<Text>().text = message;
    }

    public void UpdatePlayerCard(Player sp)
    {
        foreach (var item in Players)
        {
            if (item.name == sp.PlayerId.ToString())
            {
                item.transform.GetChild(1).GetComponentInChildren<Text>().text = sp.Cards.Count.ToString();
            }
        }
    }

    public IEnumerator MoveTo(Player sp, bool isReverseMove = false)
    {
        Transform objectToMove = null;
        Vector3 a = Vector3.zero;
        Vector3 b = Table.transform.parent.position;
        float speed = 8f;
        Vector3 objectRealPosition = Vector3.zero;

        foreach (var item in Players)
        {
            if (item.name == sp.PlayerId.ToString())
            {
                objectToMove = item.transform.GetChild(2).GetComponent<Image>().transform;
                a = objectToMove.position;
                objectRealPosition = objectToMove.position;
                objectToMove.gameObject.SetActive(true);
            }
        }

        if (isReverseMove)
        {
            Vector3 temp = a;
            a = Table.transform.parent.position;
            b = temp;
            objectToMove = Table.transform;
            objectRealPosition = Table.transform.position;
        }

        if (objectToMove == null)
        {
            yield break;
        }

        float step = (speed / (a - b).magnitude) * Time.fixedDeltaTime * 100;
        float t = 0;
        while (t <= 1.0f)
        {
            t += step; // Goes from 0 to 1, incrementing by step each time
            objectToMove.position = Vector3.Lerp(a, b, t); // Move objectToMove closer to b
            yield return new WaitForFixedUpdate();         // Leave the routine and return here in the next frame
        }
        objectToMove.position = b;

        objectToMove.position = objectRealPosition;
        if (!isReverseMove)
        {
            objectToMove.gameObject.SetActive(false);
        }
    }
}
