using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DoomUI : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private Button button;

    void Awake()
    {
        if (canvas == null)
        {
            canvas = GetComponent<Canvas>();
        }
        if (button == null)
        {
            button = GetComponentInChildren<Button>();
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvas.worldCamera = Camera.main;
    }

    public void StartExperience()
    {
        Debug.Log("Ohio button pressed");
        GameState.instance.EnterExperience("Doom");
    }
}
