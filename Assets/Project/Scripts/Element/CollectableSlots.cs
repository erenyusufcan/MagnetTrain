using DG.Tweening;
using UnityEngine;

public class CollectableSlots : MonoBehaviour
{
    private const float ContactGrow = 5f / 3f;
    private const float CarriedScale = 2f / 3f;

    public GameDirector gameDirector;
    public GameObject[] slots;

    private TrainMovement trainMovement;
    private Slot[] cargoSlots;
    private int carriedLayer;
    private bool paused;

    public int FreeSlotCount
    {
        get
        {
            int free = 0;
            foreach (Slot slot in cargoSlots)
            {
                if (!slot.isFull && slot.transform.childCount == 0)
                    free++;
            }
            return free;
        }
    }

    private void Awake()
    {
        trainMovement = GetComponent<TrainMovement>();
        carriedLayer = LayerMask.NameToLayer("CarriedCollectable");
        cargoSlots = new Slot[slots.Length];
        for (int i = 0; i < slots.Length; i++)
            cargoSlots[i] = slots[i].GetComponent<Slot>();
    }

    private void Update()
    {
        bool shouldPause = gameDirector.gameState == GameState.Paused;
        if (shouldPause == paused)
            return;

        paused = shouldPause;
        if (paused)
            DOTween.Pause(this);
        else
            DOTween.Play(this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Collectable item) && other.CompareTag("Collectable") && TryCollect(item))
            gameDirector.audioManager.PlayScrewCollectSound();
    }

    public bool TryCollect(Collectable item, float delay = 0f)
    {
        if (gameDirector.gameState != GameState.Playing || item == null || item.isBeingCollected)
            return false;

        foreach (Slot slot in cargoSlots)
        {
            if (slot.isFull || slot.transform.childCount != 0)
                continue;

            item.isBeingCollected = true;
            slot.isFull = true;
            slot.isReadyForDelivery = false;
            if (carriedLayer >= 0)
                item.gameObject.layer = carriedLayer;
            UpdateFullSlotCount();

            Transform target = item.transform;
            target.DOKill();
            target.localScale = item.OriginalScale;

            item.ShowMagnetHighlight(false);
            Sequence lift = DOTween.Sequence().SetTarget(target).SetId(this);
            lift.AppendInterval(delay);
            lift.Append(target.DOMoveY(target.position.y + 1f, 0.4f).SetEase(Ease.OutQuad));
            lift.Join(target.DOScale(item.OriginalScale * ContactGrow, 0.4f).SetEase(Ease.OutQuad));
            lift.OnComplete(() => MoveIntoSlot(target, slot));


            return true;
        }

        return false;
    }

    private void MoveIntoSlot(Transform item, Slot slot)
    {
        item.SetParent(slot.transform, true);
        Vector3 finalScale = item.localScale * (CarriedScale / ContactGrow);
        const float duration = 0.4f;

        Sequence arrival = DOTween.Sequence().SetTarget(item).SetId(this);
        arrival.Append(item.DOLocalMove(Vector3.zero, duration).SetEase(Ease.InOutQuad));
        arrival.Join(item.DOLocalRotate(Vector3.zero, duration).SetEase(Ease.InOutQuad));
        arrival.Join(item.DOScale(finalScale, duration).SetEase(Ease.InOutQuad));
        arrival.OnComplete(() => slot.isReadyForDelivery = true);
    }


    public void UpdateFullSlotCount()
    {
        int fullSlotCount = 0;
        foreach (Slot slot in cargoSlots)
        {
            if (slot.isFull)
                fullSlotCount++;
        }

        gameDirector.uiManager.collectablUI.SetCollectableCount(fullSlotCount);
        trainMovement.SetFullSlotCount(fullSlotCount);
    }

    public void ClearAllSlots()
    {
        foreach (Slot slot in cargoSlots)
        {
            slot.isFull = false;
            slot.isReadyForDelivery = false;
            for (int i = slot.transform.childCount - 1; i >= 0; i--)
            {
                Transform child = slot.transform.GetChild(i);
                if (!child.TryGetComponent<Collectable>(out _))
                    continue;

                // The spawner already disables and schedules its own objects for destruction.
                if (child.gameObject.activeSelf)
                {
                    child.DOKill();
                    child.gameObject.SetActive(false);
                    Destroy(child.gameObject);
                }
                child.SetParent(null, true);
            }
        }
        UpdateFullSlotCount();
    }
}
