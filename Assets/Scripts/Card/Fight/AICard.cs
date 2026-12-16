using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// AI卡牌数据层
/// </summary>
[CreateAssetMenu(fileName = "AICard",menuName = "AICard")]
public class AICard : BaseCard_SO
{
    public List<BaseEffect_SO> beforeAttackEffects = new List<BaseEffect_SO>(); //攻击前效果列表
    public List<BaseEffect_SO> attackEffects = new List<BaseEffect_SO>(); //攻击效果列表
    public List<BaseEffect_SO> afterAttactEffects = new List<BaseEffect_SO>(); //攻击后效果列表

    public int Level; //卡牌等级

    public int aviodFrequency; //躲避频率
    public int aviodLevel; //躲避难度

    public int damageSingle; //单次伤害量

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
    public void AfterAttactEffect()
    {

    }
}
