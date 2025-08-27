using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] float thrustPower = 200f;
    [SerializeField] float rotationPower = 10f;
    [Space]
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;
    [SerializeField] AudioClip mainEngine;
    [SerializeField] ParticleSystem thrustParticles;
    [SerializeField] ParticleSystem rightSideThrustParticles;
    [SerializeField] ParticleSystem leftSideThrustParticles;


    Rigidbody rb;
    AudioSource audioSource;

    // Callbacks
    private void OnEnable()
    {
        EnableMovements();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }
    private void Update()
    {
        HandleThrust();
        HandleRotation();
    }

    private void OnDisable()
    {
        DisableMovements();
        StopParticles();
    }

    // Methods
    private void HandleRotation()
    {
        if (rotation.IsPressed())
        {
            HandleRotationInput();
        }
        else
        {
            StopThrustParticles();
        }
    }

    private void StopThrustParticles()
    {
        leftSideThrustParticles.Stop();
        rightSideThrustParticles.Stop();
    }

    private void HandleRotationInput()
    {
        // For absolute rotation
        // transform.Rotate(Vector3.forward * rotationPower * rotation.ReadValue<float>() * Time.fixedDeltaTime);

        // For Physics Torque rotation
        float rotationDirection = rotation.ReadValue<float>();
        if (rotationDirection == 1)
        {
            rightSideThrustParticles.Play();
        }
        else
        {
            leftSideThrustParticles.Play();
        }
        rb.AddRelativeTorque(0, 0, rotationPower * rotation.ReadValue<float>() * Time.fixedDeltaTime);
    }

    private void HandleThrust()
    {
        if (thrust.IsPressed())
        {
            ApplyThrust();
        }
        else
        {
            StopThrustEffects();
        }
    }

    private void StopThrustEffects()
    {
        audioSource.Stop();
        thrustParticles.Stop();
    }

    private void ApplyThrust()
    {
        rb.AddRelativeForce(Vector3.up * thrustPower * Time.fixedDeltaTime);

        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(mainEngine);
        }

        thrustParticles.Play();
    }

    public void EnableMovements()
    {
        thrust.Enable();
        rotation.Enable();
    }

    public void DisableMovements()
    {
        thrust.Disable();
        rotation.Disable();
    }

    public void StopParticles()
    {
        thrustParticles.Stop();
        rightSideThrustParticles.Stop();
        leftSideThrustParticles.Stop();
    }
}
