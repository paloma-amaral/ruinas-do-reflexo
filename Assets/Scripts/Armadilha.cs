using UnityEngine;

// armadilha: se o jogador encostar ele perde
public class Armadilha : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D outro)
    {
        Debug.Log("Trigger armadilha: " + outro.gameObject.name + " em " + outro.transform.position);
        if (outro.CompareTag("Jogador"))
        {
            GameManager.Instancia.Perder("O Jogador caiu na armadilha!");
        }
    }
}