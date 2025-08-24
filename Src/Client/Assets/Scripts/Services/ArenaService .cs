using Models;
using Network;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Services
{
    public class ArenaService : Singleton<ArenaService> ,IDisposable
    {
        public ArenaService() 
        {
            MessageDistributer.Instance.Subscribe<ArenaChallengeRequest>(OnArenaChallengeRequest);
            MessageDistributer.Instance.Subscribe<ArenaChallengeResponse>(OnArenaChallengeResponse);
            MessageDistributer.Instance.Subscribe<ArenaBeginResponse>(OnArenaBeginResponse);
            MessageDistributer.Instance.Subscribe<ArenaEndResponse>(OnArenaEndResponse);
        }

        public void Dispose()
        {
            MessageDistributer.Instance.Unsubscribe<ArenaChallengeRequest>(OnArenaChallengeRequest);
            MessageDistributer.Instance.Unsubscribe<ArenaChallengeResponse>(OnArenaChallengeResponse);
            MessageDistributer.Instance.Unsubscribe<ArenaBeginResponse>(OnArenaBeginResponse);
            MessageDistributer.Instance.Unsubscribe<ArenaEndResponse>(OnArenaEndResponse);
        }

        public void Init()
        {
            
        }

        /// <summary>
        /// 发送挑战请求
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        internal void SendArenaChallengeRequest(int id, string name)
        {
            Debug.Log("SendArenaChallengeRequest");
            NetMessage message = new NetMessage();
            message.Request = new NetMessageRequest();
            message.Request.ArenaChallengeReq = new ArenaChallengeRequest();
            message.Request.ArenaChallengeReq.ArenaInfo = new ArenaInfo();
            message.Request.ArenaChallengeReq.ArenaInfo.Red = new ArenaPlayer()
            {
                EntityId = User.Instance.CurrentCharacterInfo.Id,
                Name = User.Instance.CurrentCharacterInfo.Name,
            };
            message.Request.ArenaChallengeReq.ArenaInfo.Blue = new ArenaPlayer()
            {
                EntityId = id,
                Name = name,
            };
            NetClient.Instance.SendMessage(message);
        }

        /// <summary>
        /// 发送挑战响应
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="request"></param>
        public void SendArenaChallengeResponse(bool accept, ArenaChallengeRequest request)
        {
            Debug.Log("SendArenaChallengeResponse");
            NetMessage message = new NetMessage();
            message.Request = new NetMessageRequest();
            message.Request.ArenaChallengeRes = new ArenaChallengeResponse();
            message.Request.ArenaChallengeRes.Result = accept ? Result.Success : Result.Failed;
            message.Request.ArenaChallengeRes.Errormsg = accept ? "挑战发起成功" : "对方拒绝与你挑战";
            message.Request.ArenaChallengeRes.ArenaInfo = request.ArenaInfo;
            NetClient.Instance.SendMessage(message);
        }

        /// <summary>
        /// 收到挑战请求
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="request"></param>
        private void OnArenaChallengeRequest(object sender, ArenaChallengeRequest request)
        {
            Debug.Log("OnArenaChallengeRequest");
            var confirm = MessageBox.Show(string.Format("{0} 邀请你进行竞技场对战", request.ArenaInfo.Red.Name), "竞技场对战", MessageBoxType.Confirm, "接受", "拒绝");
            confirm.OnYes = () =>
            {
                SendArenaChallengeResponse(true, request);
            };
            confirm.OnNo = () =>
            {
                SendArenaChallengeResponse(false, request);
            };
        }

        /// <summary>
        /// 收到挑战响应
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="response"></param>
        private void OnArenaChallengeResponse(object sender, ArenaChallengeResponse response)
        {
            Debug.Log("OnArenaChallengeResponse");
            if (response.Result != Result.Success)
                MessageBox.Show(response.Errormsg, "对方拒绝与你进行挑战");
        }

        private void OnArenaBeginResponse(object sender, ArenaBeginResponse message)
        {
            Debug.Log("OnArenaBegin");
            //ArenaManager.Instance.EnterArena(message.ArenaInfo);
        }

        private void OnArenaEndResponse(object sender, ArenaEndResponse message)
        {
            Debug.Log("OnArenaEnd");
            //ArenaManager.Instance.ExitArena(message.ArenaInfo);
        }
    }
}
