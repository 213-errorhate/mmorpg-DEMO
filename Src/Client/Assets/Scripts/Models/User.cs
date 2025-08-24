using Common.Data;
using Entities;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Models
{
    class User : Singleton<User>
    {
        NUserInfo userInfo;

        public delegate void CharacterInitHandle();
        public event CharacterInitHandle OnCharacterInit;

        public SkillBridge.Message.NUserInfo Info
        {
            get { return userInfo; }
        }


        public void SetupUserInfo(SkillBridge.Message.NUserInfo info)
        {
            this.userInfo = info;
        }

        public void AddGold(int gold)
        {
            CurrentCharacterInfo.Gold += gold;
        }

        public Character CurrentCharacter { get; set; }

        public SkillBridge.Message.NCharacterInfo CurrentCharacterInfo { get; set; }

        public MapDefine CurrentMapData { get; set; }

        public PlayerInputController CurrentCharacterObject { get; set; }

        public NTeamInfo TeamInfo { get; set; }

        public int CurrentRide = 0;

        public int LastRide = 0;

        public bool toAutoNav = false;
        public Vector3 navTarget;
        internal void Ride(int id)
        {
            LastRide = id;
            if (CurrentRide != id)
            {
                CurrentRide = id;
                CurrentCharacterObject.SendEntityEvent(EntityEvent.Ride, CurrentRide);
            }
            else
            {
                CurrentRide = 0;
                CurrentCharacterObject.SendEntityEvent(EntityEvent.Ride, 0);
            }
        }

        internal void CharacterInited()
        {
            if(OnCharacterInit != null)
                OnCharacterInit();
        }
    }
}
