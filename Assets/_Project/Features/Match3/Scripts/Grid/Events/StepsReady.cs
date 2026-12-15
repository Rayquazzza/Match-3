using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct StepsReady 
{
    public readonly IReadOnlyList<IBoardStep> Steps;
    public StepsReady(IReadOnlyList<IBoardStep> steps) { Steps = steps; }
}
