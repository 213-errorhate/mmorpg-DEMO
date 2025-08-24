using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine.Events;
using SkillBridge.Message;
using UnityEngine;
using Entities;
using Common.Data;
using Models;

namespace Managers
{
    class CharacterManager : Singleton<CharacterManager>, IDisposable
    {
        public Dictionary<int, Creature> Characters = new Dictionary<int, Creature>();

        public UnityAction<Creature> OnCharacterEnter;
        public UnityAction<Creature> OnCharacterLeave;

        public CharacterManager() 
        {

        }

        public void Dispose()
        {
            
        }

        public void Init() 
        {

        }

        public void Clear() 
        {
            int[] keys = this.Characters.Keys.ToArray();
            foreach (var key in keys)
                RemoveCharacter(key);
            Characters.Clear();
        }

        public void AddCharacter(Character character) 
        {
            Debug.LogFormat("AddCharacter{0}:{1} Map:{2} Entity:{3}", character.Id, character.Name, character.Info.mapId, character.Info.Entity.String());
            
            Characters[character.entityId] = character;
            EntityManager.Instance.AddEntity(character);
            if (OnCharacterEnter != null) 
            {
                OnCharacterEnter(character);
            }
        }


        public void RemoveCharacter(int entityId)
        {
            Debug.LogFormat("RemoveCharacter:{0}", entityId);
            if (Characters.ContainsKey(entityId)) 
            {
                EntityManager.Instance.RemoveEntity(Characters[entityId].Info.Entity);
                if (OnCharacterLeave != null) 
                {
                    OnCharacterLeave(this.Characters[entityId]);
                }
                Characters.Remove(entityId);
            }

        }

        public Creature GetCharacter(int id)
        {
            Creature character;
            Characters.TryGetValue(id, out character);
            return character;
        }
    }
}
