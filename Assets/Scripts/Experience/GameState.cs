using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState instance;
    public Experience currentExperience;
    [field: SerializeField] public GameObject exitScreen;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (exitScreen == null)
        {
            Debug.LogWarning("Please instantiate an exit screen");
        }
    }

    public void EnterExperience(string experience)
    {
        if (currentExperience != null) return;

        if (exitScreen)
        {
            exitScreen.SetActive(true);
        }

        switch (experience)
        {
            case "Doom":
                currentExperience = gameObject.AddComponent<DoomExperience>();
                currentExperience.StartExperience();
                break;
        }
    }

    public void ExitExperience()
    {
        currentExperience.EndExperience();
        Destroy(currentExperience);
        currentExperience = null;
    }
}