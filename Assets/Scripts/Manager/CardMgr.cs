using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 卡牌管理器，负责检索卡牌
/// </summary>
public class CardMgr : Single<CardMgr>
{
    private Dictionary<string,BaseCard_SO> allCards = new Dictionary<string,BaseCard_SO>(); //全部卡牌字典

    /// <summary>
    /// 初始化
    /// </summary>
    public void Init()
    {
        allCards.Clear();

        BaseCard_SO[] baseCard_SOs = Resources.LoadAll<BaseCard_SO>("Cards"); //临时加载卡牌

        //将卡牌存储到字典，方便后续查找
        foreach(BaseCard_SO card in baseCard_SOs)
        {
            allCards.Add(card.id, card);
        }

        Debug.Log($"加载完毕，共加载{allCards.Count}张卡牌");
    }

    /// <summary>
    /// 用id查找卡牌
    /// </summary>
    /// <param name="id"></param>
    public BaseCard_SO FindCardWithID(string id)
    {
        if (allCards.ContainsKey(id))
            return allCards[id];
        else
        {
            Debug.LogError($"未在全部卡牌中找到id为:{id}的卡牌");
            return null;
        } 
    }

    /// <summary>
    /// Fisher-Yates 洗牌，原地打乱 List
    /// </summary>
    public void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1); // [0, i] 闭区间
            (list[i], list[j]) = (list[j], list[i]);   // C# 7+ 元组交换
        }
    }
}
