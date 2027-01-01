using UnityEngine;

public sealed class Wallet : MonoBehaviour
{
    [SerializeField, Min(0)] private int startingBalance = 25000;
    public int Balance { get; private set; }
    private void Awake() => Balance = startingBalance;

    public bool TrySpend(int amount)
    {
        if (amount < 0 || amount > Balance) return false;
        Balance -= amount;
        return true;
    }

    public void Add(int amount)
    {
        if (amount > 0) Balance += amount;
    }
}