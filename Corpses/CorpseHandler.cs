using System;
using System.Collections.Generic;
using System.Media;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using System.Drawing;
using static System.Reflection.MethodBase;
using static FrostbittenV4.Utilities.Log;
using static FrostbittenV4.Settings;
using static FrostbittenV4.Services.D3DService;
using static FrostbittenV4.Utilities.World;
using static FrostbittenV4.Utilities.LandblockHandler;
using static FrostbittenV4.StaticDetails;
using System.Timers;

namespace FrostbittenV4.Corpses {
    public class CorpseHandler : IDisposable {
        private readonly Dictionary<int, List<D3DObj>> shapes = new Dictionary<int, List<D3DObj>>();
        private readonly HashSet<int> inQueue = new HashSet<int>();
        private readonly HashSet<int> distances = new HashSet<int>();
        private readonly SoundPlayer corpseFound = new SoundPlayer(Properties.Resources.Body);
        private readonly Timer timer = new Timer(750);
        private const float CORPSE_OFFSET = 1.4f;
        public CorpseHandler() {
            try {
                CoreManager.Current.WorldFilter.CreateObject += worldFilter_CreateObject;
                timer.Elapsed += ticker;
                corpseFound.LoadAsync();
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }
        private void addCorpse(WorldObject worldObject) {
            try {
                var landblock = getLandblockNameFromGuid(worldObject.Id);
                var coords = printCoordinates(worldObject.Coordinates().ToString());
                writeChatText($"{worldObject.Name} detected at{(!isDungeon() ? $" {coords}" : string.Empty)} {landblock}");
                var verticalArrow = CreateVerticalArrow(worldObject.Id, CORPSE_OFFSET, Color.LawnGreen);
                var pointer = CreatePointer(worldObject.Id, Color.LawnGreen);
                var ring = CreateRing(worldObject.Id);
                if (enableSound)
                    corpseFound.Play();
                shapes.Add(worldObject.Id, new List<D3DObj> { verticalArrow, ring, pointer });
                inQueue.Add(worldObject.Id);
                writeDebugText($"{worldObject.Name} ADDED - distances now contains {distances.Count}");
                if (inQueue.Count == 0 || timer.Enabled)
                    return;
                timer.Start();
                writeDebugText("Corpse ticker STARTED.");
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");               
            }          
        }
        private void ticker(object sender, ElapsedEventArgs e) {
            try {
                var key = 0;
                foreach (int id in distances) {
                    if (!CoreManager.Current.Actions.IsValidObject(id)) {
                        writeDebugText($"{id} NOT VALID.");
                        key = id;
                        break;
                    }
                    if (shapes.TryGetValue(id, out List<D3DObj> indictators)) {
                        var distance = Math.Round(CoreManager.Current.WorldFilter.Distance(id, CoreManager.Current.CharacterFilter.Id) * 240, 1);
                        if (distance <= 5.0 || distance >= 150) {
                            foreach (var item in indictators)
                                item.Visible = false;
                            //writeDebugText($"{plant.Name} indicators HIDDEN. {distance}yds");
                        }
                        else {
                            foreach (var item in indictators)
                                item.Visible = true;
                            //writeDebugText($"{plant.Name} indicators VISIBLE. {distance} yds");
                        }
                    }
                }

                if (inQueue.Count > 0) {
                    distances.UnionWith(inQueue);
                    inQueue.Clear();
                }

                if (key != 0) {
                    var hasDistanceRemoved = distances.Remove(key);
                    if (hasDistanceRemoved)
                        writeDebugText($"{key} REMOVED from distance. Now contains - {distances.Count}");
                    if (shapes.TryGetValue(key, out List<D3DObj> indictators)) {
                        foreach (var item in indictators)
                            item?.Dispose();
                    }
                    indictators = null;
                    writeDebugText($"{key} indicators are NULL.");
                    var hasShapesRemoved = shapes.Remove(key);
                    if (hasShapesRemoved)
                        writeDebugText($"{key} REMOVED from shapes. Now contains - {shapes.Count}");
                    if (distances.Count == 0 && timer.Enabled) {
                        timer.Stop();
                        writeDebugText("Corpse ticker STOPPED.");
                    }
                }             
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");               
            }
        }

        private void worldFilter_CreateObject(object sender, CreateObjectEventArgs e) {
            try {
                if (e.New.ObjectClass != ObjectClass.Corpse || !e.New.Name.Equals(MY_CORPSE_NAME))
                    return;
                writeDebugText($"{e.New.Name} -  ID {e.New.Id}");
                addCorpse(e.New);
            }
            catch (Exception ex) { 
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
                recordExceptionToXml(ex);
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
                    CoreManager.Current.WorldFilter.CreateObject -= worldFilter_CreateObject;
                    timer.Elapsed -= ticker;
                    timer?.Dispose();
                    corpseFound?.Dispose();
                }
                disposing = true;
            }
        }
    }
}
