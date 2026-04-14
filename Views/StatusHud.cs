using System;
using System.Drawing;
using VirindiViewService.Controls;
using VirindiViewService;
using static FrostbittenV4.Utilities.Log;
using static System.Reflection.MethodBase;
using static FrostbittenV4.StaticDetails;
using static FrostbittenV4.Settings;

namespace FrostbittenV4.Views {
    public class StatusHud : IDisposable {
        public readonly HudView hudView;
        private readonly HudFixedLayout hudFixedLayout;
        private readonly HudStaticText deathTitle;
        private readonly HudStaticText componentTitle;
        private readonly HudStaticText soundTitle;
        private readonly HudStaticText debugTitle;

        public readonly HudStaticText deathStatus;
        public readonly HudStaticText componentStatus;
        public readonly HudStaticText soundStatus;
        public readonly HudStaticText debugStatus;
        public StatusHud() {
            try {
                if (hudView != null)
                    return;
                var height = 0;
                hudView = new HudView("StatusHud", 130, 72, new ACImage(4988), true);
                //hudView.Location = new Point(1280, 720);
                hudView.Visible = true;
                hudView.UserGhostable = true;
                hudView.UserResizeable = false;
                hudView.ClickThrough = true;
                hudView.UserMinimizable = false;
                hudView.UserAlphaChangeable = false;
                hudView.ShowIcon = true;
                hudView.Theme = HudViewDrawStyle.GetThemeByName("Minimalist Transparent");
                hudFixedLayout = new HudFixedLayout();
                hudView.Controls.HeadControl = hudFixedLayout;

                deathTitle = new HudStaticText();
                deathTitle.Text = "Death: ";
                deathTitle.TextColor = Color.White;
                hudFixedLayout.AddControl(deathTitle, new Rectangle(0, height, 60, 16));

                deathStatus = new HudStaticText();
                deathStatus.Text = logOnDeath == true ? VALUE_ENABLED : VALUE_DISABLED;
                deathStatus.TextColor = logOnDeath == true ? Color.LawnGreen : Color.Red;
                hudFixedLayout.AddControl(deathStatus, new Rectangle(84, height, 44, 16));
                height += 18;

                componentTitle = new HudStaticText();
                componentTitle.Text = "CompWatch: ";
                componentTitle.TextColor = Color.White;
                hudFixedLayout.AddControl(componentTitle, new Rectangle(0, height, 66, 16));

                componentStatus = new HudStaticText();
                componentStatus.Text = logOnLowComponents == true ? VALUE_ENABLED : VALUE_DISABLED;
                componentStatus.TextColor = logOnLowComponents == true ? Color.LawnGreen : Color.Red;
                hudFixedLayout.AddControl(componentStatus, new Rectangle(84, height, 44, 16));
                height += 18;

                soundTitle = new HudStaticText();
                soundTitle.Text = "Sound: ";
                soundTitle.TextColor = Color.White;
                hudFixedLayout.AddControl(soundTitle, new Rectangle(0, height, 66, 16));

                soundStatus = new HudStaticText();
                soundStatus.Text = enableSound == true ? VALUE_ENABLED : VALUE_DISABLED;
                soundStatus.TextColor = enableSound == true ? Color.LawnGreen : Color.Red;
                hudFixedLayout.AddControl(soundStatus, new Rectangle(84, height, 44, 16));
                height += 18;

                debugTitle = new HudStaticText();
                debugTitle.Text = "Debug: ";
                debugTitle.TextColor = Color.White;
                hudFixedLayout.AddControl(debugTitle, new Rectangle(0, height, 60, 16));

                debugStatus = new HudStaticText();
                debugStatus.Text = enableDebug == true ? VALUE_ENABLED : VALUE_DISABLED;
                debugStatus.TextColor = enableDebug == true ? Color.LawnGreen : Color.Red;
                hudFixedLayout.AddControl(debugStatus, new Rectangle(84, height, 44, 16));
                writeDebugText("HudView CREATED.");
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
            }
        }

        //public void renderView()
        //{
        //    try
        //    {
        //        if (hudView != null)
        //            return;
        //        var height = 0;
        //        hudView = new HudView("StatusHud", 130, 72, new ACImage(4988), true);
        //        //hudView.Location = new Point(1280, 720);
        //        hudView.Visible = true;
        //        hudView.UserGhostable = true;
        //        hudView.UserResizeable = false;
        //        hudView.ClickThrough = true;
        //        hudView.UserMinimizable = false;
        //        hudView.UserAlphaChangeable = false;
        //        hudView.ShowIcon = false;
        //        hudView.Theme = HudViewDrawStyle.GetThemeByName("Minimalist Transparent");
        //        hudFixedLayout = new HudFixedLayout();
        //        hudView.Controls.HeadControl = hudFixedLayout;

