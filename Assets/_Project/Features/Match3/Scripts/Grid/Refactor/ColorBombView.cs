using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class ColorBombView : SpecialPieceView
{
    private IPoolingService _pool;

    [SerializeField] private GameObject _boltPrefab;
    [SerializeField] private float _travelTime = 0.5f;

    private void Start()
    {
        _pool = GameServiceLocator.Get<IPoolingService>();
    }

    public override IEnumerator PlayEffect(List<Vector3> targets)
    {
        if (_boltPrefab == null || targets.Count == 0)
            yield break;

        Vector3 origin = transform.position;

        foreach (Vector3 target in targets)
        {
            GameObject effect = _pool.GetFromPool(_boltPrefab, origin, Quaternion.identity);
            effect.transform.position = origin;

            if (effect.TryGetComponent(out LightingBoltEffect bolt))
            {
                bolt.Setup(target, _travelTime);
            }
        }

        yield return new WaitForSeconds(_travelTime);
    }
}