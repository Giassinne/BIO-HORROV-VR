using UnityEngine;
using UnityEngine.UI;

public class ShootableButton : MonoBehaviour
{
    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
    }

    public void OnHit()
    {
        if (button != null && button.interactable && button.gameObject.activeInHierarchy)
        {
            Debug.Log("ShootableButton hit: " + gameObject.name);
            button.onClick.Invoke();
        }
    }
}
