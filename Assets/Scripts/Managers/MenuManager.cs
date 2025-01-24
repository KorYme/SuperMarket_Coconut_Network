using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void StartClient()
    {
        SceneManager.LoadScene("ClientScene");
    }

    public void StartServer()
    {
        SceneManager.LoadScene("ServerScene");
    }
}
