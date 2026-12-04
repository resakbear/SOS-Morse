using UnityEngine;

public class RottenFishPickup : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || collected)
        {
            return;
        }

        PlayerController playerController = other.GetComponent<PlayerController>();

        if (playerController == null)
        {
            Debug.LogError("RottenFishPickup: PlayerController not found on Player.", other.gameObject);
            return;
        }

        collected = true;

        playerController.ApplySlowEffect();

        gameObject.SetActive(false);

        Debug.Log("Rotten fish collected! Player speed reduced for 2.5 seconds.");
    }
}