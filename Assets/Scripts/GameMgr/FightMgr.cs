using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightMgr : BaseMgr<FightMgr>
{
    public bool isFight = false; //用于判断是否处于战斗中

    public GameObject currentChooseCharactor; //当前行动的角色
    public GameObject currentAttactedCharactor; //被攻击的角色

    public string currentmonster; //当前对战的敌人
    public AICard currentAICard; //当前使用的AI卡
    public BPCard currentBPCard; //当前使用的BP卡

    public int FigthTurn; //当前战斗轮数

    /// <summary>
    /// 战斗初始化
    /// </summary>
    /// <param name="monster"></param>
    public void BeginFight(string monster)
    {
        isFight = true; //设置为战斗中

        //加载场景

        //生成场景物品

        //生成敌人与玩家

        //初始化AI牌组和BP牌组

        //进入AI行动
    }

    /// <summary>
    /// 结束战斗
    /// </summary>
    /// <param name="monster"></param>
    public void EndFight(string monster)
    {
        //结算损伤牌堆

        //结算死亡泰坦

        isFight = false; //设置为非战斗中
    }

    /// <summary>
    /// AI行为
    /// </summary>
    public void AIAction()
    {
        //清空指示物池

        //抽取AI卡

        //计算攻击目标

        //计算能否攻击到目标

        //发动躲避效果

        //计算攻击命中效果

        //发动攻击后效果

        //进入玩家阶段
    }
}
