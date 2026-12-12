using Kingmaker.Blueprints;
using Kingmaker.Code.UnitLogic.FactLogic;
using Kingmaker.UnitLogic.Buffs.Blueprints;

namespace CrippleSelf
{
    internal class TraumaManager
    {
        public static int MaxRank { get; private set; }
        public static List<string> GetAllTraumas()
        {
            //Logger.Trace("GetAllTraumas");
            if (!m_IsInited) Init();
            return m_Traumas;
        }

        public static List<string> GetTraumasToApply()
        {
            Logger.Trace("GetTraumasToApply");
            //TODO: cache
            if (!m_IsInited) Init();

            //Add to res if is enabled
            List<string> res = [];
            for (int i = 0; i < m_Traumas.Count; ++i)
            {
                if (true == m_IsEnabledList[i])
                    res.Add(m_Traumas[i]);
            }
            return res;
        }

        public static bool[] GetEnabledList()
        {
            Logger.Trace("GetEnabledList");
            if (!m_IsInited) Init();
            return m_IsEnabledList;
        }

        public static ref bool[] GetEnableListRef()
        {
            //Logger.Trace("GetEnableListRef");
            if (!m_IsInited) Init();
            return ref m_IsEnabledList;
        }

        public static int GetEnabledInt()
        {
            //Logger.Trace("GetEnabledInt");
            if (!m_IsInited) Init();
            return Bools2Int(m_IsEnabledList);
        }

        public static void CheckTraumaEnabledNum()
        {

        }

        private const int TRAUMA_CNT_MAX = 16;
        private static bool m_IsInited = false;
        private static List<string> m_Traumas = [];
        private static bool[] m_IsEnabledList = new bool[TRAUMA_CNT_MAX];

        //Init: load traumas from bp, (第一次OnGui或者Load技能描述或者使用技能时执行, 因为其它Mod修改BP的时间顺序是未定的)
        //第一次被调用接口时自动启用
        private static bool Init()
        {
            if (m_IsInited) return true;

            Logger.Trace("Init");

            do
            {
                //Init buff list
                //TraumaBuf
                var traumaBuf = ResourcesLibrary.TryGetBlueprint<BlueprintBuff>(AssetID.Trauma.TRAUMA_RANK);
                if (null == traumaBuf?.Components)
                    break;

                MaxRank = traumaBuf.MaxRank;
                Logger.Info($"Max Trauma Rank: {MaxRank}");

                //TraumaBuf.Component[2] as AddRandomUniqueFactOnEachRank
                AddRandomUniqueFactOnEachRank actOnRankUp = null;
                foreach (var cp in traumaBuf.Components)
                {
                    if (cp is AddRandomUniqueFactOnEachRank act)
                    {
                        actOnRankUp = act;
                        break;
                    }
                }
                if (null == actOnRankUp?.Facts)
                    break;

                //AddRandomUniqueFactOnEachRank.facts
                Logger.Info($"Find {actOnRankUp.Facts.Length} traumas");
                int trmIdx = 0;
                foreach (var fact in actOnRankUp.Facts)
                {
                    m_Traumas.Add(fact.AssetGuidThreadSafe);
                    Logger.Info($"{trmIdx++}: {fact.AssetGuidThreadSafe} - {fact.Name}");
                }

                //Init enable list
                if (Settings.MASK_DEF == Main.Settings.IsToApply_Mask)
                    Main.Settings.IsToApply_Mask = InitMask();      //兼容旧版本已有设置
                m_IsEnabledList = Int2Bools(Main.Settings.IsToApply_Mask);

                m_IsInited = true;
            } while (false);

            return m_IsInited;
        }

        private static bool[] Int2Bools(int i)
        {
            bool[] res = new bool[TRAUMA_CNT_MAX];
            for (int bitIdx = 0; bitIdx < res.Length; ++bitIdx)
            {
                int mask = (1 << bitIdx);
                res[bitIdx] = (0 != (i & mask));
            }
            return res;
        }

        private static int Bools2Int(bool[] bools)
        {
            int res = 0;
            for (int bitIdx = 0; bitIdx < bools.Length && bitIdx < TRAUMA_CNT_MAX; ++bitIdx)
            {
                int mask = (1 << bitIdx);
                if (true == bools[bitIdx])
                    res += mask;
            }
            return res;
        }

        private static int InitMask()
        {
            bool[] old =
            [
                Main.Settings.IsToApply_BrokenRibs,
                Main.Settings.IsToApply_CrippledArm_Left,
                Main.Settings.IsToApply_CrippledLeg,
                Main.Settings.IsToApply_NeurogenicShock,
                Main.Settings.IsToApply_CrippledArm_Right,
                Main.Settings.IsToApply_Concussion,
            ];
            return Bools2Int(old);
        }
    }
}
