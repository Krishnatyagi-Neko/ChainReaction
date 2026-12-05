
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    [Header("Player Colors")]
    [SerializeField] private Color[] playerColors =
    {
        Color.red,
        Color.blue
    };

    private int currentPlayerIndex = 0;

    public int CurrentPlayerId => currentPlayerIndex;

    public Color CurrentPlayerColor =>
        playerColors[currentPlayerIndex];

    public int PlayerCount => playerColors.Length;

    public void AdvanceTurn()
    {
        currentPlayerIndex++;

        if (currentPlayerIndex >= playerColors.Length)
        {
            currentPlayerIndex = 0;
        }

        Debug.Log(
            $"Player {currentPlayerIndex + 1}'s turn"
        );
    }
}
