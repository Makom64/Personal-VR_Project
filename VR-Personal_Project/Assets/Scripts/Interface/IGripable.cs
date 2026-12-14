using UnityEngine;

public interface IGripable
{
    public GameObject DropPrefabs { get; }

    public void Grip(Transform target);
    public void StopGrip(GameObject dropObject, Transform target);
}
