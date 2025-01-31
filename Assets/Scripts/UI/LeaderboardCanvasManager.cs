using UnityEngine;

public class LeaderboardCanvasManager : BasicManager
{
    public static LeaderboardCanvasManager Instance;
    
    [SerializeField] private CanvasGroup leaderboardCanvas;
    [SerializeField] private LeaderboardUnit leaderboardUnitPrefab;
    [SerializeField] private Transform leaderboardUnitParent;
    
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
    }

    protected override void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        base.OnDestroy();
    }

    public void OnLeaderboardReceived(LeaderboardData data)
    {
        leaderboardCanvas.alpha = 1;
        foreach (LeaderboardData.PlayerScoreData scoreData in data.PlayerScores)
        {
            LeaderboardUnit unit = Instantiate(leaderboardUnitPrefab, leaderboardUnitParent);
            unit.SetPlayerData(scoreData);
        }
    }

    public void OnServerStateChanged(ServerStateChangePacketData data)
    {
        if (data.CurrentServerState == ServerStateType.GameRunning)
        {
            leaderboardCanvas.alpha = 0;
            while (leaderboardUnitParent.childCount != 0)
            {
                Destroy(leaderboardUnitParent.GetChild(0).gameObject);
            }
        }
    }
}
