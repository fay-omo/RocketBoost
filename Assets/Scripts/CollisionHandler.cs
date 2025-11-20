using System;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float crashLevelLoadDelay = 2f;
    [SerializeField] float finishLevelLoadDelay = 2f;
    [SerializeField] AudioClip crashSfx;
    [SerializeField] AudioClip successSFX;
    [SerializeField] ParticleSystem successParticles;
    [SerializeField] ParticleSystem crashParticles;
    [SerializeField] InputAction nextLevelButton;
    [SerializeField] InputAction cheatButton;

    AudioSource audioSource;

    bool isControllable = true;
    bool isCollidable = true;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        isControllable = true;
    }

    void OnEnable()
    {
        nextLevelButton.Enable();
        cheatButton.Enable();
    }

    private void Update()
    {
        //RespondToDebugKeys();
        if (Keyboard.current.tabKey.isPressed)
        {
            RespondToDebugKeys();
        }
        else
        {
            return;
        }
    }

    private void RespondToDebugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame || nextLevelButton.WasPressedThisFrame() )
        {
            LoadAnotherLevel();
        }
        else if (Keyboard.current.cKey.wasPressedThisFrame || cheatButton.WasPressedThisFrame() )
        {
            Debug.Log("Pressed");
            isCollidable = !isCollidable;
        }
        else if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            ReloadLevel();
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!isControllable || !isCollidable) { return; }

        switch (other.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Don't worry about me, Carry on my friend.");
                break;
            case "Finish":
                startSuccessSequence();
                break;
            default:
                startCrashSequence();
                break;
        }        
    }

    void startCrashSequence()
    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(crashSfx);
        crashParticles.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadLevel", crashLevelLoadDelay);
    }

    void startSuccessSequence()
    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(successSFX);
        successParticles.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("LoadAnotherLevel", finishLevelLoadDelay);
    }

    void LoadAnotherLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int nextScene = currentScene + 1;

        if (nextScene == SceneManager.sceneCountInBuildSettings)
        {
            nextScene = 0;
        }

        SceneManager.LoadScene(nextScene);
    }

    void ReloadLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
}
