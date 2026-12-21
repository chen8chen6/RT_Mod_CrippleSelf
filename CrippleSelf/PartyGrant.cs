using Kingmaker;
using Kingmaker.Blueprints;
using Kingmaker.EntitySystem;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.EntitySystem.Interfaces;
using Kingmaker.PubSubSystem;
using Kingmaker.PubSubSystem.Core;
using Kingmaker.UnitLogic.Abilities.Blueprints;

namespace CrippleSelf
{
    internal sealed class PartyGrant : IAreaHandler, /*ISubscriber,*/ ICompanionChangeHandler, ISubscriber<IBaseUnitEntity>, IPartyHandler
    {
        public void OnAreaDidLoad()
        {
            foreach (BaseUnitEntity unit in Game.Instance.Player.AllCharacters)
            {
                PartyGrant.Grant(unit);
            }
        }

        public void OnAreaBeginUnloading()
        {
        }

        public void HandleRecruit()
        {
            PartyGrant.Grant(EventInvokerExtensions.BaseUnitEntity);
        }

        public void HandleUnrecruit()
        {
        }

        public void HandleAddCompanion()
        {
            PartyGrant.Grant(EventInvokerExtensions.BaseUnitEntity);
        }

        public void HandleCompanionActivated()
        {
            PartyGrant.Grant(EventInvokerExtensions.BaseUnitEntity);
        }

        public void HandleCompanionRemoved(bool stayInGame)
        {
        }

        public void HandleCapitalModeChanged()
        {
        }

        private static readonly HashSet<string> TRAUMA_FACTS = [
            AssetID.Feature.FACING_THE_END, AssetID.Feature.WOUNDED_BEAST,
            AssetID.Feature.AUGMENT_TRAUMA_ASSASSIN, AssetID.Feature.AUGMENT_TRAUMA_FIGHTER,
            AssetID.Feature.AUGMENT_TRAUMA_MK1, AssetID.Feature.AUGMENT_TRAUMA_MK2,
        ];

        private static void Grant(BaseUnitEntity unit)
        {
            BlueprintAbility crippleSelf = ResourcesLibrary.TryGetBlueprint<BlueprintAbility>(AssetID.Ability.MOD_CRIPPLE_SELF);
            if (null == crippleSelf)
            {
                Logger.Error($"Ability NOT found: CrippleSelf[{AssetID.Ability.MOD_CRIPPLE_SELF}]");
                return;
            }

            if (IsSuitable(unit) && !unit.Facts.Contains(crippleSelf))
            {
                Logger.Info($"Add ability for unit {unit.Name}");
                unit.AddFact(crippleSelf, null);
            }
            return;
        }

        private static bool IsSuitable(BaseUnitEntity unit)
        {
            return null != unit
                && unit.IsPlayerFaction
                && !unit.IsPet
                && unit.Facts.Contains(IsTraumaFact);
        }

        private static bool IsTraumaFact(EntityFact fact)
        {
            string? factId = fact?.Blueprint?.AssetGuidThreadSafe;
            return null != factId
                && TRAUMA_FACTS.Contains(factId);
        }
    }
}
