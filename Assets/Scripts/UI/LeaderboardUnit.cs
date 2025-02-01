using TMPro;
using UnityEngine;

public class LeaderboardUnit : MonoBehaviour
{
    [SerializeField] private TMP_Text _playerName;
    [SerializeField] private TMP_Text _playerScore;

    public void SetPlayerData(LeaderboardPacketData.PlayerScoreData data)
    {
        _playerName.text = data.PlayerName;
        _playerScore.text = $"({data.PlayerScore}pts)";
    }
}
