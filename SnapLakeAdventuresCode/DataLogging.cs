using UnityEngine;

public class DataLogging : MonoBehaviour
{
    public static DataLogging currentLog = new DataLogging();
    public static void Reset() => currentLog = new DataLogging();

    // Data to include in the log.
    //Timers
    public float timeToGetToNPC;
    public float timeToGetToMiddleMap;
    public float timeToGetToWaterfall;
    public float timeToFirstPhoto;
    public float totalPlayTime;

    public float timeToFirstSubmission;
    public float timeToCompleteQuest1;
    public float timeToCompleteQuest2;
    public float timeToCompleteQuest3;

    //Photos Taken
    public int photosTaken;

    public string BuildLogString()
    {
        return
        $"```Game Log\n" +
        $"User ID: {SystemInfo.deviceUniqueIdentifier.Substring(0, 4)}\n" +
        $"Time Played: {Time.realtimeSinceStartup}\n" +
        $"Time To Get To NPC: {timeToGetToNPC}\n" +
        $"Time To Get To Middle Map: {timeToGetToMiddleMap}\n" +
        $"Time To Get To Waterfall: {timeToGetToWaterfall}\n" +
        $"Time To First Photo: {timeToFirstPhoto}\n" +
        $"Photos Taken: {photosTaken}\n" +
        $"Quest Stats" +
        $"First Photo Submitted: {timeToFirstSubmission}\n" +
        $"Time To Complete Quest 1: {timeToCompleteQuest1}\n" +
        $"Time To Complete Quest 2: {timeToCompleteQuest2}\n" +
        $"Time To Complete Quest 3: {timeToCompleteQuest3}\n" +
        $"```";
    }
}
