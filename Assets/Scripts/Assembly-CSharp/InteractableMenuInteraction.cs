using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class InteractableMenuInteraction : InteractableBase
{
    public enum ButtonMode
    {
        NewGame = 0,
        Continue = 1
    }

    public SaveManager saveManager;
    public ButtonMode buttonMode;
    public string localizeID;
    public Text[] textLabels;
    public Image spriteRenderer;
    public AudioBase onHoverAudioBase;
    public AudioBase onLoseHoverAudioBase;
    public AudioBase delayedHoverAudioBase;

    // 0xcf2c70
    private void Start()
    {
        string text = Localization.Get(localizeID);
        foreach (Text textLabel in textLabels)
        {
            textLabel.text = text;
        }
    }

    // 0xcf2d34
    public override void Trigger()
    {
        switch (buttonMode)
        {
            case ButtonMode.NewGame:
                saveManager.NewGame();
                break;
            case ButtonMode.Continue:
                saveManager.Continue();
                break;
        }
    }

    // 0xcf2d74
    public override bool GetHover()
    {
        spriteRenderer.color = new Color(0.5f, 0.5f, 0.5f, 1f);
        if (delayedHoverAudioBase != null)
        {
            StartCoroutine("HoverAudioDelay");
        }
        if (onHoverAudioBase != null)
        {
            onHoverAudioBase.Play();
            return true;
        }
        return false;
    }

    // 0xcf2e70, MoveNext 0xcf3020
    private IEnumerator HoverAudioDelay()
    {
        yield return new WaitForSeconds(0.1f);
        delayedHoverAudioBase.Play();
    }

    // 0xcf2f04
    public override bool LoseHover()
    {
        if (delayedHoverAudioBase != null)
        {
            delayedHoverAudioBase.Stop();
            StopCoroutine("HoverAudioDelay");
        }
        spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
        if (onLoseHoverAudioBase != null)
        {
            onLoseHoverAudioBase.Play();
            return true;
        }
        return false;
    }
}
