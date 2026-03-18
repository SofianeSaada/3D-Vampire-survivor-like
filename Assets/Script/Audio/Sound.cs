using UnityEngine;

[System.Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;
    [Header("Volume Control")]
    [Range(0f, 1f)]
    public float volumeScale = 1f;
}