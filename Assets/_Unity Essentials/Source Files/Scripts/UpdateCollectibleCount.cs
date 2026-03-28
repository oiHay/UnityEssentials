using UnityEngine;
using TMPro;
using _Unity_Essentials.Scripts;

public class UpdateCollectibleCount : MonoBehaviour
{
    private TextMeshProUGUI collectibleText;

    void Start()
    {
        collectibleText = GetComponent<TextMeshProUGUI>();
        
        if (collectibleText == null)
        {
            Debug.LogError("UpdateCollectibleCount requires a TextMeshProUGUI on the same GameObject.");
            return;
        }

        CollectableManager.Instance.OnCollectableCollected += UpdateUI;
        UpdateUI(); // estado inicial
    }

    void OnDestroy()
    {
        CollectableManager.Instance.OnCollectableCollected -= UpdateUI;
    }

    private void UpdateUI()
    {
        collectibleText.text = $"Collectibles remaining: {CollectableManager.Instance.GetCount()}";
    }
}