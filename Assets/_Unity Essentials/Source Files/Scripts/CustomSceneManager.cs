using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class CustomSceneManager : MonoBehaviour
{
    public static CustomSceneManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().buildIndex != 0 && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            LoadScene(0);
        }
    }

    private void LoadScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
}
