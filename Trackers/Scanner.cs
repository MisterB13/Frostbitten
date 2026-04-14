using Decal.Adapter;
using System;
using Decal.Adapter.Wrappers;
using System.Media;
using System.Collections.Generic;
using System.Drawing;
using static System.Reflection.MethodBase;
using static FrostbittenV4.Utilities.Log;
using static FrostbittenV4.Services.D3DService;
using static FrostbittenV4.Utilities.World;
using static FrostbittenV4.Settings;
using System.Timers;

namespace FrostbittenV4.Trackers {
    public class Scanner : IDisposable {
        private readonly Dictionary<int, List<D3DObj>> shapes = new Dictionary<int, List<D3DObj>>();
        private readonly HashSet<int> inQueue = new HashSet<int>();
        private readonly HashSet<int> distances = new HashSet<int>();
        private readonly SoundPlayer monsterFound = new SoundPlayer(Properties.Resources.NPC);
        private readonly Timer timer = new Timer(750);

        private const string AUN_RALIREA = "Aun Ralirea";
        private const string MAGMA_GOLEM_EXARCH = "Magma Golem Exarch";
        private const string ABOMINABLE_SNOWMAN = "Abominable Snowman";
        private const string CORRUPTED_PYRE_OAK = "Corrupted Pyre Oak";
        private const string SENTIENT_FRAGMENT = "Sentient Fragment";
        private const string DARK_INFERNO = "Dark Inferno";
        private const string LADY_TAIRLA_MHOIRE = "Lady Tairla Mhoire";
        private const string DAIMYO_IDAH = "Daimyo Idah";
        private const string DAIMYO_NOBANUGA = "Daimyo Nobanuga";
        private const string HOARY_MATTEKAR = "Hoary Mattekar";
        private const string DIAMOND_LORD = "Diamond Lord";

        private static readonly List<string> monsters = new List<string> {
            AUN_RALIREA,
            MAGMA_GOLEM_EXARCH,
            LADY_TAIRLA_MHOIRE,
            SENTIENT_FRAGMENT,
            DARK_INFERNO,
            CORRUPTED_PYRE_OAK,
            DAIMYO_IDAH,
            DAIMYO_NOBANUGA,
            HOARY_MATTEKAR,
            ABOMINABLE_SNOWMAN,
            DIAMOND_LORD
        };
        public Scanner() {
            try {
                CoreManager.Current.WorldFilter.CreateObject += worldFilter_CreateObject;
                timer.Elapsed += ticker;
                monsterFound.LoadAsync();
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }
        private void addMonster(WorldObject worldObject) {
            try {
                writeChatText($"{worldObject.Name} detected at {printCoordinates(worldObject.Coordinates().ToString())}.");
                var verticalArrow = CreateVerticalArrow(worldObject.Id, 0.0f, Color.DeepPink);
                var pointer = CreatePointer(worldObject.Id, Color.DeepPink);
                if (enableSound)
                    monsterFound.Play();
                shapes.Add(worldObject.Id, new List<D3DObj> { verticalArrow, pointer });
                inQueue.Add(worldObject.Id);
                writeDebugText($"{worldObject.Name} ADDED - distances now contains {distances.Count}");               
                if (inQueue.Count == 0 || timer.Enabled)
                    return;
                timer.Start();
                writeDebugText("Scanner ticker STARTED.");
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
                    if (shapes.TryGetValue(id, out List<D3DObj> indictators))  {
                        var distance = Math.Round(CoreManager.Current.WorldFilter.Distance(id, CoreManager.Current.CharacterFilter.Id) * 240, 1);
                        if (distance <= 18.0 || distance >= 150)  {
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
                }

                if (distances.Count == 0 && timer.Enabled) {
                    timer.Stop();
                    writeDebugText("Scanner ticker STOPPED.");
                }
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}"); 
            }
        }
        private void worldFilter_CreateObject(object sender, CreateObjectEventArgs e) {
            try {
                if (e.New.ObjectClass != ObjectClass.Monster || !monsters.Contains(e.New.Name))
                    return;
                addMonster(e.New);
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
                    CoreManager.Current.WorldFilter.CreateObject -= worldFilter_CreateObject;
                    timer.Elapsed -= ticker;
                    timer?.Dispose();
                    monsterFound?.Dispose();                    
                }
                disposing = true;
            }
        }
    }
}
