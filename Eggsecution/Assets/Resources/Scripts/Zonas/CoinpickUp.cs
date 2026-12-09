using UnityEngine;

public class CoinpickUp : MonoBehaviour
{
    [SerializeField] private int _value = 1;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponentInParent<PlayerMovement>() == null) return;

        RunData.AddCoins(_value);
        Destroy(gameObject);


    }
}

