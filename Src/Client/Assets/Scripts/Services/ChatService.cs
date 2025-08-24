using Network;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Text;
using Managers;

namespace Services
{
    internal class ChatService : Singleton<ChatService>
    {
        public ChatService()
        {
            MessageDistributer.Instance.Subscribe<ChatResponse>(OnChat);
        }

        public void Dispose()
        {
            MessageDistributer.Instance.Unsubscribe<ChatResponse>(OnChat);
        }

        public void Init()
        {

        }

        public void SendChat(ChatChannel channel, string content, int toId, string toName)
        {
            NetMessage message = new NetMessage();
            message.Request = new NetMessageRequest();
            message.Request.Chat = new ChatRequest();
            message.Request.Chat.Message = new ChatMessage();
            message.Request.Chat.Message.Channel = channel;
            message.Request.Chat.Message.Message = content;
            message.Request.Chat.Message.ToId = toId;
            message.Request.Chat.Message.ToName = toName;
            NetClient.Instance.SendMessage(message);
        }

        private void OnChat(object sender, ChatResponse response)
        {
            Debug.LogFormat("OnChat :Result{0} Errormsg:{1}", response.Result, response.Errormsg);
            if (response.Result == Result.Success)
            {
                ChatManager.Instance.AddMessages(ChatChannel.System, response.systemMessages);
                ChatManager.Instance.AddMessages(ChatChannel.Local, response.localMessages);
                ChatManager.Instance.AddMessages(ChatChannel.World, response.worldMessages);
                ChatManager.Instance.AddMessages(ChatChannel.Team, response.teamMessages);
                ChatManager.Instance.AddMessages(ChatChannel.Guild, response.guildMessages);
                ChatManager.Instance.AddMessages(ChatChannel.Private, response.privateMessages);
            }
            else
            {
                ChatManager.Instance.AddSystemMessage(response.Errormsg);
            }
        }
    }
}
