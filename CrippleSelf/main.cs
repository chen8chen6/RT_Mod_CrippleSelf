using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Localization;
using Kingmaker.PubSubSystem.Core;
using Kingmaker.TextTools;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using System.Reflection;
using UnityEngine;
using UnityModManagerNet;

namespace CrippleSelf
{
#if DEBUG
    [EnableReloading]
#endif
    static class Main
    {
        public static Settings? Settings;
        public static bool Enabled;
        public static Localization ModLocalization;
        private static Harmony m_hm;

        static bool Load(UnityModManager.ModEntry modEntry)
        {
            modEntry.OnToggle = OnToggle;
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;
            modEntry.OnUnload = Unload;

            Main.Settings = Settings.Load<Settings>(modEntry);
            Logger.SetLogger(modEntry.Logger);      //Use UMM logger as mod logger

            ModLocalization = new Localization();
            ModLocalization.Start(LocalizationManager.Instance, modEntry.Path);

            m_hm = new Harmony(modEntry.Info.Id);
            m_hm.PatchAll(Assembly.GetExecutingAssembly());
            foreach (var patchedMethod in m_hm.GetPatchedMethods())
                Logger.Info($"Method patched: {patchedMethod}");

            EventBus.Subscribe(new PartyGrant());   //Add CrippleSelf ability on savedata loaded

            //TextTemplateEngine.AddTemplates() is called before Main.Load(). It's nonsense to hamnory-patch it;
            //Have to call BaseTmplateEngine.AddTemplate(string, TextTemplate) mannually.
            TextTemplateEngine.Instance.AddTemplate(TraumaTextTemplate.TemplateStr, new TraumaTextTemplate());
            return true;
        }

        static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            Enabled = value;
            return true;
        }

        static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Space(10);
            GUILayout.Label($"Choose Up to {TraumaManager.MaxRank} Traumas to apply:", GUILayout.ExpandWidth(true));
            GUILayout.EndHorizontal();

            var idList = TraumaManager.GetAllTraumas();     //TODO: static cache
            var boolList = TraumaManager.GetEnableListRef();
            for (int i = 0; i < idList.Count & i < boolList.Length; ++i)
                DrawTraumaOption(idList[i], ref boolList[i]);
        }

        static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            Settings.Save(modEntry);
        }

        static bool Unload(UnityModManager.ModEntry modEntry)
        {
            if (null != m_hm)
                m_hm.UnpatchAll();
            return true;
        }

        private static void DrawTraumaOption(string id, ref bool option)
        {
            BlueprintBuff trauma= ResourcesLibrary.TryGetBlueprint<BlueprintBuff>(id);

            string name = (null == trauma) ? "Unknown" : trauma.Name;
            string desc = (null == trauma) ? "Unknown" : trauma.Description;

            GUILayout.BeginHorizontal();
            GUILayout.Space(20);

            //name
            option = GUILayout.Toggle(option, " " + name, GUILayout.Width(180));
            GUILayout.Space(20);

            //desc, trun brown text to green
            GUILayout.Label(desc.Replace("color=#6D3200", "color=#00FF00"), GUILayout.ExpandWidth(false));

            //AlignLeft
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
        }
    }
}
