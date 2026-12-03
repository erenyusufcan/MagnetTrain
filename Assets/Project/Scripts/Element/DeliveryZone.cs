using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class DeliveryZone : MonoBehaviour
{
    public PointManager pointManager;
    public GameDirector gameDirector;
    [SerializeField] private Transform deliveryPoint;
    [SerializeField] private int deliveryCount;
    [SerializeField] private CollectableSpawner collectableSpawner;

    [Header("Y�kselme")]
    [SerializeField, Min(0f)] private float liftHeight = 0.4f;
    [SerializeField, Min(0.01f)] private float liftDuration = 0.2f;
    [SerializeField, Min(1f)] private float growMultiplier = 1.2f;

    [Header("Kavis")]
    [SerializeField, Min(0f)] private float arcWidth = 1.5f;
    [SerializeField, Min(0f)] private float arcHeight = 0.5f;
    [SerializeField, Min(0.01f)] private float travelDuration = 0.65f;
    [SerializeField, Min(0f)] private float staggerDelay = 0.08f;

    // Bu teslimde yer alacak tren slotlar�.
    private List<Slot> deliveryGroup = new List<Slot>();

    // Y�kleri teslim eden trenin slot sistemi.
    private CollectableSlots currentCargo;

    private bool deliveryInProgress;
    private bool paused;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryStartDelivery(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryStartDelivery(other);
    }

    private void Update()
    {
        bool shouldPause = gameDirector.gameState == GameState.Paused;
        if (shouldPause != paused)
        {
            paused = shouldPause;
            if (paused)
                DOTween.Pause(this);
            else
                DOTween.Play(this);
        }

        if (gameDirector.gameState != GameState.Playing)
            return;
        if (!deliveryInProgress)
            return;

        // Gruptaki b�t�n y�klerin slota ula�mas�n� bekle.
        foreach (Slot slot in deliveryGroup)
        {
            if (!slot.isReadyForDelivery)
                return;
        }

        DeliverGroup();
    }

    private void TryStartDelivery(Collider2D other)
    {
        if (gameDirector.gameState != GameState.Playing)
            return;
        if (!other.CompareTag("Train"))
            return;

        if (deliveryPoint == null || deliveryInProgress)
            return;

        CollectableSlots cargo =
            other.GetComponent<CollectableSlots>();

        if (cargo == null)
            return;

        deliveryGroup.Clear();

        // Teslimin ba�lad��� anda dolu olan slotlar� kaydet.
        foreach (GameObject slotObject in cargo.slots)
        {
            Slot slot = slotObject.GetComponent<Slot>();

            if (slot.isFull)
            {
                deliveryGroup.Add(slot);
            }
        }

        // Trende y�k yoksa teslim ba�latma.
        if (deliveryGroup.Count == 0)
            return;

        currentCargo = cargo;
        deliveryInProgress = true;
    }
    public void ResetDelivery()
    {
        deliveryGroup.Clear();

        currentCargo = null;

        deliveryInProgress = false;

        deliveryCount = 0;
    }

    private void DeliverGroup()
    {
        // Puan hesab�nda kullan�lacak y�k say�s�.
        int collectableCount = deliveryGroup.Count;

        for (int i = 0; i < deliveryGroup.Count; i++)
        {
            Slot slot = deliveryGroup[i];

            Transform collectable = slot.transform.GetChild(0);

            collectable.DOKill();
            collectable.SetParent(null, true);

            // Teslim edilen nesne tekrar toplanmas�n.
            foreach (Collider2D itemCollider
                     in collectable.GetComponentsInChildren<Collider2D>())
            {
                itemCollider.enabled = false;
            }

            slot.isFull = false;
            slot.isReadyForDelivery = false;

            // Tek ve �ift slotlar� ay�rmak i�in ger�ek slot indeksini bul.
            int slotIndex = System.Array.IndexOf(
                currentCargo.slots,
                slot.gameObject
            );

            bool goesLeft = slotIndex % 2 == 0;
            float delay = i * staggerDelay;

            PlayDeliveryAnimation(collectable, goesLeft, delay);
        }

        // Slotlar bo�ald��� i�in trenin h�z�n� ve y�k UI'�n� g�ncelle.
        currentCargo.UpdateFullSlotCount();

        // Bu teslim grubunun puan�n� bir kez ekle.
        pointManager.AddDeliveryPoints(collectableCount);
        gameDirector.timerManager.AddTime(collectableCount);

        deliveryGroup.Clear();
        currentCargo = null;
        deliveryInProgress = false;
    }

    private void PlayDeliveryAnimation(
        Transform collectable,
        bool goesLeft,
        float delay)
    {
        Vector3 initialScale = collectable.localScale;

        Vector3 start = collectable.position;
        Vector3 liftedPosition = start + Vector3.up * liftHeight;
        Vector3 target = deliveryPoint.position;

        float side = goesLeft ? -1f : 1f;

        Vector3 controlPoint =
            (liftedPosition + target) * 0.5f
            + Vector3.right * side * arcWidth
            + Vector3.up * arcHeight;

        Sequence sequence = DOTween.Sequence();
        sequence.SetTarget(this).SetId(collectable.gameObject);

        sequence.AppendInterval(delay);

        // �nce yukar� ��ks�n.
        sequence.Append(
            collectable.DOMove(liftedPosition, liftDuration)
                .SetEase(Ease.OutQuad)
        );

        // Ayn� anda biraz b�y�s�n.
        sequence.Join(
            collectable.DOScale(
                initialScale * growMultiplier,
                liftDuration
            ).SetEase(Ease.OutQuad)
        );

        // Kavis �izerek teslim noktas�na gitsin.
        sequence.Append(
            DOVirtual.Float(0f, 1f, travelDuration, t =>
            {
                float remaining = 1f - t;

                collectable.position =
                    remaining * remaining * liftedPosition
                    + 2f * remaining * t * controlPoint
                    + t * t * target;
            }).SetEase(Ease.InOutSine)
        );

        sequence.Join(
            collectable.DOScale(Vector3.zero, travelDuration)
                .SetEase(Ease.InQuad)
        );

        sequence.OnComplete(() =>
        {
            gameDirector.audioManager.PlayScrewDeliverSound();
            deliveryCount++;

            // Alt�l� gruptan bir nesnenin teslim edildi�ini bildir.
            if (gameDirector.gameState == GameState.Playing)
                collectableSpawner.RegisterDelivery();

            Destroy(collectable.gameObject);
        });

        sequence.SetLink(collectable.gameObject);
    }
}