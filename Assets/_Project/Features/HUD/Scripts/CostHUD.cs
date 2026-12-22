using Core.Events;
using TMPro;
using UnityEngine;

public sealed class CostHUD : MonoBehaviour, IEventListener<MovesChanged>
{

    [SerializeField] private TextMeshProUGUI costText;

    private void OnEnable() => this.EventStartListening<MovesChanged>();

    private void OnDisable() => this.EventStopListening<MovesChanged>();

    private void UpdateCost(int remainingCost)
    {
        costText.text = $"Remaining Cost : {remainingCost}";
    }

    // Moves Changed
    public void OnEvent(MovesChanged e)
    {
        UpdateCost(e.Remaining);
    }
}
