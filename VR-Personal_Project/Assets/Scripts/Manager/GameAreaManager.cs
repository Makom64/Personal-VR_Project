using System.Collections.Generic;
using UnityEngine;

public class GameAreaManager : SingletonBehaviour<GameAreaManager>
{
    [SerializeField] private List<GameObject> _balls;
    [SerializeField] private List<Transform> _sockets;

    private Dictionary<GameObject, Transform> _ballSocket = new();

    private void OnEnable()
    {
        InitSockets();
        InitPos();
    }
    
    private void OnTriggerExit(Collider col)
    {
        if (col.CompareTag("Balls") && col.transform.position.y < 0.0f)
        {
            col.transform.position = _ballSocket[col.gameObject].position;
        }
    }

    private void InitSockets()
    {
        for (int i = 0; i < _balls.Count; i++)
        {
            _ballSocket.Add(_balls[i], _sockets[i]);
        }
    }

    private void InitPos()
    {
        for (int i = 0; i < _balls.Count; i++)
        {
            _balls[i].transform.position = _sockets[i].position;
        }
    }
}
