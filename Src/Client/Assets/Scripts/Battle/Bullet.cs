using Common;
using Entities;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Battle
{
    internal class Bullet
    {
        private Skill skill;

        private int hit = 0;
        private float flyTime = 0;
        public float duration = 0;

        public bool Stoped = false;

        public Bullet(Skill skill)
        {
            this.skill = skill;
            var target = skill.Target;
            hit = skill.Hit;
            int distance = skill.Owner.Distance(target);
            duration = distance / skill.Define.BulletSpeed;
            Log.InfoFormat("Bullet[{0}].CastBullet[{1}] Target:{2}", skill.Define.Name, skill.Define.BulletResource, target.Id);
        }

        public void Update()
        {
            if (Stoped) return;
            flyTime += Time.deltaTime;
            if (flyTime > duration)
            {
                skill.DoHitDamages(hit);
                Stoped = true;
            }
        }
    }
}
