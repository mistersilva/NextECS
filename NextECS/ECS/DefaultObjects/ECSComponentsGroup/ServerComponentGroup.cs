using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NextECS.ECS.ECSCore;

namespace NextECS.ECS.Components.ECSComponentsGroup
{
    [System.Serializable]
    [TypeUid(7)]
    public class ServerComponentGroup : ECSComponentGroup
    {
        static public new long Id { get; set; } = 7;
    }
}
