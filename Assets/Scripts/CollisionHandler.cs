using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
public class CollisionHandler : MonoBehaviour
{
    [Tooltip("Level Load Delay")]
    [SerializeField] private float levelLoadDelay = 1.5f;
    [Tooltip("Level Sound")]
    [SerializeField] private AudioClip crashSound;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private ParticleSystem crashParticles;
    [SerializeField] private ParticleSystem winParticles;

    bool isControllable = true;
    bool isColliding = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        isControllable = true;
    }

    void Update()
    {
        RespondToDebugKeys();
    }
    AudioSource audioSource;
    private void OnCollisionEnter(Collision collision)
    {
        if (!isControllable || !isColliding)
        {
            return;
        }


        switch (collision.gameObject.tag)
        {
            case "Friendly":
                break;
            case "Finish":
                NextLevelSequence();
                break;
            case "Fuel":
                Debug.Log("Fuel Collected!");
                break;
            default:
                StartCrashSequence();
                break;
        }
    }

    void NextLevelSequence()
    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(winSound);
        winParticles.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("LoadNextLevel", levelLoadDelay);
    }
    void StartCrashSequence()

    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(crashSound);
        crashParticles.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadLevel", levelLoadDelay);
    }

    void ReloadLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    void LoadNextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;
        if (nextSceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            nextSceneIndex = 0;
        }
        SceneManager.LoadScene(nextSceneIndex);
    }

    void RespondToDebugKeys()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            LoadNextLevel();
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
            isColliding = !isColliding;
        }
    }
}
