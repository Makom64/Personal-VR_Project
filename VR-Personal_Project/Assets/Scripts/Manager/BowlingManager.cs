using System;
using System.Collections.Generic;
using UnityEngine;

public class BowlingManager : SingletonBehaviour<BowlingManager>
{
    [SerializeField] private List<GameObject> _ballPrefabs;
    [SerializeField] private List<Transform> _ballSockets;
    [SerializeField] private GameObject _pinPrefab;
    [SerializeField] private List<Transform> _pinDecks;

    private List<GameObject> _pinList;
    private Dictionary<GameObject, Transform> _ballSocketDict = new();
    private Dictionary<GameObject, Transform> _pinSettingPreset = new();

    public ObservableProperty<int> Score = new (0);

    private void Awake()
    {
        InitBalls();
    }
    
    private void OnEnable()
    {
        InitPins();
        InitBalls();
        Score.AddListener(AddScore);
    }

    private void OnDisable()
    {
        Score.RemoveAllListeners();
    }


    private void InitPins()
    {
        GameObject temp;
        for (int a = 0; a < _pinDecks.Count; a++)
        {
            temp = Instantiate(_pinPrefab, _pinDecks[a]);
            // temp = Instantiate(_pinPrefab, _pinDecks[a].position, Quaternion.identity);
            _pinList.Add(temp);
            _pinSettingPreset.Add(temp, _pinDecks[a]);
        }
    }

    private void InitBalls()
    {
        GameObject temp;
        for (int a = 0; a < _ballPrefabs.Count; a++)
        {
            temp = Instantiate(_ballPrefabs[a], _ballSockets[a].position, Quaternion.identity);
            _ballSocketDict.Add(temp, _ballSockets[a]);
        }
    }

    public void ResetBallPosition(GameObject ball)
    {
        if (!_ballSocketDict.ContainsKey(ball))
        {
            return;
        }
        ball.transform.position = _ballSocketDict[ball].position;
    }
    
    public void ResetPinDeck()
    {
        RemoveAllPins();
        SetAllPins();
    }

    public void RemoveAllPins()
    {
        for (int a = 0; a < _pinDecks.Count; a++)
        {
            _pinList[a].transform.SetPositionAndRotation(
                _pinSettingPreset[_pinList[a]].position, Quaternion.identity);
            _pinList[a].SetActive(false);
        }
    }

    public void SetAllPins()
    {
        for (int a = 0; a < _pinDecks.Count; a++)
        {
            _pinList[a].transform.SetPositionAndRotation(
                _pinSettingPreset[_pinList[a]].position, Quaternion.identity);
            _pinList[a].SetActive(true);
        }
    }

    public void AddScore(int score)
    {
        Score.Value += score;
    }

    public void RemoveScore(int score)
    {
        Score.Value -= score;
    }

    public void ResetScore()
    {
        Score.Value = 0;
    }
}
