using UnityEngine;

// zona de luz: se o reflexo encostar ele perde
public class ZonaDeLuz : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Reflexo"))
        {
            GameManager.Instancia.Perder("O Reflexo foi apagado pela luz!");
        }
    }
}