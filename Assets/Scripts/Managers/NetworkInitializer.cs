using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkInitializer : MonoBehaviour
{
    [SerializeField] private ENetClient netClient;
    [SerializeField] private ENetServer netServer;
    [SerializeField] private TMP_InputField addressInputField;
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private string menuSceneName;
    [SerializeField] private string gameSceneName;

    private void Start()
    {
        SceneManager.LoadScene(gameSceneName, LoadSceneMode.Additive);
    }

    public void StartClient()
    {
        ENetClient client = Instantiate(netClient);
        if (client.Connect(addressInputField.text, nameInputField.text))
        {
            DontDestroyOnLoad(client.gameObject);
            SceneManager.UnloadSceneAsync(menuSceneName);
        }
        else
        {
            Destroy(client.gameObject);
        }
    }

    public void StartServer()
    {
        ENetServer server = Instantiate(netServer);
        if (server.StartServer())
        {
            DontDestroyOnLoad(server.gameObject);
            SceneManager.UnloadSceneAsync(menuSceneName);
        }
        else
        {
            Destroy(server.gameObject);
        }
    }
}
