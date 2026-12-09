using UnityEngine;

[CreateAssetMenu(fileName = "GameSettings", menuName = "Settings/Game Settings")]
public class GameSettings : ScriptableObject
{
    public float FOV = 75f;
    public float MasterVolume = 1f;
    public float RenderScale = 0.25f;
    public bool VSync = true;
}