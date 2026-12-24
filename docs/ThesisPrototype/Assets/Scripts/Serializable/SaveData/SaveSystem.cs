using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class SaveSystem
{
    private static readonly string secretKey = "System_Lock_In_Encryption_489561165959";
    private static string GetSlotPath(int slotIndex)
    {
        return Path.Combine(Application.persistentDataPath, $"save_slot_{slotIndex}.json");
    }

    public static void SaveGame(SaveData data, int slotIndex)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            string encryptedJson = Encrypt(json);

            string fileHash = GenerateHMAC(encryptedJson, secretKey);

            string fileContent = fileHash + "\n" + encryptedJson;

            File.WriteAllText(GetSlotPath(slotIndex), fileContent);

            Debug.Log("Game saved successfully.");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Failed to save game: {ex.Message}");
        }
    }
    public static SaveData LoadGame(int slotIndex)
    {
        string path = GetSlotPath(slotIndex);
        if (File.Exists(path))
        {
            try
            {
                string fileContent = File.ReadAllText(path);
                string encryptedJson = string.Empty;

                string[] splitContent = fileContent.Split(new[] { '\n' }, 2);

                if (splitContent.Length == 2)
                {
                    string savedHash = splitContent[0].Trim();
                    encryptedJson = splitContent[1].Trim();

                    string calculatedHash = GenerateHMAC(encryptedJson, secretKey);
                    if (savedHash != calculatedHash)
                    {
                        Debug.LogError("[SaveSystem] TAMPER DETECTED! The save file has been modified externally.");
                        return null;
                    }
                }
                else
                {
                    encryptedJson = fileContent;
                }

                string jsonToParse = string.Empty;
                try
                {
                    jsonToParse = Decrypt(encryptedJson);
                }
                catch
                {
                    jsonToParse = null;
                }

                if (string.IsNullOrEmpty(jsonToParse) || !jsonToParse.TrimStart().StartsWith("{"))
                {
                    Debug.LogWarning("[SaveSystem] Encrypted load failed or file is plain text. Falling back to standard JSON read.");
                    jsonToParse = encryptedJson;
                }

                SaveData data = JsonUtility.FromJson<SaveData>(jsonToParse);
                return data;
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Failed to load game: {ex.Message}");
                return null;
            }
        }
        else
        {
            Debug.LogWarning("No save file found.");
            return null;
        }
    }

    public static bool SlotExists(int slotIndex)
    {
        return File.Exists(GetSlotPath(slotIndex));
    }

    public static void DeleteSave(int slotIndex)
    {
        string path = GetSlotPath(slotIndex);
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log($"Deleted save slot {slotIndex}.");
        }
    }

    private static string Encrypt(string plainJson)
    {
        string xorString = ApplyXOR(plainJson, secretKey);
        byte[] bytes = Encoding.UTF8.GetBytes(xorString);
        return Convert.ToBase64String(bytes);
    }

    private static string Decrypt(string encryptedData)
    {
        byte[] bytes = Convert.FromBase64String(encryptedData);
        string xorString = Encoding.UTF8.GetString(bytes);
        return ApplyXOR(xorString, secretKey);
    }

    private static string ApplyXOR(string text, string key)
    {
        StringBuilder output = new StringBuilder(text.Length);
        for (int i = 0; i < text.Length; i++)
        {
            output.Append((char)(text[i] ^ key[i % key.Length]));
        }
        return output.ToString();
    }

    private static string GenerateHMAC(string data, string key)
    {
        byte[] keyBytes = Encoding.UTF8.GetBytes(key);
        byte[] dataBytes = Encoding.UTF8.GetBytes(data);

        using (var hmac = new HMACSHA256(keyBytes))
        {
            byte[] hashBytes = hmac.ComputeHash(dataBytes);
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }
    }
}
