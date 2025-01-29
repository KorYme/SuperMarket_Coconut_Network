using System;

// This enum must have a maximum of 16 possibilities (for serialization purpose)
public enum ServerStateType : byte
{
    WaitingForPlayersConnection, // Not enough players connected to launch a game
    WaitingForPlayersReady, // Waiting for all players to send a ReadyPacket (launch after some time not to wait disconnected player ?)(still need to determine this packet)
    LaunchingGame, // Simple timer sent to clients with the moment the game will be launched
    GameRunning, // Players connected at the beginning of this phase are playing, others are waiting for the game to end
    GameEnded, // Send Leaderboard to all players and play next state in X seconds
}


public class ServerStateMachine
{
    public ServerStateType StateType { get; private set; }
    
    // States
    private WaitingForPlayersConnectionState waitingForPlayersConnectionState;
    private WaitingForPlayersReadyState waitingForPlayersReadyState;
    private LaunchingGameState launchingGameState;
    private GameRunningState gameRunningState;
    private GameEndedState gameEndedState;

    public ServerStateMachine(ENetServer server, ServerStateType initialState = ServerStateType.WaitingForPlayersConnection)
    {
        waitingForPlayersConnectionState = new WaitingForPlayersConnectionState(server, this);
        waitingForPlayersReadyState = new WaitingForPlayersReadyState(server, this);
        launchingGameState = new LaunchingGameState(server, this);
        gameRunningState = new GameRunningState(server, this);
        gameEndedState = new GameEndedState(server, this);
        
        StateType = initialState;
        GetState(StateType).StartState(StateType);
    }

    public void Update(float deltaTime)
    {
        GetState(StateType).Update(deltaTime);
    }

    public void ChangeState(ServerStateType newState)
    {
        if (newState == StateType) return;
        GetState(StateType).StopState(newState);
        ServerStateType oldState = StateType;
        StateType = newState;
        GetState(StateType).StartState(oldState);
    }

    private ServerState GetState(ServerStateType state)
    {
        return state switch
        {
            ServerStateType.WaitingForPlayersConnection => waitingForPlayersConnectionState,
            ServerStateType.WaitingForPlayersReady => waitingForPlayersReadyState,
            ServerStateType.LaunchingGame => launchingGameState,
            ServerStateType.GameRunning => gameRunningState,
            ServerStateType.GameEnded => gameEndedState,
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, null)
        };
    }
}

public abstract class ServerState
{
    protected ENetServer server;
    protected ServerStateMachine stateMachine;

    public abstract void StartState(ServerStateType previousState);

    public virtual void Update(float deltaTime){}

    public abstract void StopState(ServerStateType nextState);
}

public class WaitingForPlayersConnectionState : ServerState
{
    public WaitingForPlayersConnectionState(ENetServer serverRef, ServerStateMachine stateMachineRef)
    {
        server = serverRef;
        stateMachine = stateMachineRef;
    }

    public override void StartState(ServerStateType previousState)
    {
        server.OnClientConnected += OnClientConnected;
    }

    public override void StopState(ServerStateType nextState)
    {
        server.OnClientConnected -= OnClientConnected;
    }
    
    private void OnClientConnected()
    {
        if (server.Clients.Count > NetworkConstants.MINIMUM_PLAYERS_READY)
        {
            stateMachine.ChangeState(ServerStateType.WaitingForPlayersReady);
        }
    }
}

public class WaitingForPlayersReadyState : ServerState
{
    public WaitingForPlayersReadyState(ENetServer serverRef, ServerStateMachine stateMachineRef)
    {
        server = serverRef;
        stateMachine = stateMachineRef;
    }

    public override void StartState(ServerStateType previousState)
    {
        if (previousState == ServerStateType.WaitingForPlayersConnection)
        {
            // Display UI with ready button for all clients
        }
        server.OnPlayerReadyPacketReceived += OnPlayerReadyPacketReceived;
    }

    public override void StopState(ServerStateType nextState)
    {
        if (nextState == ServerStateType.WaitingForPlayersConnection)
        {
            // Hide UI with ready button for all clients
        }
        server.OnPlayerReadyPacketReceived -= OnPlayerReadyPacketReceived;
    }
    
    private void OnPlayerReadyPacketReceived(PlayerReadyPacketData data)
    {
        if (!data.IsReady) return;
        if (server.Clients.Count > NetworkConstants.MINIMUM_PLAYERS_READY)
        {
            
        }
    }
}

public class LaunchingGameState : ServerState
{
    public LaunchingGameState(ENetServer serverRef, ServerStateMachine stateMachineRef)
    {
        server = serverRef;
        stateMachine = stateMachineRef;
    }

    public override void StartState(ServerStateType previousState)
    {
        server.OnClientDisconnected += OnClientDisconnected;
    }

    public override void Update(float deltaTime)
    {
        
    }

    public override void StopState(ServerStateType nextState)
    {
        if (nextState == ServerStateType.GameRunning)
        {
            // Hide UI with ready button for all clients
        }
        server.OnClientDisconnected -= OnClientDisconnected;
    }
    
    private void OnClientDisconnected()
    {
        ./
    }
}

public class GameRunningState : ServerState
{
    public GameRunningState(ENetServer serverRef, ServerStateMachine stateMachineRef)
    {
        server = serverRef;
        stateMachine = stateMachineRef;
    }

    public override void StartState(ServerStateType previousState)
    {
    }

    public override void StopState(ServerStateType nextState)
    {
    }
}

public class GameEndedState : ServerState
{
    public GameEndedState(ENetServer serverRef, ServerStateMachine stateMachineRef)
    {
        server = serverRef;
        stateMachine = stateMachineRef;
    }

    public override void StartState(ServerStateType previousState)
    {
    }

    public override void StopState(ServerStateType nextState)
    {
    }
}