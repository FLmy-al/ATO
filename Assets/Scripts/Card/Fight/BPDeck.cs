using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// BPÅÆ×éÊý¾Ý²ã
/// </summary>
public class BPDeck : MonoBehaviour
{
    private List<BPCard> cards = new List<BPCard>(); //³éÅÆ¶Ñbp¿¨ÅÆÁÐ±í
    private List<BPCard> discards = new List<BPCard>(); //ÆúÅÆ¶Ñbp¿¨ÅÆÁÐ±í
    private List<BPCard> woundCards = new List<BPCard>(); //ËðÉË¶Ñbp¿¨ÅÆÁÐ±í


    /// <summary>
    /// Ïò³éÅÆ¶ÑÄÚÌí¼Ó¿¨ÅÆ
    /// </summary>
    public void AddCardToCards(BPCard card)
    {
        if (card != null)
        {
            cards.Add(card);
        }
        else
        {
            Debug.LogError("Ìí¼Ó¿¨ÅÆÊ§°Ü£¬Î´ÕÒµ½¿¨ÅÆ»ò¿¨ÅÆÎª¿Õ");
        }
    }

    /// <summary>
    /// ´Ó³éÅÆ¶ÑÖÐÒÆ³ý¿¨ÅÆ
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
            Debug.LogError("ÒÆ³ý¿¨ÅÆÊ§°Ü£¬Î´ÕÒµ½¿¨ÅÆ»ò¿¨ÅÆÎª¿Õ");
        }
    }

    /// <summary>
    /// ÏòÆúÅÆ¶ÑÖÐÌí¼Ó¿¨ÅÆ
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
            Debug.LogError("Ìí¼Ó¿¨ÅÆÊ§°Ü£¬Î´ÕÒµ½¿¨ÅÆ»ò¿¨ÅÆÎª¿Õ");
        }
    }

    /// <summary>
    /// ´ÓÆúÅÆ¶ÑÖÐÒÆ³ý¿¨ÅÆ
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
            Debug.LogError("ÒÆ³ý¿¨ÅÆÊ§°Ü£¬Î´ÕÒµ½¿¨ÅÆ»ò¿¨ÅÆÎª¿Õ");
        }
    }

    /// <summary>
    /// ÏòËðÉË¶ÑÄÚÌí¼Ó¿¨ÅÆ
    /// </summary>
    public void AddCardToWoundCards(BPCard card)
    {
        if (card != null)
        {
            woundCards.Add(card);
        }
        else
        {
            Debug.LogError("Ìí¼Ó¿¨ÅÆÊ§°Ü£¬Î´ÕÒµ½¿¨ÅÆ»ò¿¨ÅÆÎª¿Õ");
        }
    }

    /// <summary>
    /// ´ÓËðÉË¶ÑÖÐÒÆ³ý¿¨ÅÆ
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
            Debug.LogError("ÒÆ³ý¿¨ÅÆÊ§°Ü£¬Î´ÕÒµ½¿¨ÅÆ»ò¿¨ÅÆÎª¿Õ");
        }
    }
}
