using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;
using WhatTheHack.Buildings;

namespace WhatTheHack
{
    public class HackMechanoidFloatMenuOptionProvider : FloatMenuOptionProvider
    {
        public override bool Drafted => false;
        public override bool Undrafted => true;
        public override bool Multiselect => false;
        public override bool CanSelfTarget => false;
        public override bool RequiresManipulation => true;
        public override bool MechanoidCanDo => false;

        public override bool TargetPawnValid(Pawn targetPawn, FloatMenuContext context) => 
            base.TargetPawnValid(targetPawn, context) && targetPawn.IsMechanoid();

        public override IEnumerable<FloatMenuOption> GetOptionsFor(Pawn clickedPawn, FloatMenuContext context)
        {
            if (!TargetPawnValid(clickedPawn, context))
                yield break;

            var actingPawn = context.FirstSelectedPawn;
            if (actingPawn == null)
                yield break;

            // collect any current hacking-related bills
            var bills = clickedPawn.BillStack?.Bills
                        .Where(b =>
                            b.recipe == WTH_DefOf.WTH_HackMechanoid ||
                            b.recipe == WTH_DefOf.WTH_ShutDownMechanoid ||
                            b.recipe == WTH_DefOf.WTH_InduceEmergencySignal)
                        .ToList() ?? new List<Bill>();

            // --- HACK option: only show if not hacked ---
            if (!clickedPawn.IsHacked() && bills.All(b => b.recipe != WTH_DefOf.WTH_HackMechanoid))
            {
                yield return new FloatMenuOption("WTH_Menu_HackMechanoid".Translate(), () =>
                {
                    HealthCardUtility.CreateSurgeryBill(clickedPawn, WTH_DefOf.WTH_HackMechanoid,
                        clickedPawn.RaceProps.body.AllParts.First(x =>
                            WTH_DefOf.WTH_HackMechanoid.appliedOnFixedBodyParts.Contains(x.def)));
                });
            }

            // --- SHUTDOWN and EMERGENCY SIGNAL: always available if not already queued ---
            foreach (var recipe in new[] { WTH_DefOf.WTH_ShutDownMechanoid, WTH_DefOf.WTH_InduceEmergencySignal })
            {
                if (bills.All(b => b.recipe != recipe))
                {
                    yield return new FloatMenuOption(recipe.LabelCap, () =>
                    {
                        HealthCardUtility.CreateSurgeryBill(clickedPawn, recipe,
                            clickedPawn.RaceProps.body.AllParts.First(x =>
                                recipe.appliedOnFixedBodyParts.Contains(x.def)));
                    });
                }
            }
        }
    }
}
