using UnityEngine.EventSystems;

// Sent every frame by ScrollCenterScaler to each item: how far it is from the center mark,
// in viewport heights (0 = on the mark). Lets an item resize or restyle its own content by distance.
public interface ICenterDistanceHandler : IEventSystemHandler
{
    void OnCenterDistance(float distance);
}

public class CenterDistanceEventData : BaseEventData
{
    public float Distance;

    public CenterDistanceEventData(EventSystem eventSystem) : base(eventSystem) { }
}
