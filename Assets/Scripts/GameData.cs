// Static container that carries the result of a run from GameScene to FeedbackScene.
public static class GameData
{
    public static bool Won;
    public static string FailureReason = "";
    public static int Score;
    public static float CompletionTime;
    public static int ObjectivesCompleted;
    public static int ObjectivesTotal = 3;
}
