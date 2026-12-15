using System;
using System.Collections.Generic;
using UnityEngine;

public class BowlingManager : SingletonBehaviour<BowlingManager>
{
    [Header("볼링공 프리팹")][SerializeField] private List<GameObject> _ballPrefabs;
    [Header("볼링공 보관 소켓")][SerializeField] private List<Transform> _ballSockets;
    [Header("볼링핀 프리팹")][SerializeField] private GameObject _pinPrefab;
    [Header("볼링핀 덱")][SerializeField] private List<Transform> _pinDecks;

    private List<GameObject> _pinList = new();
    // 볼링공 별 위치 딕셔너리
    private Dictionary<GameObject, Transform> _ballSocketDict = new();
    // 볼링핀 별 위치 딕셔너리
    private Dictionary<GameObject, Transform> _pinSettingPreset = new();

    public ObservableProperty<int> Score = new (0);
    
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

    // 볼링핀 덱에 볼링핀을 놓고 딕셔너리를 채운다.
    private void InitPins()
    {
        GameObject temp;
        for (int a = 0; a < _pinDecks.Count; a++)
        {
            temp = Instantiate(_pinPrefab, _pinDecks[a].position, Quaternion.identity);
            _pinList.Add(temp);
            _pinSettingPreset.Add(temp, _pinDecks[a]);
        }
    }

    // 볼링공 소켓에 볼링공을 놓고 딕셔너리를 채운다.
    private void InitBalls()
    {
        GameObject temp;
        for (int a = 0; a < _ballPrefabs.Count; a++)
        {
            temp = Instantiate(_ballPrefabs[a], _ballSockets[a].position, Quaternion.identity);
            _ballSocketDict.Add(temp, _ballSockets[a]);
        }
    }

    // 볼링공을 매개변수로 해당 공의 보관함으로 되돌린다
    public void ResetBallPosition(GameObject ball)
    {
        if (!_ballSocketDict.ContainsKey(ball))
        {
            return;
        }
        ball.transform.position = _ballSocketDict[ball].position;
    }
    
    // 볼링핀을 제거하고 덱을 다시 채운다.
    public void ResetPinDeck()
    {
        RemoveAllPins();
        SetAllPins();
    }

    // 모든 볼링핀을 제거한다.
    public void RemoveAllPins()
    {
        foreach (GameObject pin in _pinList)
        {
            pin.SetActive(false);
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
