
using UnityEngine;

public class FishPickup : MonoBehaviour
{
    [SerializeField] private int points = 300;

    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || collected)
        {
            return;
        }

        // Find the ScoreManager on the Player
        ScoreManager scoreManager = other.GetComponent<ScoreManager>();

        if (scoreManager == null)
        {
            Debug.LogError("FishPickup: ScoreManager not found on Player.", other.gameObject);
            return;
        }

        // Prevent collecting the fish more than once
        collected = true;

        // Add points
        scoreManager.AddScore(points);

        Debug.Log($"{gameObject.name} collected! +{points} points");

        // Deactivate the fish
        gameObject.SetActive(false);
    }
}

