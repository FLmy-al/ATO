using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 使徒基类
/// </summary>
public class BaseMonster : MonoBehaviour
{
    public List<MonsterLevel> monsterLevels = new List<MonsterLevel>(); //使徒等级数值列表

    public MonsterLevel currentLevel; //当前使徒等级

    public BaseCard_SO singature; //标志行为
    public BaseCard_SO rountine; //常规行为

    [Min(1)]public int size_x; //尺寸x
    [Min(1)]public int size_y; //尺寸y
}

/// <summary>
/// 使徒等级数值
/// </summary>
[Serializable]
public class MonsterLevel
{
    [Min(1)] public int avoidDiff; //损伤难度
    [Min(1)] public int speed; //速度
    [Min(1)]public int hp; //血量
}
