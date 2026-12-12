using UnityModManagerNet;

namespace CrippleSelf
{
    public class Settings : UnityModManager.ModSettings
    {
        public const int MASK_DEF = -1;

        //Since V1.2.0, these 6 variables are merged into IsToApply_Mask and used only for importing old ver settings
        public bool IsToApply_BrokenRibs = true;
        public bool IsToApply_Concussion = true;
        public bool IsToApply_CrippledArm_Left = false;
        public bool IsToApply_CrippledArm_Right = false;
        public bool IsToApply_CrippledLeg = true;
        public bool IsToApply_NeurogenicShock = true;

        public int IsToApply_Mask = MASK_DEF;   //bit[i] = isEnabled[Trauma[i]]

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            IsToApply_Mask = TraumaManager.GetEnabledInt();
            Save(this, modEntry);
        }

        public int GetHash()
        {
            return TraumaManager.GetEnabledInt();
        }

    }
}
