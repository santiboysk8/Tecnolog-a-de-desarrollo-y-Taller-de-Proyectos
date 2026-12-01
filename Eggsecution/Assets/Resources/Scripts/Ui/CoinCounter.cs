using TMPro;
using UnityEngine;


public class CoinCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text _coinText;

    private void OnEnable()
    {
        RunData.OnCoinsChanged += UpdateText;
        UpdateText(RunData._coins);  
    }

    private void OnDisable()
    {
        RunData.OnCoinsChanged -= UpdateText;
    }

    private void UpdateText(int coins)
    {
        _coinText.text = coins.ToString();
    }
}
