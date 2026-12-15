using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// AIÅÆ×éÊý¾Ý²ã
/// </summary>
public class AIDeck
{
    private List<AICard> cards = new List<AICard>(); //³éÅÆ¶Ñai¿¨ÅÆÁÐ±í
    private List<AICard> discards = new List<AICard>(); //ÆúÅÆ¶Ñai¿¨ÅÆÁÐ±í


    /// <summary>
    /// Ïò³éÅÆ¶ÑÄÚÌí¼Ó¿¨ÅÆ
    /// </summary>
    public void AddCardToCards(AICard card)
    {
        if(card != null)
        {
            cards.Add(card);
        }else
        {
            Debug.LogError("Ìí¼Ó¿¨ÅÆÊ§°Ü£¬Î´ÕÒµ½¿¨ÅÆ»ò¿¨ÅÆÎª¿Õ");
        }
    }

    /// <summary>
    /// ´Ó³éÅÆ¶ÑÖÐÒÆ³ý¿¨ÅÆ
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
            Debug.LogError("ÒÆ³ý¿¨ÅÆÊ§°Ü£¬Î´ÕÒµ½¿¨ÅÆ»ò¿¨ÅÆÎª¿Õ");
        }
    }

    /// <summary>
    /// ÏòÆúÅÆ¶ÑÖÐÌí¼Ó¿¨ÅÆ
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
            Debug.LogError("Ìí¼Ó¿¨ÅÆÊ§°Ü£¬Î´ÕÒµ½¿¨ÅÆ»ò¿¨ÅÆÎª¿Õ");
        }
    }

    /// <summary>
    /// ´ÓÆúÅÆ¶ÑÖÐÒÆ³ý¿¨ÅÆ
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
            Debug.LogError("ÒÆ³ý¿¨ÅÆÊ§°Ü£¬Î´ÕÒµ½¿¨ÅÆ»ò¿¨ÅÆÎª¿Õ");
        }
    }
}
