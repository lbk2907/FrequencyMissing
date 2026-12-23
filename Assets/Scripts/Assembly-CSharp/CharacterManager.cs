using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    public float characterShowTime = 0.5f;
    public float characterSwitchTime = 0.25f;
    public SpriteRenderer fadeRenderer;
    public float fadeOutAlpha = 0.5f;
    public Vector3 outsidePosition = new Vector3(10f, -2f, 0f);
    public Vector3 insidePosition = new Vector3(-2f, -2f, 0f);
    public AnimationCurve showAnimationCurve;
    public AnimationCurve hideAnimationCurve;
    private Dictionary<string, Character> characterDictionary = new Dictionary<string, Character>();
    private Character currentCharacter;

    // 0xce33c8
    private void Awake()
    {
        foreach (Character character in transform.root.GetComponentsInChildren<Character>())
        {
            characterDictionary.Add(character.characterName, character);
            character.gameObject.SetActive(false);
        }
    }

    // 0xce0d40
    public Coroutine Show(string character)
    {
        if (!characterDictionary.ContainsKey(character))
        {
            return null;
        }
        return StartCoroutine(ShowRoutine(character));
    }

    // 0xce34c8, MoveNext 0xce39e8
    private IEnumerator ShowRoutine(string character)
    {
        bool showingCharacter = false;
        if (currentCharacter != null)
        {
            showingCharacter = true;
            yield return Hide(true);
        }
        currentCharacter = characterDictionary[character];
        currentCharacter.gameObject.SetActive(true);
        currentCharacter.SetPosition(transform.TransformPoint(outsidePosition));
        float lerpValue = 0f;
        while (lerpValue < 1f)
        {
            lerpValue += Time.deltaTime / (showingCharacter ? characterSwitchTime : characterShowTime);
            currentCharacter.SetPosition(transform.TransformPoint(Vector3.Lerp(outsidePosition, insidePosition, showAnimationCurve.Evaluate(lerpValue))));
            if (fadeRenderer != null && !showingCharacter)
            {
                fadeRenderer.color = new Color(fadeRenderer.color.r, fadeRenderer.color.g, fadeRenderer.color.b, Mathf.Lerp(0f, fadeOutAlpha, lerpValue));
            }
            yield return null;
        }
    }

    // 0xce0724
    public Coroutine Hide(bool showingCharacter = false)
    {
        if (currentCharacter == null)
        {
            return null;
        }
        return StartCoroutine(HideRoutine(showingCharacter));
    }

    // 0xce3578, MoveNext 0xce36d4
    private IEnumerator HideRoutine(bool showingCharacter)
    {
        float lerpValue = 0f;
        while (lerpValue < 1f)
        {
            lerpValue += Time.deltaTime / (showingCharacter ? characterSwitchTime : characterShowTime);
            if (currentCharacter != null)
            {
                currentCharacter.SetPosition(transform.TransformPoint(Vector3.Lerp(insidePosition, outsidePosition, hideAnimationCurve.Evaluate(lerpValue))));
            }
            if (fadeRenderer != null && !showingCharacter)
            {
                fadeRenderer.color = new Color(fadeRenderer.color.r, fadeRenderer.color.g, fadeRenderer.color.b, Mathf.Lerp(fadeOutAlpha, 0f, lerpValue));
            }
            yield return null;
        }
        currentCharacter.gameObject.SetActive(false);
        currentCharacter.SetPosition(transform.TransformPoint(outsidePosition));
        currentCharacter = null;
    }
}
