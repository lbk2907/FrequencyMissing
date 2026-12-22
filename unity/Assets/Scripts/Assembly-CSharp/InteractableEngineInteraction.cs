using UnityEngine;

public class InteractableEngineInteraction : InteractableBase
{
    public SpriteRenderer spriteRenderer;
    public Sprite downSprite;
    public Sprite upSprite;
    public AudioBase onLoseHoverAudioBase;
    public float scale = 650f;
    private int buttonID;
    private EngineBossPuzzle bossPuzzle;
    private AudioBase hoverAudio;

    // 0xcf2a6c
    public void Initialize(EngineBossPuzzle bossPuzzle, int buttonID, AudioBase hoverAudio)
    {
        float aspect = (float)Screen.width / (float)Screen.height;
        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.size = new Vector2(aspect * scale, boxCollider.size.y);
        this.bossPuzzle = bossPuzzle;
        this.buttonID = buttonID;
        this.hoverAudio = hoverAudio;
    }

    // 0xcf2b48
    public override void Trigger()
    {
        spriteRenderer.sprite = upSprite;
        bossPuzzle.SetFinished(buttonID);
    }

    // 0xcf2b80
    public override bool GetHover()
    {
        hoverAudio.Play();
        spriteRenderer.sprite = downSprite;
        return true;
    }

    // 0xcf2bc0
    public override bool LoseHover()
    {
        spriteRenderer.sprite = upSprite;
        if (onLoseHoverAudioBase != null)
        {
            onLoseHoverAudioBase.Play();
            return true;
        }
        return false;
    }
}
