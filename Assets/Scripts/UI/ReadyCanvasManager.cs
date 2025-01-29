using UnityEngine;
using UnityEngine.UI;

public class ReadyCanvasManager : BasicManager
{
    public static ReadyCanvasManager Instance;
    
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Button button;
    
    protected override void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        base.Awake();
    }

    public void SetEnabled(bool canvasEnabled)
    {
        canvasGroup.alpha = canvasEnabled ? 1 : 0;
    }
}
