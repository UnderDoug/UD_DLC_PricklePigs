using System;
using System.Collections.Generic;
using ConsoleLib.Console;
using XRL;
using XRL.Collections;
using XRL.Rules;
using XRL.World;
using XRL.World.Anatomy;
using XRL.World.Parts;
using XRL.World.Parts.Genotype;
using XRL.CharacterBuilds;
using XRL.CharacterBuilds.Qud;

namespace XRL.World.Parts.Genotype
{
    public class Mutated_UD_PricklePig : MutatedAnimal
    {
        public int StartWithGoldRings => Entry.Properties.GetInteger(nameof(StartWithGoldRings), 0);
        public bool InvertedRollerAnimation => Entry.Properties.GetBool(nameof(InvertedRollerAnimation), 0);
            
        public override void Initialize()
        {
            base.Initialize();

            var rollRunner = ParentObject.RequirePart<UD_RollRunner>();
            if (InvertedRollerAnimation)
                rollRunner.InvertedRollerAnimation++;
        }

        public override void Remove()
        {
            base.Remove();

            if (InvertedRollerAnimation
                && ParentObject.TryGetPart(out UD_RollRunner rollRunner))
                rollRunner.InvertedRollerAnimation--;

            NeedPartSupportEvent.Send(ParentObject, nameof(UD_RollRunner), this);
        }
        
        protected static void PostprocessPlayerItem(GameObject Object)
        {
            Object.Seen();
            Object.MakeUnderstood();
            Object.GetPart<EnergyCellSocket>()?.Cell?.MakeUnderstood();
            Object.GetPart<MagazineAmmoLoader>()?.Ammo?.MakeUnderstood();
        }
        
        private static SubtypeEntry GetSubtype(EmbarkInfo Info)
            => Info?.getModule<QudSubtypeModule>() is QudSubtypeModule subtypeModule
                && subtypeModule?.data?.Entry is SubtypeEntry subtype
            ? subtypeModule.Overrides?.GetValue(subtype)
                ?? subtype
            : null
            ;
        
        private static string GetSubtypeTileColor(SubtypeEntry Subtype)
            => (Subtype?.Icon?.Foreground)?.GetString() is string tileColor
                && !tileColor.IsNullOrEmpty()
            ? $"&{tileColor}"
            : null
            ;
        
        private static string GetSubtypeTileColor(EmbarkInfo Info)
            => GetSubtypeTileColor(GetSubtype(Info))
            ;

        public override bool WantEvent(int ID, int Cascade)
            => base.WantEvent(ID, Cascade)
            || ID == EmbarkEvent.ID
            || ID == PartSupportEvent.ID
            ;
        
        public override bool HandleEvent(PartSupportEvent E)
            => (E.Skip == this
                || E.Type != nameof(UD_RollRunner))
            && base.HandleEvent(E)
            ;
        
        public override bool HandleEvent(EmbarkEvent E)
        {
            if (E.Element is GameObject player)
            {
                if (E.EventID == QudGameBootModule.BOOTEVENT_AFTERBOOTPLAYEROBJECT)
                {
                    if (StartWithGoldRings > 0)
                    {
                        string blueprint = "Cheap UD Gold Ring";
                        try
                        {
                            if (player.ReceiveObject(
                                Blueprint: blueprint,
                                Number: StartWithGoldRings,
                                AfterObjectCreated: PostprocessPlayerItem) == StartWithGoldRings)
                                player.WantToReequip();
                        }
                        catch (Exception x)
                        {
                            MetricsManager.LogError($"exception creating {blueprint}", x);
                        }
                    }
                    if (GetSubtypeTileColor(E.Info) is string tileColor
                        && !tileColor.IsNullOrEmpty())
                        player.Render.ColorString = player.Render.TileColor = $"&{tileColor}";
                }
            }
            if (E.EventID == QudGameBootModule.BOOTEVENT_BOOTPLAYERTILEFOREGROUND)
            {
                if (GetSubtypeTileColor(E.Info) is string tileColor
                    && !tileColor.IsNullOrEmpty())
                    E.Element ??= tileColor;
            }
            return base.HandleEvent(E);
        }
        
        public override bool Render(RenderEvent E)
        {            
            // This gives tile colours a high enough priority to skip HP-based colouring (white)
            if (ParentObject.Render.TileColor is string tileColor)
                E.ApplyColors(tileColor, 6);
                
            return base.Render(E);
        }
    }
}
