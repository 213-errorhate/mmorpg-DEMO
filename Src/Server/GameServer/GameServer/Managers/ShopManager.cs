using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common;
using Common.Data;
using GameServer.Services;
using Network;
using SkillBridge.Message;

namespace GameServer.Managers
{
    class ShopManager : Singleton<ShopManager>
    {
        public Result BuyItem(NetConnection<NetSession> sender, int shopId, int shopItemId) 
        {
            if (!DataManager.Instance.ShopItems.ContainsKey(shopId))
                return Result.Failed;

            ShopItemDefine shopItem;
            if (DataManager.Instance.ShopItems[shopId].TryGetValue(shopItemId, out shopItem)) 
            {
                Log.InfoFormat("BugItem : character:{0} : itemId:{1} : Count:{2} : Price:{3} : Status:{4}", sender.Session.Character.Id, shopItem.ItemID, shopItem.Count, shopItem.Price, shopItem.Status);
                if (sender.Session.Character.Gold > shopItem.Price) 
                {
                    sender.Session.Character.ItemManager.AddItem(shopItem.ItemID, shopItem.Count);
                    sender.Session.Character.Gold -= shopItem.Price;
                    DBService.Instance.Save(false);
                    return Result.Success;
                }
                return Result.Failed;
            }
            return Result.Failed;
        }
    }
}
