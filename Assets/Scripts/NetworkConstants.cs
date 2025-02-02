public static class NetworkConstants
{
    // Don't push this value above 16 (for serialization purpose)
    public const uint MAX_PLAYERS_NUMBER = 16;
    
    public const int NETWORK_PORT = 9947;
    
    public const float PHYSICS_UPDATE_RATE = 1.0f / 60.0f;
    public const float NETWORK_UPDATE_RATE = 1.0f / 45.0f;
    
    public const uint TARGET_JITTER_BUFFER_SIZE = 4;
    public const float JITTER_BUFFER_ADVANCEMENT_STEP = 0.05f;
    
    // Reconcialiation
    public const float MAX_PREDICTION_ERROR = 0.05f;
    
    // Server State Machine
    public const uint LAUNCHING_TIME_SECONDS = 5;
    public const uint GAME_TIME_SECONDS = 150;
    public const uint END_GAME_TIME_SECONDS = 5;
    
    public const uint MINIMUM_PLAYERS_READY = 2;

#if DEBUG_NETWORK_ISSUES
    public const int LAG_INCREMENTAL_VALUE = 25;
    public const int LAG_MAX_VALUE = 1000;
    public const int JITTER_INCREMENTAL_VALUE = 10;
    public const int JITTER_MAX_VALUE = 100;
    public const int DROP_INCREMENTAL_VALUE = 5;
    public const int DROP_MAX_VALUE = 100;
#endif
}
