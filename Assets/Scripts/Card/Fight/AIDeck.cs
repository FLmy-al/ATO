using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// AI牌组数据层
/// </summary>
public class AIDeck : Single<AIDeck>
{
    private List<AICard> cards = new List<AICard>(); //抽牌堆ai卡牌列表
    private List<AICard> discards = new List<AICard>(); //弃牌堆ai卡牌列表

    public List<AICard> firstLevelCards = new List<AICard>(); //一级卡牌牌堆
    public List<AICard> secondLevelCards = new List<AICard>(); //二级卡牌牌堆
    public List<AICard> thirdLevelCards = new List<AICard>(); //三级卡牌牌堆

    /// <summary>
    /// 加载AI牌组
    /// </summary>
    /// <param name="monsterName"></param>
    public void LoadCard(string monsterName)
    {
        if (monsterName != "")
        {
            //清空牌组
            cards.Clear();
            discards.Clear();
            firstLevelCards.Clear();
            secondLevelCards.Clear();
            thirdLevelCards.Clear();
            //添加新牌组
            AICard[] allCards = Resources.LoadAll<AICard>("Cards/" + monsterName + "/AICards");
            Debug.Log("共加载" + allCards.Length + "张AI卡牌");
            foreach (AICard card in allCards)
            {
                switch(card.Level)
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
            foreach(AICard card in firstLevelCards)
            {
                cards.Add(card);
                firstLevelCards.Remove(card);
            }
            //洗牌抽牌堆
            CardMgr.Instance.Shuffle<AICard>(cards);
        }else
        {
            Debug.LogError("需要加载的怪物名称为空");
        }
    }

    /// <summary>
    /// 向抽牌堆内添加卡牌
    /// </summary>
    public void AddCardToCards(AICard card)
    {
        if(card != null)
        {
            cards.Add(card);
        }else
        {
            Debug.LogError("添加卡牌失败，未找到卡牌或卡牌为空");
        }
    }

    /// <summary>
    /// 从抽牌堆中移除卡牌
    /// </summary>
    /// <param name="addCard"></param>
    public void RemoveCardFromCards(AICard card)
    {
        if(card != null)
        {
            if(cards.Contains(card))
            {
                cards.Remove(card);
            }
        }else
        {
            Debug.LogError("移除卡牌失败，未找到卡牌或卡牌为空");
        }
    }

    /// <summary>
    /// 向弃牌堆中添加卡牌
    /// </summary>
    /// <param name="addCard"></param>
    public void AddCardToDiscards(AICard card)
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
    public void RemoveCardFromDiscards(AICard card)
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
}
