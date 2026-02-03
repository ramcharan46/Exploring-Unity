using UnityEngine;
using System.Collections;

// This script should be attached to the WEAPON
public class ShadowStrikeDagger : MonoBehaviour
{
    [Header("References")]
    // --- NEW ---
    // Assign your Player object in the Inspector
    public GameObject playerObject; 

    [Header("Ability Settings")]
    public KeyCode abilityKey = KeyCode.B;
    public float delayBetweenKills = 0.3f;
    public float distanceBehind = 1.5f;
    public AudioClip teleportSound; // Assign your teleport sound effect here in the Inspector

    [Header("Ability State")]
    public bool isSwinging = false; 

    // --- NEW: These components will be fetched from the playerObject ---
    private AudioSource audioSource;
    private CharacterController controller; 
    
    private Vector3 originalPosition; // To store where the player started
    
    void Start()
    {
        // --- NEW ---
        // We get the components from the player, not this weapon
        if (playerObject == null)
        {
            Debug.LogError("CRITICAL ERROR: Player Object is not assigned to ShadowStrikeDagger script!");
            return;
        }

        // Try to get the components from the assigned Player Object
        audioSource = playerObject.GetComponent<AudioSource>();
        controller = playerObject.GetComponent<CharacterController>();

        // Check if the player has the required components
        if (audioSource == null)
        {
            Debug.LogWarning("No AudioSource found on the Player Object! Adding one.");
            audioSource = playerObject.AddComponent<AudioSource>();
        }
        if (controller == null)
        {
            Debug.LogWarning("No CharacterController found on the Player Object! Player movement will not be disabled during the ability.");
        }
    }

    void Update()
    {
        // Don't do anything if the player isn't set
        if (playerObject == null) return; 

        // Check for key press and if the ability is already running
        if (Input.GetKeyDown(abilityKey) && !isSwinging)
        {
            StartCoroutine(ExecuteShadowStrike());
        }
    }

    private IEnumerator ExecuteShadowStrike()
    {
        isSwinging = true; // Set ability to active
        
        // Disable the PLAYER's movement controller so they can't move
        if (controller != null)
        {
            controller.enabled = false;
        }

        // --- 1. Store the PLAYER's starting position ---
        originalPosition = playerObject.transform.position;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        if (enemies.Length == 0)
        {
            Debug.Log("No enemies found to strike.");
            isSwinging = false; // Reset ability state
            
            // Re-enable the PLAYER's controller if we exit early
            if (controller != null)
            {
                controller.enabled = true;
            }
            yield break;
        }

        Debug.Log($"Found {enemies.Length} enemies. Executing strike...");

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null)
            {
                continue;
            }

            // --- 2. Teleport the PLAYER ---
            Vector3 targetPosition = enemy.transform.position - (enemy.transform.forward * distanceBehind);
            playerObject.transform.position = targetPosition;
            
            // --- 3. Play Sound from the PLAYER---
            if (audioSource != null && teleportSound != null)
            {
                audioSource.PlayOneShot(teleportSound);
            }
            
            // --- 4. Make the PLAYER Look at Enemy ---
            playerObject.transform.LookAt(enemy.transform);

            // --- 5. "Kill" Enemy ---
            // Get the enemy's script and tell it to destroy itself
            CollisionDetection enemyScript = enemy.GetComponent<CollisionDetection>(); 
            
            if (enemyScript != null)
            {
                // This triggers the 'isSwinging' variable on the ENEMY's script
                enemyScript.isSwinging = true; 
            }
            else
            {
                Debug.LogWarning($"Could not find 'Enemy' script on {enemy.name}");
            }
            
            // --- 6. Wait ---
            yield return new WaitForSeconds(delayBetweenKills);
        }
        
        Debug.Log("Shadow Strike complete. Returning to start position.");

        // --- 7. Teleport PLAYER back to the original position ---
        playerObject.transform.position = originalPosition;
        if (audioSource != null && teleportSound != null)
        {
            // Play the sound one last time for the return
            audioSource.PlayOneShot(teleportSound);
        }

        isSwinging = false; // Reset ability state
        
        // Re-enable the PLAYER's movement controller
        if (controller != null)
        {
            controller.enabled = true;
        }
    }
}

