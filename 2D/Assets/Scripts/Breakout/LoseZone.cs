using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseZone : MonoBehaviour
{
    private bool isRestarting = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isRestarting) return;

        if (other.name == "Ball")
        {
            isRestarting = true;
            StartCoroutine(RestartLevel());
        }
    }
     private IEnumerator RestartLevel()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}