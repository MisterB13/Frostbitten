using System.Collections.Generic;
using System.Drawing;
using System.Media;

namespace FrostbittenV4.Models {
    public class Plant {
        public Color Color { get; private set; }
        public float Height { get; private set; }
        public float Offset { get; private set; }
        public string Stream { get; private set; }
        public Plant(Color color, float height, float offset, string stream) {
            Color = color;
            Height = height;
            Offset = offset;
            Stream = stream;
        }

        private const string ARGENORY_PLANT = "Argenory Plant";
        private const string BERIMPHUR_PLANT = "Berimphur Plant";
        private const string COLBAN_PLANT = "Colban Plant";
        private const string HENNACIN_PLANT = "Hennacin Plant";
        private const string LAPYAN_PLANT = "Lapyan Plant";
        private const string MINALIM_PLANT = "Minalim Plant";
        private const string RELANIM_PLANT = "Relanim Plant";
        private const string VERDALIM_PLANT = "Verdalim Plant";
        private const string THANANIM_PLANT = "Thananim Plant";
        private const string SNOWFLOWER_PLANT = "Snowflower";
        private const string SUNFLOWER_PLANT = "Sunflower";

        /// <summary>
        /// Height is from the ground, dz is an offset from the default height of the object
        /// </summary>
        private const float COMMON_PLANT_HEIGHT = 2.7f; //Doesn't include Snowflower and Sunflower
        private const float EXOTIC_PLANT_HEIGHT = 5.2f; //Only Snowflower and Sunflower
        private const float COMMON_PLANT_OFFSET = 1.8f;
        private const float EXOTIC_PLANT_OFFSET = 2.8f;

        public static readonly List<string> plantNames = new List<string>
        { ARGENORY_PLANT, BERIMPHUR_PLANT, COLBAN_PLANT, HENNACIN_PLANT, LAPYAN_PLANT, MINALIM_PLANT, RELANIM_PLANT, VERDALIM_PLANT, THANANIM_PLANT, SNOWFLOWER_PLANT, SUNFLOWER_PLANT };

        public static readonly Dictionary<string, Plant> plantDB = new Dictionary<string, Plant> {
            { ARGENORY_PLANT,   new Plant(Color.White,             COMMON_PLANT_HEIGHT, COMMON_PLANT_OFFSET, "FrostbittenV4.Resources.Argenory_Plant.wav") },
            { BERIMPHUR_PLANT,  new Plant(Color.Yellow,            COMMON_PLANT_HEIGHT, COMMON_PLANT_OFFSET, "FrostbittenV4.Resources.Berimphur_Plant.wav") },
            { COLBAN_PLANT,     new Plant(Color.Blue,              COMMON_PLANT_HEIGHT, COMMON_PLANT_OFFSET, "FrostbittenV4.Resources.Colban_Plant.wav") },
            { HENNACIN_PLANT,   new Plant(Color.DarkRed,           COMMON_PLANT_HEIGHT, COMMON_PLANT_OFFSET, "FrostbittenV4.Resources.Hennacin_Plant.wav") },
            { LAPYAN_PLANT,     new Plant(Color.Aqua,              COMMON_PLANT_HEIGHT, COMMON_PLANT_OFFSET, "FrostbittenV4.Resources.Lapyan_Plant.wav") },
            { MINALIM_PLANT,    new Plant(Color.MediumSpringGreen, COMMON_PLANT_HEIGHT, COMMON_PLANT_OFFSET, "FrostbittenV4.Resources.Minalim_Plant.wav") },
            { RELANIM_PLANT,    new Plant(Color.MediumPurple,      COMMON_PLANT_HEIGHT, COMMON_PLANT_OFFSET, "FrostbittenV4.Resources.Relanim_Plant.wav") },
            { VERDALIM_PLANT,   new Plant(Color.Green,             COMMON_PLANT_HEIGHT, COMMON_PLANT_OFFSET, "FrostbittenV4.Resources.Verdalim_Plant.wav") },
            { THANANIM_PLANT,   new Plant(Color.Black,             COMMON_PLANT_HEIGHT, COMMON_PLANT_OFFSET, "FrostbittenV4.Resources.Thananim_Plant.wav") },
            { SNOWFLOWER_PLANT, new Plant(Color.DodgerBlue,        EXOTIC_PLANT_HEIGHT, EXOTIC_PLANT_OFFSET, "FrostbittenV4.Resources.Snowflower.wav") },     //Was DeepSkyBlue
            { SUNFLOWER_PLANT,  new Plant(Color.DarkOrange,        EXOTIC_PLANT_HEIGHT, EXOTIC_PLANT_OFFSET, "FrostbittenV4.Resources.Sunflower.wav") }       //Was Orange
        };
    }
}
