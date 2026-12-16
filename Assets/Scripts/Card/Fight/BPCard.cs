using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// BP卡牌数据层
/// </summary>
public class BPCard : BaseCard_SO
{
    public List<BaseEffect_SO> failEffects = new List<BaseEffect_SO>(); //失败效果列表
    public List<BaseEffect_SO> woundEffects = new List<BaseEffect_SO>(); //损伤效果列表
    public List<BaseEffect_SO> criticalEffects = new List<BaseEffect_SO>(); //关键攻击效果列表

    public int Level; //卡牌等级

    public int woundLevel; //损伤难度

    //掉落物

    /// <summary>
    /// 失败效果
    /// </summary>
    public void FailEffect()
    {

    }

    /// <summary>
    /// 损伤效果
    /// </summary>
    public void WoundEffect()
    {

    }

    /// <summary>
    /// 关键攻击效果
    /// </summary>
    public void CriticalEffect()
    {

    }
}
