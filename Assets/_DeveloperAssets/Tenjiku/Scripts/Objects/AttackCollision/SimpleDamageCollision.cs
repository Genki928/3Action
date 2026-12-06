using System.Collections.Generic;
using UnityEngine;

public class SimpleDamageCollision : DamageCollisionBase
{
    HashSet<Collider> _list = new();

    void OnTriggerEnter(Collider col)
    {
        if (col.TryGetComponent<CharacterBase>(out var cb))
        {
            // 既に効果を適応済みなら中断
            if (!_list.Add(col)) return;

            InteractContext ictx = new(cb);

            // メインハンドに持つアイテムが持つ、実行時におこる処理を実行
            foreach (var ability in _ability)
            {
                // 実行時効果を持つなら関数を実行
                if (ability is InteractAbility impact)
                {
                    impact.Interact(ictx);
                }
            }
        }
    }
}