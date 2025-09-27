using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManagerX : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject powerupPrefab;

    private float spawnRangeX = 10;
    private float spawnZMin = 15; // set min spawn Z
    private float spawnZMax = 25; // set max spawn Z

    public int enemyCount;
    public int waveCount = 1;
    public int powerupCount;

    [Header("Difficulty Settings")]
    public float baseEnemySpeed = 20f; // Starting enemy speed
    public float speedIncreasePerWave = 2f; // How much faster enemies get each wave
    public float maxEnemySpeed = 50f; // Cap the maximum speed

    [Header("Powerup Settings")]
    public bool spawnPowerupOnExpiry = true; // Auto-spawn powerup when player's expires
    private PlayerControllerX playerController;
    private bool lastPowerupState = false; // Track when powerup expires

    public GameObject player; 

    void Start()
    {
        // Display initial difficulty settings
        Debug.Log($"Starting Game - Base Enemy Speed: {baseEnemySpeed}, Speed Increase Per Wave: {speedIncreasePerWave}");
        
        // Get reference to player controller for powerup tracking
        if (player != null)
        {
            playerController = player.GetComponent<PlayerControllerX>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        // FIXED: Count ENEMIES instead of POWERUPS
        enemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
        powerupCount = GameObject.FindGameObjectsWithTag("Powerup").Length;

        if (enemyCount == 0)
        {
            SpawnEnemyWave(waveCount);
        }

        // Check if player's powerup expired and spawn a new one
        if (spawnPowerupOnExpiry && playerController != null)
        {
            // Detect when powerup expires (goes from true to false)
            if (lastPowerupState == true && playerController.hasPowerup == false)
            {
                // Only spawn if there aren't already powerups in the scene
                if (powerupCount == 0)
                {
                    SpawnSinglePowerup();
                    Debug.Log("Spawned replacement powerup after expiry");
                }
            }
            lastPowerupState = playerController.hasPowerup;
        }
    }

    // Generate random spawn position for powerups and enemy balls
    Vector3 GenerateSpawnPosition()
    {
        float xPos = Random.Range(-spawnRangeX, spawnRangeX);
        float zPos = Random.Range(spawnZMin, spawnZMax);
        return new Vector3(xPos, 0, zPos);
    }

    void SpawnEnemyWave(int enemiesToSpawn)
    {
        Vector3 powerupSpawnOffset = new Vector3(0, 0, -15); // make powerups spawn at player end

        // Calculate current wave's enemy speed
        float currentEnemySpeed = baseEnemySpeed + (speedIncreasePerWave * (waveCount - 1));
        currentEnemySpeed = Mathf.Min(currentEnemySpeed, maxEnemySpeed); // Cap at max speed
        
        Debug.Log($"Wave {waveCount}: Spawning {enemiesToSpawn} enemies with speed {currentEnemySpeed}");

        // IMPROVED: Spawn powerups based on wave count
        int powerupsToSpawn = waveCount; // Wave 1 = 1 powerup, Wave 2 = 2 powerups, etc.
        int existingPowerups = GameObject.FindGameObjectsWithTag("Powerup").Length;
        
        // Only spawn powerups if there are fewer than the wave requires
        if (existingPowerups < powerupsToSpawn)
        {
            int powerupsNeeded = powerupsToSpawn - existingPowerups;
            Debug.Log($"Wave {waveCount}: Spawning {powerupsNeeded} powerups (Total for wave: {powerupsToSpawn})");
            
            for (int i = 0; i < powerupsNeeded; i++)
            {
                // Spread powerups around the player's area with some randomization
                Vector3 randomOffset = new Vector3(Random.Range(-5f, 5f), 0, Random.Range(-5f, 5f));
                Instantiate(powerupPrefab, GenerateSpawnPosition() + powerupSpawnOffset + randomOffset, powerupPrefab.transform.rotation);
            }
        }

        // Spawn enemy balls based on wave number
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            GameObject enemy = Instantiate(enemyPrefab, GenerateSpawnPosition(), enemyPrefab.transform.rotation);
            
            // Set the enemy's speed based on the current wave
            EnemyX enemyScript = enemy.GetComponent<EnemyX>();
            if (enemyScript != null)
            {
                enemyScript.speed = currentEnemySpeed;
            }
        }

        waveCount++;
        ResetPlayerPosition(); // put player back at start
    }

    // Helper method to spawn a single powerup (used for expiry respawn)
    void SpawnSinglePowerup()
    {
        Vector3 powerupSpawnOffset = new Vector3(0, 0, -15);
        Vector3 randomOffset = new Vector3(Random.Range(-5f, 5f), 0, Random.Range(-5f, 5f));
        Instantiate(powerupPrefab, GenerateSpawnPosition() + powerupSpawnOffset + randomOffset, powerupPrefab.transform.rotation);
    }

    // Move player back to position in front of own goal
    void ResetPlayerPosition()
    {
        player.transform.position = new Vector3(0, 1, -7);
        player.GetComponent<Rigidbody>().velocity = Vector3.zero;
        player.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
    }
}