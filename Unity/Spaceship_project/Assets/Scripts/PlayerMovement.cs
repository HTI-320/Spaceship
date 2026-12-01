using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float YawInput => yawInput;
    public float PitchInput => pitchInput;

    [Header("Movement")]
    public float moveSpeed = 20f;

    [Header("Rotation")]
    public float yawSpeed = 80f;
    public float pitchSpeed = 60f;

    [Header("Banking")]
    public float maxBankAngle = 50f;
    public float bankSmoothness = 4f;

    private float currentBank = 0f;
    private float yawInput;
    private float pitchInput;

    [Header("Boost Settings")]
    public Key boostKey = Key.Space;
    public float boostMultiplier = 3f;
    public float boostDuration = 3f;
    public float boostCooldown = 10f;
    public TMP_Text boostText;

    private float currentMultiplier = 1f;
    private bool canBoost = true;

    [Header("Boost Visual Effects")]
    public TrailRenderer[] boostTrails;
    public ParticleSystem[] thrusterParticles;
    public Light[] thrusterLights;
    public float normalStartSpeed = 5f;
    public float boostStartSpeed = 18f;
    public float normalLightIntensity = 2f;
    public float boostLightIntensity = 8f;
    public GameObject boostFX;


    void Start()
    {
        if (boostText != null)
        {
            boostText.text = "Boost: READY";
        }
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current != null && Keyboard.current[boostKey].wasPressedThisFrame && canBoost)
        {
            StartCoroutine(BoostRoutine());
        }

        yawInput = 0f;
        pitchInput = 0f;

        // Left joystick
        if (ArduinoInput.Instance != null)
        {
            Vector2 stick = ArduinoInput.Instance.Move1;
            yawInput = stick.x;
            pitchInput = stick.y;   // stick up = -1 = nose up (same as W). Use invertY1 if reversed.
        }

        // Keyboard fallback (overrides the joystick while a key is held)
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed)
                yawInput = -1f;

            if (Keyboard.current.dKey.isPressed)
                yawInput = 1f;

            if (Keyboard.current.wKey.isPressed)
                pitchInput = -1f;

            if (Keyboard.current.sKey.isPressed)
                pitchInput = 1f;
        }

        // Rotate spaceship
        transform.Rotate(
            pitchInput * pitchSpeed * Time.deltaTime,
            yawInput * yawSpeed * Time.deltaTime,
            0f,
            Space.Self
        );

        // Calculate banking
        float targetBank = yawInput * maxBankAngle;

        currentBank = Mathf.Lerp(
            currentBank,
            targetBank,
            bankSmoothness * Time.deltaTime
        );

        // Move forward if space key is pressed
        //if (Keyboard.current.spaceKey.isPressed)
       // {
        transform.position += transform.forward * moveSpeed * currentMultiplier * Time.deltaTime;
       // }
    }

    void LateUpdate()
    {
        // Apply bank to local Z axis
        transform.localRotation *= Quaternion.Euler(
            0f,
            0f,
            currentBank
        );
    }

    IEnumerator BoostRoutine()
    {
        canBoost = false;
        currentMultiplier = boostMultiplier; // Triples speed (3x)

        SetTrailsEmitting(true);
        SetThrusterFlare(true);

        if (boostText != null)
        {
            boostText.text = "Boost: ACTIVE!";
        }
        // instantiate the particle effect
        Instantiate(boostFX, transform.position, transform.rotation);
        // Keep triple speed for 3 seconds
        yield return new WaitForSeconds(boostDuration);

        // Return to normal speed
        currentMultiplier = 1f;

        SetTrailsEmitting(false);
        SetThrusterFlare(false);

        // 10-second cooldown countdown
        float cooldownTimer = boostCooldown;
        while (cooldownTimer > 0f)
        {
            if (boostText != null)
            {
                boostText.text = "Boost: " + cooldownTimer.ToString("F1") + "s";
            }

            cooldownTimer -= Time.deltaTime;
            yield return null;
        }

        canBoost = true;

        if (boostText != null)
        {
            boostText.text = "Boost: READY";
        }
    }

    void SetTrailsEmitting(bool state)
    {
        if (boostTrails == null) return;

        foreach (TrailRenderer trail in boostTrails)
        {
            if (trail != null)
            {
                trail.emitting = state;
            }
        }
    }

    void SetThrusterFlare(bool boosting)
    {
        if (thrusterParticles != null)
        {
            foreach (ParticleSystem ps in thrusterParticles)
            {
                if (ps == null) continue;
                var main = ps.main;
                main.startSpeed = boosting ? boostStartSpeed : normalStartSpeed;
            }
        }

        if (thrusterLights != null)
        {
            foreach (Light l in thrusterLights)
            {
                if (l != null)
                {
                    l.intensity = boosting ? boostLightIntensity : normalLightIntensity;
                }
            }
        }
    }

}