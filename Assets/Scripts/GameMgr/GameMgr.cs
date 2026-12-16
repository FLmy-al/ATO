using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 游戏管理器，用于初始化所有管理器
/// </summary>
public class GameMgr : SingleMono<GameMgr>
{
    private void Awake()
    {
        //场景切换不移除
        DontDestroyOnLoad(this);
        //卡牌管理器初始化
        CardMgr.Instance.Init();
    }
}
