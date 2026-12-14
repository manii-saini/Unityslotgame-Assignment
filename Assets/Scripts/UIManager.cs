using UnityEngine;
using TMPro;

/// <summary>
/// Manages all UI elements for the slot machine game.
/// Updates balance, bet, and displays win/loss messages with animations.
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI balanceText;
    [SerializeField] private TextMeshProUGUI betText;
    [SerializeField] private TextMeshProUGUI spinButtonText;
    [SerializeField] private TextMeshProUGUI winMessageText;
    [SerializeField] private GameObject spinButton;
    [SerializeField] private GameObject bettingPanel;
    [SerializeField] private GameObject resultPanel;

    private SlotMachine slotMachine;
    private int currentBet = 10;

    /// <summary>
    /// Initializes the UI manager with a reference to the slot machine.
    /// </summary>
    public void Initialize(SlotMachine machine)
    {
        slotMachine = machine;
        slotMachine.AddWinnings += OnWinningsAdded; // Subscribe to balance update event
    }

    /// <summary>
    /// Called when the slot machine adds winnings to the balance.
    /// </summary>
    private void OnWinningsAdded(int amount)
    {
        currentBet = Mathf.Min(currentBet, slotMachine.currentBalance > 0 ? 10 : 0);
        UpdateBalance(slotMachine.currentBalance);
        UpdateCurrentBet(currentBet);
    }

    /// <summary>
    /// Updates the balance display.
    /// </summary>
    public void UpdateBalance(int balance)
    {
        if (balanceText != null)
            balanceText.text = $"Balance: ${balance}";
    }

    /// <summary>
    /// Updates the current bet display.
    /// </summary>
    public void UpdateCurrentBet(int bet)
    {
        if (betText != null)
            betText.text = $"Bet: ${bet}";
    }

    /// <summary>
    /// Sets the current bet amount. Ensures bet doesn't exceed available balance.
    /// </summary>
    public void SetBet(int amount)
    {
        if (amount <= 0) return;
        if (slotMachine != null && amount > slotMachine.currentBalance)
        {
            Debug.LogWarning("Bet exceeds balance. Adjusting to balance.");
            amount = slotMachine.currentBalance;
        }
        currentBet = amount;
        UpdateCurrentBet(currentBet);
    }

    /// <summary>
    /// Triggers the win message animation and displays the win.
    /// </summary>
    public void ShowWinMessage(int multiplier, string symbolName)
    {
        if (winMessageText != null)
        {
            winMessageText.text = $"WIN! {symbolName}x{multiplier}";
            winMessageText.gameObject.SetActive(true);
        }
        Debug.Log($"Slot Win: {symbolName} x{multiplier}");
    }

    /// <summary>
    /// Triggers the loss/message display when no win occurs.
    /// </summary>
    public void ShowLossMessage()
    {
        if (winMessageText != null)
        {
            winMessageText.text = "No win this spin.";
            winMessageText.gameObject.SetActive(true);
        }
        Invoke(nameof(HideMessage), 2.0f);
    }

    /// <summary>
    /// Hides the result message after a short delay.
    /// </summary>
    private void HideMessage()
    {
        if (winMessageText != null)
            winMessageText.gameObject.SetActive(false);
    }

    /// <summary>
    /// Enables or disables the spin button based on game state.
    /// </summary>
    public void SetSpinButtonActive(bool active)
    {
        if (spinButton != null)
            spinButton.SetActive(active);
    }

    /// <summary>
    /// Enables or disables the betting panel.
    /// </summary>
    public void SetBettingPanelActive(bool active)
    {
        if (bettingPanel != null)
            bettingPanel.SetActive(active);
    }

    /// <summary>
    /// Enables or disables the result panel.
    /// </summary>
    public void SetResultPanelActive(bool active)
    {
        if (resultPanel != null)
            resultPanel.SetActive(active);
    }

    /// <summary>
    /// Resets the UI to the initial state for a new round.
    /// </summary>
    public void ResetRound()
    {
        UpdateBalance(slotMachine.currentBalance);
        UpdateCurrentBet(currentBet);
        HideMessage();
        SetSpinButtonActive(true);
        SetBettingPanelActive(true);
        SetResultPanelActive(false);
    }
}// UI: Win/loss message system
