using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;

namespace Local.BNMManager
{
    interface ISubManager
    {
        public Task Load(IConfig config);
        public void Init();
        public void Bind();
    }
}


