using System;
using System.Collections.Generic;
using UnityEngine;

public class BowlingManager : SingletonBehaviour<BowlingManager>
{
    [SerializeField] private List<GameObject> _ballPrefabs;
    [SerializeField] private List<Transform> _ballSockets;
    [SerializeField] private GameObject _pinPrefab;
    [SerializeField] private List<Transform> _pinDecks;

    private Dictionary<GameObject, Transform> _ballSocketDict = new();
    private Dictionary<Transform, GameObject> _pinSettingPreset = new();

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
        foreach (Transform location in _pinDecks)
        {
            _pinSettingPreset.Add(location, Instantiate(_pinPrefab, location.position, Quaternion.identity));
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
    
    public void ResetPin()
    {
        for (int deck = 0; deck < _pinDecks.Count; deck++)
        {
            if (_pinSettingPreset.ContainsKey(_pinDecks[deck]))
            {
                _pinSettingPreset[_pinDecks[deck]].transform.SetPositionAndRotation(
                    _pinDecks[deck].position, Quaternion.identity);
                _pinSettingPreset[_pinDecks[deck]].SetActive(false);
            }
        }
        for (int deck = 0; deck < _pinDecks.Count; deck++)
        {
            if (_pinSettingPreset.ContainsKey(_pinDecks[deck]))
            {
                _pinSettingPreset[_pinDecks[deck]].transform.SetPositionAndRotation(
                    _pinDecks[deck].position, Quaternion.identity);
                _pinSettingPreset[_pinDecks[deck]].SetActive(true);
                
            }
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
