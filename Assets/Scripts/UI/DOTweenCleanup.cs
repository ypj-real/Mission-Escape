using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class DOTweenCleanup
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        DOTween.KillAll();                              // leftovers from the previous run
        SceneManager.sceneUnloaded -= OnSceneUnloaded;  // avoid double subscription
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    static void OnSceneUnloaded(Scene scene) { DOTween.KillAll(); }
}