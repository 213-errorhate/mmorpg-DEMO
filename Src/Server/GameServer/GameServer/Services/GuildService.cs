using Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SkillBridge.Message;
using GameServer.Entities;
using Common;
using GameServer.Managers;
using System.Runtime.Remoting.Messaging;

namespace GameServer.Services
{
    class GuildService : Singleton<GuildService>
    {
        public GuildService()
        {
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<GuildCreateRequest>(OnGuildCreate);
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<GuildListRequest>(OnGuildList);
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<GuildJoinRequest>(OnGuildJoinRequest);
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<GuildJoinResponse>(OnGuildJoinResponse);
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<GuildLeaveRequest>(OnGuildLeave);
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<GuildAdminRequest>(OnGuildAdmin);
        }

        public void Init()
        {
            GuildManager.Instance.Init();
        }

        private void OnGuildCreate(NetConnection<NetSession> sender, GuildCreateRequest request)
        {
            Character character = sender.Session.Character;
            Log.InfoFormat("OnGuildCreate : GuildName {0} character [{1}]{2}", request.GuildName, character.Id, character.Name);
            sender.Session.Response.guildCreate = new GuildCreateResponse();
            if (character.Guild != null)
            {
                sender.Session.Response.guildCreate.Result = Result.Failed;
                sender.Session.Response.guildCreate.Errormsg = "已经有公会";
                sender.SendResponse();
                return;
            }
            if (GuildManager.Instance.CheckNameExisted(request.GuildName))
            {
                sender.Session.Response.guildCreate.Result = Result.Failed;
                sender.Session.Response.guildCreate.Errormsg = "公会名称已存在";
                sender.SendResponse();
                return;
            }

            GuildManager.Instance.CreateGuild(request.GuildName, request.GuildNotice, character);
            sender.Session.Response.guildCreate.guildInfo = character.Guild.GuildInfo(character);
            sender.Session.Response.guildCreate.Result = Result.Success;
            sender.SendResponse();
        }

        private void OnGuildList(NetConnection<NetSession> sender, GuildListRequest request)
        {
            Character character = sender.Session.Character;
            Log.InfoFormat("OnGuildList : character[{0}]:{1}", character.Id, character.Name);

            sender.Session.Response.guildList = new GuildListResponse();
            sender.Session.Response.guildList.Guilds.AddRange(GuildManager.Instance.GetGuildInfo());
            sender.Session.Response.guildList.Result = Result.Success;
            sender.SendResponse();
        }

        /// <summary>
        /// 收到加入公会请求
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="request"></param>
        private void OnGuildJoinRequest(NetConnection<NetSession> sender, GuildJoinRequest request)
        {
            Character character = sender.Session.Character;
            Log.InfoFormat("OnGuildList :GuildId:{0}  character[{1}]:{2}", request.Apply.GuildId, character.Id, character.Name);
            var guild = GuildManager.Instance.GetGuild(request.Apply.GuildId);
            if (guild == null)
            {
                sender.Session.Response.guildJoinRes = new GuildJoinResponse();
                sender.Session.Response.guildJoinRes.Result = Result.Failed;
                sender.Session.Response.guildJoinRes.Errormsg = "该公会未存在";
                sender.SendResponse();
                return;
            }
            request.Apply.characterId = character.Data.ID;
            request.Apply.Name = character.Data.Name;
            request.Apply.Class = character.Data.Class;
            request.Apply.Level = character.Data.Level;

            //离线保存添加公会请求
            if (guild.JoinApply(request.Apply))
            {
                var leader = SessionManager.Instance.GetSession(guild.Data.LeaderId);
                if (leader != null)
                {//给会长发送申请加入请求
                    leader.Session.Response.guildJoinReq = request;
                    leader.SendResponse();
                }
                else
                {//会长不在线
                    sender.Session.Response.guildJoinRes = new GuildJoinResponse();
                    sender.Session.Response.guildJoinRes.Result = Result.Failed;
                    sender.Session.Response.guildJoinRes.Errormsg = "会长不在线";
                    sender.SendResponse();
                }
            }
            else
            {
                sender.Session.Response.guildJoinRes = new GuildJoinResponse();
                sender.Session.Response.guildJoinRes.Result = Result.Failed;
                sender.Session.Response.guildJoinRes.Errormsg = "请勿重复申请";
                sender.SendResponse();
            }

            //在线添加公会
            /*var leader = SessionManager.Instance.GetSession(guild.Data.LeaderId);
            if (leader != null)
            {
                if (guild.JoinApply(request.Apply))
                {//给会长发送申请加入请求
                    leader.Session.Response.guildJoinReq = request;
                    leader.SendResponse();
                }
                else
                {//提交重复
                    sender.Session.Response.guildJoinRes = new GuildJoinResponse();
                    sender.Session.Response.guildJoinRes.Result = Result.Failed;
                    sender.Session.Response.guildJoinRes.Errormsg = "请勿重复申请";
                    sender.SendResponse();
                }
            }
            else
            {//会长不在线
                sender.Session.Response.guildJoinRes = new GuildJoinResponse();
                sender.Session.Response.guildJoinRes.Result = Result.Failed;
                sender.Session.Response.guildJoinRes.Errormsg = "会长不在线";
                sender.SendResponse();
            }*/
        }

