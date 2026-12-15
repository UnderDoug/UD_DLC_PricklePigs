using System;
using System.Collections.Generic;

using XRL.Formatting;
using XRL.World.Effects;

namespace XRL.World.Parts
{
    public class UD_RollRunner : IScribedPart
    {
        protected static readonly string PRICKLE_PIG_BALL_TILE = "Creatures/Prickle_Pig_Ball_";
        protected static readonly string PRICKLE_PIG_BALL_TILE_INV = $"{PRICKLE_PIG_BALL_TILE}INV_";
        protected static readonly string TILE_EXT = ".png";
        protected static readonly List<string> PRICKLE_PIG_BALL_TILES = new List<string>(4)
        {
            $"{PRICKLE_PIG_BALL_TILE}1{TILE_EXT}",
            $"{PRICKLE_PIG_BALL_TILE}2{TILE_EXT}",
            $"{PRICKLE_PIG_BALL_TILE}3{TILE_EXT}",
            $"{PRICKLE_PIG_BALL_TILE}4{TILE_EXT}",
        };
        protected static readonly List<string> PRICKLE_PIG_BALL_TILES_INV = new List<string>(4)
        {
            $"{PRICKLE_PIG_BALL_TILE_INV}1{TILE_EXT}",
            $"{PRICKLE_PIG_BALL_TILE_INV}2{TILE_EXT}",
            $"{PRICKLE_PIG_BALL_TILE_INV}3{TILE_EXT}",
            $"{PRICKLE_PIG_BALL_TILE_INV}4{TILE_EXT}",
        };
        
        [NonSerialized]
        private Running Rolling;
        
        [NonSerialized]
        private bool BeingRemoved;
        
        public bool RequiresSupport = true;

        public int InvertedRollerAnimation;

        public static int CalculateAnimationFrameNumber(int Frame)
            => Math.Clamp((int)Math.Floor(((Frame % 20) + 1)/ 4.0), 0, 3)
            ;

        public static string GetAnimationFrame(int Frame, int InvertedRollerAnimation = 0)
            => InvertedRollerAnimation <= 0
            ? PRICKLE_PIG_BALL_TILES[CalculateAnimationFrameNumber(Frame)]
            : PRICKLE_PIG_BALL_TILES_INV[CalculateAnimationFrameNumber(Frame)]
            ;
            
        private static bool CheckRenderContext(RenderEvent E)
            => (E.Context?.StartsWith("UI,Status") is not true)
            && (E.Context?.StartsWith("UI,Trade") is not true)
            ;
            
        public override void Initialize()
        {
            base.Initialize();
            BeingRemoved = false;
            Run.SyncAbility(ParentObject);
        }

        public override void FinalizeRead(SerializationReader Reader)
        {
            base.FinalizeRead(Reader);
            ParentObject.TryGetEffect<Running>(out Rolling);
        }

        public override void Remove()
        {
            base.Remove();
            Rolling = null;
            BeingRemoved = true;
            Run.SyncAbility(ParentObject);
        }
        
        public override bool WantTurnTick()
            => true
            ;
        
        public override void TurnTick(long TimeTick, int Amount)
        {
            if (Rolling != null
                && !ParentObject.TryGetEffect<Running>(out Rolling))
                Rolling = null;

            base.TurnTick(TimeTick, Amount);
        }

        public override void Register(GameObject Object, IEventRegistrar Registrar)
        {
            base.Register(Object, Registrar);
            Registrar.Register(EffectRemovedEvent.ID, EventOrder.EXTREMELY_EARLY);
            Registrar.Register("ApplyRunning");
        }

        public override bool WantEvent(int ID, int Cascade)
            => base.WantEvent(ID, Cascade)
            || ID == GetRunningBehaviorEvent.ID
            || ID == NeedPartSupportEvent.ID
            ;

        public override bool HandleEvent(EffectRemovedEvent E)
        {
            if (E.Name == nameof(Running)
                && ParentObject == E.Actor)
                Rolling = null;
                
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(GetRunningBehaviorEvent E)
        {
            if (!BeingRemoved)
            {
                E.AbilityName = IComponent<GameObject>._S("UD_RollRunner GetRunningBehavior Ability Name", "Roll");
                E.Verb = IComponent<GameObject>._S("UD_RollRunner GetRunningBehavior Verb", "roll");
                E.EffectDisplayName = IComponent<GameObject>._S("UD_RollRunner GetRunningBehavior DisplayName", "{{G|rolling}}");
                E.EffectMessageName = IComponent<GameObject>._S("UD_RollRunner GetRunningBehavior MessageName", "rolling");
                E.Stats?.Set("Roll", Value: true);
            }
            return base.HandleEvent(E);
        }
        
        public override bool HandleEvent(NeedPartSupportEvent E)
        {
            if (RequiresSupport
                && E.Type == nameof(UD_RollRunner)
                && !PartSupportEvent.Check(E, this))
                ParentObject.RemovePart(this);
                
            return base.HandleEvent(E);
        }

        public override bool FireEvent(Event E)
        {
            if (E.ID == "ApplyRunning")
                E.TryGetParameter<Running>("Effect", out Rolling);
            
            return base.FireEvent(E);
        }

        public override bool Render(RenderEvent E)
        {
            // This does the rolling animation.
            if (Rolling != null
                && !E.Alt
                && E.Visible
                && CheckRenderContext(E))
                E.Tile = GetAnimationFrame(XRL.Core.XRLCore.GetCurrentFrameAtFPS(60) + ParentObject.BaseID, InvertedRollerAnimation);
                
            return base.Render(E);
        }
            
        protected override void Replicate(ReplicationEvent E)
        {
            base.Replicate(E);
            E.Replicator.Current.QueueFinalize();
        }

        protected override void HandleEvent(ReplicationFinalizeEvent E)
        {
            if (E.Target is UD_RollRunner rollRunner)
            {
                if (rollRunner.ParentObject is not GameObject parent
                    || !parent.TryGetEffect<Running>(out rollRunner.Rolling))
                    rollRunner.Rolling = null;
            }
        }
    }
}
