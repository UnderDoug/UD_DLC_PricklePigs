using System;
using System.Collections.Generic;
using System.Text;

using XRL.Blueprints;
using XRL.Language;
using XRL.Templates;
using XRL.World.Parts;

namespace XRL.World.Effects
{
    public class UD_Fast : IScribedEffect
    {
        public static readonly int BaseDuration = 600;
        public static readonly int BoostedDuration = 800;

        public static readonly string BaseDisplayName = "{{B|fast}}";
        public static readonly string BoostedDisplayName = "{{B|boosted}}";

        public StatisticBlueprint MoveSpeedStatBlueprint => Statistic.RequireBlueprint("MoveSpeed");
        public StatisticBlueprint SpeedStatBlueprint => Statistic.RequireBlueprint("Speed");

        public bool Boosted;
        private int RemainingBoosted;

        private readonly IPart SupportPart = new();

        public override string ApplySound => "Sounds/Missile/Fires/Rifles/sfx_missile_spaserRifle_fire";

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

        public UD_Fast(bool Boosted)
            : this()
        {
            this.Boosted = Boosted;
            if (Boosted)
            {
                DisplayName = BoostedDisplayName;
                Duration = BoostedDuration;
            }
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

            if (!Object.TryGetEffect(out UD_Fast fastEffect))
                return base.Apply(Object);

            if (fastEffect.Boosted && !Boosted)
                RemainingBoosted = fastEffect.Duration;

            fastEffect.Duration = Boosted ? BoostedDuration : BaseDuration ;
            fastEffect.DisplayName = Boosted ? BoostedDisplayName : BaseDisplayName;
            if (Boosted)
            {
                Object.RequirePart<UD_RollRunner>();
                Run.SyncAbility(Object);
            }

            return false;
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
        }

        public override void CollectStats(StatCollector Stats)
        {
            base.CollectStats(Stats);
            Stats.Set($"{Statistics.MoveSpeed.Name}Bonus", -StatShifter.Get(Statistics.MoveSpeed, GetBoostAmount()));
            Stats.Set($"{Statistics.Quickness.Name}Bonus", StatShifter.Get(Statistics.Quickness, GetBoostAmount()));
            Stats.Set(nameof(Boosted), Boosted);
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

        public void CheckRemaining()
        {
            if (Boosted
                && RemainingBoosted <= 0)
            {
                RemainingBoosted = 0;
                Boosted = false;

                string key = $"{nameof(Effect)}.{nameof(UD_Fast)}.Details";
                if (TemplateFactory.Repository.ContainsKey(key))
                    TemplateFactory.Repository.Remove(key);

                ApplyBoost();
                DisplayName = BaseDisplayName;
                NeedPartSupportEvent.Send(Object, nameof(UD_RollRunner), SupportPart);

                if (!RemoveSound.IsNullOrEmpty())
                    Object.PlayWorldSound(RemoveSound);
                Object.EmitMessage($"=subject.t= =subject.verb:feel= a little sluggish and =subject.verb:slow= down a bit.", Color: "w");
            }
        }

        public override bool WantEvent(int ID, int Cascade)
            => base.WantEvent(ID, Cascade)
            || ID == PartSupportEvent.ID
            ;

        public override bool HandleEvent(PartSupportEvent E)
            => (E.Skip == SupportPart
                || E.Type != nameof(UD_RollRunner))
            && base.HandleEvent(E)
            ;

        public override bool HandleEvent(ZoneThawedEvent E)
        {
            if (UseThawEventToUpdateDuration()
                && E.TicksFrozen > 0)
            {
                if (E.TicksFrozen > RemainingBoosted)
                    RemainingBoosted = 0;
                else
                    RemainingBoosted -= (int)E.TicksFrozen;
            }

            return base.HandleEvent(E);
        }

        public override bool HandleEvent(BeforeBeginTakeActionEvent E)
        {
            if (UseStandardDurationCountdown()
                && Object?.Brain != null
                && RemainingBoosted > 0
                && RemainingBoosted != 9999)
                RemainingBoosted--;

            return base.HandleEvent(E);
        }
    }
}
