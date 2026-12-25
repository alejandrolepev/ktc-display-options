using BepInEx;
using UnityEngine;
#if IL2CPP
using BepInEx.Unity.IL2CPP;
#else
using BepInEx.Unity.Mono;
#endif

namespace KtcDisplayOptions
{
#if IL2CPP
    [BepInPlugin(Id, Name, Version)]
    public class Plugin : BasePlugin
    {
        public const string Id = "alejandrolepev.ktcdisplayoptions";
        public const string Name = "KTC Display Options";
        public const string Version = "0.2.0";

        internal static DisplayController Controller { get; private set; }

        public override void Load()
        {
            Controller = new DisplayController(Config, Log);
            AddComponent<Runner>();
        }
    }

    public class Runner : MonoBehaviour
    {
        public Runner(System.IntPtr pointer) : base(pointer)
        {
        }

        private void Update()
        {
            Plugin.Controller.Update();
        }
    }
#else
    [BepInPlugin(Id, Name, Version)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Id = "alejandrolepev.ktcdisplayoptions";
        public const string Name = "KTC Display Options";
        public const string Version = "0.2.0";

        private DisplayController _controller;

        private void Awake()
        {
            _controller = new DisplayController(Config, Logger);
        }

        private void Update()
        {
            _controller.Update();
        }
    }
#endif
}
