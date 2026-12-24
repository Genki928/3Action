using System.Collections.Generic;
using UnityEngine;

public class EffectDisplayManager : MonoBehaviour
{
    List<EffectDisplayObject> _effects;
    PlayerController _player;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    void EnableIcon(int id)
    {
        ;
    }

    void DisableIcon(int id)
    {
        ;
    }

    //void OnEnable()
    //{
    //    if (_player == null) return;

    //    _player.MoveSpeed.OnGotEffect += EnableIcon;
    //    _player.Power.OnGotEffect += EnableIcon;

    //    _player.MoveSpeed.OnRemovedEffect += DisableIcon;
    //    _player.Power.OnRemovedEffect += DisableIcon;
    //}

    //void OnDisable()
    //{
    //    if (_player == null) return;

    //    _player.MoveSpeed.OnGotEffect -= EnableIcon;
    //    _player.Power.OnGotEffect -= EnableIcon;

    //    _player.MoveSpeed.OnRemovedEffect -= DisableIcon;
    //    _player.Power.OnRemovedEffect -= DisableIcon;
    //}
}
