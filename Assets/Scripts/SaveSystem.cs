using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class PlayerSaveData
{
    public int version = 1;
    public List<string> unlockedIcons = new List<string>();
    public string lastSavedUtc;
}

public static class SaveSystem
{
    private static string SavePath =>
        Path.Combine(Application.persistentDataPath, "save.json");

    public static void Save(PlayerSaveData data)
    {
        data.lastSavedUtc = DateTime.UtcNow.ToString("o");

        string dir = Path.GetDirectoryName(SavePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        string json = JsonUtility.ToJson(data, prettyPrint: true);
        string tempPath = SavePath + ".tmp";
        string backupPath = SavePath + ".bak";

        File.WriteAllText(tempPath, json);

        if (File.Exists(SavePath))
        {
            File.Replace(tempPath, SavePath, backupPath, ignoreMetadataErrors: true);
        }
        else
        {
            File.Move(tempPath, SavePath);
        }
    }

    public static PlayerSaveData Load()
    {
        if (!File.Exists(SavePath))
            return new PlayerSaveData();

        try
        {
            string json = File.ReadAllText(SavePath);
            var data = JsonUtility.FromJson<PlayerSaveData>(json);
            return data ?? new PlayerSaveData();
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Save load failed ({ex.Message}). Trying backup...");
            string backupPath = SavePath + ".bak";
            if (File.Exists(backupPath))
            {
                try
                {
                    var backup = JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(backupPath));
                    if (backup != null) return backup;
                }
                catch { /* fall through */ }
            }
            return new PlayerSaveData();
        }
    }
}