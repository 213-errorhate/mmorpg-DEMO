using Entities;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Managers
{
    interface IEntityNotify 
    {
        void OnEntityRemoved();
        void OnEntityChanged(Entity entity);
        void OnEntityEvent(EntityEvent entity, int param);
    }
    class EntityManager: Singleton<EntityManager>
    {
        Dictionary<int, Entity> entitys = new Dictionary<int, Entity>();

        Dictionary<int, IEntityNotify> notifiers = new Dictionary<int, IEntityNotify>();

        public void RegisterEntityChangeNotify(int entityId, IEntityNotify notify) 
        {
            notifiers[entityId] = notify;
        }

        public void AddEntity(Entity entity) 
        {
            entitys[entity.entityId] = entity;
        }

        public void RemoveEntity(NEntity entity) 
        {
            entitys.Remove(entity.Id);
            if (notifiers.ContainsKey(entity.Id)) 
            {
                notifiers[entity.Id].OnEntityRemoved();
                notifiers.Remove(entity.Id);
            }
        }

        internal void OnEntitySync(NEntitySync data)
        {
            Entity entity = null;
            entitys.TryGetValue(data.Id, out entity);
            if (entity != null) 
            {
                if (data.Entity != null)
                    entity.EntityData = data.Entity;
                if (notifiers.ContainsKey(data.Id)) 
                {
                    notifiers[entity.entityId].OnEntityChanged(entity);
                    notifiers[entity.entityId].OnEntityEvent(data.Event, data.Param);
                }
            }
        }

        public Entity GetEntity(int entityId)
        {
            Entity entity = null;
            entitys.TryGetValue (entityId, out entity);
            return entity;
        }
    }
}
