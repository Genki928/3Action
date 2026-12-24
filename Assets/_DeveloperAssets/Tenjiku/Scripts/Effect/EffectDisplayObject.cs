using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EffectDisplayObject : MonoBehaviour
{
    Image _effectObj;
    List<Image> _arrowObj;
    bool _isInit = false;

    void Update()
    {
        if (!_isInit) return;
    }

    public void Init(Sprite effectImg, Sprite arrowImg)
    {
        // ‰æ‘œİ’è
        _effectObj.sprite = effectImg;
        foreach (var arrow in _arrowObj)
            arrow.sprite = arrowImg;

        // ‰Šú‰»
        _isInit = true;
    }
}
