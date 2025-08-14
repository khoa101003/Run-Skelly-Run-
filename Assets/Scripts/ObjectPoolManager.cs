using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;

public class ObjectPoolManager : MonoBehaviour
{
    [SerializeField] private bool _addToDontDestroyOnLoad = false;

    private GameObject _emptyHolder;
    private static GameObject _particleSystemsEmpty;
    private static GameObject _gameObjectsEmpty;
    private static GameObject _soundFXEmpty;
    private static Dictionary<GameObject, ObjectPool<GameObject>> _objectPools = new Dictionary<GameObject, ObjectPool<GameObject>>();
    private static Dictionary<GameObject, GameObject> _cloneToPrefabMap = new Dictionary<GameObject, GameObject>();

    public enum PoolType
    {
        ParticleSystems,
        GameObject,
        SoundFX
    }

    public static PoolType PoolingType;

    private void Awake()
    {
        SetupEmptires();
    }
    private void SetupEmptires()
    {
        _emptyHolder = new GameObject("Object Pool");

        _particleSystemsEmpty = new GameObject("ParticleSystems");
        _particleSystemsEmpty.transform.SetParent(_emptyHolder.transform);

        _gameObjectsEmpty = new GameObject("GameObjects");
        _gameObjectsEmpty.transform.SetParent(_emptyHolder.transform);

        _soundFXEmpty = new GameObject("SoundFX");
        _soundFXEmpty.transform.SetParent(_emptyHolder.transform);

        if (_addToDontDestroyOnLoad)
        {
            DontDestroyOnLoad(_emptyHolder.transform.root);
        }

    }

    private static void CreatePool(GameObject prefab, Vector3 pos, Quaternion rot, PoolType type = PoolType.GameObject)
    {
        ObjectPool<GameObject> pool = new ObjectPool<GameObject>(
            createFunc: () => CreateObject(prefab, pos, rot, type),
            actionOnGet: OnGetObject,
            actionOnRelease: OnReleaseObject,
            actionOnDestroy: OnDestroyObject
        );
        _objectPools.Add(prefab, pool);
    }

    private static GameObject CreateObject(GameObject prefab, Vector3 pos, Quaternion rot, PoolType type = PoolType.GameObject)
    {
        prefab.SetActive(false);
        GameObject clone = Instantiate(prefab, pos, rot);
        prefab.SetActive(true);
        GameObject parentObject = SetParentObject(type);
        clone.transform.SetParent(parentObject.transform);

        return clone;
    }

    private static void OnGetObject(GameObject obj)
    {
        obj.SetActive(true);
        obj.transform.position = Vector3.zero; // Reset position if needed
        obj.transform.rotation = Quaternion.identity; // Reset rotation if needed
    }
    private static void OnReleaseObject(GameObject obj)
    {
        obj.SetActive(false);
    }
    private static void OnDestroyObject(GameObject obj)
    {
        if (_cloneToPrefabMap.ContainsKey(obj))
        {
            _cloneToPrefabMap.Remove(obj);
        }
    }
    private static GameObject SetParentObject(PoolType type)
    {
        switch (type)
        {
            case PoolType.ParticleSystems:
                return _particleSystemsEmpty;
            case PoolType.GameObject:
                return _gameObjectsEmpty;
            case PoolType.SoundFX:
                return _soundFXEmpty;
            default:
                return null;
        }
    }

    private static T SpawnObject<T>(GameObject prefab, Vector3 pos, Quaternion rot, PoolType type = PoolType.GameObject) where T : Object
    {
        if (!_objectPools.ContainsKey(prefab))
        {
            CreatePool(prefab, pos, rot, type);
        }

        GameObject clone = _objectPools[prefab].Get();

        if (clone != null)
        {
            if (!_cloneToPrefabMap.ContainsKey(clone))
            {
                _cloneToPrefabMap.Add(clone, prefab);
            }
            clone.transform.position = pos;
            clone.transform.rotation = rot;
            clone.SetActive(true);

            if (typeof(T) == typeof(GameObject))
            {
                return clone as T;
            }

            // If T is not GameObject, we assume it has a component of type T
            T component = clone.GetComponent<T>();
            if (component != null)
            {
                return component;
            }
            // If the component is not found, we instantiate a new one
            Debug.LogError("Object {obj.name} does not have component of type " + typeof(T).Name + ". Creating a new one.");
            return null;
        }

        return null;
    }

    public static GameObject SpawnObject(GameObject prefab, Vector3 pos, Quaternion rot, PoolType type = PoolType.GameObject)
    {
        return SpawnObject<GameObject>(prefab, pos, rot, type);
    }
    public static T SpawnObject<T>(T prefab, Vector3 pos, Quaternion rot, PoolType type = PoolType.GameObject) where T : Component
    {
        return SpawnObject<T>(prefab, pos, rot, type);
    }
    public static void ReuturnObjectToPool(GameObject obj, PoolType type = PoolType.GameObject)
    {
        if (_cloneToPrefabMap.TryGetValue(obj, out GameObject prefab))
        {
            GameObject parentObject = SetParentObject(type);
            if (obj.transform.parent != parentObject.transform)
            {
                obj.transform.SetParent(parentObject.transform);
            }
            if (_objectPools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
            {
                pool.Release(obj);
            }
            else
            {
                Debug.LogWarning("No pool found for prefab: " + prefab.name);
            }
        }
        else
        {
            Debug.LogWarning("The object is not in the clone to prefab map: " + obj.name);
        }
    }
}
