using Common;
using Common.Data;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Managers
{
    class Spawner
    {
        public SpawnRuleDefine Define { get; set; }
        public Map Map;

        ///<summary>
        /// 刷新时间
        /// </summary>
        private float spawnTime = 0f;

        ///<summary>
        ///消失时间
        /// </summary>
        private float unspawnTime = 1f;
        private bool spawned = false;
        private SpawnPointDefine spawnPoint;

        public Spawner(SpawnRuleDefine define, Map map)
        {
            Map = map;
            Define = define;
            if (DataManager.Instance.SpawnPoints.ContainsKey(Map.Define.ID))
            {
                if (DataManager.Instance.SpawnPoints[Map.Define.ID].ContainsKey(Define.SpawnPoint))
                {
                    spawnPoint = DataManager.Instance.SpawnPoints[Map.Define.ID][Define.SpawnPoint];
                }
                else
                {
                    Log.ErrorFormat("SpawnRule[{0}]SpawnPoint[{1}] not existed", Define.ID, Define.SpawnPoint);
                }
            }
        }

        public void Update()
        {
            if (CanSpawn())
                Spawn();
        }

        private bool CanSpawn()
        {
            if (spawned)
                return false;
            if (unspawnTime + Define.SpawnPeriod > Time.time)
                return false;
            return true;
        }

        private void Spawn()
        {
            spawned = true;
            Log.InfoFormat("Map[{0}]Spawn[{1}:Mon:{2},Lv:{3}] At Point", Define.MapID, Define.ID, Define.MapID, Define.SpawnLevel);
            Map.MonsterManager.Create(Define.SpawnMonID, Define.SpawnLevel, spawnPoint.Position, spawnPoint.Direction);
        }
    }
}
