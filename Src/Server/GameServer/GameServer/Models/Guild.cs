using Common;
using Common.Utils;
using GameServer.Entities;
using GameServer.Managers;
using GameServer.Services;
using log4net.Core;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace GameServer.Models
{
    class Guild
    {
        public int Id 
        {
            get { return Data.Id; }
        }
        public Character Leader;

        public string Name 
        {
            get { return Data.Name; }
        }
        public double timestamp;
        public TGuild Data;

        public Guild(TGuild guild)
        {
            Data = guild;
        }

        internal bool JoinApply(NGuildApplyInfo apply)
        {
            var oldApply = Data.Applies.FirstOrDefault(v => v.CharacterId == apply.characterId);
            if (oldApply != null)
                return false;

            var dbApply = DBService.Instance.Entities.GuildApplies.Create();
            dbApply.GuildId = apply.GuildId;
            dbApply.CharacterId = apply.characterId;
            dbApply.Name = apply.Name;
            dbApply.Class = apply.Class;
            dbApply.Level = apply.Level;
            dbApply.ApplyTime = DateTime.Now;

            DBService.Instance.Entities.GuildApplies.Add(dbApply);
            Data.Applies.Add(dbApply);

            DBService.Instance.Save(false);

            timestamp = TimeUtil.timestamp;
            return true;
        }

        internal bool JoinAppove(NGuildApplyInfo apply)
        {
            var oldApply = Data.Applies.FirstOrDefault(v => v.CharacterId == apply.characterId);
            if (oldApply == null)
                return false;

            oldApply.Result = (int)apply.Result;

            if (apply.Result == ApplyResult.Accept)
            {
                AddMember(apply.characterId, apply.Name, apply.Class, apply.Level, apply.GuildId,GuildTitle.None);
                //Data.Applies.Remove(oldApply);
            }
            DBService.Instance.Save(false);

            timestamp = TimeUtil.timestamp;
            return true;
        }

        public void AddMember(int characterId,string name,int @class,int level, int guildId, GuildTitle title)
        {
            DateTime now = DateTime.Now;
            TGuildMember dbMember = new TGuildMember()
            {
                GuildId = guildId,
                CharacterId = characterId,
                Name = name,
                Class = @class,
                Level = level,
                Title = (int)title,
                JoinTime = now,
                LastTime = now,
            };
            Data.Members.Add(dbMember);
            var character = CharacterManager.Instance.GetCharacter(characterId);
            if (character != null) 
            {
                character.Data.GuildId = dbMember.GuildId;
            }
            timestamp = TimeUtil.timestamp;
        }

        public bool Leave(Character member)
        {
            if (member.Id == Leader.Id)
                return false;
            DateTime now = DateTime.Now;
            TGuildMember dbMember = GetDBMember(member.Id);
            //Data.Members.Remove(dbMember);
            var character = CharacterManager.Instance.GetCharacter(member.Id);
            if (character != null)
            {
                character.Data.GuildId = 0;
            }
            timestamp = TimeUtil.timestamp;
            return true;
        }

        public void PostProcess(Character from, NetMessageResponse message)
        {
            if (message.Guild == null)
            {
                message.Guild = new GuildResponse(); ;
                message.Guild.Result = Result.Success;
                message.Guild.guildInfo = GuildInfo(from);
            }
        }

        internal NGuildInfo GuildInfo(Character from)
        {
            NGuildInfo info = new NGuildInfo()
            {
                Id = Id,
                GuildName = Name,
                Notice = Data.Notice,
                leaderId = Data.LeaderId,
                leaderName = Data.LeaderName,
                createTime = (long)TimeUtil.GetTimestamp(Data.CreateTime),
                memberCount = Data.Members.Count,
            };

            if (from != null)
            {
                info.Members.AddRange(GetMemberInfos());
                if (from.Id == Data.LeaderId)
                    info.Applys.AddRange(GetApplyInfos());
            }
            return info;
        }

        private List<NGuildMemberInfo> GetMemberInfos()
        {
            List<NGuildMemberInfo> members = new List<NGuildMemberInfo>();

            foreach (var member in Data.Members)
            {
                NGuildMemberInfo memberInfo = new NGuildMemberInfo()
                {
                    Id = member.Id,
                    characterId = member.CharacterId,
                    Title = (GuildTitle)member.Title,
                    joinTime = (long)TimeUtil.GetTimestamp(member.JoinTime),
                    lastTime = (long)TimeUtil.GetTimestamp(member.LastTime),
                };
                var character = CharacterManager.Instance.GetCharacter(member.CharacterId);
                if (character != null)
                {
                    memberInfo.Info = character.GetBasicInfo();
                    memberInfo.Status = 1;
                    member.Level = character.Data.Level;
                    member.Name = character.Data.Name;
                    member.LastTime = DateTime.Now;
                    if (member.CharacterId == Data.LeaderId)
                        Leader = character;
                }
                else
                {
                    memberInfo.Info = GetMemberInfo(member);
                    memberInfo.Status = 0;
                    if (member.CharacterId == Data.LeaderId)
                        Leader = null;
                }

                members.Add(memberInfo);
            }
            return members;
        }

        NCharacterInfo GetMemberInfo(TGuildMember member)
        {
            return new NCharacterInfo()
            {
                Id = member.CharacterId,
                Name = member.Name,
                Class = (CharacterClass)member.Class,
                Level = member.Level,
            };
        }

        List<NGuildApplyInfo> GetApplyInfos()
        {
            List<NGuildApplyInfo> applies = new List<NGuildApplyInfo>();
            foreach (var apply in Data.Applies)
            {
                applies.Add(new NGuildApplyInfo()
                {
                    characterId = apply.CharacterId,
                    GuildId = apply.GuildId,
                    Class = apply.Class,
                    Level = apply.Level,
                    Name = apply.Name,
                    Result = (ApplyResult)apply.Result
                });
            }
            return applies;
        }

        private TGuildMember GetDBMember(int characterId)
        {
            foreach (var member in Data.Members)
            {
                if (member.CharacterId == characterId)
                {
                    return member;
                }
            }
            return null;
        }

        public bool ExcuteAdmin(GuildAdminCommand command, int targetId, int sourceId,string notice)
        {
            TGuildMember target = GetDBMember(targetId);
            TGuildMember source = GetDBMember(sourceId);
            switch (command)
            {
                case GuildAdminCommand.Promote:
                    if (target.Title == (int)GuildTitle.VicePresident)
                        return false;
                    target.Title = (int)GuildTitle.VicePresident;
                    break;
                case GuildAdminCommand.Depost:
                    if (target.Title == (int)GuildTitle.None)
                        return false;
                    target.Title = (int)GuildTitle.None;
                    break;
                case GuildAdminCommand.Transfer:
                    if (target.CharacterId == Leader.Id)
                        return false;
                    target.Title = (int)GuildTitle.President;
                    source.Title = (int)GuildTitle.None;
                    Data.LeaderId = targetId;
                    Data.LeaderName = target.Name;
                    break;
                case GuildAdminCommand.Kickout:
                    if (target.Title == (int)GuildTitle.VicePresident || source.Title == (int)GuildTitle.None)
                        return false;
                    Leave(CharacterManager.Instance.GetCharacter(targetId));
                    break;
                case GuildAdminCommand.Notice:
                    if (notice == Data.Notice)
                        return false;
                    foreach (var mem in CharacterManager.Instance.Characters)
                    {
                        mem.Value.Guild.Data.Notice = notice;
                        mem.Value.Guild.timestamp = TimeUtil.timestamp;
                    } 
                    break;
            }
            DBService.Instance.Save(false);
            timestamp = TimeUtil.timestamp;
            return true;
        }
    }
}
