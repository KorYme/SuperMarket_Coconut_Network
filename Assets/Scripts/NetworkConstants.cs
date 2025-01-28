public static class NetworkConstants
{
    public const uint MAX_PLAYERS_NUMBER = 16; 
    public const int NETWORK_PORT = 9947; 
    public const float NETWORK_UPDATE_RATE = 1.0f / 10.0f;
    public const float PHYSICS_UPDATE_RATE = 1.0f / 30.0f;

#if DEBUG_NETWORK_ISSUES
    public const float LAG_INCREMENTAL_VALUE = 0.025f;
    public const float LAG_MAX_VALUE = 1f;
    public const float JITTER_INCREMENTAL_VALUE = 0.01f;
    public const float JITTER_MAX_VALUE = 0.1f;
    public const int DROP_INCREMENTAL_VALUE = 5;
    public const int DROP_MAX_VALUE = 100;
#endif
}
