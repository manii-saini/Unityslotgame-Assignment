using UnityEngine;

/// <summary>
/// Global game manager that handles overall game state, initialization, and persistence.
/// Ensures the slot machine and UI systems persist across scenes if needed.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("Singleton Reference")]
    public static GameManager Instance { get; private set; }

    [Header("System References")]
    public SlotMachine slotMachine;
    public UIManager uiManager;
    public SymbolFactory symbolFactory;

    private void Awake()
    {
        // Singleton setup
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Initialize systems if not already set
        if (slotMachine == null)
        {
            slotMachine = FindObjectOfType<SlotMachine>();
        }
        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UIManager>();
            if (uiManager != null)
                uiManager.Initialize(slotMachine);
        }
        if (symbolFactory == null)
        {
            symbolFactory = FindObjectOfType<SymbolFactory>();
        }

        // Initialize if everything is ready
        InitializeGame();
    }

    /// <summary>
    /// Sets up the initial game state - balance, bet, UI references.
    /// </summary>
    private void InitializeGame()
    {
        if (slotMachine != null && uiManager != null)
        {
            uiManager.UpdateBalance(slotMachine.currentBalance);
            uiManager.UpdateCurrentBet(slotMachine.currentBet);
        }
    }

    /// <summary>
    /// Resets the game to initial state.
    /// </summary>
    public void ResetGame()
    {
        if (slotMachine != null)
        {
            slotMachine.ResetBalance();
        }
        if (uiManager != null)
        {
            uiManager.ResetRound();
        }
    }
}