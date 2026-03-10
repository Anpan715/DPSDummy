using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;

namespace DPSDummy.NPCs
{
    public class DPSDummyNPC : ModNPC
    {
        public override string Texture => $"{Mod.Name}/Content/NPCs/DPSDummyNPC";

        public int owner = -1;
        private int totalDamageTaken = 0;
        private ulong firstHitTick = 0;

        public override void SetDefaults()
        {
            NPC.width = 34;
            NPC.height = 44;
            NPC.damage = 0;
            NPC.lifeMax = 1000;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.friendly = false;
            NPC.dontTakeDamage = false;
            NPC.noTileCollide = true;
        }

        public override void AI()
        {
            NPC.velocity = Vector2.Zero;
            NPC.rotation = 0f;
        }

        public void ResetTracking()
        {
            totalDamageTaken = 0;
            firstHitTick = 0;
        }

        private void TrackDamage(int damage)
        {
            if (damage <= 0) return;

            totalDamageTaken += damage;

            if (firstHitTick == 0)
            {
                firstHitTick = Main.GameUpdateCount;
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            TrackDamage(hit.Damage);
        }

        public override void OnKill()
        {
            double timeSeconds = 0;

            if (firstHitTick != 0)
                timeSeconds = (Main.GameUpdateCount - firstHitTick) / 60.0;

            double dps = timeSeconds > 0 ? totalDamageTaken / timeSeconds : totalDamageTaken;

            string message = Language.GetTextValue(
                "Mods.DPSDummy.ChatMessages.DPSResult",
                totalDamageTaken,
                timeSeconds.ToString("F2"),
                dps.ToString("F2")
            );

            Main.NewText(message);
        }
    }
}