using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Controls a single reel's spinning, symbol display, and rotation animation.
/// Handles the physics of the reel spin and symbol swapping during animation.
/// </summary>
public class SlotReel : MonoBehaviour
{
    [Header("Reel Configuration")]
    [SerializeField] private int reelId;
    [SerializeField] private int symbolCount = 3;
    [SerializeField] private float spinDuration = 2.0f;
    [SerializeField] private float symbolSwapInterval = 0.1f;
    [SerializeField] private SymbolFactory symbolFactory;
    
    [Header("Visuals")]
    [SerializeField] private float symbolHeight = 2.5f;
    [SerializeField] private List<Symbol> displayedSymbols = new List<Symbol>();

    private int currentSymbolIndex = 0;
    private bool isSpinning = false;
    private System.Random rng;

    private void Awake()
    {
        rng = new System.Random();
        InitializeSymbols();
    }

    /// <summary>
    /// Initializes the symbols on this reel, positioning them evenly.
    /// </summary>
    private void InitializeSymbols()
    {
        for (int i = 0; i < symbolCount; i++)
        {
            Symbol sym = symbolFactory.GetSymbol();
            sym.transform.SetParent(transform);
            sym.transform.localPosition = new Vector3(0, (i - (symbolCount - 1) / 2f) * symbolHeight, 0);
            sym.transform.localScale = Vector3.one;
            sym.SetSymbolName($"Symbol_{rng.Next(7)}"); // 7 symbol types
            displayedSymbols.Add(sym);
        }
    }

    /// <summary>
    /// Starts the reel spinning animation.
    /// </summary>
    public void Spin()
    {
        if (isSpinning) return;
        isSpinning = true;
        StartCoroutine(SpinRoutine());
    }

    /// <summary>
    /// Coroutine that handles the reel spinning animation with easing.
    /// Spins rapidly then slows down to land on a symbol.
    /// </summary>
    private System.Collections.IE SpinRoutine()
    {
        float elapsedTime = 0f;
        float spinSpeed = 360f / 0.1f; // 360 degrees per swap interval
        int totalSwaps = Mathf.CeilToInt(spinDuration / symbolSwapInterval);
        
        // Phase 1: Rapid spinning
        while (elapsedTime < spinDuration * 0.8f)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / (spinDuration * 0.8f);
            
            // Rotate rapidly
            transform.Rotate(Vector3.forward * spinSpeed * Time.deltaTime);
            
            // Swap symbols at intervals
            if (progress > 0 && Mathf.Approximately(progress % (symbolSwapInterval / (spinDuration * 0.8f)), 0))
            {
                SwapSymbol();
            }
            
            yield return null;
        }
        
        // Phase 2: Slow down with easing for landing effect
        float slowDownTime = spinDuration - elapsedTime;
        float startTime = Time.time;
        
        while (Time.time - startTime < slowDownTime && elapsedTime < spinDuration)
        {
            elapsedTime = Time.time - startTime;
            float t = 1f - (elapsedTime / slowDownTime);
            // Easing: ease out cubic for smooth landing
            float easedT = 1f - Mathf.Pow(1f - t, 3f);
            
            // Rotate with decreasing speed
            float spinThisFrame = easedT * spinSpeed * Time.deltaTime;
            transform.Rotate(Vector3.forward * spinThisFrame);
            
            // Snap to nearest symbol position
            currentSymbolIndex = Mathf.RoundToInt((symbolCount - 1) / 2 + (easedT * ((symbolCount - 1) / 2) * -1));
            UpdateDisplayedSymbol();
            
            yield return null;
        }
        
        // Ensure we end on a proper symbol position
        transform.localRotation = Quaternion.Euler(0, 0, 0);
        currentSymbolIndex = (symbolCount - 1) / 2;
        UpdateDisplayedSymbol();
        isSpinning = false;
        
        // Signal that spin is complete
        SlotMachine.Instance?.OnReelSpinComplete(reelId);
    }

    /// <summary>
    /// Swaps the top symbol with a random one from the pool.
    /// </summary>
    private void SwapSymbol()
    {
        if (displayedSymbols.Count > 0)
        {
            Symbol topSym = displayedSymbols[0];
            int randomIndex = rng.Next(Enum.GetNames(typeof(SymbolType)).Length);
            SymbolType randomType = (SymbolType)randomIndex;
            topSym.SetSymbolName(randomType.ToString());
            topSym.type = randomType;
        }
    }

    /// <summary>
    /// Updates which symbol is currently displayed at the top of the reel.
    /// </summary>
    private void UpdateDisplayedSymbol()
    {
        for (int i = 0; i < displayedSymbols.Count; i++)
        {
            bool isVisible = (i == currentSymbolIndex);
            displayedSymbols[i].gameObject.SetActive(isVisible);
            if (isVisible)
            {
                displayedSymbols[i].SetSymbolName($"Symbol_{i}");
            }
        }
    }

    /// <summary>
    /// Called by the slot machine when all reels have finished spinning.
    /// Triggers win checking logic.
    /// </summary>
    public void CheckSymbols()
    {
        // Collect the currently displayed symbol from each reel
        // This is handled by the SlotMachine singleton
    }
}