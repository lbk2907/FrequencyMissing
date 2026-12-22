using System;
using UnityEngine;
using UnityEngine.UI;

public class DialogManager : MonoBehaviour
{
    public DialogButton dialogButtonPrefab;
    public Transform[] dialogButtonPositions;
    public Text[] subtitleTextMeshes;
    public Image subtitleBoxRenderer;
    private DialogButton[] dialogButtons;
    public static DialogManager instance;
    private Action<int> onDialogChoice;

    // 0xce4e48
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        dialogButtons = new DialogButton[dialogButtonPositions.Length];
        for (int i = 0; i < dialogButtonPositions.Length; i++)
        {
            dialogButtons[i] = Instantiate(dialogButtonPrefab.gameObject, dialogButtonPositions[i].position, dialogButtonPositions[i].rotation).GetComponent<DialogButton>();
            dialogButtons[i].transform.SetParent(dialogButtonPositions[i].parent, true);
            dialogButtons[i].transform.localPosition = dialogButtonPositions[i].localPosition;
            dialogButtons[i].transform.SetSiblingIndex(dialogButtonPositions[i].GetSiblingIndex());
            dialogButtons[i].transform.localScale = Vector3.one;
            dialogButtons[i].name = dialogButtonPrefab.gameObject.name + "_" + i.ToString("00");
            dialogButtons[i].Initialize(i, this);
            Destroy(dialogButtonPositions[i].gameObject);
        }
        subtitleBoxRenderer.enabled = false;
        instance = this;
    }

    // 0xce5428
    private void OnDestroy()
    {
        if (instance != this)
        {
            return;
        }
        instance = null;
    }

    // 0xce54dc: the choices fill the last of the four buttons
    public void SetUpDialog(DialogChoice[] choices, Action<int> onDialogChoice)
    {
        this.onDialogChoice = onDialogChoice;
        int validChoices = 0;
        for (int i = 0; i < choices.Length; i++)
        {
            bool valid = true;
            for (int j = 0; j < choices[i].conditions.Length; j++)
            {
                if (!choices[i].conditions[j].Evaluate())
                {
                    valid = false;
                    break;
                }
            }
            if (valid)
            {
                validChoices++;
            }
        }
        int buttonIndex = 4 - validChoices;
        for (int i = 0; i < choices.Length; i++)
        {
            bool valid = true;
            for (int j = 0; j < choices[i].conditions.Length; j++)
            {
                if (!choices[i].conditions[j].Evaluate())
                {
                    valid = false;
                    break;
                }
            }
            if (valid)
            {
                dialogButtons[buttonIndex].SetUp(Localization.Get(choices[i].audioID), AudioManager.instance.GetID(choices[i].audioID), i);
                buttonIndex++;
            }
        }
    }

    // 0xce483c
    public void DoDialogChoice(int choice)
    {
        for (int i = 0; i < dialogButtons.Length; i++)
        {
            dialogButtons[i].Remove();
        }
        onDialogChoice(choice);
    }

    // 0xcdd870
    public void SetSubtitle(string subtitleText)
    {
        if (!string.IsNullOrEmpty(subtitleText))
        {
            subtitleText = Localization.Get(subtitleText);
        }
        subtitleBoxRenderer.enabled = !string.IsNullOrEmpty(subtitleText);
        for (int i = 0; i < subtitleTextMeshes.Length; i++)
        {
            subtitleTextMeshes[i].text = subtitleText;
        }
    }
}
