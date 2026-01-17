using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameOnTouch : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EndGame();
        }
    }

    void EndGame()
    {
        Debug.Log("GAME OVER");

        // Option 1: Stop play mode (Editor only)
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit(); // build only
#endif
    }
}

