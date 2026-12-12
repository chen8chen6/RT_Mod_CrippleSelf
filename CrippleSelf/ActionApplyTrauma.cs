using Kingmaker.Blueprints;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.UnitLogic.Mechanics.Actions;

namespace CrippleSelf
{
    internal class Mod_CrippleSelf_ApplySelectedTraumas : ContextActionApplyBuff
    {
        public override void RunAction()
        {
            List<string> traumasToApply = TraumaManager.GetTraumasToApply();

            foreach (var traumaId in traumasToApply)
            {
                BlueprintBuff TraumaBuff = ResourcesLibrary.TryGetBlueprint<BlueprintBuff>(traumaId);
                if (null == TraumaBuff)
                    continue;

                m_Buff = TraumaBuff.ToReference<BlueprintBuffReference>();
                base.RunAction();
            }
        }
    }

    internal class Mod_CrippleSelf_RemoveTraumas : ContextActionRemoveBuff
    {
        public override void RunAction()
        {
            List<string> allTraumas = TraumaManager.GetAllTraumas();

            foreach (var traumaId in allTraumas)
            {
                BlueprintBuff TraumaBuff = ResourcesLibrary.TryGetBlueprint<BlueprintBuff>(traumaId);
                if (null == TraumaBuff)
                    continue;

                m_Buff = TraumaBuff.ToReference<BlueprintBuffReference>();
                base.RunAction();
            }
        }
    }


}
