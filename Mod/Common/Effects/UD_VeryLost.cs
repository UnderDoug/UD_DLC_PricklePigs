namespace XRL.World.Effects
{
    public class UD_VeryLost : Lost
    {
        public UD_VeryLost()
            : base()
        {
            DisplayName = "very lost";
            DisableUnlost = true;
        }

        public UD_VeryLost(
            int Duration = 9999,
            string InitialZone = null,
            string World = null,
            int MaxOrientZ = 10
            )
            : base(
                  Duration: Duration,
                  InitialZone: InitialZone,
                  World: World,
                  MaxOrientZ: MaxOrientZ,
                  DisableUnlost: true)
        { }

        public override string GetDetails()
            => $"{base.GetDetails()} Must ask for directions."
            ;

        public override bool Apply(GameObject Object)
        {
            if (Object.HasEffectDescendedFrom<Lost>())
                Object.RemoveEffectDescendedFrom<Lost>();

            return base.Apply(Object);
        }

        public override bool HandleEvent(GetDisplayNameEvent E)
        {
            if (E.Object != Object
                || Object.IsPlayer()
                || E.Reference)
                return base.HandleEvent(E);

            E.AddAdjective(DisplayName);
            return true;
        }
    }
}
