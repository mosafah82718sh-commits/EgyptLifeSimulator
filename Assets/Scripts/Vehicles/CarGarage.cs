using System.Collections.Generic;
using UnityEngine;

/// <summary>Local garage and purchase rules. UI can call TryBuy and SelectOwnedCar.</summary>
public sealed class CarGarage : MonoBehaviour
{
    [SerializeField] private Wallet wallet;
    [SerializeField] private CarDefinition[] catalogue;
    private readonly HashSet<string> owned = new HashSet<string>();

    private void Awake()
    {
        if (!wallet) wallet = GetComponent<Wallet>();
        var saved = EgyptSaveSystem.Load().ownedCarIds;
        if (saved != null) foreach (var id in saved) if (!string.IsNullOrEmpty(id)) owned.Add(id);
    }

    public IReadOnlyList<CarDefinition> Catalogue => catalogue;
    public bool Owns(string id) => !string.IsNullOrEmpty(id) && owned.Contains(id);

    public bool TryBuy(string id)
    {
        var car = Find(id);
        if (car == null || Owns(id) || wallet == null || !wallet.TrySpend(car.price)) return false;
        owned.Add(id);
        SaveOwned();
        return true;
    }

    public bool SelectOwnedCar(string id)
    {
        if (!Owns(id)) return false;
        PlayerPrefs.SetString("EgyptLife_SelectedCar", id);
        PlayerPrefs.Save();
        return true;
    }

    private CarDefinition Find(string id)
    {
        if (catalogue == null) return null;
        foreach (var car in catalogue) if (car != null && car.carId == id) return car;
        return null;
    }

    private void SaveOwned()
    {
        var data = EgyptSaveSystem.Load();
        data.ownedCarIds = new string[owned.Count];
        owned.CopyTo(data.ownedCarIds);
        EgyptSaveSystem.Save();
    }
}