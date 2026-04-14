using Decal.Adapter;
using Decal.Adapter.Wrappers;
using System;
using System.Security.Policy;
using System.Xml.Linq;
using static FrostbittenV4.Utilities.Log;
using static System.Reflection.MethodBase;

namespace FrostbittenV4 {
    public class NetworkPackets {
        private DateTime lastMovement = DateTime.Now;
        public NetworkPackets() {
			try {
                CoreManager.Current.EchoFilter.ServerDispatch += echoFilter_ServerDispatch;
                //CoreManager.Current.EchoFilter.ClientDispatch += echoFilter_ClientDispatch;
                //CoreManager.Current.CharacterFilter.ActionComplete += characterFilter_ActionComplete;
            }
			catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }

        private void characterFilter_ActionComplete(object sender, EventArgs e)
        {
            try
            {
                writeDebugText($"Action Complete."); //Doesnt work with 2h melee combat 
            }
            catch (Exception ex)
            {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }

        private void checkLastAction()
        {
            try
            {

            }
            catch (Exception ex)
            {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }

        private void echoFilter_ClientDispatch(object sender, NetworkMessageEventArgs e)
        {
            try
            {
                if(e.Message.Type != 0xF7B1)
                    return;
                var action = e.Message.Value<int>("action");
                switch (action) 
                {
                    case 0x00A1: //The client is ready for the character to materialize after portalling or logging on.
                        writeDebugText("Client is ready after portalling or logging on.");
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }

        private void echoFilter_ServerDispatch(object sender, NetworkMessageEventArgs e)
        {
            try
            {
                switch (e.Message.Type)
                {
                    case 0xF748:

                        //var myself = e.Message.Value<int>("object");
                        //if (myself == CoreManager.Current.CharacterFilter.Id)
                        //{
                        //    var duration = lastMovement - DateTime.Now;
                        //    writeDebugText($"Movement detect, last movement was {duration.ToString(@"hh\:mm\:ss\.fff")}");
                        //    lastMovement = DateTime.Now;
                        //}
                        //writeDebugText($"F748 Landcell - {e.Message.Struct("position").Value<int>("landcell")}");
                        //break;
                    case 0xF619:
                        //var id = e.Message.Value<int>("object");
                        //var obj = CoreManager.Current.WorldFilter[id];
                        //writeDebugText(id.ToString());
                        //if (obj != null)
                        //{
                        //    writeDebugText($"{obj.Name} has died and re-materialized at lifestone.");
                        //}
                        //var position = e.Message.Value<int>("position");
                        //writeDebugText($"Position - {position}");
                        //writeChatText("Character has died and re-materialized at lifestone.");
                        //writeChatText($"{e.Message.Struct("position").Value<int>("landcell")}");
                        break;
                    case 0xF74C: //Animation 63308
                        var stance = e.Message.Value<short>("stance"); //The stance for a character or monster.
                        var animation = e.Message.Value<byte>("animation_type");
                        var Id = e.Message.Value<int>("object");
                        if (Id != CoreManager.Current.CharacterFilter.Id)
                            break;
                        var activity = e.Message.Value<short>("activity");                      
                        ///buffing = 0, looting = 0 (includes turning to loot), combat = 0 changing stances = 0, healthbolt = 0 
                        ///turning = 1, movement = 1, jumping = 1
                        //writeDebugText($"Activity - {activity}"); //0x0 - idle, 0x1 - active Appears to be movement which includes the stepping forward and back in changing stances and drinking potions
                        switch (stance)
                        {
                            case 60: //[HandCombat] melee UA weapon with no shield in attack stanc
                                //CoreManager.Current.Actions.AddChatText($"[{stance}] 0x3C HandCombatStance {Id}", 5);
                                break;
                            case 68:  

                                if (animation == 6) //0x06 Move to Object
                                {
                                    var target = e.Message.Value<int>("target"); //The object thats being moved to [Monster/Player,Etc..]
                                    if (CoreManager.Current.Actions.IsValidObject(target)) {
                                        var obj1 = CoreManager.Current.WorldFilter[target];
                                        if (obj1 != null && obj1.ObjectClass == ObjectClass.Monster)
                                            CoreManager.Current.Actions.AddChatText($"[2H] Moving towards {obj1.Name}", 5);
                                    }                                  
                                }

                                if (animation == 8) //0x08	Turn to Object
                                {
                                    var target = e.Message.Value<int>("target");
                                    if (CoreManager.Current.Actions.IsValidObject(target))
                                    {
                                        var obj1 = CoreManager.Current.WorldFilter[target];
                                        if (obj1 != null && obj1.ObjectClass == ObjectClass.Monster)
                                            CoreManager.Current.Actions.AddChatText($"[2H] Turning towards {obj1.Name}", 5);
                                    }
                                }

                                var attackAnimation = e.Message.Value<byte>("type_flags");
                                if (attackAnimation == 1) //0x01 has target(attack animation)
                                {
                                    var target = e.Message.Value<int>("targetid"); //The target that's being attacked
                                    if (CoreManager.Current.Actions.IsValidObject(target))
                                    {
                                        var name = CoreManager.Current.WorldFilter[target].Name;
                                        CoreManager.Current.Actions.AddChatText($"[2H] {name} is being attacked", 5);
                                    }                                     
                                }

                                if (attackAnimation == 0)
                                {
                                    var target = e.Message.Value<int>("targetid");
                                    //writeDebugText($"TargetId - {target}");
                                    if (CoreManager.Current.Actions.IsValidObject(target))
                                    {
                                        var name = CoreManager.Current.WorldFilter[target].Name;
                                        CoreManager.Current.Actions.AddChatText($"Attempting to attack {name}", 5);
                                    }
                                }

                                
                                break;
                            default:
                                break;
                        }
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }

        public void Dispose() {
            Dispose(true);
            // Use SupressFinalize in case a subclass
            // of this type implements a finalizer.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing) {
            if (!disposing) {
                if (disposing) {
                    CoreManager.Current.EchoFilter.ServerDispatch -= echoFilter_ServerDispatch;
                    //CoreManager.Current.EchoFilter.ClientDispatch -= echoFilter_ClientDispatch;
                    //CoreManager.Current.CharacterFilter.ActionComplete -= characterFilter_ActionComplete;
                }
                disposing = true;
            }
        }
    }
}
