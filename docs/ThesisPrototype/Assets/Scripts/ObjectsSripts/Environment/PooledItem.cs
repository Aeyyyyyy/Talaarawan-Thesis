using UnityEngine;

public class PooledItem : MonoBehaviour, IPoolable
{
    [SerializeField] private string poolKey = "Object_";

    public void OnSpawnFromPool()
    {
        //reset state upong being borrowed from pool
    }

    public void OnReturnToPool()
    {
        //clear and stop all activities
    }

    public void DespawnSelf()
    {
        ObjectPoolManager.Instance.ReturnToPool(poolKey, gameObject);
    }
}
