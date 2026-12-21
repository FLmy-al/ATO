using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 骰子管理器
/// </summary>
public class DiceMgr : Single<DiceMgr>
{
    /// <summary>
    /// 投掷数个六面骰,加上加值
    /// </summary>
    public int[] SixSideDice(int count,int add)
    {
        int[] results = new int[count];
        for(int i = 0;i < count;i++)
        {
            results[i] = Random.Range(1, 6 + 1) + add; //Range左闭右开
        }
        return results;
    }
    /// <summary>
    /// 投掷数个十面骰,加上加值
    /// </summary>
    /// <param name="add"></param>
    /// <returns></returns>
    public int[] TenSideDice(int count, int add)
    {
        int[] results = new int[count];
        for (int i = 0; i < count; i++)
        {
            results[i] = Random.Range(1, 10 + 1) + add; //Range左闭右开
        }
        return results;
    }
}
