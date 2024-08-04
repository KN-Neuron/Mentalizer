using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Local.BNMManager
{
    interface ISubManager
    {
        public void Load(IConfig config);
        public void Init();
        public void Bind();
    }
}


