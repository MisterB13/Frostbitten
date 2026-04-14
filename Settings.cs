
namespace FrostbittenV4 {
    public static class Settings  {
        static Settings() { }
        public static bool logOnDeath { get; set; }
        public static bool logOnLowComponents { get; set; }
        public static bool enableSound { get; set; }
        public static bool enableDebug { get; set; }

        public static void resetSettingsToDefault() {
            logOnDeath = false;
            logOnLowComponents = false;
            enableSound = true;
            enableDebug = true;
        }
    }    
}
