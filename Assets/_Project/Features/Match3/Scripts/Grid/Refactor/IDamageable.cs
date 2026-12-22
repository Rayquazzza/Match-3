using UnityEngine;

public interface IDamageable 
{
    int Health { get; }
    int ScoreValue { get; }
    bool TakeDamage(int amount = 1);
}
