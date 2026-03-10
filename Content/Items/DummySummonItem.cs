using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace DPSDummy.Content.Items
{
    public class DummySummonItem : ModItem
    {
        private int[] hpOptions = new int[] { 1000, 5000, 10000, 100000, 1000000, 10000000, 100000000 };
        private int selectedIndex = 0;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.consumable = false;
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = 1;
        }

        public override bool AltFunctionUse(Player player)
        {
            return true;
        }

        public override bool CanUseItem(Player player)
        {
            return true;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            string text = Language.GetTextValue(
                "Mods.DPSDummy.Items.DummySummonItem.Tooltip2",
                hpOptions[selectedIndex]
            );

            tooltips.Add(new TooltipLine(Mod, "CurrentHP", text));
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.DirtBlock, 10);
            recipe.Register();
        }

        public override bool? UseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                selectedIndex = (selectedIndex + 1) % hpOptions.Length;

                Main.NewText(Language.GetTextValue(
                    "Mods.DPSDummy.ChatMessages.SetHP",
                    hpOptions[selectedIndex]
                ));

                return true;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC n = Main.npc[i];
                if (n.active && n.type == ModContent.NPCType<NPCs.DPSDummyNPC>())
                {
                    var modnpc = n.ModNPC as NPCs.DPSDummyNPC;

                    if (modnpc != null && modnpc.owner == player.whoAmI)
                    {
                        n.active = false;

                        if (Main.netMode == NetmodeID.MultiplayerClient)
                            NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, i);

                        Main.NewText(Language.GetTextValue("Mods.DPSDummy.ChatMessages.DummyDespawn"));
                        return true;
                    }
                }
            }

            Vector2 pos = Main.MouseWorld;

            int idx = NPC.NewNPC(
                new EntitySource_ItemUse(player, Item),
                (int)pos.X,
                (int)pos.Y,
                ModContent.NPCType<NPCs.DPSDummyNPC>()
            );

            if (idx >= 0 && idx < Main.maxNPCs)
            {
                NPC spawned = Main.npc[idx];

                spawned.lifeMax = hpOptions[selectedIndex];
                spawned.life = spawned.lifeMax;

                var modnpc = spawned.ModNPC as NPCs.DPSDummyNPC;

                if (modnpc != null)
                {
                    modnpc.owner = player.whoAmI;
                    modnpc.ResetTracking();
                }

                spawned.netUpdate = true;

                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, idx);

                Main.NewText(Language.GetTextValue(
                    "Mods.DPSDummy.ChatMessages.DummySpawn",
                    spawned.lifeMax
                ));
            }

            return true;
        }
    }
}