using UnityEngine.EventSystems;

// Implemented by items in a ScrollCenterScaler list that want to know when they pass over the center mark
// (e.g. to hide their own background so the mark shows through).
public interface ICenterMarkHandler : IEventSystemHandler
{
    void OnCenterMarkEnter();
    void OnCenterMarkExit();
}
