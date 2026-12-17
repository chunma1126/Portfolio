using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T instance;
    private static bool isApplicationQuitting;
    
    public static T Instance
    {
        get
        {
            if (isApplicationQuitting)
            {
                return null;
            }

            if (instance == null)
            {
                instance = FindFirstObjectByType<T>();

                if (instance == null)
                {
                    GameObject obj = new GameObject($"[Singleton] {typeof(T)}");
                    instance = obj.AddComponent<T>();
                }
            }
            
            return instance;
        }
    }

    protected virtual void Awake()
    {
        if (instance == null)
        {
            instance = this as T;
            isApplicationQuitting = false;
            //DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Debug.LogWarning($"[Singleton] {typeof(T)} 중복 인스턴스 파괴됨.");
            Destroy(gameObject);
        }
    }
    
    protected virtual void OnDestroy()
    {
        if (instance == this)
            isApplicationQuitting = true;
    }
}