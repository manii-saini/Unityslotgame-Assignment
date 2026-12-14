using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Main slot machine controller handles reel spinning, symbol selection, and win detection.
/// </summary>
public class SlotMachine : MonoBehaviour
{
    [Header("Reel Settings")]
    [SerializeField] private float reelSpinDuration = 2.0f;
    [SerializeField] private float symbolSwapInterval = 0.1f;
    [SerializeField] private int symbolsPerReel = 3;
    
    [Header("Payout Settings")]
    [SerializeField] private Dictionary<string, int> symbolPayouts = new Dictionary<string, int>
    {
        {"cherry", 5},
        {"lemon", 3},
        {"orange", 4},
        {"plum", 6},
        {"bell", 10},
        {"star", 20},
        {"wild", 50}
    };

    [Header("UI References")]
    [SerializeField] private Transform[] reelContainers;
    [SerializeField] private SymbolFactory symbolFactory;
    [SerializeField] private UIManager uiManager;

    private int currentBet = 10;
    private int playerBalance = 1000;
    private bool isSpinning = false;
    private System.Random rng;

    private void Awake()
    {
        rng = new System.Random();
        InitializeReels();
        uiManager?.UpdateBalance(playerBalance);
        uiManager?.UpdateCurrentBet(currentBet);
    }

    private void InitializeReels()
    {
        foreach (var reelContainer in reelContainers)
        {
            symbolFactory.CreateSymbols(reelContainer, symbolsPerReel);
        }
    }

    /// <summary>
    /// Place a bet and start the spin.
    /// </summary>
    public void Spin()
    {
        if (isSpinning || playerBalance < currentBet) return;
        
        isSpinning = true;
        playerBalance -= currentBet;
        uiManager?.UpdateBalance(playerBalance);
        
        // Start spinning all reels with slight delay for sequential effect
        for (int i = 0; i < reelContainers.Length; i++)
        {
            float delay = i * 0.3f;
            Invoke($"SpinReel_{i}", delay);
        }
    }

    private void SpinReel_0() { SpinReel(0); }
    private void SpinReel_1() { SpinReel(1); }
    private void SpinReel_2() { SpinReel(2); }

    private void SpinReel(int reelIndex)
    {
        if (reelIndex >= reelContainers.Length) return;
        
        var reel = reelContainers[reelIndex];
        var symbols = symbolFactory.GetSymbols(reel);
        
        // Generate random sequence of symbols for the reel
        List<string> symbolSequence = GenerateSymbolSequence();
        int startIndex = rng.Next(symbolSequence.Count);
        
        // Animate the reel spinning
        StartCoroutine(AnimateReel(reel, symbols, symbolSequence, startIndex, reelIndex));
    }

    private List<string> GenerateSymbolSequence()
    {
        List<string> sequence = new List<string>();
        int totalSymbols = Enum.GetNames(typeof(SymbolType)).Length;
        
        for (int i = 0; i < symbolsPerReel + 4; i++) // Extra symbols for smooth scroll
        {
            SymbolType type = (SymbolType)(rng.Next(totalSymbols));
            sequence.Add(type.ToString());
        }
        return sequence;
    }

    private System.Collections.IE AnimateReel(Transform reel, List<Symbol> originalSymbols, 
        List<string> symbolSequence, int startIndex, int reelIndex)
    {
        float elapsedTime = 0f;
        int displayedIndex = startIndex;
        
        // Show the spinning animation
        while (elapsedTime < reelSpinDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / reelSpinDuration;
            
            // Update symbol positions
            for (int i = 0; i < symbolsPerReel; i++)
            {
                int sequenceIndex = (startIndex + i) % symbolSequence.Count;
                Symbol sym = reel.GetChild(i).GetComponent<Symbol>();
                if (sym != null)
                {
                    sym.SetSymbolName(symbolSequence[sequenceIndex]);
                }
            }
            
            // Slow down as we approach the end for landing effect
            float easing = 1f - Mathf.SmoothStep(0, 1, progress);
            yield return null;
        }
        
        // Ensure final symbols are set
        for (int i = 0; i < symbolsPerReel; i++)
        {
            int finalIndex = (startIndex + i + 4) % symbolSequence.Count;
            Symbol sym = reel.GetChild(i).GetComponent<Symbol>();
            if (sym != null)
            {
                sym.SetSymbolName(symbolSequence[finalIndex]);
            }
        }
        
        isSpinning = false;
        CheckForWin();
    }

