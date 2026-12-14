using UnityEngine;

public class WeaponController : MonoBehaviour, IGripable
{
    private WeaponData _weaponData;
    
    public GameObject DropPrefabs { get; }

    private void Awake()
    {
        _weaponData = GetComponent<WeaponData>();
    }
    
    public void Grip(Transform target)
    {
        
    }

    public void StopGrip(GameObject dropPrefab, Transform target)
    {
        
    }
}
