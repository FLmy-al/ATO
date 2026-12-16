using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ÉËº¦Ð§¹û
/// </summary>
public class DamageEffect : BaseEffect_SO
{
    public override void Effect(EffectContext context,EffectParameter parameter)
    {
        context.target.GetEffectDamage(parameter.amount);
    }
}
