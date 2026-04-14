using System;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using static System.Reflection.MethodBase;
using static FrostbittenV4.StaticDetails;
using static FrostbittenV4.Utilities.Log;
using static FrostbittenV4.Utilities.LandblockHandler;
using FrostbittenV4.Plants;
using FrostbittenV4.Corpses;
using System.Reflection;
using FrostbittenV4.Trackers;
using System.Threading.Tasks;
using FrostbittenV4.Deaths;
using static FrostbittenV4.Files.FileHandler;
using FrostbittenV4.Utilities;
using static FrostbittenV4.Settings;
using System.Windows.Forms;


namespace FrostbittenV4 {
    [FriendlyName(PLUGIN_NAME)]
    public class FilterCore : FilterBase {
        private PlantHandler plantHandler;
        private CorpseHandler corpseHandler;
        private Scanner scanner;
        private DeathHandler deathHandler;
        private LogOutHandler logOutHandler;
        private Commands commands;
        private ChatMessageHandler chatMessageHandler;
        //private StatusHud statusHud;
        private NetworkPackets networktPackets;

        private bool isCreated;
        private bool isDestroyed;
        public static bool vtank;
        //public static Death lastDeath;
        //private static bool hasInitialized;
        //private static bool canAccess = true;
 
        protected override void Startup() {
            try {
                ////if (hasInitialized && canAccess) {
                //   Task.Run(() => MessageBox.Show("Startup method attempted to initialize more than once.", "Startup", MessageBoxButtons.OK));
                //   canAccess = false;                                       
                //}
                //if (hasInitialized) 
                //    return;
                Core.FilterInitComplete += core_FilterInitComplete;
                //Core.CharacterFilter.Login += characterFilter_Login;
                //Core.CharacterFilter.LoginComplete += characterFilter_LoginComplete;
                //hasInitialized = true;
            }
            catch (Exception ex) { recordExceptionToXml(ex); }
        }

        protected override void Shutdown() {
            try  {
                Core.CharacterFilter.Login -= characterFilter_Login;
                Core.CharacterFilter.LoginComplete -= characterFilter_LoginComplete;
                Core.CharacterFilter.Logoff -= characterFilter_Logoff;
                destroyObjects();
            }
            catch (Exception ex) { recordExceptionToXml(ex); }
        }

        private void core_FilterInitComplete(object sender, EventArgs e) {
            try {
                
                Task.Run(() => { loadLandblocks(); });
                Core.CharacterFilter.Login += characterFilter_Login;
                Core.CharacterFilter.LoginComplete += characterFilter_LoginComplete;
                Core.CharacterFilter.Logoff += characterFilter_Logoff;
                
            }
            catch (Exception ex) { recordExceptionToXml(ex); }
        }

        private void characterFilter_Logoff(object sender, LogoffEventArgs e) {
            try {
                 //if (statusHud != null) { statusHud?.Dispose(); statusHud = null; } //hud has to be destroyed every logout
                 //if (commands != null) { commands?.Dispose(); commands = null; }
            }
            catch (Exception ex) { recordExceptionToXml(ex); }
        }     

        private void characterFilter_Login(object sender, LoginEventArgs e) {
            try {
                resetSettingsToDefault(); //loading settings
                //if (statusHud == null) statusHud = new StatusHud(); //has to be created every login
                //if (commands == null) commands = new Commands(null);
                MY_CORPSE_NAME = $"Corpse of {Core.CharacterFilter.Name}";
                CHARACTER_NAME = Core.CharacterFilter.Name;
                CHARACTER_SERVER = Core.CharacterFilter.Server;
                createObjects();
                vtank = false;
                var currentDomain = AppDomain.CurrentDomain;
                Assembly[] assemblies = currentDomain.GetAssemblies();
                foreach (Assembly assembly in assemblies) {
                    if (assembly.FullName.Contains("uTank2")) {
                        vtank = true;
                        writeDebugText("uTank2 assembly found.");
                        break;
                    }     
                }
            }
            catch (Exception ex) { 
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}"); 
            }
        }

