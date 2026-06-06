using UnityEngine;

public class ImageManager : MonoBehaviour
{
    public static ImageManager Instance;

    public DialogImageSO DialogImageSO;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public Sprite GetCgByName(string ImageName)
    {
        return DialogImageSO.GetCgByName(ImageName);
    }
    public Sprite GetIconByName(string ImageName)
    {
        return DialogImageSO.GetIconByName(ImageName);
    }
    public Sprite GetWeatherIcon(WeatherType weatherType)
    {
        return DialogImageSO.GetWeatherIcon(weatherType);
    }

}
