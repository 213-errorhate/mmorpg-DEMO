using GameServer.Entities;
using GameServer.Managers;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Models
{
    internal class Chat
    {

        private Character Owner;

        private int localIdx;
        private int worldIdx;
        private int systemIdx;
        private int teamIdx;
        private int guildIdx;
        public Chat(Character owner)
        {
            Owner = owner; 
        }

        public void PostProcess(NetMessageResponse message)
        {
            if (message.Chat == null)
            {
                message.Chat = new ChatResponse();
                message.Chat.Result = Result.Success;
            }

            localIdx = ChatManager.Instance.GetLocalMessage(Owner.Info.mapId, localIdx, message.Chat.localMessages);
            worldIdx = ChatManager.Instance.GetWorldMessage(worldIdx, message.Chat.worldMessages);
            systemIdx = ChatManager.Instance.GetSystemMessage(systemIdx, message.Chat.systemMessages);
            if(Owner.Team != null)
                teamIdx = ChatManager.Instance.GetTeamMessage(Owner.Team.Id, teamIdx, message.Chat.teamMessages);
            if (Owner.Guild != null)
                guildIdx = ChatManager.Instance.GetTeamMessage(Owner.Guild.Id, guildIdx, message.Chat.guildMessages);
        }
    }
}
