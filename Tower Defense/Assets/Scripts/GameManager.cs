using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance {get; private set; }
    public static event Action<int> OnLivesChanged;
    public static event Action<int> OnResourcesChanged;
    private int _lives = 20;
    private int _resource = 175;
    public int Resources => _resource;
    private float _gameSpeed = 1f;
    public float GameSpeed => _gameSpeed;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    private void OnEnable()
    {
        Enemy.OnEnemyReachedEnd += HandleEnemyReachedEnd;
        Enemy.OnEnemyDestroyed += HandleEnemyDestroyed;
    }
    private void OnDisable()
    {
        Enemy.OnEnemyReachedEnd -= HandleEnemyReachedEnd;
        Enemy.OnEnemyDestroyed -= HandleEnemyDestroyed;
    }
    private void Start()
    {
        OnLivesChanged?.Invoke(_lives);
        OnResourcesChanged?.Invoke(_resource);
    }
    private void HandleEnemyReachedEnd(EnemyData data)
    {
        _lives = Mathf.Max(0, _lives - data.damage);
        OnLivesChanged?.Invoke(_lives);
    }
    private void HandleEnemyDestroyed(Enemy enemy)
    {
        AddResource(Mathf.RoundToInt(enemy.Data.resourceReward));
    }
    private void AddResource(int amount)
    {
        _resource += amount;
        OnResourcesChanged?.Invoke(_resource);
    }
    public void SetTimeScale(float scale)
    {
        Time.timeScale = scale;
    }
    public void SetGameSpeed(float newSpeed)
    {
        _gameSpeed = newSpeed;
        SetTimeScale(_gameSpeed);
    }
    public void SpendResources(int amount)
    {
        if (_resource >= amount)
        {
            _resource -= amount;
            OnResourcesChanged?.Invoke(_resource);
        }
    }
}
