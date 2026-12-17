using System;
using System.Collections.Generic;
using System.Text;

namespace XRL.World.ObjectBuilders
{
    [Serializable]
    public class UD_AlwaysEquipAsArmor : IObjectBuilder
    {
        public override void Apply(GameObject Object, string Context)
        {
            Object.ModIntProperty("AlwaysEquipAsArmor", 1);
        }
    }
}
