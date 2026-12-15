using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : SingletonBehaviour<ScoreManager>
{
    [SerializeField] private List<ScoreUI> _scoreUIList;
}
