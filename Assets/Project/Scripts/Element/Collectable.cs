using UnityEngine;

public class Collectable : MonoBehaviour
{
    public bool isBeingCollected;
    [SerializeField] private SpriteRenderer magnetHighlight;

    public Vector3 OriginalScale { get; private set; }

    private void Awake()
    {
        OriginalScale = transform.localScale;
    }

    public void ShowMagnetHighlight(bool show)
    {
        if (magnetHighlight != null)
            magnetHighlight.enabled = show;
    }
}
