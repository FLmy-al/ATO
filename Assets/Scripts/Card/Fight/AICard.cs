using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// AI卡牌数据层
/// </summary>
[CreateAssetMenu(fileName = "AICard_SO",menuName = "AICard_SO")]
public class AICard : BaseCard_SO
{
    public List<EffectEntry> beforeAttackEffects = new List<EffectEntry>(); //攻击前效果列表
    public List<EffectEntry> attackEffects = new List<EffectEntry>(); //攻击效果列表
    public List<EffectEntry> afterAttackEffects = new List<EffectEntry>(); //攻击后效果列表

    [Min(1)]public int Level; //卡牌等级

    [Min(1)]public int aviodFrequency; //躲避频率
    [Min(1)]public int aviodLevel; //躲避难度

    [Min(1)] public int damageSingle; //单次伤害量

    /// <summary>
    /// 攻击前效果
    /// </summary>
    public void BeforeAttackEffect()
    {

    }

    /// <summary>
    /// 攻击效果
    /// </summary>
    /// <param name="Frequency"></param>
    public void AttackEffect(int Frequency)
    {

    }

    /// <summary>
    /// 攻击后效果
    /// </summary>
    public void AfterAttackEffect()
    {

    }
}
