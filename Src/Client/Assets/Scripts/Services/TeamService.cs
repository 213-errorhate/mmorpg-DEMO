using Managers;
using Models;
using Network;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Services
{
    class TeamService : Singleton<TeamService>,IDisposable
    {

        public void Init()
        {
            
        }

        public TeamService()
        {
            MessageDistributer.Instance.Subscribe<TeamInvitRequest>(OnTeamInvitRequest);
            MessageDistributer.Instance.Subscribe<TeamInvitResponse>(OnTeamInvitResponse);
            MessageDistributer.Instance.Subscribe<TeamInfoResponse>(OnTeamInfo);
            MessageDistributer.Instance.Subscribe<TeamLeaveResponse>(OnTeamLeave);
        }
        public void Dispose()
        {
            MessageDistributer.Instance.Unsubscribe<TeamInvitRequest>(OnTeamInvitRequest);
            MessageDistributer.Instance.Unsubscribe<TeamInvitResponse>(OnTeamInvitResponse);
            MessageDistributer.Instance.Unsubscribe<TeamInfoResponse>(OnTeamInfo);
            MessageDistributer.Instance.Unsubscribe<TeamLeaveResponse>(OnTeamLeave);
        }

        public void SendTeamInviteRequest(int friendId, string friendName)
        {
            Debug.Log("SendTeamInviteRequest");
            NetMessage message = new NetMessage();
            message.Request = new NetMessageRequest();
            message.Request.teamInvitReq = new TeamInvitRequest();
            message.Request.teamInvitReq.FromId = User.Instance.CurrentCharacterInfo.Id;
            message.Request.teamInvitReq.FromName = User.Instance.CurrentCharacterInfo.Name;
            message.Request.teamInvitReq.ToId = friendId;
            message.Request.teamInvitReq.ToName = friendName;
            NetClient.Instance.SendMessage(message);
        }

        public void SendTeamInviteResponse(bool accept, TeamInvitRequest request)
        {
            Debug.Log("SendTeamInviteResponse");
            NetMessage message = new NetMessage();
            message.Request = new NetMessageRequest();
            message.Request.teamInvitRes = new TeamInvitResponse();
            message.Request.teamInvitRes.Result = accept ? Result.Success : Result.Failed;
            message.Request.teamInvitRes.Errormsg = accept ? "组队成功" : "对方拒绝你的组队请求";
            message.Request.teamInvitRes.Request = request;
            NetClient.Instance.SendMessage(message);
        }

        /// <summary>
        /// 收到添加组队请求
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="request"></param>
        private void OnTeamInvitRequest(object sender, TeamInvitRequest request)
        {
            var confirm = MessageBox.Show(string.Format("{0} 邀请你加入队伍", request.FromName), "组队请求", MessageBoxType.Confirm, "接受", "拒绝");
            confirm.OnYes = () =>
            {
                SendTeamInviteResponse(true, request);
            };
            confirm.OnNo = () =>
            {
                SendTeamInviteResponse(false, request);
            };
        }

        /// <summary>
        /// 收到组队邀请响应
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="response"></param>
        private void OnTeamInvitResponse(object sender, TeamInvitResponse response)
        {
            if (response.Result == Result.Success)
                MessageBox.Show(response.Request.ToName + "加入您的队伍", "邀请组队成功");
            else
                MessageBox.Show(response.Errormsg, "邀请组队失败");
        }

        private void OnTeamInfo(object sender, TeamInfoResponse response)
        {
            Debug.Log("OnTeamInfo");
            TeamManager.Instance.UpdateTeamInfo(response.Team);
        }

        public void SendTeamLeaveRequest(int id)
        {
            Debug.Log("SendTeamLeaveRequest");
            NetMessage message = new NetMessage();
            message.Request = new NetMessageRequest();
            message.Request.teamLeave = new TeamLeaveRequest();
            message.Request.teamLeave.TeamId = User.Instance.TeamInfo.Id;
            message.Request.teamLeave.TeamId = User.Instance.CurrentCharacterInfo.Id;
            NetClient.Instance.SendMessage(message);
        }

        private void OnTeamLeave(object sender, TeamLeaveResponse response)
        {
            if (response.Result == Result.Success)
            {
                TeamManager.Instance.UpdateTeamInfo(null);
                MessageBox.Show("退出成功", "退出队伍");
            }
            else
            {
                MessageBox.Show("退出失败", "退出队伍", MessageBoxType.Error);
            }
        }
    }
}