    /// <summary>
    /// Checks if the spin resulted in a win and handles payouts.
    /// </summary>
    private void CheckForWin()
    {
        List<Symbol> allSymbols = new List<Symbol>();
        
        // Collect the top (visible) symbol from each reel
        foreach (Transform reel in reelContainers)
        {
            for (int i = 0; i < symbolsPerReel; i++)
            {
                Symbol sym = reel.GetChild(i).GetComponent<Symbol>();
                if (sym != null) allSymbols.Add(sym);
            }
        }

        // Check if all visible symbols are the same
        string firstSymbolName = allSymbols[0].symbolName;
        bool allSame = true;
        
        for (int i = 1; i < allSymbols.Count; i++)
        {
            if (allSymbols[i].symbolName != firstSymbolName)
            {
                allSame = false;
                break;
            }
        }

        if (allSame && symbolPayouts.TryGetValue(firstSymbolName, out int payout))
        {
            playerBalance += payout * currentBet;
            uiManager?.UpdateBalance(playerBalance);
            uiManager?.ShowWinMessage(payout, firstSymbolName);
        }
        else
        {
            uiManager?.ShowLossMessage();
        }
    }

    /// <summary>
    /// Adjusts the bet amount.
    /// </summary>
    public void SetBet(int amount)
    {
        if (amount <= 0 || playerBalance < amount) return;
        currentBet = amount;
        uiManager?.UpdateCurrentBet(currentBet);
    }

    /// <summary>
    /// Adds winnings to the player balance.
    /// </summary>
    public void AddWinnings(int amount)
    {
        playerBalance += amount;
        uiManager?.UpdateBalance(playerBalance);
    }

    /// <summary>
    /// Resets the player balance to initial state.
    /// </summary>
    public void ResetBalance()
    {
        playerBalance = 1000;
        currentBet = 10;
        uiManager?.UpdateBalance(playerBalance);
        uiManager?.UpdateCurrentBet(currentBet);
    }
}

/// <summary>
/// Represents a symbol on the slot reel with its name and type.
/// </summary>
public class Symbol : MonoBehaviour
{
    public string symbolName;
    public SymbolType type;

    /// <summary>
    /// Sets the symbol name and updates visual representation.
    /// </summary>
    public void SetSymbolName(string name)
    {
        symbolName = name;
        // In a full project, this would update the sprite renderer
        // to display the corresponding symbol sprite
        Debug.Log($"Symbol set to: {name}");
    }
}

/// <summary>
/// Enum defining the different symbol types in the game.
/// </summary>
public enum SymbolType
{
    Cherry,
    Lemon,
    Orange,
    Plum,
    Bell,
    Star,
    Wild
}

/// <summary>
/// Factory for creating and managing symbol instances on reels.
/// </summary>
public class SymbolFactory : MonoBehaviour
{
    [SerializeField] private Symbol symbolPrefab;
    [SerializeField] private int initialSymbolsPerReel = 3;

    private List<Symbol> symbolPool = new List<Symbol>();

    /// <summary>
    /// Creates symbols for a given reel container.
    /// </summary>
    public void CreateSymbols(Transform reelContainer, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Symbol sym = Instantiate(symbolPrefab, reelContainer);
            sym.type = (SymbolType)i;
            sym.SetSymbolName(sym.type.ToString());
            symbolPool.Add(sym);
        }
    }

    /// <summary>
    /// Gets all symbols currently on a reel.
    /// </summary>
    public List<Symbol> GetSymbols(Transform reel)
    {
        List<Symbol> symbols = new List<Symbol>();
        foreach (Transform child in reel)
        {
            Symbol sym = child.GetComponent<Symbol>();
            if (sym != null) symbols.Add(sym);
        }
        return symbols;
    }
}

/// <summary>
/// Handles UI updates for balance, bet, and win/loss messages.
/// </summary>
public class UIManager : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI balanceText;
    [SerializeField] private TMPro.TextMeshProUGUI betText;
    [SerializeField] private TMPro.TextMeshProUGUI winMessageText;

    private SlotMachine slotMachine;

    public void Initialize(SlotMachine machine)
    {
        slotMachine = machine;
    }

    public void UpdateBalance(int balance)
    {
        balanceText?.text = $"Balance: ${balance}";
    }

    public void UpdateCurrentBet(int bet)
    {
        betText?.text = $"Bet: ${bet}";
    }

    public void ShowWinMessage(int multiplier, string symbolName)
    {
        winMessageText?.text = $"WIN! {symbolName}x{multiplier}";
        // Trigger win animation/particle effect
        Debug.Log($"Win! Multiplier: {multiplier}, Symbol: {symbolName}");
    }

    public void ShowLossMessage()
    {
        winMessageText?.text = "Try again!";
        Debug.Log("No win this spin.");
    }
}/* Add win sound support */
// Bonus: Wild symbol payout configuration
