using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkInitializer : MonoBehaviour
{
    [SerializeField] private ENetClient netClient;
    [SerializeField] private ENetServer netServer;
    [SerializeField] private TMP_InputField inputField;
    
    public void StartClient()
    {
        ENetClient client = Instantiate(netClient);
        if (client.Connect(inputField.text))
        {
            ENetClient.Instance = client;
            DontDestroyOnLoad(client.gameObject);
        }
        SceneManager.LoadScene("ClientScene");
    }

    public void StartServer()
    {
        ENetServer server = Instantiate(netServer);
        if (server.StartServer())
        {
            ENetServer.Instance = server;
            DontDestroyOnLoad(server.gameObject);
        }
        SceneManager.LoadScene("ServerScene");
    }
}
