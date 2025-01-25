using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private ENetClient _netClient;
    [SerializeField] private ENetServer _netServer;
    
    public void StartClient()
    {
        Instantiate(_netClient);
    }

    public void StartServer()
    {
        Instantiate(_netServer);
    }
}
