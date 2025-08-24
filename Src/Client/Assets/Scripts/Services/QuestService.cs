using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Managers;
using Models;
using Network;
using SkillBridge.Message;
using UnityEngine;

namespace Services
{
    class QuestService : Singleton<QuestService>, IDisposable
    {
        public QuestService() 
        {
            MessageDistributer.Instance.Subscribe<QuestAcceptResponse>(OnQuestAccept);
            MessageDistributer.Instance.Subscribe<QuestSubmitResponse>(OnQuestSubmit);
        }
        public void Dispose()
        {
            MessageDistributer.Instance.Unsubscribe<QuestAcceptResponse>(OnQuestAccept);
            MessageDistributer.Instance.Unsubscribe<QuestSubmitResponse>(OnQuestSubmit);
        }

        public bool SendQuestAccept(Quest quest) 
        {
            NetMessage message = new NetMessage();
            message.Request = new NetMessageRequest();
            message.Request.questAccept = new QuestAcceptRequest();
            message.Request.questAccept.QuestId = quest.Define.ID;
            NetClient.Instance.SendMessage(message);
            return true;
        }

        private void OnQuestAccept(object sender, QuestAcceptResponse response)
        {
            Debug.LogFormat("OnQuestAccept:{0} ERR:{1}", response.Result, response.Errormsg);

            if (response.Result == Result.Success)
            {
                QuestManager.Instance.OnQuestAccpted(response.Quest);
            }
            else 
            {
                MessageBox.Show("任务接取失败", "错误", MessageBoxType.Error);
            }
        }

        public bool SendQuestSubmit(Quest quest)
        {
            NetMessage message = new NetMessage();
            message.Request = new NetMessageRequest();
            message.Request.questSubmit = new QuestSubmitRequest();
            message.Request.questSubmit.QuestId = quest.Define.ID;
            NetClient.Instance.SendMessage(message);
            return true;
        }
        private void OnQuestSubmit(object sender, QuestSubmitResponse response)
        {
            Debug.LogFormat("OnQuestSubmit:{0} ERR:{1}", response.Result, response.Errormsg);

            if (response.Result == Result.Success)
            {
                QuestManager.Instance.OnQuestSubmit(response.Quest);
            }
            else
            {
                MessageBox.Show("任务取消失败", "错误", MessageBoxType.Error);
            }
        }
    }
}
