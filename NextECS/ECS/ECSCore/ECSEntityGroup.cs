using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using NextECS.Extensions;
using NextECS.Core.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace NextECS.ECS.ECSCore
{
    [System.Serializable]
    public abstract class ECSEntityGroup
    {
        public long InstanceId = Guid.NewGuid().GuidToLongR();
    }
}
