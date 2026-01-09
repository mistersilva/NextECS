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
    [TypeUid(6)]
    public class ECSComponentGroup : ECSComponent
    {
        public static new long Id { get; set; } = 6;
    }
}
