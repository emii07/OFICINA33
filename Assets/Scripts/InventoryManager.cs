
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventoryInfo
{
    public string id;
    public string title;

    [TextArea(3, 6)]
    public string description;
}

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    private List<InventoryInfo> informations = new List<InventoryInfo>();

    public List<InventoryInfo> Informations => informations;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public bool AddInformation(string id, string title, string description)
    {
        foreach (InventoryInfo info in informations)
        {
            if (info.id == id)
            {
                return false;
            }
        }

        InventoryInfo newInfo = new InventoryInfo();

        newInfo.id = id;
        newInfo.title = title;
        newInfo.description = description;

        informations.Add(newInfo);

        return true;
    }
}
