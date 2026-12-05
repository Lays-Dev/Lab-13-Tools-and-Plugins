using UnityEngine;
using GameAnalyticsSDK;

public class GameAnalyticsManager : MonoBehaviour
{
    private void Start()
    {
        GameAnalytics.Initialize();

        Debug.Log("GameAnalytics Initialized!");

        SendTestEvent();
    }

    public void SendTestEvent()
    {
        GameAnalytics.NewDesignEvent("WeatherSceneLoaded");

        Debug.Log("GameAnalytics Test Event Sent!");
    }
}

