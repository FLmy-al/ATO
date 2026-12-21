using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// BP牌组数据层
/// </summary>
public class BPDeck : Single<BPDeck>
{
    private List<BPCard> cards = new List<BPCard>(); //抽牌堆bp卡牌列表
    private List<BPCard> discards = new List<BPCard>(); //弃牌堆bp卡牌列表
    private List<BPCard> woundCards = new List<BPCard>(); //损伤堆bp卡牌列表

    public List<BPCard> firstLevelCards = new List<BPCard>(); //一级卡牌牌堆
    public List<BPCard> secondLevelCards = new List<BPCard>(); //二级卡牌牌堆
    public List<BPCard> thirdLevelCards = new List<BPCard>(); //三级卡牌牌堆

    /// <summary>
    /// 加载BP牌组
    /// </summary>
    /// <param name="monsterName"></param>
    public void LoadCard(string monsterName)
    {
        if (monsterName != "")
        {
            //清空牌组
            cards.Clear();
            discards.Clear();
            woundCards.Clear();
            firstLevelCards.Clear();
            secondLevelCards.Clear();
            thirdLevelCards.Clear();
            //添加新牌组
            BPCard[] allCards = Resources.LoadAll<BPCard>("Cards/" + monsterName + "/BPCards");
            Debug.Log("共加载" + allCards.Length + "张BP卡牌");
            foreach (BPCard card in allCards)
            {
                switch (card.Level)
                {
                    case 1:
                        firstLevelCards.Add(card);
                        break;
                    case 2:
                        secondLevelCards.Add(card);
                        break;
                    case 3:
                        thirdLevelCards.Add(card);
                        break;
                    default:
                        Debug.LogError(card.cardName + " 未定义卡牌等级");
                        break;
                }
            }
            //将等级一的卡牌添加到抽牌堆
            foreach (BPCard card in firstLevelCards)
            {
                cards.Add(card);
            }
            firstLevelCards.Clear();
            //洗牌抽牌堆
            CardMgr.Instance.Shuffle<BPCard>(cards);
        }
        else
        {
            Debug.LogError("需要加载的怪物名称为空");
        }
    }

    /// <summary>
    /// 向抽牌堆内添加卡牌
    /// </summary>
    public void AddCardToCards(BPCard card)
    {
        if (card != null)
        {
            cards.Add(card);
        }
        else
        {
            Debug.LogError("添加卡牌失败，未找到卡牌或卡牌为空");
        }
    }

    /// <summary>
    /// 从抽牌堆中移除卡牌
    /// </summary>
    /// <param name="addCard"></param>
    public void RemoveCardFromCards(BPCard card)
    {
        if (card != null)
        {
            if (cards.Contains(card))
            {
                cards.Remove(card);
            }
        }
        else
        {
            Debug.LogError("移除卡牌失败，未找到卡牌或卡牌为空");
        }
    }

    /// <summary>
    /// 向弃牌堆中添加卡牌
    /// </summary>
    /// <param name="addCard"></param>
    public void AddCardToDiscards(BPCard card)
    {
        if (card != null)
        {
            discards.Add(card);
        }
        else
        {
            Debug.LogError("添加卡牌失败，未找到卡牌或卡牌为空");
        }
    }

    /// <summary>
    /// 从弃牌堆中移除卡牌
    /// </summary>
    /// <param name="addCard"></param>
    public void RemoveCardFromDiscards(BPCard card)
    {
        if (card != null)
        {
            if (discards.Contains(card))
            {
                discards.Remove(card);
            }
        }
        else
        {
            Debug.LogError("移除卡牌失败，未找到卡牌或卡牌为空");
        }
    }

    /// <summary>
    /// 向损伤堆内添加卡牌
    /// </summary>
    public void AddCardToWoundCards(BPCard card)
    {
        if (card != null)
        {
            woundCards.Add(card);
        }
        else
        {
            Debug.LogError("添加卡牌失败，未找到卡牌或卡牌为空");
        }
    }

    /// <summary>
    /// 从损伤堆中移除卡牌
    /// </summary>
    /// <param name="card"></param>
    public void RemoveCardFromWoundCards(BPCard card)
    {
        if (card != null)
        {
            if (woundCards.Contains(card))
            {
                woundCards.Remove(card);
            }
        }
        else
        {
            Debug.LogError("移除卡牌失败，未找到卡牌或卡牌为空");
        }
    }
}
