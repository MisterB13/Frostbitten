using Decal.Adapter;
using Decal.Adapter.Wrappers;
using Decal.Filters;

namespace FrostbittenV4.Utilities {
    public static class World {
        public static string printCoordinates(string coords) => "<Tell:IIDString:110011:" + coords + ">" + coords + "<\\Tell>";
        public static WorldObject getObjectFromGuid(int guid) => CoreManager.Current.WorldFilter[guid];
        public static bool isDungeon() {
            if ((CoreManager.Current.Actions.Landcell & 0x0000FFFF) < 0x0100)
                return false;
            bool isDungeon;
            FileService service = CoreManager.Current.Filter<FileService>();
            byte[] dungeonBlock = service.GetCellFile(CoreManager.Current.Actions.Landcell);
            if (dungeonBlock == null || dungeonBlock.Length < 5) {
                // This shouldn't happen...
                isDungeon = true;
                if (dungeonBlock == null)
                    CoreManager.Current.Actions.AddChatText("Null cell file for landblock: " + CoreManager.Current.Actions.Landcell.ToString("X8"), 6);
                else
                    CoreManager.Current.Actions.AddChatText("Cell file is only " + dungeonBlock.Length
                        + " bytes long for landblock: " + CoreManager.Current.Actions.Landcell.ToString("X8"), 6);
            }
            else
                isDungeon = (dungeonBlock[4] & 0x01) == 0;
            return isDungeon;
        }
    }
}
