using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private ENetClient netClient;
    [SerializeField] private ENetServer netServer;
    [SerializeField] private TMP_InputField inputField;
    
    public void StartClient()
    {
        Instantiate(netClient)?.Connect(inputField.text);
        SceneManager.LoadScene("ClientScene");
    }

    public void StartServer()
    {
        Instantiate(netServer);
    }
}
