using UnityEngine;

public readonly struct SwapPlayed
{
    public readonly bool IsRevert;

    public SwapPlayed(bool isRevert)
    {
        IsRevert = isRevert;
    }
}
