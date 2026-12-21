using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// BP卡牌数据层
/// </summary>
[CreateAssetMenu(fileName = "BPCard_SO",menuName = "BPCard_SO")]
public class BPCard : BaseCard_SO
{
    public List<EffectEntry> failEffects = new List<EffectEntry>(); //失败效果列表
    public List<EffectEntry> woundEffects = new List<EffectEntry>(); //损伤效果列表
    public List<EffectEntry> criticalEffects = new List<EffectEntry>(); //关键攻击效果列表

    public int Level; //卡牌等级

    public int woundDiff; //损伤难度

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
