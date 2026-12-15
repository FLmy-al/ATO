using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 卡牌数据基类
/// </summary>
[CreateAssetMenu(fileName = "Card_SO", menuName = "Card")]
public class BaseCard_SO : ScriptableObject
{
    public string id; //卡牌id
    public string cardName; //卡牌名称
    public string description; //卡牌描述
    public Sprite frontSprite; //正面卡牌图片
    public Sprite backSprite; //反面卡牌图片
}
