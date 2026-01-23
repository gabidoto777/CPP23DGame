using UnityEngine;

public class EndGameOnTouch : MonoBehaviour
{
    private bool hasEnded = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasEnded) return;

        if (other.CompareTag("Player"))
        {
            hasEnded = true;
            EndGame();
        }
    }

    void EndGame()
    {
        Debug.Log("GAME OVER");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
