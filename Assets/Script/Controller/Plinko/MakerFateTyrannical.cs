// Project: Plinko
// FileName: MakerFateTyrannical.cs
// Author: AX
// CreateDate: 20230427
// CreateTime: 15:38
// Description:

using System;
using UnityEngine;

public class MakerFateTyrannical : MonoBehaviour
{
    private void OnMouseOver()
    {

        if (Input.GetMouseButtonDown(0))
        {
            float x = Input.mousePosition.x;
            ScoreWallTraffic.Instance.GeneKeaWall(x);

            //打点 关闭商店后行为
            CashOutManager.UseCustomer().SendEvent1304();
        }
    }



}