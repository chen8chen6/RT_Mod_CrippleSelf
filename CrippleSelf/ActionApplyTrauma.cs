using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Code.UnitLogic.FactLogic;
using Kingmaker.EntitySystem;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.UnitLogic.Buffs;
using Kingmaker.UnitLogic.Mechanics.Actions;
using Kingmaker.UnitLogic.Mechanics.Blueprints;
using Kingmaker.UnitLogic.Mechanics.Facts;
using Kingmaker.Utility.DotNetExtensions;
using Kingmaker.Utility.Random;

namespace CrippleSelf
{

    [HarmonyPatch(typeof(AddRandomUniqueFactOnEachRank))]
    internal class AddRandomUniqueFactOnEachRank_Patches
    {
        [HarmonyPatch(nameof(AddRandomUniqueFactOnEachRank.Update)), HarmonyPrefix]
        public static bool Update_Prefix(ref AddRandomUniqueFactOnEachRank __instance)
        {
            Logger.Info($"----- Update_Prefix ----- {Mod_CrippleSelf_TraumaRankUp.IsProcessing}");
            if (!Mod_CrippleSelf_TraumaRankUp.IsProcessing)
            {
                return true;
            }

            //Remove invalid facts
            var facts = __instance.Facts;   //.facts is collection of facts may apply, a.k.a 6 traumas
            MechanicEntity concreteOwner = __instance.Owner;
            AddRandomUniqueFactOnEachRank.ComponentData componentData = __instance.RequestSavableData<AddRandomUniqueFactOnEachRank.ComponentData>();
            componentData.AddedFacts.RemoveAll(delegate (EntityFactRef<MechanicEntityFact> i)
            {
                bool flag = i.Fact == null || !facts.HasReference(i.Fact.Blueprint);
                if (flag)
                {
                    concreteOwner.Facts.Remove(i.Fact, true);
                }
                return flag;
            });

            //hashset = addedFacts
            //enumerator = facts may be applyed
            //Have no idea about the code's doing here
            HashSet<MechanicEntityFact> hashSet = (from f in componentData.AddedFacts
                                                   select f.Fact).ToTempHashSet<MechanicEntityFact>();
            using (ReferenceArrayProxy<BlueprintMechanicEntityFact>.Enumerator enumerator = __instance.Facts.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    BlueprintMechanicEntityFact blueprint = enumerator.Current;
                    MechanicEntityFact mechanicEntityFact = concreteOwner.Facts.Get<MechanicEntityFact>(blueprint);
                    if (mechanicEntityFact != null && !hashSet.Contains(mechanicEntityFact))
                    {
                        componentData.AddedFacts.Add(mechanicEntityFact);
                    }
                }
                goto IL_10B;
            }

            //Remove last added fact, until entity has rank num of added facts
            IL_D0:
            List<EntityFactRef<MechanicEntityFact>> addedFacts = componentData.AddedFacts;
            EntityFactRef<MechanicEntityFact> entityFactRef = addedFacts[addedFacts.Count - 1];
            concreteOwner.Facts.Remove(entityFactRef, true);
            componentData.AddedFacts.Remove(entityFactRef);
            IL_10B:
            if (componentData.AddedFacts.Count > 0)
            {
                if (componentData.AddedFacts.Count > __instance.Rank)
                {
                    goto IL_D0;
                }
            }

            //Randomly select a fact to add
            Func<BlueprintMechanicEntityFact, bool> hasNotFact = null;
            while (componentData.AddedFacts.Count < __instance.Rank)
            {
                IEnumerable<BlueprintMechanicEntityFact> source = __instance.Facts;
                Func<BlueprintMechanicEntityFact, bool> predicate;
                if ((predicate = hasNotFact) == null)
                {
#if false
                    predicate = (hasNotFact = ((BlueprintMechanicEntityFact i) => !concreteOwner.Facts.Contains(i)));
#else
                    //Character doesn't have && should be in ToApply List
                    predicate = (hasNotFact = ((BlueprintMechanicEntityFact i)
                        => (!concreteOwner.Facts.Contains(i) && Mod_CrippleSelf_TraumaRankUp.TraumasToApply.Contains(i.AssetGuidThreadSafe))));
#endif
                }

                //from mayApply list, select a random fact
                BlueprintMechanicEntityFact blueprintMechanicEntityFact = source.Where(predicate).Random(PFStatefulRandom.Mechanics, null);
                if (blueprintMechanicEntityFact == null)
                {
                    break;
                }
                Logger.Trace($"Random buf is {blueprintMechanicEntityFact.NameSafe()}");

                //Add this fact on character
                MechanicEntityFact mechanicEntityFact2 = concreteOwner.Facts.Add<MechanicEntityFact>(blueprintMechanicEntityFact.CreateFact(__instance.Context, concreteOwner, default(BuffDuration)));
                if (mechanicEntityFact2 == null)
                {
                    break;
                }
                mechanicEntityFact2.AddSource(__instance.Fact, __instance);
                componentData.AddedFacts.Add(mechanicEntityFact2);
            }

            Logger.Trace("AddedFact");
            foreach (var f in componentData.AddedFacts)
            {
                Logger.Info($"{f.Fact.Blueprint.AssetGuidThreadSafe} - {f.Fact.Blueprint.NameSafe()}");
            }
            Logger.Info("----- Update_Prefix -----");

            return false;
        }
    }

    internal class Mod_CrippleSelf_TraumaRankUp : ContextActionApplyBuff
    {
        public static bool IsProcessing => null != TraumasToApply;
        public static List<string> TraumasToApply = null;
        public override void RunAction()
        {
            Logger.Trace($"Mod_CrippleSelf_TraumaRankUp start: buf: {m_Buff.NameSafe()}, rank: {Ranks}");
            if (Ranks.IsZero)
                return;

            var temp = TraumaManager.GetTraumasToApply();
            if (null == temp || temp.Count < Ranks.Value)
            {
                Logger.Error($"TraumasToApply is null -OR- Rank({Ranks.Value} < TraumasToApply.Count({temp?.Count}))");
                foreach (var f in temp)
                {
                    Logger.Trace(f);
                }
                return;
            }

            TraumasToApply = temp;

            try { base.RunAction(); }
            catch (Exception e) { Logger.Error($"Mod_CrippleSelf_TraumaRankUp.RunAction() failed: {e}"); }

            TraumasToApply = null;  ////TODO: 会不会发生CPU指令重排导致在RunAction之前运行?

            Logger.Trace($"Mod_CrippleSelf_TraumaRankUp: end");
            return;
        }
    }

}
