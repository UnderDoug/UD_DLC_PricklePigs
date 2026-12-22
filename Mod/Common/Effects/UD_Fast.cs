using System;
using System.Collections.Generic;
using System.Text;

using XRL.Blueprints;
using XRL.Language;
using XRL.Templates;
using XRL.World.Parts;

namespace XRL.World.Effects
{
    [Serializable]
    public class UD_Fast : IScribedEffect
    {
        public static readonly int BaseDuration = 600;
        public static readonly int BoostedDuration = 800;

        public static readonly string BaseDisplayName = "{{B|fast}}";
        public static readonly string BoostedDisplayName = "{{B|boosted}}";

        public StatisticBlueprint MoveSpeedStatBlueprint => Statistic.RequireBlueprint("MoveSpeed");
        public StatisticBlueprint SpeedStatBlueprint => Statistic.RequireBlueprint("Speed");

        public bool Boosted;
        private int AdditionalNonBoostedDuration;

        private readonly IPart SupportPart = new();

        private bool DoApplySound = true;
        public override string ApplySound => DoApplySound ? "Sounds/Missile/Fires/Rifles/sfx_missile_spaserRifle_fire" : null;

        private bool SuppressRemoveMessage;

        public override EffectType Type
            => EffectType.Metabolic
            | EffectType.Minor
            | EffectType.Removable
            ;

        public UD_Fast()
            : base()
        {
            DisplayName = BaseDisplayName;
            Duration = BaseDuration;
        }

        public UD_Fast(bool Boosted, int? Duration = null)
            : this()
        {
            this.Boosted = Boosted;
            if (Boosted)
                BecomeBoosted();
            if (Duration.HasValue)
                this.Duration = Duration.GetValueOrDefault();
        }

        public UD_Fast(UD_Fast Source)
            : this(Boosted: false, Source.AdditionalNonBoostedDuration)
        {
            DoApplySound = false;
        }

        public override void Write(GameObject Basis, SerializationWriter Writer)
        {
            base.Write(Basis, Writer);
            Writer.WriteOptimized(AdditionalNonBoostedDuration);
            Writer.Write(DoApplySound);
        }

        public override void Read(GameObject Basis, SerializationReader Reader)
        {
            base.Read(Basis, Reader);
            AdditionalNonBoostedDuration = Reader.ReadOptimizedInt32();
            DoApplySound = Reader.ReadBoolean();
        }

        public override bool SameAs(Effect FX)
            => FX is UD_Fast fastFX
            && Boosted == fastFX.Boosted
            && base.SameAs(FX)
            ;

        public override bool UseStandardDurationCountdown()
            => true
            ;

        public override bool UseThawEventToUpdateDuration()
            => true
            ;

        public override bool Apply(GameObject Object)
        {
            if (!Object.FireEvent($"Apply{nameof(UD_Fast)}"))
                return false;

            if (!ApplyEffectEvent.Check(Object, nameof(UD_Fast), this))
                return false;

            if (Object.TryGetEffect(out UD_Fast fastEffect))
            {
                if (fastEffect.Boosted
                    && !Boosted)
                {
                    AdditionalNonBoostedDuration = Math.Clamp((Duration - fastEffect.Duration) + fastEffect.AdditionalNonBoostedDuration, 0, Math.Max(0, BaseDuration - fastEffect.Duration));
                    BecomeBoosted(fastEffect.Duration);
                    fastEffect.AdditionalNonBoostedDuration = 0;
                }
                if (Boosted)
                    fastEffect.SuppressRemoveMessage = true;

                Object.RemoveEffect(fastEffect);
            }
            return base.Apply(Object);
        }

        public override void Applied(GameObject Object)
        {
            base.Applied(Object);
            ApplyBoost();
            if (Boosted)
            {
                Object.RequirePart<UD_RollRunner>();
                Run.SyncAbility(Object);
            }
        }

        public override void Remove(GameObject Object)
        {
            base.Remove(Object);
            StatShifter.RemoveStatShifts();
            NeedPartSupportEvent.Send(Object, nameof(UD_RollRunner), SupportPart);

            if (!SuppressRemoveMessage)
            {
                if (AdditionalNonBoostedDuration <= 0
                    || Object.ApplyEffect(new UD_Fast(this), SkipApply: true))
                    Object.EmitMessage($"=subject.t= =subject.verb:feel= a little sluggish and =subject.verb:slow= down a bit.", Color: "w");
            }
        }

        public override void CollectStats(StatCollector Stats)
        {
            base.CollectStats(Stats);
            Stats.Set($"{Statistics.MoveSpeed.Name}Bonus", -StatShifter.Get(Statistics.MoveSpeed, GetBoostAmount()));
            Stats.Set($"{Statistics.Quickness.Name}Bonus", StatShifter.Get(Statistics.Quickness, GetBoostAmount()));
            Stats.Set(nameof(Boosted), Boosted);
        }

        private void BecomeBoosted(int? Duration = null)
        {
            Boosted = true;
            DisplayName = BoostedDisplayName;
            this.Duration = Duration ?? BoostedDuration;
        }

        public int GetBoostAmount()
            => Boosted ? 10 : 5
            ;

        public void ApplyBoost()
        {
            StatShifter.RemoveStatShifts();
            StatShifter.SetStatShift(Statistics.Quickness.Name, GetBoostAmount());
            StatShifter.SetStatShift(Statistics.MoveSpeed.Name, -GetBoostAmount());
        }

        public override bool WantEvent(int ID, int Cascade)
            => base.WantEvent(ID, Cascade)
            || ID == PartSupportEvent.ID
            || ID == GetDebugInternalsEvent.ID
            ;

        public override bool HandleEvent(PartSupportEvent E)
            => (E.Skip == SupportPart
                || E.Type != nameof(UD_RollRunner))
            && base.HandleEvent(E)
            ;

        public override bool HandleEvent(GetDebugInternalsEvent E)
        {
            E.AddEntry(this, nameof(Boosted), Boosted);
            E.AddEntry(this, nameof(AdditionalNonBoostedDuration), AdditionalNonBoostedDuration);
            return base.HandleEvent(E);
        }
    }
}
