using Common;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Network;
using GameServer.Entities;
using GameServer.Managers;

namespace GameServer.Services
{
    class TeamService : Singleton<TeamService>
    {
        private List<FriendAddRequest> friendRequests = new List<FriendAddRequest>();
        public void Init()
        {
            TeamManager.Instance.Init();
        }

        public TeamService()
        {
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<TeamInvitRequest>(OnTeamInvitRequest);
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<TeamInvitResponse>(OnTeamInvitResponse);
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<TeamLeaveRequest>(OnTeamLeave);
        }

        /// <summary>
        /// 收到组队请求
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="request"></param>
        private void OnTeamInvitRequest(NetConnection<NetSession> sender, TeamInvitRequest request)
        {
            Character character = sender.Session.Character;
            Log.InfoFormat("OnTeamInvitRequest : FromId:{0} FromName:{1} ToID:{2} ToName:{3}", request.FromId, request.FromName, request.ToId, request.ToName);
            //TODO:执行一些前置数据校验

            //开始逻辑
            NetConnection<NetSession> target = SessionManager.Instance.GetSession(request.ToId);
            if (target == null)
            {
                sender.Session.Response.teamInvitRes = new TeamInvitResponse();
                sender.Session.Response.teamInvitRes.Result = Result.Failed;
                sender.Session.Response.teamInvitRes.Errormsg = "好友不在线";
                sender.SendResponse();
                return;
            }

            if (target.Session.Character.Team != null)
            {
                sender.Session.Response.teamInvitRes = new TeamInvitResponse();
                sender.Session.Response.teamInvitRes.Result = Result.Failed;
                sender.Session.Response.teamInvitRes.Errormsg = "对方已经有了队伍";
                sender.SendResponse();
                return;
            }
            //转发请求
            Log.InfoFormat("ForwardTeamInviteRequest: : FromId:{0} FromName:{1} ToId:{2} ToName:{3}", request.FromId, request.FromName, request.ToId, request.ToName);
            target.Session.Response.teamInvitReq = request;
            target.SendResponse();
        }

        /// <summary>
        /// 收到组队响应
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="response"></param>
        private void OnTeamInvitResponse(NetConnection<NetSession> sender, TeamInvitResponse response)
        {
            Character character = sender.Session.Character;
            Log.InfoFormat("OnTeamInvitResponse : :character:{0} Result:{1} FromId:{2} ToID:{3}", character.Id, response.Result, response.Request.FromId, response.Request.ToId);
            sender.Session.Response.teamInvitRes = response;
            if (response.Result == Result.Success)
            {//接受了组队请求
                var requester = SessionManager.Instance.GetSession(response.Request.FromId);
                if (requester == null)
                {
                    sender.Session.Response.teamInvitRes.Result = Result.Failed;
                    sender.Session.Response.teamInvitRes.Errormsg = "请求这已下线";
                }
                else
                {
                    TeamManager.Instance.AddTeamMember(requester.Session.Character, character);
                    requester.Session.Response.teamInvitRes = response;
                    requester.SendResponse();
                }
            }
            sender.SendResponse();
        }

        private void OnTeamLeave(NetConnection<NetSession> sender, TeamLeaveRequest request)
        {
            Character character = sender.Session.Character;
            Log.InfoFormat("OnTeamLeave : : character:{0} TeamID:{1} : {2}", character.Id, request.TeamId, request.characterId);
            sender.Session.Response.teamLeave = new TeamLeaveResponse();
            sender.Session.Response.teamLeave.Result = Result.Success;
            sender.Session.Response.teamLeave.characterId = request.characterId;

            character.Team.Leave(character);
            sender.SendResponse();
        }
    }
}
