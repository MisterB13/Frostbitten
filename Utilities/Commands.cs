using Decal.Adapter;
using System;
using static System.Reflection.MethodBase;
using static FrostbittenV4.Utilities.Log;
using static FrostbittenV4.Settings;
using static FrostbittenV4.StaticDetails;
using FrostbittenV4.Views;

namespace FrostbittenV4.Utilities {
    public class Commands : IDisposable {
            private readonly StatusHud statusHud;       
        public Commands(StatusHud hud) {
            try {
                CoreManager.Current.CommandLineText += core_CommandLineText;
                statusHud = hud;
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }           
        }
        //private void core_CommandLineText(object sender, ChatParserInterceptEventArgs e) {
        //    try {
        //        if (e.Text.Equals("/fb help", StringComparison.OrdinalIgnoreCase)) {
        //            writeSystemText($"---- Welcome to {PLUGIN_NAME} Help Menu ----");
        //            writeSystemText("");
        //            writeSystemText("         ----- LIST OF COMMANDS -----");
        //            writeSystemText("- /fb sound - Toggles Sound.");
        //            writeSystemText("- /fb debug - Toggles Debug Mode.");
        //            writeSystemText("- /fb death - Toggles Log on Death.");
        //            writeSystemText("- /fb comps - Toggles Log on Low Components.");
        //            //writeSystemText("- /fb hud   - Toggles Status HUD.");
        //            e.Eat = true;
        //        }
        //        if (e.Text.Equals("/fb sound", StringComparison.OrdinalIgnoreCase)) {
        //            //writeChatText(statusHud.ToString());
        //            //writeDebugText($"values passed: enableSound - {enableSound} Name - {nameof(statusHud.soundStatus)}");
        //            var value = statusHud.setHudStatusValue(enableSound, nameof(statusHud.soundStatus));
        //            writeDebugText($"value returned: {value}");
        //            enableSound = value;
        //            writeSystemText($"Sound - {(value ? VALUE_ENABLED : VALUE_DISABLED)}");
        //            writeDebugText($"View: Text - {statusHud.soundStatus.Text} TextColor - {statusHud.soundStatus.TextColor.Name}");
        //            e.Eat = true;
        //        }
        //        if (e.Text.Equals("/fb debug", StringComparison.OrdinalIgnoreCase)) {
        //            var value = statusHud.setHudStatusValue(enableDebug, nameof(statusHud.debugStatus));
        //            enableDebug = value;
        //            writeSystemText($"Debug Mode - {(value ? VALUE_ENABLED : VALUE_DISABLED)}");
        //            e.Eat = true;
        //        }
        //        if (e.Text.Equals("/fb death", StringComparison.OrdinalIgnoreCase)) {
        //            var value = statusHud.setHudStatusValue(logOnDeath, nameof(statusHud.deathStatus));
        //            logOnDeath = value;
        //            writeSystemText($"Death Logoff - {(value ? VALUE_ENABLED : VALUE_DISABLED)}");
        //            e.Eat = true;
        //        }
        //        if (e.Text.Equals("/fb comps", StringComparison.OrdinalIgnoreCase)) {
        //            var value = statusHud.setHudStatusValue(logOnLowComponents, nameof(statusHud.componentStatus));
        //            logOnLowComponents = value;
        //            writeSystemText($"Low Component Logoff - {(value ? VALUE_ENABLED : VALUE_DISABLED)}");
        //            e.Eat = true;
        //        }
        //    }
        //    catch (Exception ex) {
        //        recordExceptionToXml(ex);
        //        writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
        //    }
        //}

        private void core_CommandLineText(object sender, ChatParserInterceptEventArgs e) {
            try {
                if (e.Text.Equals("/fb help", StringComparison.OrdinalIgnoreCase)) {
                    writeSystemText($"---- Welcome to {PLUGIN_NAME} Help Menu ----");
                    writeSystemText("         ----- LIST OF COMMANDS -----");
                    writeSystemText("- /fb sound - Toggles Sound.");
                    writeSystemText("- /fb debug - Toggles Debug Mode.");
                    writeSystemText("- /fb death - Toggles Log on Death.");
                    writeSystemText("- /fb comps - Toggles Log on Low Components.");
                    if (lastDeath != null) writeSystemText(lastDeath.ToString());
                    //writeSystemText("- /fb hud   - Toggles Status HUD.");
                    e.Eat = true;
                }
                if (e.Text.Equals("/fb sound", StringComparison.OrdinalIgnoreCase)) {
                    enableSound = !enableSound;
                    writeSystemText($"Sound - {(enableSound ? VALUE_ENABLED : VALUE_DISABLED)}");
                    e.Eat = true;
                }
                if (e.Text.Equals("/fb debug", StringComparison.OrdinalIgnoreCase)) {
                    enableDebug = !enableDebug;
                    writeSystemText($"Debug Mode - {(enableDebug ? VALUE_ENABLED : VALUE_DISABLED)}");
                    e.Eat = true;
                }
                if (e.Text.Equals("/fb death", StringComparison.OrdinalIgnoreCase)) {
                    logOnDeath = !logOnDeath;
                    writeSystemText($"Death Logoff - {(logOnDeath ? VALUE_ENABLED : VALUE_DISABLED)}");
                    e.Eat = true;
                }
                if (e.Text.Equals("/fb comps", StringComparison.OrdinalIgnoreCase)) {
                    logOnLowComponents = !logOnLowComponents;
                    writeSystemText($"Low Component Logoff - {(logOnLowComponents ? VALUE_ENABLED : VALUE_DISABLED)}");
                    e.Eat = true;
                }
            }
            catch (Exception ex)
            {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }

        //private void setValue(string propertyName, bool propertyValue)
        //{
        //    var type = typeof(Settings);
        //    PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.Static);
        //    foreach (var property in properties)
        //    {
        //        var key = property.Name;
        //        var value = (bool)property.GetValue(type);
        //        writeDebugText($"{key}={value.ToString()}");
        //        if (key.Equals(propertyName))
        //        {
        //            propertyValue = !propertyValue;

        //        }
        //    }            
        //}

        public void Dispose() {
            Dispose(true);
            // Use SupressFinalize in case a subclass
            // of this type implements a finalizer.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing) {
            if (!disposing) {
                if (disposing)
                    CoreManager.Current.CommandLineText -= core_CommandLineText;
                //if (statusHud != null) { statusHud?.Dispose(); statusHud = null; }
                disposing = true;
            }
        }
    }
}