        /// <summary>
        /// 收到加公会响应
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="response"></param>
        private void OnGuildJoinResponse(NetConnection<NetSession> sender, GuildJoinResponse response)
        {
            Character character = sender.Session.Character;
            Log.InfoFormat("OnGuildJoinResponse: : GuildId{0} characterId:[{1}]{2}", response.Apply.GuildId, character.Id, character.Name);

            var guild = GuildManager.Instance.GetGuild(response.Apply.GuildId);
            if (response.Result == Result.Success)
            {//接收了公会请求
                guild.JoinAppove(response.Apply);
            }

            var requester = SessionManager.Instance.GetSession(response.Apply.characterId);
            if (requester != null)
            {
                requester.Session.Character.Guild = guild;
                requester.Session.Response.guildJoinRes = response;
                requester.Session.Response.guildJoinRes.Result = Result.Success;
                requester.Session.Response.guildJoinRes.Errormsg = "加入公会成功";
                requester.SendResponse();
            }
        }

        private void OnGuildLeave(NetConnection<NetSession> sender, GuildLeaveRequest request)
        {
            Character character = sender.Session.Character;
            Log.InfoFormat("OnGuildLeave: :character:{0}", character.Id);
            sender.Session.Response.guildLeave = new GuildLeaveResponse();

            bool result = character.Guild.Leave(character);
            if (result)
            {
                sender.Session.Response.guildLeave.Result = Result.Success;
                DBService.Instance.Save(false);

            }
            else
            {
                sender.Session.Response.guildLeave.Result = Result.Failed;
                sender.Session.Response.guildLeave.Errormsg = "请先转让会长职位";
            }
            sender.SendResponse();

        }
        
        private void OnGuildAdmin(NetConnection<NetSession> sender, GuildAdminRequest request)
        {
            Character character = sender.Session.Character;
            Log.InfoFormat("OnGuildAdminRequest : character{0}", character.Id);
            sender.Session.Response.guildAdmin = new GuildAdminResponse();
            if (character.Guild == null)
            {
                sender.Session.Response.guildAdmin.Result = Result.Failed;
                sender.Session.Response.guildAdmin.Errormsg = "你不存在公会，怎么来的?";
                return; 
            }
            if (character.Id == character.Guild.Leader.Id && request.Command != GuildAdminCommand.Notice)
            {
                sender.Session.Response.guildAdmin.Result = Result.Failed;
                sender.Session.Response.guildAdmin.Errormsg = "你不是会长吗？对自己操作什么?";
                return;
            }

            bool result = character.Guild.ExcuteAdmin(request.Command, request.Target, character.Id, request.Notice);
            if (!result)
            {
                switch (request.Command)
                {
                    case GuildAdminCommand.Promote:
                        sender.Session.Response.guildAdmin.Errormsg = "对方职位无法再提升";
                        break;
                    case GuildAdminCommand.Depost:
                        sender.Session.Response.guildAdmin.Errormsg = "对方职位已是最低";
                        break;
                    case GuildAdminCommand.Kickout:
                        sender.Session.Response.guildAdmin.Errormsg = "对方职位高或与你同等";
                        break;
                    case GuildAdminCommand.Notice:
                        sender.Session.Response.guildAdmin.Errormsg = "未修改其公会通告的内容";
                        break;
                }
                sender.Session.Response.guildAdmin.Result = Result.Failed;
                sender.SendResponse();
                return;
            }

            if (request.Command != GuildAdminCommand.Notice)
            {
                var target = SessionManager.Instance.GetSession(request.Target);
                if (target != null)
                {
                    target.Session.Response.guildAdmin = new GuildAdminResponse();
                    target.Session.Response.guildAdmin.Result = Result.Success;
                    target.Session.Response.guildAdmin.Command = request;
                    target.SendResponse();
                }
            }

            sender.Session.Response.guildAdmin.Result = Result.Success;
            sender.Session.Response.guildAdmin.Command = request;
            sender.SendResponse();
        }
    }
}
