using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    [Header("Back Ground Sound")]
    public Slider backGroundVolumeSlider;
    public AudioSource[] backGroundVolumeAS;
    public Sprite openBGSoundSprite;
    public Sprite closeBGSoundSprite;
    public Image btnOpenCloseBGSound;

    [Header("FX Sound")]
    public Slider FXVolumeSlider;
    public AudioSource[] FXVolumeAS;
    public Sprite openFXSoundSprite;
    public Sprite closeFXSoundSprite;
    public Image btnOpenCloseFXSound;


    void Start()
    {
        backGroundVolumeSlider.value = PlayerPrefs.GetFloat("BGSound",1f);
        FXVolumeSlider.value = PlayerPrefs.GetFloat("FXSound", 0.7f);
    }

    void Update()
    {
        
        foreach (AudioSource source in backGroundVolumeAS) { source.volume = backGroundVolumeSlider.value; }
        foreach (AudioSource source in FXVolumeAS) { source.volume = FXVolumeSlider.value; }
        PlayerPrefs.SetFloat("BGSound", backGroundVolumeSlider.value);
        PlayerPrefs.SetFloat("FXSound", FXVolumeSlider.value);

        if (backGroundVolumeSlider.value != 0)
        {
            btnOpenCloseBGSound.sprite = openBGSoundSprite;
        }
        else
        {
            btnOpenCloseBGSound.sprite = closeBGSoundSprite;
        }
        if (FXVolumeSlider.value != 0)
        {
            btnOpenCloseFXSound.sprite = openFXSoundSprite;
        }
        else
        {
            btnOpenCloseFXSound.sprite = closeFXSoundSprite;
        }
    }

    public void OnClickOpenCloseBG()
    {
        if(backGroundVolumeSlider.value == 0) 
        {
            backGroundVolumeSlider.value = 1;
            PlayerPrefs.SetFloat("BGSound", 1f);
            btnOpenCloseBGSound.sprite = openBGSoundSprite;
        }
        else
        {
            backGroundVolumeSlider.value = 0;
            PlayerPrefs.SetFloat("BGSound", 0f);
            btnOpenCloseBGSound.sprite = closeBGSoundSprite;
        }
    }

    public void OnClickOpenCloseFX()
    {
        if (FXVolumeSlider.value == 0)
        {
            FXVolumeSlider.value = 1;
            PlayerPrefs.SetFloat("FXSound", 1f);
            btnOpenCloseFXSound.sprite = openFXSoundSprite;
        }
        else
        {
            FXVolumeSlider.value = 0;
            PlayerPrefs.SetFloat("FXSound", 0f);
            btnOpenCloseFXSound.sprite = closeFXSoundSprite;
        }
    }
}
