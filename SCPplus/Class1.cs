using Exiled.API.Features;
using Exiled.API.Interfaces;
using Exiled.Loader.Models;
using LabApi.Loader;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCPplus
{
    public class Class1:Plugin<Config>
    {
        public override string Author => "__QAQ__";
        public override string Name => "SCPplus";
        public override Version RequiredExiledVersion => new Version(9,10,0);
        public override Version Version => new Version(1,0,0);
        public override void OnEnabled()
        {
            Exiled.Events.Handlers.Player.Hurting += hurt;
            base.OnEnabled();
        }
        public override void OnDisabled()
        {
            Exiled.Events.Handlers.Player.Hurting -= hurt;
            base.OnDisabled();
        }
        public override void OnReloaded()
        {

            base.OnReloaded();
        }
        public void hurt(Exiled.Events.EventArgs.Player.HurtingEventArgs ev)
        {
            if (ev.Attacker.Role == RoleTypeId.Scp049)
            {
                ev.Player.Hurt(ev.Attacker, float.MaxValue, Exiled.API.Enums.DamageType.Scp049);
            }
            if (ev.Attacker.Role == RoleTypeId.Scp096)
            {
                ev.Player.Hurt(ev.Attacker, float.MaxValue, Exiled.API.Enums.DamageType.Scp096);
            }
            if (ev.Attacker.Role == RoleTypeId.Scp0492)
            {
                ev.Player.Hurt(ev.Attacker, 10, Exiled.API.Enums.DamageType.Scp0492);
            }
        }
        
    }
    public class Config : IConfig {
        public bool IsEnabled {  get; set; }=true;
        public bool Debug {  get; set; }=false;
    }

}
