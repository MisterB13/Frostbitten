using Decal.Adapter;
using Decal.Adapter.Wrappers;
using System;
using System.Drawing;
using static System.Reflection.MethodBase;
using static FrostbittenV4.Utilities.Log;

namespace FrostbittenV4.Services {
    public static class D3DService {
        public static D3DObj CreateVerticalArrow(int guid, float offset, Color color) {
            try {   //10354432
                var verticalArrow = CoreManager.Current.D3DService.MarkObjectWithShape(guid, D3DShape.VerticalArrow, color.ToArgb());
                verticalArrow.Scale(2);
                verticalArrow.PBounce = 1;
                verticalArrow.HBounce = 1;
                verticalArrow.Autoscale = false;
                verticalArrow.Visible = true;
                verticalArrow.PSpin = 1.2f;
                if (offset > 0.0f)  {
                    verticalArrow.Anchor(guid, 0.0f, 0.0f, 0.0f, offset);
                    //writeDebugText($"offset set to {offset}.");
                }
                return verticalArrow;
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}"); 
            }
            writeDebugText($"D3DObj is NULL");
            return null;
        }
        public static D3DObj CreatePointer(int guid, Color color) {
            try {
                var pointer = CoreManager.Current.D3DService.PointToObject(guid, color.ToArgb());
                pointer.Visible = true;
                pointer.Scale(1);
                pointer.Autoscale = false;
                return pointer;
            }
            catch (Exception ex) { 
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}"); 
            }
            writeDebugText($"D3DObj is NULL");
            return null;
        }
        public static D3DObj CreateRing(int guid) {
            try {
                var marker = CoreManager.Current.D3DService.MarkObjectWithShape(guid, D3DShape.Ring,
                        Color.DarkViolet.ToArgb());
                marker.Scale(1.3f);
                marker.Visible = true;
                marker.Anchor(guid, 0.0f, 0.0f, 0.0f, 0.0f);
                return marker;
            }
            catch (Exception ex) {
                recordExceptionToXml(ex);
                writeDebugText($"{GetCurrentMethod().Name}: ({ex.GetType().Name}) - {ex.Message}"); 
            }
            writeDebugText($"D3DObj is NULL");
            return null;
        }
    }
}
