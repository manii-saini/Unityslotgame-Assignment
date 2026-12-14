using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Factory for creating and managing symbol instances on reels.
/// Handles pooling and symbol creation for optimal performance.
/// </summary>
public class SymbolFactory : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private Symbol symbolPrefab;
    [SerializeField] private int symbolsPerReel = 3;
    [SerializeField] private int symbolPoolSize = 20;

    private List<Symbol> symbolPool = new List<Symbol>();
    private Transform activeReelContainer;

    /// <summary>
    /// Creates symbols for a given reel container and returns them in a pool.
    /// </summary>
    public void CreateSymbols(Transform reelContainer, int count)
    {
        activeReelContainer = reelContainer;

        // Initialize pool if empty
        if (symbolPool.Count == 0)
        {
            for (int i = 0; i < symbolPoolSize; i++)
            {
                Symbol sym = Instantiate(symbolPrefab, reelContainer);
                sym.name = $"Symbol_{i}";
                symbolPool.Add(sym);
            }
        }

        // Position and configure the first 'count' symbols on the reel
        for (int i = 0; i < count; i++)
        {
            Symbol sym = symbolPool[i];
            sym.transform.localPosition = new Vector3(0, (i - (count - 1) / 2f) * 2.5f, 0);
            sym.transform.localScale = Vector3.one;
            
            // Assign a random symbol type initially
            sym.type = (SymbolType)(Random.Range(0, System.Enum.GetNames(typeof(SymbolType)).Length));
            sym.SetSymbolName(sym.type.ToString());
        }

        // Hide remaining pooled symbols
        for (int i = count; i < symbolPoolSize; i++)
        {
            symbolPool[i].gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Gets symbols currently positioned on a reel container.
    /// </summary>
    public List<Symbol> GetActiveSymbols(Transform reel)
    {
        List<Symbol> symbols = new List<Symbol>();
        foreach (Transform child in reel)
        {
            Symbol sym = child.GetComponent<Symbol>();
            if (sym != null && sym.gameObject.activeInHierarchy)
                symbols.Add(sym);
        }
        return symbols;
    }

    /// <summary>
    /// Returns a symbol to the pool or activates one if needed.
    /// </summary>
    public Symbol GetSymbol()
    {
        foreach (Symbol sym in symbolPool)
        {
            if (!sym.gameObject.activeInHierarchy)
            {
                sym.gameObject.SetActive(true);
                sym.transform.SetParent(activeReelContainer);
                sym.transform.localPosition = Vector3.zero;
                return sym;
            }
        }
        // If no inactive symbol, create a new one
        Symbol newSym = Instantiate(symbolPrefab, activeReelContainer);
        newSym.name = $"Symbol_{symbolPool.Count}";
        symbolPool.Add(newSym);
        return newSym;
    }
}