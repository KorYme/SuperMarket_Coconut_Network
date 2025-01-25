using TMPro;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private ENetClient netClient;
    [SerializeField] private ENetServer netServer;
    [SerializeField] private TMP_InputField inputField;
    
    public void StartClient()
    {
        Instantiate(netClient)?.Connect(inputField.text);
    }

    public void StartServer()
    {
        Instantiate(netServer);
    }
}
