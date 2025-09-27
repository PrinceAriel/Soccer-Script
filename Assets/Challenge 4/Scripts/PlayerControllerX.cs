using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    private Rigidbody playerRb;
    private float speed = 500;
    private GameObject focalPoint;

    [Header("Powerup Settings")]
    public bool hasPowerup; // Made public so SpawnManager can track it
    public GameObject powerupIndicator;
    public int powerUpDuration = 5;
    private float normalStrength = 10; // how hard to hit enemy without powerup
    private float powerupStrength = 25; // how hard to hit enemy with powerup

    [Header("Turbo Boost Settings")]
    public float turboBoostMultiplier = 2f; // Speed multiplier during boost
    public float turboBoostDuration = 0.5f; // How long the boost lasts
    public float turboBoostCooldown = 2f; // Cooldown between boosts
    public float turboImpactMultiplier = 3f; // Extra knockback when hitting enemies during boost
    public ParticleSystem turboParticles; // Particle effect for turbo
    private bool isBoosting = false;
    private bool canBoost = true;
    private float currentSpeedMultiplier = 1f;
    
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
        
        // Try to find the Smoke_Particle object if not assigned
        if (turboParticles == null)
        {
            GameObject smokeParticle = GameObject.Find("Smoke_Particle");
            if (smokeParticle != null)
            {
                turboParticles = smokeParticle.GetComponent<ParticleSystem>();
                if (turboParticles != null)
                {
                    turboParticles.Stop(); // Make sure it's not playing at start
                }
            }
        }
    }

    void Update()
    {
        // Add force to player in direction of the focal point (and camera)
        float verticalInput = Input.GetAxis("Vertical");
        
        // Get forward direction and project it onto the horizontal plane
        Vector3 forwardDirection = focalPoint.transform.forward;
        forwardDirection.y = 0; // Remove vertical component
        forwardDirection.Normalize(); // Normalize to maintain speed
        
        // Apply movement with current speed multiplier (affected by turbo boost)
        playerRb.AddForce(forwardDirection * verticalInput * speed * currentSpeedMultiplier * Time.deltaTime);
        
        // Keep player grounded (prevent flying up)
        if (transform.position.y > 1.5f)
        {
            Vector3 pos = transform.position;
            pos.y = 1.5f;
            transform.position = pos;
            
            // Zero out upward velocity if too high
            if (playerRb.velocity.y > 0)
            {
                Vector3 vel = playerRb.velocity;
                vel.y = 0;
                playerRb.velocity = vel;
            }
        }

        // Set powerup indicator position to beneath player
        powerupIndicator.transform.position = transform.position + new Vector3(0, -0.6f, 0);

        // Check for turbo boost input
        if (Input.GetKeyDown(KeyCode.Space) && canBoost && !isBoosting)
        {
            StartCoroutine(TurboBoost());
        }
    }

    // Coroutine for turbo boost
    IEnumerator TurboBoost()
    {
        isBoosting = true;
        canBoost = false;
        
        // Start boost effect
        currentSpeedMultiplier = turboBoostMultiplier;
        
        // Start particle effect
        if (turboParticles != null)
        {
            turboParticles.Play();
        }
        
        // Apply instant impulse for immediate boost feeling (HORIZONTAL ONLY)
        Vector3 boostDirection = focalPoint.transform.forward * Input.GetAxis("Vertical");
        boostDirection.y = 0; // Remove vertical component
        
        if (boostDirection.magnitude > 0.1f)
        {
            boostDirection.Normalize(); // Normalize after removing Y component
            // Reduced impulse force to prevent flying
            playerRb.AddForce(boostDirection * speed * 0.2f, ForceMode.Impulse);
        }
        
        Debug.Log("Turbo Boost Activated!");
        
        // Wait for boost duration
        yield return new WaitForSeconds(turboBoostDuration);
        
        // End boost effect
        currentSpeedMultiplier = 1f;
        isBoosting = false;
        
        // Stop particle effect
        if (turboParticles != null)
        {
            turboParticles.Stop();
        }
        
        Debug.Log("Turbo Boost Ended");
        
        // Wait for cooldown
        yield return new WaitForSeconds(turboBoostCooldown);
        
        canBoost = true;
        Debug.Log("Turbo Boost Ready!");
    }

    // If Player collides with powerup, activate powerup
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Powerup"))
        {
            Destroy(other.gameObject);
            hasPowerup = true;
            powerupIndicator.SetActive(true);
            StartCoroutine(PowerupCooldown()); // ← THIS LINE STARTS THE TIMER!
            Debug.Log("Powerup collected! Duration: " + powerUpDuration + " seconds");
        }
    }

    // Coroutine to count down powerup duration
    IEnumerator PowerupCooldown()
    {
        yield return new WaitForSeconds(powerUpDuration);
        hasPowerup = false;
        powerupIndicator.SetActive(false);
        Debug.Log("Powerup expired!");
    }

    // If Player collides with enemy
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Rigidbody enemyRigidbody = other.gameObject.GetComponent<Rigidbody>();
            // Calculate direction away from player
            Vector3 awayFromPlayer = other.gameObject.transform.position - transform.position;
            awayFromPlayer.y = 0; // Keep force horizontal to prevent enemies flying upward
            awayFromPlayer = awayFromPlayer.normalized;
            
            float knockbackForce = normalStrength;
            
            // Apply different force based on power-up state
            if (hasPowerup)
            {
                knockbackForce = powerupStrength;
            }
            
            // TURBO BOOST SUPER KNOCKBACK
            if (isBoosting)
            {
                knockbackForce *= turboImpactMultiplier; // Multiply force during turbo
                Debug.Log($"TURBO IMPACT! Force: {knockbackForce}");
                
                // Add slight upward force for dramatic effect during turbo hit
                awayFromPlayer.y = 0.3f;
            }
            
            // Apply the calculated force
            enemyRigidbody.AddForce(awayFromPlayer * knockbackForce, ForceMode.Impulse);
        }
    }
}