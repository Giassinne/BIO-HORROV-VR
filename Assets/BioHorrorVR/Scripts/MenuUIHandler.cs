using UnityEngine;

public class MenuUIHandler : MonoBehaviour
{
    public void OnStartButtonPressed()
    {
        if (VRSimpleGameManager.Instance != null)
        {
            VRSimpleGameManager.Instance.StartGame();
        }
    }

    public void OnReplayButtonPressed()
    {
        if (VRSimpleGameManager.Instance != null)
        {
            VRSimpleGameManager.Instance.Restart();
        }
    }
}
