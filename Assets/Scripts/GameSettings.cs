using UnityEngine;

// Persistent player settings (saved in PlayerPrefs).
public static class GameSettings
{
    const string VolumeKey = "MasterVolume";
    const string SensitivityKey = "MouseSensitivity";

    public static float MasterVolume
    {
        get { return PlayerPrefs.GetFloat(VolumeKey, 1f); }
        set { PlayerPrefs.SetFloat(VolumeKey, value); AudioListener.volume = value; }
    }

    public static float MouseSensitivity
    {
        get { return PlayerPrefs.GetFloat(SensitivityKey, 2f); }
        set { PlayerPrefs.SetFloat(SensitivityKey, value); }
    }

    public static void Apply() { AudioListener.volume = MasterVolume; }
}
