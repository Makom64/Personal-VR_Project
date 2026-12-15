using UnityEngine;

public abstract class SingletonBehaviour<T> : MonoBehaviour where  T : SingletonBehaviour<T>
{
    [SerializeField] private bool _destoryOnLoad;

    private static T _instance;

    protected virtual void Awake()
    {
        SetSingleton();
    }

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<T>();
            }

            return _instance;
        }
    }

    private void SetSingleton()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this as T;
            DestroyOnLoad();
        }
    }

    private void DestroyOnLoad()
    {
        if (_destoryOnLoad) return;
        DontDestroyOnLoad(gameObject);
    }
}
