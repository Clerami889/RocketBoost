using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Movement : MonoBehaviour
{
    [Tooltip("Thrust and Rotation")]
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;
    [SerializeField] float thrustForce = 10f;
    [SerializeField] float rotationForce = 10f;
    [Tooltip("Sound Effects")]
    [SerializeField] AudioClip mainEngineSound;
    Rigidbody rb;
    AudioSource audioSource;

    [SerializeField] ParticleSystem mainEngineParticles;

    [SerializeField] ParticleSystem leftBoosterParticles;
    [SerializeField] ParticleSystem rightBoosterParticles;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }


    void Update()
    {

    }

    void FixedUpdate()
    {
        ProcessThrust();
        ProcessRotation();
    }

    private void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            StartThrusting();
        }
        else
        {
            StopThrusting();
        }
    }

    private void StartThrusting()
    {
        rb.AddRelativeForce(Vector3.up * thrustForce * Time.fixedDeltaTime);
        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(mainEngineSound);
        }

        if (!mainEngineParticles.isPlaying)
        {
            mainEngineParticles.Play();
        }
    }
    private void StopThrusting()
    {
        mainEngineParticles.Stop();
        audioSource.Stop();
    }

    private void ProcessRotation()
    {
        float rotationInput = rotation.ReadValue<float>();
        if (rotationInput < 0)
        {
            RotateRight();

        }
        else if (rotationInput > 0)
        {
            RotateLeft();
        }
        else
        {
            StopRotation();
        }
    }

    private void RotateRight()
    {
        ApplyRotation(rotationForce);
        if (!rightBoosterParticles.isPlaying)
        {
            leftBoosterParticles.Stop();
            rightBoosterParticles.Play();
        }
    }

    private void RotateLeft()
    {
        ApplyRotation(-rotationForce);
        if (!leftBoosterParticles.isPlaying)
        {
            rightBoosterParticles.Stop();
            leftBoosterParticles.Play();
        }
    }
    private void StopRotation()
    {
        leftBoosterParticles.Stop();
        rightBoosterParticles.Stop();
    }

    private void ApplyRotation(float rotationForce2)
    {
        rb.freezeRotation = true;
        transform.Rotate(Vector3.forward * rotationForce2 * Time.fixedDeltaTime);
        rb.freezeRotation = false;
    }
}
