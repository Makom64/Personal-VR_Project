 using UnityEngine;
 using System.Collections.Generic;

public class PinTableController : SingletonBehaviour<PinTableController>
{
    [SerializeField] private GameObject _pinPrefab;
    [SerializeField] private List<Transform> _pinDecks;

    private Dictionary<Transform, GameObject> _pinSettingPreset = new();

    private void OnEnable()
    {
        foreach (Transform location in _pinDecks)
        {
            _pinSettingPreset.Add(location, Instantiate(_pinPrefab, location.position, Quaternion.identity));
        }
    }

    public void RemovePin()
    {
        
    }

    public void SetPin()
    {
        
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
}
