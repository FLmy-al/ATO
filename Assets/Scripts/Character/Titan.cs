using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 泰坦数据层
/// </summary>
public class Titan : MonoBehaviour
{
    public int wound; //损伤数值
    public int fate; //命运数值
    public int rage; //怒气数值

    public int speed; //移动距离

    public TitanType type; //泰坦类型

    public Sprite background; //背景图

    /// <summary>
    /// 受到攻击伤害
    /// </summary>
    public void GetAttackDamage(int damage)
    {
        wound += damage;

        //抽取损伤卡牌
    }

    /// <summary>
    /// 受到效果伤害
    /// </summary>
    public void GetEffectDamage(int damage)
    {
        wound += damage;
    }
}

/// <summary>
/// 泰坦类型
/// </summary>
public enum TitanType
{
    dreamWalker //梦行者
}

