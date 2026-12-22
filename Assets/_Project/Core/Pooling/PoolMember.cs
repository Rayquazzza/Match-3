using UnityEngine;

public class PoolMember : MonoBehaviour
{
    public GameObject myPrefab;
    private bool _isReturning;

    public void ReturnToPool()
    {
        if (_isReturning || this == null || gameObject == null) return;
        _isReturning = true;

        var pool = GameServiceLocator.Get<IPoolingService>();
        if (pool == null)
        {
            _isReturning = false;
            return;
        }

        if (transform.parent == null || transform.parent.gameObject.activeInHierarchy)
        {
            transform.SetParent(null);
        }

        pool.ReturnToPool(myPrefab, gameObject);
        _isReturning = false;
    }
}