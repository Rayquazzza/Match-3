using UnityEngine;

public class PooledVfx : MonoBehaviour
{
    private ParticleSystem _ps;

    private void Awake()
    {
        _ps = GetComponent<ParticleSystem>();
    }

    private void OnEnable()
    {
        _ps.Clear(true);
        _ps.Play(true);
    }
}