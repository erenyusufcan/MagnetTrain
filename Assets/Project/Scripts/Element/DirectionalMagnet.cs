using System.Collections.Generic;
using UnityEngine;

public class DirectionalMagnet : MonoBehaviour
{
    [SerializeField] private GameDirector gameDirector;
    [SerializeField] private PolygonCollider2D area;
    [SerializeField] private MagnetRadarView radar;
    [SerializeField] private LayerMask collectableLayer;
    [SerializeField, Min(0.01f)] private float cooldown = 10f;
    [SerializeField, Min(0.01f)] private float flashDuration = 0.3f;

    private readonly List<Collider2D> overlaps = new List<Collider2D>();
    private readonly List<Collectable> targets = new List<Collectable>();
    private CollectableSlots slots;
    private ContactFilter2D filter;
    private float remaining;
    private float flash;

    private void Awake()
    {
        slots = GetComponent<CollectableSlots>();
        filter.SetLayerMask(collectableLayer);
        filter.useTriggers = true;
    }

    private void LateUpdate()
    {
        bool playing = gameDirector.gameState == GameState.Playing;
        bool showRadar = playing || gameDirector.gameState == GameState.Paused;

        if (playing)
        {
            remaining = Mathf.Max(0f, remaining - Time.deltaTime);
            flash = Mathf.Max(0f, flash - Time.deltaTime);
        }

        bool hasSpace = slots.FreeSlotCount > 0;
        bool ready = playing && remaining <= 0f && hasSpace;
        FindTargets(ready);

        float fill = 1f - remaining / cooldown;
        float opacity = Mathf.Lerp(0.10f, 0.52f, fill) + 0.40f * flash / flashDuration;
        radar.SetAppearance(showRadar, opacity);

        gameDirector.uiManager.magnetButtonUI.SetCharge(fill, Mathf.CeilToInt(remaining),
            ready, hasSpace, targets.Count > 0);
    }

    public void CollectWithMagnet()
    {
        if (gameDirector.gameState != GameState.Playing || remaining > 0f || slots.FreeSlotCount == 0)
            return;

        Physics2D.SyncTransforms();
        FindTargets(true);

        int collected = 0;
        foreach (Collectable item in targets)
        {
            if (slots.TryCollect(item, collected * 0.055f))
                collected++;
        }

        if (collected == 0)
            return;

        remaining = cooldown;
        flash = flashDuration;
        gameDirector.audioManager.PlayScrewCollectSound();
        FindTargets(false);
    }

    public void ResetCharge()
    {
        remaining = 0f;
        flash = 0f;
        FindTargets(false);
    }

    private void FindTargets(bool ready)
    {
        foreach (Collectable item in targets)
        {
            if (item != null)
                item.ShowMagnetHighlight(false);
        }
        targets.Clear();
        if (!ready)
            return;

        area.OverlapCollider(filter, overlaps);
        foreach (Collider2D hit in overlaps)
        {
            if (hit.TryGetComponent(out Collectable item) && !item.isBeingCollected &&
                area.OverlapPoint(item.transform.position))
                targets.Add(item);
        }

        Vector2 center = area.transform.position;
        targets.Sort((first, second) =>
            ((Vector2)first.transform.position - center).sqrMagnitude.CompareTo(
                ((Vector2)second.transform.position - center).sqrMagnitude));

        int freeSlots = slots.FreeSlotCount;
        if (targets.Count > freeSlots)
            targets.RemoveRange(freeSlots, targets.Count - freeSlots);

        foreach (Collectable item in targets)
            item.ShowMagnetHighlight(true);
    }
}
