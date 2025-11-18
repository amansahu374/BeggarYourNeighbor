using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //model script
    public GameDataManager GameDataControllerScript;
    //view script
    public GameViewManager GameViewControllerScript;

    private int m_CurrentPlayerIndex = -1;
    private bool m_IsScreenClicked = false;

    private void OnEnable()
    {
        InputManager.OnScreenTapDelegate += ScreenClicked;
    }

    private void OnDisable()
    {
        InputManager.OnScreenTapDelegate -= ScreenClicked;
    }

    private void Start()
    {
        StartCoroutine(InitGame());
    }

    IEnumerator InitGame()
    {
        GameDataControllerScript.InitGame();
        GameViewControllerScript.InitGame(GameDataControllerScript.Players);
        StartCoroutine(RunGame());

        yield return null;
    }

    IEnumerator RunGame()
    {
        Player currentPlayer = null;
        Player playerToDrawFaceCard = null;
        bool wasFaceCardDrawn = false;
        int chances = 0;
        Card topCard = null;

        while (true)
        {
            currentPlayer = GetCurrentPlayer();

            if (wasFaceCardDrawn)
            {
                for (int i = 0; i < chances; i++)
                {
                    yield return StartCoroutine(WaitForPlayerInput(currentPlayer,
                        "Waiting for " + currentPlayer.PlayerName + "'s Turn \n chances left - " + (chances - i)));

                    yield return StartCoroutine(GameViewControllerScript.MoveTo(currentPlayer));
                    topCard = DrawCardOnTheTable(currentPlayer);
                    
                    if (GameRules.IsFaceCard(topCard) || currentPlayer.Cards.Count == 0)
                    {
                        break;
                    }
                    yield return new WaitForSeconds(0.1f);
                }
            }
            else
            {
                yield return StartCoroutine(WaitForPlayerInput(currentPlayer, 
                    "Waiting for " + currentPlayer.PlayerName + "'s Turn"));
                
                yield return StartCoroutine(GameViewControllerScript.MoveTo(currentPlayer));
                topCard = DrawCardOnTheTable(currentPlayer);
            }
            
            //if the current player has a face card
            if (GameRules.IsFaceCard(topCard))
            {
                wasFaceCardDrawn = true;
                chances = GameRules.GetNumberOfChance(topCard);
                playerToDrawFaceCard = currentPlayer;
            }
            else
            {
                //player was not able to draw a face card
                if (wasFaceCardDrawn && playerToDrawFaceCard != null)
                {
                    yield return StartCoroutine(GameViewControllerScript.MoveTo(playerToDrawFaceCard, true));
                    playerToDrawFaceCard.AddCardsToTheBottom(GameDataControllerScript.GetAllTheTableCard());
                    
                    GameViewControllerScript.EnableTurnDisplay(true,
                        "Cards added to " + playerToDrawFaceCard.PlayerName + "'s deck ");
                    GameViewControllerScript.UpdatePlayerCard(playerToDrawFaceCard);
                    GameViewControllerScript.ClearTable();
                    
                    yield return new WaitForSeconds(2);

                    GameViewControllerScript.EnableTurnDisplay(false,"");
                }
                wasFaceCardDrawn = false;
            }
            
            //if any player has 0 cards then end game
            if (ShouldEndGame())
            {
                break;
            }
            yield return null;
        }
        StartCoroutine(EndGame());
    }

    IEnumerator WaitForPlayerInput(Player currentPlayer, string message)
    {
        GameViewControllerScript.EnableTurnDisplay(true, message);
        if (currentPlayer.PlayerType != Player.PlayerCategory.AI)
        {
            yield return new WaitUntil(() => m_IsScreenClicked);
        }
        else
        {
            yield return new WaitForSeconds(Random.Range(1, 2f));
        }
        GameViewControllerScript.EnableTurnDisplay(false, "");
    }
    IEnumerator EndGame()
    {
        foreach (var item in GameDataControllerScript.Players)
        {
            if (item.Cards.Count != 0)
            {
                GameViewControllerScript.EnableTurnDisplay(false, "");
                GameViewControllerScript.EnableGameEndDisplay("Game ended '" + item.PlayerName + "' won");
            }
        }
        
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene(0);
        yield return null;
    }

    bool ShouldEndGame()
    {
        foreach (var item in GameDataControllerScript.Players)
        {
            if(item.Cards.Count <= 0)
            {
                
                return true;
            }
        }

        return false;
    }

    Player GetCurrentPlayer()
    {
        if(m_CurrentPlayerIndex == GameDataControllerScript.Players.Count - 1)
        {
            m_CurrentPlayerIndex = -1;
        }

        m_CurrentPlayerIndex++;

        return GameDataControllerScript.Players[m_CurrentPlayerIndex];
    }

    Card DrawCardOnTheTable(Player player)
    {
        Card cardToDraw = player.GetTopCard();
        
        GameDataControllerScript.AddCardOnTheTable(cardToDraw);
        GameViewControllerScript.AddCardOnTheTable(cardToDraw, GameDataControllerScript.TableCards.Count);
        GameViewControllerScript.UpdatePlayerCard(player);

        return cardToDraw;
    }

    void ScreenClicked(bool isClicked)
    {
        m_IsScreenClicked = isClicked;
    }
}
