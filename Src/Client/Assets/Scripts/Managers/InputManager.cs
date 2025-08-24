using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Managers
{
    internal class InputManager : MonoSingleton<InputManager>
    {
        public bool IsInputMode = false;

        public bool IsRide = false;

        public KeyCode RideKey = KeyCode.F;

        private void Update()
        {
            if (Input.GetKeyUp(RideKey))
            {
                if (!IsRide)
                    User.Instance.Ride(0);
                else
                    User.Instance.Ride(User.Instance.LastRide);
            }
        }
    }
}
