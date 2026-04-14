using System;
using static FrostbittenV4.StaticDetails;

namespace FrostbittenV4.Models {
    public class Death {
        public string Coordinates { get; private set; }
        public string Landblock  { get; private set; }
        public string Killer { get; private set; }
        public string Message { get; private set; }
        public DateTime Time { get; private set; }
        public Death(string coordinates, string landblock, string killer, string message, DateTime time)  {
            Coordinates = coordinates;
            Landblock = landblock;
            Killer = killer;
            Message = message;
            Time = time;
        }

        public override string ToString() {
            var location = Coordinates.Equals(DEFAULT_VALUE_UNKNOWN) ? Landblock : $"<Tell:IIDString:110011:{Coordinates}>{Coordinates}<\\Tell> - {Landblock}";
            return $"Last death at {location} by {Killer} @ {Time}";
        }

    }
}
