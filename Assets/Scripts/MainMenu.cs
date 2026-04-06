using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private LeaderboardManager leaderboardManager;

    void Start()
    {
        // Ensure FirebaseManager exists
        if (FirebaseManager.Instance == null)
        {
            GameObject firebaseObj = new GameObject("FirebaseManager");
            firebaseObj.AddComponent<FirebaseManager>();
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }
}
