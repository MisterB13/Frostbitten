using System;
using System.Collections.Generic;
using System.Media;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using static System.Reflection.MethodBase;
using static FrostbittenV4.Utilities.Log;
using static FrostbittenV4.Settings;
using static FrostbittenV4.Services.D3DService;
using static FrostbittenV4.Utilities.World;
using System.Timers;
using static FrostbittenV4.Models.Plant;
using System.Text;
using System.IO;

namespace FrostbittenV4.Plants
{
    public class PlantHandler : IDisposable
    {
        private readonly Dictionary<int, List<D3DObj>> shapes = new Dictionary<int, List<D3DObj>>();
        private readonly Dictionary<int, bool> distances = new Dictionary<int, bool>();
        private Timer timer = new Timer(1000);
        private static readonly object staticLock = new object();
        private static bool isRunning = false;
        public PlantHandler()
        {
            try
            {
                CoreManager.Current.WorldFilter.CreateObject += worldFilter_CreateObject;
                timer.Elapsed += OnTimedEvent;
            }
            catch (Exception ex)
            {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }

        private void checkVisibility()
        {
            try
            {
                if (distances.Count == 0 && timer.Enabled)
                {
                    timer.Stop();
                    writeDebugText("Plant ticker STOPPED.");
                    return;
                }

                var copy = new Dictionary<int, bool>(distances);
                foreach (var entry in copy)
                {
                    var id = entry.Key;
                    var isVisible = entry.Value;

                    if (!CoreManager.Current.Actions.IsValidObject(id)) { //catches only plants not snowflowers/sunflowers
                        removeEntry(id);
                        writeDebugText($"{id} NOT VALID.");
                        break;
                    }
                    if (CoreManager.Current.WorldFilter[id] == null || CoreManager.Current.WorldFilter[id].Container != 0) { //catches only snowflowers/sunflowers
                        removeEntry(id);
                        writeDebugText($"{id} NOT on landscape.");
                        break;
                    }

                    var distance = Math.Round(CoreManager.Current.WorldFilter.Distance(id, CoreManager.Current.CharacterFilter.Id) * 240, 1);
                    //writeDebugText($"Key - {id} Value - {isVisible} Distance - {distance} Count - {copy.Count}");
                    if ((distance >= 150.0 || distance <= 18.0) && isVisible == true) // Change to not Visible
                        changeVisibility(id, false);

                    if (distance < 150.0 && distance > 18.0 && isVisible == false) // Change to Visible
                        changeVisibility(id, true);
                }
            }
            catch (Exception ex)
            {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
                var details = GetFullExceptionDetails(ex);
                File.AppendAllText("errors.log", details);
                writeChatText("Message: " + ex.Message);
                writeChatText("Inner: " + ex.InnerException);
                writeChatText("StackTrace: " + ex.StackTrace);
            }
        }

        public static string GetFullExceptionDetails(Exception ex)
        {
            var sb = new StringBuilder();

            int level = 0;
            while (ex != null)
            {
                sb.AppendLine($"--- Exception Level {level} ---");
                sb.AppendLine($"Type: {ex.GetType().FullName}");
                sb.AppendLine($"Message: {ex.Message}");
                sb.AppendLine($"Source: {ex.Source}");
                sb.AppendLine($"StackTrace:");
                sb.AppendLine(ex.StackTrace);
                sb.AppendLine();

                ex = ex.InnerException;
                level++;
            }

            return sb.ToString();
        }

        private void OnTimedEvent(object sender, ElapsedEventArgs e)
        {
            if (isRunning) return;
            lock (staticLock)
            {
                if(isRunning) return;
                isRunning = true;
            }

            var staThread = new System.Threading.Thread(() =>
            {
                try
                {
                    checkVisibility();
                }
                catch (Exception ex)
                {
                    recordExceptionToXml(ex);
                    writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
                }
                finally
                {
                    isRunning = false;
                    // Restart timer after work is done
                    //timer?.Start();
                }
            });
            staThread.SetApartmentState(System.Threading.ApartmentState.STA);
            staThread.Start();           
        }

        private void changeVisibility(int id, bool visibility) {
            try {
                if (distances.ContainsKey(id)) {
                    distances[id] = visibility;
                    writeDebugText($"ID - {id} set Visibility to {visibility} in distances.");

                    if (shapes.TryGetValue(id, out List<D3DObj> indictators)) {
                        foreach (var marker in indictators)
                            marker.Visible = visibility;
                        writeDebugText($"Indictators set to {visibility}");
                    }
                }
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }

        private void removeEntry(int key) {
            try {
                if (distances.ContainsKey(key))
                    writeChatText($"Key found - {key}");
                else
                    writeChatText($"Key not found - {key}");


                var removed = distances.Remove(key);
                if (removed) {
                    writeDebugText($"{key} REMOVED from distance. Now contains - {distances.Count}");
                    if (shapes.TryGetValue(key, out List<D3DObj> indictators)) {
                        foreach (var item in indictators)
                            item?.Dispose();
                    }
                    else {
                        writeDebugText("Error occurred when removing indictators");
                        return;
                    }
                    indictators = null;
                    writeDebugText($"{key} indicators are NULL.");
                    shapes.Remove(key);
                    writeDebugText($"{key} REMOVED from shapes. Now contains - {shapes.Count}");
                }
                else
                    writeDebugText($"Removing {key} has failed.");
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }


        private async void addPlant(WorldObject worldObject) //ADD a check to see if that ID exists in the collection
        {
            try
            {
                if (distances.ContainsKey(worldObject.Id))
                {
                    writeDebugText($"Plant collection already contains key for {worldObject.Name} - {worldObject.Id}");
                    return;
                }

                if (plantDB.TryGetValue(worldObject.Name, out var plantInfo))
                {
                    writeChatText($"{worldObject.Name} detected at {printCoordinates(worldObject.Coordinates().ToString())}.");
                    var verticalArrow = CreateVerticalArrow(worldObject.Id, plantInfo.Offset, plantInfo.Color);
                    var pointer = CreatePointer(worldObject.Id, plantInfo.Color);
                    if (enableSound)
                        await SoundHandler.PlayWavFileAsync(plantInfo.Stream);
                   
                    shapes.Add(worldObject.Id, new List<D3DObj> { verticalArrow, pointer });
                    distances.Add(worldObject.Id, true);
                    writeDebugText($"{worldObject.Name} ADDED - now contains {distances.Count}");
                    WindowAlert.FlashIfMinimized();
                }
                else
                    writeDebugText($"{worldObject.Name} NOT FOUND.");

                if (distances.Count == 0 || timer.Enabled)
                    return;
                timer.Start();
                writeDebugText("Plant ticker STARTED.");
            }
            catch (Exception ex)
            {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }
        /// <summary>
        /// Handles distances of objects that need to be checked or removed
        /// !CoreManager.Current.Actions.IsValidObject(id) removes plants but not snowflowers and sunflowers
        /// CoreManager.Current.WorldFilter[id].Container != 0 removes snowflowers and sunflowers  
        /// </summary>     
      

        private void worldFilter_CreateObject(object sender, CreateObjectEventArgs e)
        {
            try
            {
                if (!plantNames.Contains(e.New.Name) || e.New.Container != 0 || e.New.Values(LongValueKey.HookType) != 0)
                    return;
                if (Math.Round(CoreManager.Current.WorldFilter.Distance(e.New.Id, CoreManager.Current.CharacterFilter.Id) * 240, 1) <= 20.0) { //Prevents objects from being re-added when picked up. 
                    writeDebugText($"{e.New.Name} - with ID {e.New.Id} TOO CLOSE.");
                    return;
                }
                addPlant(e.New);
            }
            catch (Exception ex)
            {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }

        public void Dispose()
        {
            Dispose(true);
            // Use SupressFinalize in case a subclass
            // of this type implements a finalizer.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing) {
            if (!disposing)
                if (disposing) {
                    CoreManager.Current.WorldFilter.CreateObject -= worldFilter_CreateObject;
                    if (timer != null) {
                        if (timer.Enabled)
                            timer.Stop();
                        timer.Elapsed -= OnTimedEvent;
                        timer.Dispose();
                        timer = null;
                    }
                }
                disposing = true;
        }
    }
}
