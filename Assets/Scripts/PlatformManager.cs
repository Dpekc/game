using UnityEngine;
using System.Collections.Generic;

public class PlatformManager : MonoBehaviour
{
    public static PlatformManager Instance;

    public enum ActiveColor { None, Red, Blue }
    public ActiveColor currentColor = ActiveColor.None;

    private List<GameObject> redPlatforms = new List<GameObject>();
    private List<GameObject> bluePlatforms = new List<GameObject>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        GameObject[] reds = GameObject.FindGameObjectsWithTag("RedPlatform");
        GameObject[] blues = GameObject.FindGameObjectsWithTag("BluePlatform");

        redPlatforms.AddRange(reds);
        bluePlatforms.AddRange(blues);

        SetPlatformsActive(redPlatforms, false);
        SetPlatformsActive(bluePlatforms, false);
    }

    public void SwitchToRed()
    {
        if (currentColor == ActiveColor.Red)
        {
            SetPlatformsActive(redPlatforms, false);
            currentColor = ActiveColor.None;
            return;
        }

        currentColor = ActiveColor.Red;
        SetPlatformsActive(redPlatforms, true);
        SetPlatformsActive(bluePlatforms, false);
    }

    public void SwitchToBlue()
    {
        if (currentColor == ActiveColor.Blue)
        {
            SetPlatformsActive(bluePlatforms, false);
            currentColor = ActiveColor.None;
            return;
        }

        currentColor = ActiveColor.Blue;
        SetPlatformsActive(redPlatforms, false);
        SetPlatformsActive(bluePlatforms, true);
    }

    void SetPlatformsActive(List<GameObject> platforms, bool active)
    {
        foreach (GameObject platform in platforms)
        {
            if (platform != null)
            {
                platform.GetComponent<Collider2D>().enabled = active;
                platform.GetComponent<SpriteRenderer>().enabled = active;
            }
        }
    }
}