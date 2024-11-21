using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Global.UseCases.GameState
{

    public static class GameState
    {
        public enum Common
        {
            MainMenu,
            Loading,
        }

        public enum Airport
        {
            Menu,
            Playing,
            Paused,
            GameOver,
        }

        public enum VampireSurvivor
        {
            Menu,
            Playing,
            Paused,
            GameOver,
        }
    }

}
