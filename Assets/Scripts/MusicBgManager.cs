using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicBgManager : MonoBehaviour
{
    private const string PLAYER_PREFS_MUSIC_BG_VOLUME = "MusicBgVolume";// key de luu do am cua nhac nen trong PlayerPrefs
    public static MusicBgManager Instance { get; private set; }
    private AudioSource audioSource;
    private float volume = .3f;

    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();// lay component AudioSource tren GameObject nay
        volume = PlayerPrefs.GetFloat(PLAYER_PREFS_MUSIC_BG_VOLUME, .3f);// lay do am cua nhac nen tu PlayerPrefs, neu chua co thi su dung gia tri mac dinh la 0.3
        audioSource.volume = volume;// dat do am cua AudioSource bang do am hien tai
    }
    
    public void ChangeVolume()
    {
        volume += 0.1f;// tang do am len 0.1
        if(volume > 1f){
            volume = 0f;// neu do am lon hon 1 thi dat lai do am ve 0
        }
        audioSource.volume = volume;// dat do am cua AudioSource bang do am hien tai
        PlayerPrefs.SetFloat(PLAYER_PREFS_MUSIC_BG_VOLUME, volume);// luu do am hien tai vao PlayerPrefs de co the lay lai do am khi load lai game
        PlayerPrefs.Save();// luu PlayerPrefs
    }
    public float GetVolume()
    {
        return volume;// tra ve do am hien tai
    }
}
