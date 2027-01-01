using System;
using System.IO;
using UnityEngine;

/// <summary>Versioned local save foundation. Online account sync is added through an auth/backend adapter later.</summary>
[Serializable]
public sealed class EgyptSaveData
{
    public int schemaVersion = 1;
    public int money = 25000;
    public string playerName = "Player";
    public string currentScene = "Prototype_Egypt";
    public string[] ownedCarIds = new string[0];
    public float playerX, playerY, playerZ;
    public float playerYaw;
    public long savedAtUtcTicks;
}

public static class EgyptSaveSystem
{
    private const string FileName = "egypt_life_save.json";
    private static string SavePath => Path.Combine(Application.persistentDataPath, FileName);
    private static EgyptSaveData cached;

    public static EgyptSaveData Load()
    {
        if (cached != null) return cached;
        try
        {
            if (File.Exists(SavePath))
            {
                cached = JsonUtility.FromJson<EgyptSaveData>(File.ReadAllText(SavePath));
                if (cached != null && cached.schemaVersion == 1) return cached;
            }
        }
        catch (Exception ex) { Debug.LogWarning("Egypt save could not be read: " + ex.Message); }
        cached = new EgyptSaveData();
        return cached;
    }

    public static void Save()
    {
        var data = Load();
        data.savedAtUtcTicks = DateTime.UtcNow.Ticks;
        try
        {
            string temp = SavePath + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(data, true));
            if (File.Exists(SavePath)) File.Delete(SavePath);
            File.Move(temp, SavePath);
        }
        catch (Exception ex) { Debug.LogError("Egypt save failed: " + ex.Message); }
    }

    public static void SetMoney(int amount)
    {
        Load().money = Mathf.Max(0, amount);
        Save();
    }

    public static void SetScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;
        Load().currentScene = sceneName;
        Save();
    }

    public static void SetPlayerPosition(Vector3 position, float yaw)
    {
        var data = Load();
        data.playerX = position.x; data.playerY = position.y; data.playerZ = position.z;
        data.playerYaw = yaw;
        Save();
    }

    public static Vector3 GetPlayerPosition()
    {
        var d = Load();
        return new Vector3(d.playerX, d.playerY, d.playerZ);
    }

    public static void ResetCache() => cached = null;
}