        //private void initialUpdate() {
        //    foreach (var worldObject in Core.WorldFilter.GetLandscape()) {
        //        if (worldObject.ObjectClass == ObjectClass.Corpse && worldObject.Name.Equals($"Corpse of {Core.CharacterFilter.Name}")) {
        //            corpseHandler.addCorpse(worldObject);
        //            writeDebugText($"{worldObject.Name} ADDED to Corpse list.");
        //        }
        //        if (worldObject.ObjectClass == ObjectClass.Monster && monsters.Contains(worldObject.Name)) {
        //            scanner.addMonster(worldObject);
        //            writeDebugText($"{worldObject.Name} ADDED to Monster list.");
        //        }
        //        if (plantNames.Contains(worldObject.Name) && worldObject.Container == 0 && worldObject.Values(LongValueKey.HookType) == 0) {
        //            plantHandler.addPlant(worldObject);
        //            writeDebugText($"{worldObject.Name} ADDED to Plant list.");
        //        }
        //    }           
        //}

        private async void characterFilter_LoginComplete(object sender, EventArgs e) {
            try {
                writeDebugText($"File version {Assembly.GetExecutingAssembly().GetName().Name}");
                writeSystemText($"Welcome to {PLUGIN_NAME} running v{Assembly.GetExecutingAssembly().GetName().Version}");
                writeSystemText("Type /fb help - for more information on settings.");
                if (string.IsNullOrEmpty(Core.CharacterFilter.Name))
                {
                    CoreManager.Current.Actions.AddChatText("Name not initalized.", 5);
                    WindowAlert.FlashIfMinimized();
                    await Task.Run(() => MessageBox.Show("Name not initalized.", "Name Value", MessageBoxButtons.OK));
                    //if (enableSound)
                    //    await SoundHandler.PlayWavFileAsync("FrostbittenV4.Resources.doh.wav");                   
                }
                    
                await Task.Run(() => {
                    lastDeath = null;
                    var death = deathHandler.load();
                    if (death == null)
                        return;
                    lastDeath = death;
                    if (lastDeath != null) writeSystemText(lastDeath.ToString());
                });

                await Task.Run(() => {
                    var count = getFileCount();
                    if (count == 0) 
                        return;
                    var exceptions = $"<Tell:IIDString:{PLUGIN_NAME.GetHashCode()}:Open_Exceptions_Folder>HERE<\\Tell>";
                    writeSystemText($"{count} Exception{(count > 1 ? "s" : string.Empty)} found, Click {exceptions} to view.\n");
                });
                writeSystemText($"My GUID is {Core.CharacterFilter.Id}");
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}"); 
            }
        }

        private void createObjects() {
            try {
                if (isCreated)
                    return;
                if (plantHandler == null) plantHandler = new PlantHandler();
                if (corpseHandler == null) corpseHandler = new CorpseHandler();
                if (scanner == null) scanner = new Scanner();
                if (deathHandler == null) deathHandler = new DeathHandler();
                if (logOutHandler == null) logOutHandler = new LogOutHandler();
                //if (statusHud == null) statusHud = new StatusHud();
                if (commands == null) commands = new Commands(null);
                if (chatMessageHandler == null) chatMessageHandler = new ChatMessageHandler();
                if (networktPackets == null) networktPackets = new NetworkPackets();
                isCreated = true;
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}"); 
            }
        }
        private void destroyObjects() {
            try {
                if (isDestroyed)
                    return;
                if (plantHandler != null) { plantHandler.Dispose(); plantHandler = null; }
                if (corpseHandler != null) {  corpseHandler.Dispose(); corpseHandler = null; }
                if (scanner != null) { scanner.Dispose(); scanner = null; }
                if (deathHandler != null) { deathHandler.Dispose();  deathHandler = null; }
                if (logOutHandler != null) { logOutHandler.Dispose(); logOutHandler = null; }
                if (commands != null) { commands.Dispose(); commands = null; }
                if (chatMessageHandler != null) { chatMessageHandler.Dispose(); chatMessageHandler = null; }
                if (networktPackets != null) { networktPackets.Dispose(); networktPackets = null; }
                isDestroyed = true;
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}"); 
            }
        }
    }
}
