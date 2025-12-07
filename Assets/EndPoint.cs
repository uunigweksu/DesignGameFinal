using UnityEngine;

public class EndPoint : MonoBehaviour
{
    public GameObject winScreen;
    public GameObject loseScreen;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Time.timeScale = 0f;

            if (KeyCounter.instance != null && KeyCounter.instance.GetKeyCount() == 4)
            {
                winScreen.SetActive(true);
            }
            else
            {
                loseScreen.SetActive(true);
            }
        }
    }
}
