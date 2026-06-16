using System;
using System.Collections;
using System.Collections.Generic;
using HutongGames.PlayMaker.Actions;
using Modding;
using UnityEngine;

namespace KeepLifeblood
{
    public class KeepLifeblood : Mod
    {
        int lb = 0, lbcounter = 0;
        public KeepLifeblood() : base("KeepLifeblood") { }
        public override string GetVersion() => "1.0";
        public override void Initialize()
        {
            On.RestBench.OnTriggerEnter2D += RestBench_OnTriggerEnter2D;
            ModHooks.BlueHealthHook += ModHooks_BlueHealthHook;
        }

        private int ModHooks_BlueHealthHook()
        {
            int clb = 0, jlb = 0;
            bool Heart = PlayerData.instance.GetBool("equippedCharm_8");
            bool Core = PlayerData.instance.GetBool("equippedCharm_9");
            bool Joni = PlayerData.instance.GetBool("equippedCharm_27");

            if (Joni) return 0;

            //if (Joni) jlb = PlayerData.instance.GetInt("joniHealthBlue");

            if (lbcounter == 0)
            { //The if and following counter increase is to stop the code from executing multiple times
                lbcounter++;

                //Stops lifeblood from those charms from duplicating
                if (Heart)
                {
                    clb += 2;
                    lb -= 2;
                }
                if (Core)
                {
                    clb += 4;
                    lb -= 4;
                }

                //Only allows for the charms to refresh lifeblood if there is no more bonus lifeblood
                if (Heart && Core && lb + clb <= 6)
                {
                    lb = 0;
                    clb = 6;
                }
                else if (Heart && lb + clb <= 2)
                {
                    lb = 0;
                    clb = 2;
                }
                else if (Core && lb + clb <= 4)
                {
                    lb = 0;
                    clb = 4;
                }
            }
            int output = lb + clb - jlb;
            if (!PlayerData.instance.GetBool("atBench")) return clb;
            return output;
        }

        private void RestBench_OnTriggerEnter2D(On.RestBench.orig_OnTriggerEnter2D orig, RestBench self, Collider2D otherObject)
        { //Counts the lifeblood you have before entering the bench
            if (!PlayerData.instance.GetBool("atBench") && !PlayerData.instance.GetBool("equippedCharm_27"))
            {
                lb = PlayerData.instance.GetInt("healthBlue");
                lbcounter=0;
            }
            orig(self, otherObject);
        }

    }
}