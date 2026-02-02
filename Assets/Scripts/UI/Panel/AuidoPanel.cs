using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AuidoPanel : PanelBase
{
    [SerializeField]private Button backBtn;
    [SerializeField]private Slider mainSlider;
    [SerializeField]private Slider BGMSlider;
    [SerializeField]private Slider SFXSlider;

    override protected void Start()
    {
        base.Start();
        backBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.CloseUI("AudioPanel",UILayer.Popup);
        });
        mainSlider.onValueChanged.AddListener(delegate {MainValueChangeCheck(); });
        BGMSlider.onValueChanged.AddListener(delegate { BGMValueChangeCheck();});
        SFXSlider.onValueChanged.AddListener(delegate { SFXValueChangeCheck();});
    }

    private void MainValueChangeCheck()
    {
        AudioManager.Instance.MainVolume = mainSlider.value;
    }
    private void BGMValueChangeCheck()
    {
        AudioManager.Instance.BGMVolume = BGMSlider.value;
    }
    private void SFXValueChangeCheck()
    {
        AudioManager.Instance.SFXVolume = SFXSlider.value;
    }
}
