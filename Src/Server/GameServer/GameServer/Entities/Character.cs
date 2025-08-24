using Common.Data;
using GameServer.Core;
using GameServer.Managers;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Network;
using Common;
using GameServer.Models;

namespace GameServer.Entities
{
    class Character : Creature, IPostResponser
    {
       
        public TCharacter Data;

        public ItemManager ItemManager;
        public StatusManager StatusManager;
        public QuestManager QuestManager;
        public FriendManager FriendManager;

        public Team Team;
        public double TeamUpdateTs;

        public Guild Guild;
        public double GuildUpdateeTS;

        public Chat Chat;

        public Character(CharacterType type,TCharacter cha):
            base(type, cha.TID, cha.Level, new Core.Vector3Int(cha.MapPosX, cha.MapPosY, cha.MapPosZ),new Core.Vector3Int(100,0,0))
        {
            Data = cha;
            Id = cha.ID;
            Info.Id = cha.ID;
            Info.Name = cha.Name;
            Info.Exp = cha.Exp;
            Info.Gold = cha.Gold;
            Info.Class = (CharacterClass)cha.Class;
            Info.mapId = cha.MapID;
            Info.Bag = new NBagInfo();
            Info.Bag.Unlocked = Data.Bag.Unlocked;
            Info.Bag.Items = Data.Bag.Items;
            Info.Equips = Data.Equips;
            Info.Ride = 0;

            ItemManager = new ItemManager(this);
            ItemManager.GetItemInfos(Info.Items);
            StatusManager = new StatusManager(this);
            QuestManager = new QuestManager(this);
            QuestManager.GetQuestInfos(Info.Quests);
            FriendManager = new FriendManager(this);
            FriendManager.GetFriendInfos(Info.Friends);

            Guild = GuildManager.Instance.GetGuild(Data.GuildId);

            Chat = new Chat(this);

            Info.attrDynamic = new NAttributeDynamic();
            Info.attrDynamic.Hp = cha.HP;
            Info.attrDynamic.Mp = cha.MP;
        }

        internal void AddExp(int exp)
        {
            Exp += exp;
            CheckLevelUp();
        }

        private void CheckLevelUp()
        {
            //经验公式：EXP = POWER(LV,3) * 10 + LV * 40 + 50
            long needExp = (long)Math.Pow(Level, 3) * 10 + Level * 40 + 50;
            if (Exp > needExp)
            {
                LevelUp();
            }
        }

        private void LevelUp()
        {
            Level += 1;
            Log.InfoFormat("Character[{0}:{1}] LevelUp:{2}", Id, Info.Name, Level);
            CheckLevelUp();
        }

        public long Gold 
        {
            get { return Data.Gold; }
            set 
            {
                if (Data.Gold == value)
                    return;
                StatusManager.AddGoldChange((int)(value - Data.Gold));
                Data.Gold = value;
                Info.Gold = value;
            }
        }

        public long Exp
        {
            get { return Data.Exp; }
            private set 
            {
                if (Data.Exp == value)
                    return;
                StatusManager.AddExpChange((int)(value - Data.Exp));
                Data.Exp = value;
                Info.Exp = value;
            }
        }

        public int Level
        {
            get { return Data.Level; }
            private set
            {
                if (Data.Level == value)
                    return;
                StatusManager.AddLevelUp((int)(value - Data.Level));
                Data.Level = value;
                Info.Level = value;
            }
        }

        public int Ride 
        {
            get { return Info.Ride; }
            set 
            {
                if (Info.Ride == value)
                    return;
                Info.Ride = value;
            }
        }

        public void PostProcess(NetMessageResponse message)
        {
            Log.InfoFormat("PostProcess > Character : characterID{0}:{1}", Id, Info.Name);
            FriendManager.PostProcess(message);
            
            if (Team != null)
            {
                Log.InfoFormat("PostProcess > Team: characterID{0}:{1} {2}<{3}", Id, Info.Name, TeamUpdateTs, Team.timestamp);
                if (TeamUpdateTs < Team.timestamp)
                {
                    TeamUpdateTs = Team.timestamp;
                    Team.PostProcess(message);
                }
            }

            if (Guild != null)
            {
                Log.InfoFormat("PostProcess > Guild: characterID{0}:{1} {2}<{3}", Id, Info.Name, GuildUpdateeTS, Guild.timestamp);
                if (Info.Guild == null)
                {
                    Info.Guild = Guild.GuildInfo(this);
                    if (message.mapCharacterEnter != null)
                        GuildUpdateeTS = Guild.timestamp;
                }
                if (GuildUpdateeTS < Guild.timestamp && message.mapCharacterEnter == null)
                {
                    GuildUpdateeTS = Guild.timestamp;
                    Guild.PostProcess(this, message);
                }
            }
            if (StatusManager.HasStatus)
                StatusManager.PostProcess(message);
            Chat.PostProcess(message);
        }

        /// <summary>
        /// 角色离开时调用
        /// </summary>
        public void Clear()
        {
            FriendManager.offlineNotify();
        }

        public NCharacterInfo GetBasicInfo()
        {
            return new NCharacterInfo()
            {
                Id = Id,
                Name = Info.Name,
                Class = Info.Class,
                Level = Info.Level,
            };
        }
    }
}
