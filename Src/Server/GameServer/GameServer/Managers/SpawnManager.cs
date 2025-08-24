using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Managers
{
    /// <summary>
    /// 刷怪管理器
    /// </summary>
    class SpawnManager
    {
        private Map Map;

        public List<Spawner> Spawns = new List<Spawner>();

        public void Init(Map map)
        {
            Map = map;
            if (DataManager.Instance.SpawnRules.ContainsKey(map.Define.ID))
            {
                foreach (var define in DataManager.Instance.SpawnRules[map.Define.ID].Values)
                {
                    Spawns.Add(new Spawner(define, Map));
                }
            }
        }

        public void Update()
        {
            foreach (var sp in Spawns)
            {
                sp.Update();
            }
        }
    }
}
