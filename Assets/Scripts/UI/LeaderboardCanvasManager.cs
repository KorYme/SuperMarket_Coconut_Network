using System.Collections.Generic;
using UnityEngine;

public class LeaderboardCanvasManager : BasicManager
{
    public static LeaderboardCanvasManager Instance;
    
    [SerializeField] private CanvasGroup leaderboardCanvas;
    [SerializeField] private LeaderboardUnit leaderboardUnitPrefab;
    [SerializeField] private Transform leaderboardUnitParent;
    
    private List<LeaderboardUnit> leaderboardUnits = new List<LeaderboardUnit>();
    
    protected override void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        base.Awake();
        leaderboardCanvas.alpha = 0;
        for (int i = 0; i < NetworkConstants.MAX_PLAYERS_NUMBER; i++)
        {
            leaderboardUnits.Add(Instantiate(leaderboardUnitPrefab, leaderboardUnitParent));
        }
    }

    protected override void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        base.OnDestroy();
    }

    public void OnLeaderboardReceived(LeaderboardPacketData data)
    {
        for (int i = 0; i < data.PlayerScores.Count; i++)
        {
            leaderboardUnits[i].SetPlayerData(data.PlayerScores[i]);
            leaderboardUnits[i].gameObject.SetActive(true);
        }
        for (int i = data.PlayerScores.Count; i < NetworkConstants.MAX_PLAYERS_NUMBER; i++)
        {
            leaderboardUnits[i].gameObject.SetActive(false);
        }
        leaderboardCanvas.alpha = 1;
    }

    public void OnServerStateChanged(ServerStateChangePacketData data)
    {
        if (data.CurrentServerState == ServerStateType.GameRunning)
        {
            leaderboardCanvas.alpha = 0;
        }
    }
}
