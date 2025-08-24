using Common;
using GameServer.Entities;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Battle
{
    class Bullet
    {
        private Skill skill;
        private NSkillHitInfo hitInfo;
        private bool TimeMode = true;

        private float flyTime = 0;
        private float duration = 0;

        public bool Stoped = false;

        public Bullet(Skill skill, Creature target, NSkillHitInfo hitInfo)
        {
            this.skill = skill;
            this.hitInfo = hitInfo;
            int distance = skill.Owner.Distance(target);
            if (TimeMode)
            {
                duration = distance / skill.Define.BulletSpeed;
            }
            Log.InfoFormat("Bullet[{0}].CastBullet[{1}] Target:{2}", skill.Define.Name, skill.Define.BulletResource, target.Id);
        }

        public void Update()
        {
            if (Stoped) return;
            if (TimeMode)
            {
                UpdateTime();
            }
            else
            {
                UpdatePos();
            }
        }

        private void UpdateTime()
        {
            flyTime += Time.deltaTime;
            if (flyTime > duration)
            {
                hitInfo.isBullet = true;
                Stoped = true;
                skill.DoHit(hitInfo);
            }
        }

        private void UpdatePos()
        {
            /*
            int distance = skill.Owner.Distance(target);
            if (distance > 50)
            {
                pos += speed * Time.deltaTime;
            }
            else
            {
                hitInfo.isBullet = true;

            }*/
        }
    }
}
