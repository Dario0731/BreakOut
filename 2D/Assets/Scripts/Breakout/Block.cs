using UnityEngine;
using UnityEngine.SceneManagement;

public class Block : MonoBehaviour
{
    private static bool isChangingLevel = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isChangingLevel) return;

        int remainingBlocks = GameObject.FindGameObjectsWithTag("Block").Length;

        Debug.Log("Bloques antes de destruir este: " + remainingBlocks);

        Destroy(gameObject);

        if (remainingBlocks == 1)
        {
            isChangingLevel = true;

            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            int nextSceneIndex = currentSceneIndex + 1;

            Debug.Log("Escena actual index: " + currentSceneIndex);
            Debug.Log("Siguiente escena index: " + nextSceneIndex);
            Debug.Log("Total escenas en build: " + SceneManager.sceneCountInBuildSettings);

            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                Debug.Log("Juego completado");
            }
        }
    }

    private void OnEnable()
    {
        isChangingLevel = false;
    }
}