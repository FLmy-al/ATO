using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 卡牌效果基类
/// </summary>
public abstract class BaseEffect_SO : ScriptableObject
{
    public abstract void Effect(EffectContext context,EffectParameter parameter);
}
/// <summary>
/// 效果上下文
/// </summary>
public class EffectContext
{
    public GameObject actor; //发动者
    public Titan target; //目标
}
/// <summary>
/// 效果数值
/// </summary>
[Serializable]
public class EffectParameter
{
    public int amount;
}
