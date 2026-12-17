using UnityEngine;

public class ExperienceManager : MonoBehaviour
{
    public static ExperienceManager instance;
    public Experience currentExperience;
    [field: SerializeField] public GameObject exitScreen;
    [field: SerializeField] public GameObject holograms;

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
            exitScreen = GameObject.Find("ExitExperience");
        }
        if (holograms == null)
        {
            holograms = GameObject.Find("Holograms");
        }
    }

    public void EnterExperience(string experience)
    {
        if (currentExperience != null) return;

        if (exitScreen)
        {
            exitScreen.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Exit screen couldn't be found, please initialize it or check its name");
            return;
        }

        if (holograms)
        {
            holograms.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Holograms couldn't be found, please initialize it or check its name");
            return;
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
        exitScreen.SetActive(false);
        holograms.SetActive(true);
    }
}