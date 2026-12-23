using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DialogButton : InteractableBase
{
    public delegate void UpdateButtonID(int buttonID);

    public Text[] textLabels;
    public Image spriteRenderer;
    public AudioBase onHoverAudioBase;
    public AudioBase onLoseHoverAudioBase;
    public float buttonIndex0Pitch = 0.8f;
    public float buttonPitchDifference = -0.1f;
    public float scale = 650f;
    private int buttonIndex = -1;
    private int choiceIndex = -1;
    private DialogManager dialogManager;
    private string hoverAudioID;

    // 0xce42ec, 0xce43a4
    public static event UpdateButtonID onUpdateButtonID;

    // 0xce445c
    public void Initialize(int buttonIndex, DialogManager dialogManager)
    {
        float aspect = (float)Screen.width / (float)Screen.height;
        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.size = new Vector2(aspect * scale, boxCollider.size.y);
        gameObject.SetActive(false);
        this.dialogManager = dialogManager;
        this.buttonIndex = buttonIndex;
        if (onHoverAudioBase != null && onHoverAudioBase.GetComponent<AudioSource>() != null)
        {
            onHoverAudioBase.GetComponent<AudioSource>().pitch = buttonIndex0Pitch + buttonPitchDifference * buttonIndex;
        }
    }

    // 0xce4614
    public void SetUp(string buttonText, string audioID, int choiceIndex)
    {
        gameObject.SetActive(true);
        for (int i = 0; i < textLabels.Length; i++)
        {
            textLabels[i].text = buttonText;
        }
        hoverAudioID = audioID;
        this.choiceIndex = choiceIndex;
        spriteRenderer.color = Color.white;
    }

    // 0xce46f0
    public void Remove()
    {
        gameObject.SetActive(false);
        hoverAudioID = "";
    }

    // 0xce475c
    public override void Trigger()
    {
        if (AudioManager.instance.ContainsAudio(hoverAudioID))
        {
            AudioManager.instance.Stop(hoverAudioID);
            StopCoroutine("HoverAudioDelay");
        }
        onUpdateButtonID?.Invoke(-1);
        dialogManager.DoDialogChoice(choiceIndex);
    }

    // 0xce48b4
    public override bool GetHover()
    {
        onUpdateButtonID?.Invoke(buttonIndex);
        spriteRenderer.color = new Color(0.5f, 0.5f, 0.5f, 1f);
        if (AudioManager.instance.ContainsAudio(hoverAudioID))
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

    // 0xce49f0, MoveNext 0xce4d28
    private IEnumerator HoverAudioDelay()
    {
        yield return new WaitForSeconds(0.1f);
        AudioManager.instance.Play(hoverAudioID);
    }

    // 0xce4a84
    public override bool LoseHover()
    {
        onUpdateButtonID?.Invoke(-1);
        if (AudioManager.instance.ContainsAudio(hoverAudioID))
        {
            AudioManager.instance.Stop(hoverAudioID);
            StopCoroutine("HoverAudioDelay");
        }
        spriteRenderer.color = Color.white;
        if (onLoseHoverAudioBase != null)
        {
            onLoseHoverAudioBase.Play();
            return true;
        }
        return false;
    }
}
