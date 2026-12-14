using System.Collections.Generic;
using UnityEngine;

public class BowlingManager : SingletonBehaviour<BowlingManager>
{
    [SerializeField] private List<GameObject> _ballPrefabs;
    [SerializeField] private List<Transform> _ballSockets;

    private Dictionary<GameObject, Transform> _ballSocketDict = new();

    private void Awake()
    {
        InitBalls();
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
}
