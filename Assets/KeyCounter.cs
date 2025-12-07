using UnityEngine;
using TMPro;

public class KeyCounter : MonoBehaviour
{
    public static KeyCounter instance;

    public TextMeshProUGUI keyText;
    private int keyCount = 0;

    void Awake()
    {
        if (instance == null)
            instance = this;
    }

    public void AddKey()
    {
        keyCount++;
        UpdateUI();
    }

    private void UpdateUI()
    {
        keyText.text = "Key: " + keyCount.ToString();
    }
    public int GetKeyCount()
    {
        return keyCount;
    }
}