        //        deathTitle = new HudStaticText();
        //        deathTitle.Text = "Death: ";
        //        deathTitle.TextColor = Color.White;
        //        hudFixedLayout.AddControl(deathTitle, new Rectangle(0, height, 60, 16));

        //        deathStatus = new HudStaticText();
        //        deathStatus.Text = logOnDeath == true ? VALUE_ENABLED : VALUE_DISABLED;
        //        deathStatus.TextColor = logOnDeath == true ? Color.LawnGreen : Color.Red;
        //        hudFixedLayout.AddControl(deathStatus, new Rectangle(84, height, 44, 16));
        //        height += 18;

        //        componentTitle = new HudStaticText();
        //        componentTitle.Text = "CompWatch: ";
        //        componentTitle.TextColor = Color.White;
        //        hudFixedLayout.AddControl(componentTitle, new Rectangle(0, height, 66, 16));

        //        componentStatus = new HudStaticText();
        //        componentStatus.Text = logOnLowComponents == true ? VALUE_ENABLED : VALUE_DISABLED;
        //        componentStatus.TextColor = logOnLowComponents == true ? Color.LawnGreen : Color.Red;
        //        hudFixedLayout.AddControl(componentStatus, new Rectangle(84, height, 44, 16));
        //        height += 18;

        //        soundTitle = new HudStaticText();
        //        soundTitle.Text = "Sound: ";
        //        soundTitle.TextColor = Color.White;
        //        hudFixedLayout.AddControl(soundTitle, new Rectangle(0, height, 66, 16));

        //        soundStatus = new HudStaticText();
        //        soundStatus.Text = enableSound == true ? VALUE_ENABLED : VALUE_DISABLED;
        //        soundStatus.TextColor = enableSound == true ? Color.LawnGreen : Color.Red;
        //        hudFixedLayout.AddControl(soundStatus, new Rectangle(84, height, 44, 16));
        //        height += 18;

        //        debugTitle = new HudStaticText();
        //        debugTitle.Text = "Debug: ";
        //        debugTitle.TextColor = Color.White;
        //        hudFixedLayout.AddControl(debugTitle, new Rectangle(0, height, 60, 16));

        //        debugStatus = new HudStaticText();
        //        debugStatus.Text = enableDebug == true ? VALUE_ENABLED : VALUE_DISABLED;
        //        debugStatus.TextColor = enableDebug == true ? Color.LawnGreen : Color.Red;
        //        hudFixedLayout.AddControl(debugStatus, new Rectangle(84, height, 44, 16));
        //        writeDebugText("HudView CREATED.");
        //    }
        //    catch (Exception ex) {
        //        recordExceptionToXml(ex);
        //        writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
        //    }     
        //}

        //public bool setVisibility()
        //{
        //    try
        //    {
        //        if (hudView.Visible)
        //        {
        //            hudView.Visible = false;
        //            return false;
        //        }
        //        else
        //        {
        //            hudView.Visible = true;
        //            return true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        recordExceptionToXml(ex);
        //        writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}");
        //        return false;
        //    }
        //}

        public bool setHudStatusValue(bool settingValue, string statusName) {
            switch (statusName) {
                case nameof(deathStatus):
                    if (!settingValue) {
                        deathStatus.Text = VALUE_ENABLED;
                        deathStatus.TextColor = Color.LawnGreen;
                        return true;
                    }
                    else {
                        deathStatus.Text = VALUE_DISABLED;
                        deathStatus.TextColor = Color.Red;
                        return false;
                    }
                case nameof(componentStatus):
                    if (!settingValue) {
                        componentStatus.Text = VALUE_ENABLED;
                        componentStatus.TextColor = Color.LawnGreen;
                        return true;
                    }
                    else {
                        componentStatus.Text = VALUE_DISABLED;
                        componentStatus.TextColor = Color.Red;
                        return false;
                    }
                case nameof(soundStatus):
                    if (!settingValue) {
                        writeDebugText($"settingValue - {settingValue}");
                        soundStatus.Text = VALUE_ENABLED;
                        soundStatus.TextColor = Color.LawnGreen;
                        writeDebugText("returning true");
                        return true;
                    }
                    else {
                        writeDebugText($"settingValue - {settingValue}");
                        soundStatus.Text = VALUE_DISABLED;
                        soundStatus.TextColor = Color.Red;
                        writeDebugText("returning false");
                        return false;
                    }
                case nameof(debugStatus):
                    if (!settingValue) {
                        debugStatus.Text = VALUE_ENABLED;
                        debugStatus.TextColor = Color.LawnGreen;
                        return true;
                    }
                    else {
                        debugStatus.Text = VALUE_DISABLED;
                        debugStatus.TextColor = Color.Red;
                        return false;
                    }
                default:
                    writeDebugText($"ERROR - {statusName} NOT FOUND.");
                    return false;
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
                     hudView?.Dispose();                    
                }
                disposing = true;
            }
        }
    }
}
