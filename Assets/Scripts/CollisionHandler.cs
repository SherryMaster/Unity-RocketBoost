using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{

    [SerializeField] float levelLoadDelay = 2f;
    [SerializeField] AudioClip crashAudio;
    [SerializeField] AudioClip victoryAudio;
    [SerializeField] ParticleSystem explosionParticles;
    [SerializeField] ParticleSystem victoryParticles;

    // Constants
    const string RESPAWN = "Respawn";
    const string FINISH = "Finish";
    const string FUEL = "Fuel";

    // Components
    Movement movement;
    AudioSource audioSource;

    // States
    bool levelLoadStarted = false;
    bool isControllable = true;
    bool isCollidable = true;

    // Unity's Callbacks
    private void Start()
    {
        movement = GetComponent<Movement>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        RespondToDebugKeys();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!isCollidable || !isControllable) return;
        switch (other.gameObject.tag)
        {
            default:
                StartCrashSequence();
                break;
            case FINISH:
                StartVictorySequence();
                break;
            case RESPAWN:
                break;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        switch (other.gameObject.tag)
        {
            case FUEL:
                Destroy(other.gameObject);
                break;
        }
    }

    // Methods
    void LoadNextLevel()
    {
        if (!levelLoadStarted)
        {
            levelLoadStarted = true;
            int sceneIndex = GetCurrentSceneIndex();
            sceneIndex++;
            if (sceneIndex == SceneManager.sceneCountInBuildSettings)
            {
                sceneIndex = 0;
            }
            SceneManager.LoadScene(sceneIndex);
            levelLoadStarted = false;
        }
    }

    void StartVictorySequence()
    {
        isControllable = false;
        audioSource.Stop();
        GetComponent<Movement>().enabled = false;
        audioSource.PlayOneShot(victoryAudio);
        victoryParticles.Play();
        Invoke(nameof(LoadNextLevel), levelLoadDelay);
    }

    void StartCrashSequence()
    {
        isControllable = false;
        audioSource.Stop();
        GetComponent<Movement>().enabled = false;
        audioSource.PlayOneShot(crashAudio);
        explosionParticles.Play();
        Invoke(nameof(ResetLevel), levelLoadDelay);
    }

    void ResetLevel()
    {
        int currentSceneIndex = GetCurrentSceneIndex();
        SceneManager.LoadScene(currentSceneIndex);
    }

    void RespondToDebugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadNextLevel();
        }
        else if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            isCollidable = !isCollidable;
        }
    }

    private static int GetCurrentSceneIndex()
    {
        return SceneManager.GetActiveScene().buildIndex;
    }
}

