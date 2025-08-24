using Common;
using GameServer.Entities;
using GameServer.Managers;
using Network;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Services
{
    public class ArenaService : Singleton<ArenaService>
    {

        public ArenaService() 
        {
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<ArenaChallengeRequest>(OnArenaChallengeRequest);
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<ArenaChallengeResponse>(OnArenaChallengeResponse);
        }

        public void Dispose()
        {
            MessageDistributer<NetConnection<NetSession>>.Instance.Unsubscribe<ArenaChallengeRequest>(OnArenaChallengeRequest);
            MessageDistributer<NetConnection<NetSession>>.Instance.Unsubscribe<ArenaChallengeResponse>(OnArenaChallengeResponse);
        }

        public void Init()
        {
            ArenaManager.Instance.Init();
        }

        void OnArenaChallengeRequest(NetConnection<NetSession> sender, ArenaChallengeRequest request)
        {
            Character character = sender.Session.Character;
            Log.InfoFormat("OnArenaChallengeRequest : RedId:{0} RedName:{1} BlueID:{2} BlueName:{3}", request.ArenaInfo.Red.EntityId, request.ArenaInfo.Red.Name, request.ArenaInfo.Blue.EntityId, request.ArenaInfo.Blue.Name);
            NetConnection<NetSession> blue = null;
            if (request.ArenaInfo.Blue.EntityId > 0)
            {
                blue = SessionManager.Instance.GetSession(request.ArenaInfo.Blue.EntityId);
            }
            if (blue == null)
            {
                sender.Session.Response.ArenaChallengeRes = new ArenaChallengeResponse();
                sender.Session.Response.ArenaChallengeRes.Result = Result.Success;
                sender.Session.Response.ArenaChallengeRes.Errormsg = "好友不存在或不在线";
                sender.SendResponse();
                return;
            }
            Log.InfoFormat("ForwardArenaChallengeRequest: RedId:{0} RedName:{1} BlueID:{2} BlueName:{3}", request.ArenaInfo.Red.EntityId, request.ArenaInfo.Red.Name, request.ArenaInfo.Blue.EntityId, request.ArenaInfo.Blue.Name);
            blue.Session.Response.ArenaChallengeReq = request;
            blue.SendResponse();
        }

        void OnArenaChallengeResponse(NetConnection<NetSession> sender, ArenaChallengeResponse response)
        {
            Character character = sender.Session.Character;
            Log.InfoFormat("OnArenaChallengeResponse : character:{0} Result:{1} FromId:{2} ");
            var requester = SessionManager.Instance.GetSession(response.ArenaInfo.Red.EntityId);
            if (requester == null)
            {
                sender.Session.Response.ArenaChallengeRes.Result = Result.Failed;
                sender.Session.Response.ArenaChallengeRes.Errormsg = "挑战者已已下线";
                sender.SendResponse();
                return;
            }

            if (response.Result == Result.Failed)
            {
                requester.Session.Response.ArenaChallengeRes = response;
                requester.Session.Response.ArenaChallengeRes.Result = Result.Success;
                requester.SendResponse();
                return;
            }

            //var arena = ArenaManager.Instance.NewArena(response.ArenaInfo, requester, sender);
            SendArenaBegin(requester,sender);
        }

        void SendArenaBegin(NetConnection<NetSession> Red, NetConnection<NetSession> Blue)
        {
            var arenaBegin = new ArenaBeginResponse();
            arenaBegin.Result = Result.Failed;
            arenaBegin.Errormsg = "对方不在线";
            //arenaBegin.ArenaInfo = arena.ArenaInfo;
            Red.Session.Response.arenaBegin = arenaBegin;
            Red.SendResponse();
            Blue.Session.Response.arenaBegin = arenaBegin;
            Blue.SendResponse();
        }
    }
}
