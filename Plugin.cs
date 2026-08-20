using System;
using System.ComponentModel;
using Exiled.API.Features;
using Exiled.API.Interfaces;
using Exiled.Events.EventArgs.Player;

namespace InfitityRadio
{
    public class Plugin : Plugin<Config>
    {
        public override string Name => "SlowRadioBattery";
        public override string Author => "Letors1s";
        public override Version Version => new Version(1, 0, 3);
        public override Version RequiredExiledVersion => new Version(9, 14, 2);

        private int _tickCounter = 0;

        public override void OnEnabled()
        {
            Exiled.Events.Handlers.Player.UsingRadioBattery += OnUsingRadioBattery;
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            Exiled.Events.Handlers.Player.UsingRadioBattery -= OnUsingRadioBattery;
            base.OnDisabled();
        }

        private void OnUsingRadioBattery(UsingRadioBatteryEventArgs ev)
        {   
            if (Config.SlowMul < 1) return;

            _tickCounter++;

            if(Config.RadioIsInfinity)
            {
                ev.IsAllowed = false;
            }
            else
            {
                
                if (_tickCounter >= Config.SlowMul)
                {
                    _tickCounter = 0;
                }
                else
                {
                    ev.IsAllowed = false;
                }
            }
            
        }
    }

    public class Config : IConfig
    {
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
        public int SlowMul { get; set; } = 100;
        public bool RadioIsInfinity { get; set; } = false;
    }
}
