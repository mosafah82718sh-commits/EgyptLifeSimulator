using UnityEngine;

public sealed class Wallet : MonoBehaviour
{
    [SerializeField, Min(0)] private int startingBalance = 25000;
    public int Balance { get; private set; }

    private void Awake()
    {
        Balance = EgyptSaveSystem.Load().money;
        if (Balance == 0 && startingBalance > 0 && !PlayerPrefs.HasKey("EgyptLife_SaveInitialized"))
        {
            Balance = startingBalance;
            PlayerPrefs.SetInt("EgyptLife_SaveInitialized", 1);
            EgyptSaveSystem.SetMoney(Balance);
        }
    }

    public bool TrySpend(int amount)
    {
        if (amount < 0 || amount > Balance) return false;
        Balance -= amount;
        EgyptSaveSystem.SetMoney(Balance);
        return true;
    }

    public void Add(int amount)
    {
        if (amount <= 0) return;
        Balance += amount;
        EgyptSaveSystem.SetMoney(Balance);
    }
}