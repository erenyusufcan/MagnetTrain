using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectableSpawner : MonoBehaviour
{
    [SerializeField] private int rowCount;
    [SerializeField] private int columnCount;
    [SerializeField] private float startX;
    [SerializeField] private float startY;
    [SerializeField] private float spacingX;
    [SerializeField] private float spacingY;
    [SerializeField] private int totalCollectableCount;
    private List<GameObject> spawnedCollectables = new List<GameObject>();

    public int deliveredInGroup;

    public GameObject collectablePrefab;    

    private Vector2[,] _spawnPositions;
    private List<Vector2> _availablePositions = new List<Vector2>();
    private List<Vector2> _deletedPositions = new List<Vector2>();


    private void Awake()
    {
        CreatSpawnPoints();
    }
    private void Start()
    {
        InstantiateCollectable();
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.R))
        {
            InstantiateCollectable();
        }
    }


    private void CreatSpawnPoints()
    {
        _spawnPositions = new Vector2[rowCount,columnCount];   
        if(_availablePositions.Count > 0)
        {
            _availablePositions.Clear();
        }
        for (int i = 0; i < rowCount; i++)
        {
            for (int j = 0; j < columnCount; j++)
            {
                float x = startX + (j * spacingX);
                float y = startY + (i * spacingY);
                _spawnPositions[i,j] = new Vector2(x,y);
                _availablePositions.Add(_spawnPositions[i,j]);
            }
        }
    }
    private void InstantiateCollectable()
    {
        if(_deletedPositions.Count > 0)
        {
            foreach (var position in _deletedPositions)
            {
                _availablePositions.Add(position);
            }
            _deletedPositions.Clear();
        }
        for (int i = 0; i < totalCollectableCount; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, _availablePositions.Count);    
            Vector2 spawnPosition = _availablePositions[randomIndex];
            GameObject collectable = Instantiate(collectablePrefab, spawnPosition, Quaternion.identity);
            spawnedCollectables.Add(collectable);
            Vector3 originalScale = collectable.transform.localScale;
            collectable.transform.localScale = Vector3.zero;
            collectable.transform.DOKill();
            collectable.transform.DOScale(originalScale, 0.5f).SetEase(Ease.OutBack);

            _deletedPositions.Add(spawnPosition);
            _availablePositions.RemoveAt(randomIndex);
        }
    }

    public void RegisterDelivery()
    {
       deliveredInGroup++;
       if(deliveredInGroup >= totalCollectableCount)
       {
            deliveredInGroup = 0;
            InstantiateCollectable();
        }   
    }

    public void RestartCollectables()
    {
        foreach (GameObject collectable in spawnedCollectables)
        {
            // Daha önce teslim edilip yok edilen nesneler null olabilir.
            if (collectable == null)
                continue;

            // Teslim sequence'ini durdur.
            DOTween.Kill(collectable);

            // Transform üzerindeki doðma ve toplama tween'lerini durdur.
            collectable.transform.DOKill();

            // Destroy kare sonunda gerçekleþir. Bu sýrada nesne
            // trigger veya baþka bir davranýþ çalýþtýrmasýn.
            collectable.SetActive(false);

            Destroy(collectable);
        }

        spawnedCollectables.Clear();

        deliveredInGroup = 0;

        InstantiateCollectable();
    }
}
