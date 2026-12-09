
using UnityEngine;

public class Collectible : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            Debug.Log("Collected coin: " + gameObject.name);

            LevelManager.instance.CollectItem();

            Destroy(gameObject);
        }
    }
}

