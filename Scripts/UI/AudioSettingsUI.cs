using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    public Button toggleButton;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;
    public Image buttonImage;

    private void Start()
    {
        if (toggleButton != null)
            toggleButton.onClick.AddListener(ToggleAudio);

        UpdateButtonImage();
    }

    private void OnDestroy()
    {
        if (toggleButton != null)
            toggleButton.onClick.RemoveListener(ToggleAudio);
    }

    private void ToggleAudio()
    {
        if (AudioManager.instance == null)
            return;

        AudioManager.instance.ToggleMute();
        UpdateButtonImage();
    }

    private void UpdateButtonImage()
    {
        if (buttonImage == null || AudioManager.instance == null)
            return;

        buttonImage.sprite = AudioManager.instance.IsMuted()
            ? soundOffSprite
            : soundOnSprite;
    }
}
