using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Prototype route booking. Scene transitions require destination scenes in Build Settings.</summary>
public sealed class TravelBooking : MonoBehaviour
{
    [SerializeField] private Wallet wallet;
    [SerializeField] private TravelRoute[] routes;

    public bool Book(string routeId)
    {
        if (!wallet || routes == null) return false;
        TravelRoute route = null;
        foreach (var item in routes) if (item && item.routeId == routeId) { route = item; break; }
        if (route == null || string.IsNullOrEmpty(route.destinationScene)) return false;
        if (!Application.CanStreamedLevelBeLoaded(route.destinationScene)) return false;
        if (!wallet.TrySpend(route.ticketPrice)) return false;
        EgyptSaveSystem.SetScene(route.destinationScene);
        EgyptSceneFlow.TargetScene = route.destinationScene;
        SceneManager.LoadScene("Loading");
        return true;
    }
}