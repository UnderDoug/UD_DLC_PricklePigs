using System;
using System.Collections.Generic;
using System.Text;

using XRL.World.Effects;

namespace XRL.World.Parts
{
    [Serializable]
    public class UD_FastOnEat : IScribedPart
    {
        public bool Boosted;

        public override bool SameAs(IPart p)
            => p is UD_FastOnEat fastOnEat
            && Boosted == fastOnEat.Boosted
            && base.SameAs(p)
            ;

        public override bool WantEvent(int ID, int Cascade)
            => base.WantEvent(ID, Cascade)
            || ID == AfterConsumeEvent.ID
            ;

        public override bool HandleEvent(AfterConsumeEvent E)
        {
            if (E.Object == ParentObject)
            {
                E.Actor.ApplyEffect(new UD_Fast(Boosted));
            }
            return base.HandleEvent(E);
        }
    }
}
