using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Options panel: master volume + mouse sensitivity (saved with PlayerPrefs).
public class OptionsController : MonoBehaviour
{
    public Slider volumeSlider;
    public Slider sensitivitySlider;
    public TMP_Text volumeValue;
    public TMP_Text sensitivityValue;

    void Awake()
    {
        volumeSlider.onValueChanged.AddListener(v =>
        {
            GameSettings.MasterVolume = v;
            RefreshLabels();
            Pop(volumeValue);
        });
        sensitivitySlider.onValueChanged.AddListener(v =>
        {
            GameSettings.MouseSensitivity = v;
            RefreshLabels();
            Pop(sensitivityValue);
        });
    }

    void OnEnable()
    {
        volumeSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        sensitivitySlider.SetValueWithoutNotify(GameSettings.MouseSensitivity);
        RefreshLabels();
    }

    void RefreshLabels()
    {
        volumeValue.text = Mathf.RoundToInt(volumeSlider.value * 100f) + "%";
        sensitivityValue.text = sensitivitySlider.value.ToString("0.0");
    }

    static void Pop(TMP_Text label)
    {
        DOTween.Kill(label.transform);
        label.transform.localScale = Vector3.one;
        label.transform.DOPunchScale(Vector3.one * 0.15f, 0.2f, 4).SetId(label.transform).SetUpdate(true);
    }
}
