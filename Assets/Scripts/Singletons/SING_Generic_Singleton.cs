using UnityEngine;

public class GenericSingleton<T> : MonoBehaviour where T : Component
{
    protected static T instance;

    public static bool hasInstance => instance != null;
    public static T TryGetInstance() => hasInstance ? instance : null;

    public static T Instance
    {
        get 
        {
            if (instance == null)
            {
                instance = FindAnyObjectByType<T>();
                if (instance == null)
                {
                    var go = new GameObject(typeof(T).Name + " Generated");
                    instance = go.AddComponent<T>();
                }
            }

            return instance;
        }
    }

    // If script needs to use this base singleton and uses Awake, remember to call base.Awake()
    protected virtual void Awake()
    {
        InitializeSingleton();
    }

    protected virtual void InitializeSingleton() 
    {
        if (!Application.isPlaying) return;

        instance = this as T;
    }
}
