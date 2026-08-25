using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.BellsAndWhistles;
using StardewValley.Extensions;
using StardewValley.GameData;
using StardewValley.Locations;
using StardewValley.Menus;
using StardewValley.TerrainFeatures;
using xTile.Dimensions;

namespace IslandExpansion
{
    internal sealed class ModEntry : Mod
    {
        public static ModEntry? Instance;
        public List<SuspensionBridge> suspensionBridges = [];
        public List<string> suspensionBrigdeLocations = ["ResoNight.IslandExpansion_islandNorthWest", "ResoNight.IslandExpansion_Farming_Island"];
        public bool MoveBirdieToMSIsland = true;

        public override void Entry(IModHelper helper)
        {
            Instance = this;
            helper.Events.World.ObjectListChanged += World_ObjectListChanged;
            helper.Events.Player.Warped += Player_Warped;
            helper.Events.GameLoop.SaveLoaded += GameLoop_SaveLoaded;
            helper.Events.World.TerrainFeatureListChanged += World_TerrainFeatureListChanged;
            GameLocation.RegisterTileAction("ResoNight.IslandExpansion_RepairPirateShip", HandleShipRepair);
            GameLocation.RegisterTileAction("ResoNight.IslandExpansion_WalnutRoomDoor", HandleQiWalnutRoomDoor);
            GameLocation.RegisterTileAction("ResoNight.IslandExpansion_QuestionmarkEmote", HandleQuestionmarkEmote);
            GameLocation.RegisterTileAction("ResoNight.IslandExpansion_TotemRecipePickup", HandleTotemRecipePickup);
            GameLocation.RegisterTileAction("ResoNight.IslandExpansion_F_Island_FarmObelisk", HandleFarmObeliskWarp);
            GameLocation.RegisterTileAction("ResoNight.IslandExpansion_ThrowWalnutsIntoFountain", ThrowWalnutsIntoFountain);
            GameLocation.RegisterTileAction("ResoNight.IslandExpansion_BananaShrine", GorillaAnimations.HandleBananaShrine);

            var config = Helper.Data.ReadJsonFile<Dictionary<string, string>>("config.json");
            if (config == null) { Monitor.Log("config.json file is missing", LogLevel.Warn); }
            else
            {
                if (config.TryGetValue("MoveBirdieToMoonscytheIsland", out var moveBirdie))
                {
                    if (moveBirdie.Equals("true", StringComparison.OrdinalIgnoreCase))
                    {
                        MoveBirdieToMSIsland = true;
                    }
                    else if (moveBirdie.Equals("false", StringComparison.OrdinalIgnoreCase))
                    {
                        MoveBirdieToMSIsland = false;
                    }
                    else
                    {
                        Monitor.Log($"The value in your config file under 'MoveBirdieToMoonscytheIsland' is '{moveBirdie}', but it must be either true or false!", LogLevel.Error);
                    }
                }
                else
                {
                    Monitor.Log("The config file in the Mods/IslandExpansion/IslandExpansion folder does not contain the key 'MoveBirdieToMoonscytheIsland'. Please put it back in", LogLevel.Warn);
                }
            }


            if (MoveBirdieToMSIsland)
            {
                new Harmony(ModManifest.UniqueID).Patch(
                    original: AccessTools.Method(
                        typeof(IslandSecret),
                        "checkAction"
                    ),
                    prefix: new HarmonyMethod(
                        typeof(HarmonyPatches),
                        nameof(HarmonyPatches.IslandSecretCheckAction_Prefix)
                    )
                );

                new Harmony(ModManifest.UniqueID).Patch(
                    original: AccessTools.Method(
                        typeof(GameLocation),
                        "isActionableTile"
                    ),
                    postfix: new HarmonyMethod(
                        typeof(HarmonyPatches),
                        nameof(HarmonyPatches.GameLocationIsActionableTile_Postfix)
                    )
                );

                new Harmony(ModManifest.UniqueID).Patch(
                    original: AccessTools.Method(
                        typeof(IslandWest),
                        "resetLocalState"
                    ),
                    postfix: new HarmonyMethod(
                        typeof(HarmonyPatches),
                        nameof(HarmonyPatches.IslandWestResetLocalStateHarmony_Postfix)
                    )
                );
            }

            new Harmony(ModManifest.UniqueID).Patch(
                original: AccessTools.Method(
                    typeof(StardewValley.Object),
                    "performUseAction"
                ),
                postfix: new HarmonyMethod(
                    typeof(TotemHarmonyPatches),
                    nameof(TotemHarmonyPatches.performUseAction_Postfix)
                )
            );

            new Harmony(ModManifest.UniqueID).Patch(
                original: AccessTools.Method(
                    typeof(IslandSecret),
                    "resetLocalState"
                ),
                postfix: new HarmonyMethod(
                    typeof(HarmonyPatches),
                    nameof(HarmonyPatches.IslandSecretResetLocalStateHarmony_Postfix)
                )
            );

            new Harmony(ModManifest.UniqueID).Patch(
                original: AccessTools.Method(
                    typeof(IslandEast),
                    "resetLocalState"
                ),
                postfix: new HarmonyMethod(
                    typeof(HarmonyPatches),
                    nameof(HarmonyPatches.IslandEastResetLocalStateHarmony_Postfix)
                )
            );

            new Harmony(ModManifest.UniqueID).Patch(
                original: AccessTools.Method(
                    typeof(GameLocation),
                    "resetLocalState"
                ),
                postfix: new HarmonyMethod(
                    typeof(HarmonyPatches),
                    nameof(HarmonyPatches.GameLocationResetLocalStateHarmony_Postfix)
                )
            );

            new Harmony(ModManifest.UniqueID).Patch(
                original: AccessTools.Method(
                    typeof(GameLocation),
                    "UpdateWhenCurrentLocation"
                ),
                postfix: new HarmonyMethod(
                    typeof(HarmonyPatches),
                    nameof(HarmonyPatches.GameLocationUpdateWhenCurrentLocationHarmony_Postfix)
                )
            );

            new Harmony(ModManifest.UniqueID).Patch(
                original: AccessTools.Method(
                    typeof(GameLocation),
                    "draw"
                ),
                postfix: new HarmonyMethod(
                    typeof(HarmonyPatches),
                    nameof(HarmonyPatches.GameLocationDrawHarmony_Postfix)
                )
            );

            new Harmony(ModManifest.UniqueID).Patch(
                original: AccessTools.Method(
                    typeof(GameLocation),
                    "DayUpdate"
                ),
                postfix: new HarmonyMethod(
                    typeof(HarmonyPatches),
                    nameof(HarmonyPatches.GameLocationDayUpdateHarmony_Postfix)
                )
            );

            new Harmony(ModManifest.UniqueID).Patch(
                original: AccessTools.Method(
                    typeof(IslandSecret),
                    "checkForBuriedItem"
                ),
                prefix: new HarmonyMethod(
                    typeof(HarmonyPatches),
                    nameof(HarmonyPatches.BlockIslandSecretFunction)
                )
            );

            new Harmony(ModManifest.UniqueID).Patch(
                original: AccessTools.Method(
                    typeof(IslandSecret),
                    "SetBuriedNutLocations"
                ),
                prefix: new HarmonyMethod(
                    typeof(HarmonyPatches),
                    nameof(HarmonyPatches.BlockIslandSecretFunction)
                )
            );
        }

        private bool HandleFarmObeliskWarp(GameLocation location, string[] args, Farmer who, Point point)
        {
            Game1.getLocationFromName("IslandWest").performAction(["FarmObelisk"], who, default);
            return true;
        }

        private bool ThrowWalnutsIntoFountain(GameLocation location, string[] args, Farmer who, Point point)
        {
            if (Game1.MasterPlayer.mailReceived.Contains("ResoNight.IslandExpansion_GotFountainWalnuts") || !GameStateQuery.CheckConditions("ichortower.SecretNoteFramework_PLAYER_HAS_MOD_NOTE Any ResoNight.IslandExpansion_SecretNote_F_Island_Fountain"))
            {
                return false;
            }
            location.createQuestionDialogue("Throw a Golden Walnut into the Fountain?",
                [
                new Response("Yes", "Yes"),
                new Response("No", "Be egoistic")
                ], ThrowWalnutIntoFountainAnimation);
            return true;
        }

        private void ThrowWalnutIntoFountainAnimation(Farmer who, string answer)
        {
            if (answer == "Yes")
            {
                if (Game1.MasterPlayer.mailReceived.Contains("ResoNight.IslandExpansion_GotFountainWalnuts"))
                {
                    Game1.drawObjectDialogue("Someone else has thrown a Walnut into the Fountain already!");
                    return;
                }
                if (Game1.netWorldState.Value.GoldenWalnuts < 1)
                {
                    Game1.drawObjectDialogue("Look in the mirror... the guy in the reflection of the water... Not even a single Walnut to donate. Wow.");
                    return;
                }

                var location = who.currentLocation;
                Game1.MasterPlayer.mailReceived.Add("ResoNight.IslandExpansion_GotFountainWalnuts");
                Game1.netWorldState.Value.GoldenWalnuts -= 1;
                who.faceDirection(0);
                who.animateOnce(62);
                TemporaryAnimatedSprite sprite = new(0, 9999f, 1, 999, Game1.player.Position + new Vector2(0f, -96f), false, false)
                {
                    id = 696969,
                    motion = new Vector2(0f, -15f),
                    initialPosition = Game1.player.Position + new Vector2(0f, -96f),
                    acceleration = new Vector2(0f, 0.5f),
                    drawAboveAlwaysFront = true,
                    reachedStopCoordinate = _ => ThrowWalnutIntoFountainSplash(location)

                };
                Game1.delayedActions.Add(new DelayedAction(250, () => sprite.yStopCoordinate = 103 * 64 - 32));
                sprite.CopyAppearanceFromItemId("73");
                location.temporarySprites.Add(sprite);
            }
        }

        private void ThrowWalnutIntoFountainSplash(GameLocation location)
        {
            TemporaryAnimatedSprite sprite = location.getTemporarySpriteByID(696969);
            location.temporarySprites.Remove(sprite);
            location.playSound("dropItemInWater");
            sprite = new TemporaryAnimatedSprite(0, sprite.Position, Color.Cyan)
            {
                alpha = 0.5f
            };
            location.temporarySprites.Add(sprite);
            Color color = Color.White;
            if (Game1.currentSeason == "winter") { color = Color.Cyan; }
            Game1.delayedActions.Add(new DelayedAction(1000, () => { TemporaryAnimatedSprite spark = new(10, new Vector2(24f, 102f) * 64f, color); location.temporarySprites.Add(spark); location.playSound("yoba"); }));
            Game1.delayedActions.Add(new DelayedAction(1800, () => { TemporaryAnimatedSprite spark = new(10, new Vector2(26f, 101f) * 64f, color); location.temporarySprites.Add(spark); location.playSound("yoba"); }));
            Game1.delayedActions.Add(new DelayedAction(2600, () => { TemporaryAnimatedSprite spark = new(10, new Vector2(25f, 99f) * 64f, color); location.temporarySprites.Add(spark); location.playSound("yoba"); }));

            DelayedAction.functionAfterDelay(() => dropFountainWalnuts(location), 4300);
        }

        private void dropFountainWalnuts(GameLocation location)
        {
            List<Vector2> spawnTiles = [
                new Vector2(24f, 101f) * 64f,
                new Vector2(26f, 101f) * 64f,
                new Vector2(24f, 102f) * 64f,
                new Vector2(25f, 102f) * 64f,
                new Vector2(26f, 102f) * 64f
                ];
            for (int i = 0; i < 5; i++)
            {
                TemporaryAnimatedSprite sprite = new(0, spawnTiles[i], Color.Aquamarine)
                {
                    alpha = 0.5f
                };
                location.temporarySprites.Add(sprite);
                location.playSound("dropItemInWater");
                if (!Game1.player.team.collectedNutTracker.Contains("ResoNight.IslandExpansion_F_Island_FountainWalnuts_5"))
                {
                    Game1.createItemDebris(ItemRegistry.Create("(O)73"), spawnTiles[i], 0);
                    Game1.player.team.collectedNutTracker.Add($"ResoNight.IslandExpansion_F_Island_FountainWalnuts_{i + 1}");
                }
                else
                {
                    Game1.createItemDebris(ItemRegistry.Create("(O)166"), spawnTiles[i], 0, null, 6688);
                }
            }
        }
        private void GameLoop_SaveLoaded(object? sender, SaveLoadedEventArgs e)
        {
            Game1.MasterPlayer.mailReceived.OnValueAdded += MailReceived_OnValueAdded;
            Game1.getLocationFromName("IslandWest").largeTerrainFeatures.RemoveWhere(b => b.Tile == new Vector2(71, 4));
            if (Game1.player.mailReceived.Contains("ResoNight.IslandExpansion_Received_WarpTotemRecipe"))
            {
                Game1.getLocationFromName("ResoNight.IslandExpansion_islandNorthWest").removeMapTile(84, 14, "Buildings");
            }

            if (MoveBirdieToMSIsland)
            {
                Game1.MasterPlayer.mailReceived.Add("ResoNight.IslandExpansion_BirdieIsAtMoonscytheIsland");
            }
            else
            {
                Game1.MasterPlayer.mailReceived.Remove("ResoNight.IslandExpansion_BirdieIsAtMoonscytheIsland");
            }

            Game1.delayedActions.Add(new DelayedAction(1000, () =>
            {
                NPC Birdie = Game1.getCharacterFromName("Birdie");
                Birdie.currentLocation.characters.Remove(Birdie);
                Game1.AddCharacterIfNecessary("Birdie");
            }));

            Game1.getLocationFromName("ResoNight.IslandExpansion_Moonscythe_Island").addOneTimeGiftBox(ItemRegistry.Create("(O)688", 3), 75, 42, 4);
            Game1.getLocationFromName("ResoNight.IslandExpansion_Farming_Island").addOneTimeGiftBox(ItemRegistry.Create("(O)688", 3), 90, 129, 4);
        }

        private void World_TerrainFeatureListChanged(object? sender, TerrainFeatureListChangedEventArgs e)
        {
            if (Game1.MasterPlayer.mailReceived.Contains("ResoNight.IslandExpansion_found_BuriedTreasure")) { return; }
            if (!e.Added.Any()) { return; }
            if (e.Location.Name != "ResoNight.IslandExpansion_islandNorthWest") { return; }
            foreach (var action in e.Added)
            {
                var tile = action.Key;
                if (action.Value is HoeDirt)
                {
                    if (tile.X == 42 && tile.Y == 19)
                    {
                        Game1.createItemDebris(ItemRegistry.Create("(O)166"), new Vector2(42f, 19f) * 64f, 0, e.Location);
                        Game1.MasterPlayer.mailReceived.Add("ResoNight.IslandExpansion_found_BuriedTreasure");
                    }
                }
            }
        }

        private void MailReceived_OnValueAdded(string value)
        {
            if (value == "ResoNight.IslandExpansion_Island_NW_Bridge_Repaired")
            {
                suspensionBridges.Add(new SuspensionBridge(98, 96));
            }
            else if (value == "ResoNight.IslandExpansion_F_Island_Removed_Boulder")
            {
                if (Game1.player.currentLocation.Name == "ResoNight.IslandExpansion_Farming_Island")
                {
                    Game1.delayedActions.Add(new DelayedAction(1500, () => Game1.drawObjectDialogue("A Boulder in the distance has been destroyed.")));
                }
            }
        }

        private void Player_Warped(object? sender, WarpedEventArgs e)
        {
            if (e.NewLocation.Name == "ResoNight.IslandExpansion_Farming_Island" && !Game1.MasterPlayer.mailReceived.Contains("ResoNight.IslandExpansion_Visited_Farming_Island"))
            {
                Game1.player.team.RequestSetMail(StardewValley.Network.NetEvents.PlayerActionTarget.All, "ResoNight.IslandExpansion_Visited_Farming_Island", StardewValley.Network.NetEvents.MailType.Received, true);
            }
            else if (e.NewLocation.Name == "ResoNight.IslandExpansion_Volcano" && !Game1.MasterPlayer.mailReceived.Contains("ResoNight.IslandExpansion_Visited_Volcano"))
            {
                Game1.player.team.RequestSetMail(StardewValley.Network.NetEvents.PlayerActionTarget.All, "ResoNight.IslandExpansion_Visited_Volcano", StardewValley.Network.NetEvents.MailType.Received, true);
            }
        }



        private bool HandleShipRepair(GameLocation location, string[] args, Farmer player, Point point)
        {
            if (player.ActiveItem.ItemId == "388" && player.ActiveItem.Stack == 999 && player.hasQuest("ResoNight.IslandExpansion_BrokenPirateShip"))
            {
                player.removeFirstOfThisItemFromInventory("388", 999);
                player.completeQuest("ResoNight.IslandExpansion_BrokenPirateShip");
                Game1.PlayEvent("ResoNight.IslandExpansion_ShipRepairing", false, false);
            }
            else
            {
                Game1.activeClickableMenu = new DialogueBox("If you want to Repair the Ship, you need 999 Wood!");
                if (!player.hasQuest("ResoNight.IslandExpansion_BrokenPirateShip"))
                {
                    player.addQuest("ResoNight.IslandExpansion_BrokenPirateShip");
                }
                else { }
            }
            ;
            return true;
        }


        private bool HandleQiWalnutRoomDoor(GameLocation location, string[] args, Farmer player, Point point)
        {
            if (!IslandWest.IsQiWalnutRoomDoorUnlocked(out var actualFoundWalnutsCount))
            {
                Game1.drawObjectDialogue(Game1.content.LoadString("Strings\\Locations:qiNutDoor", actualFoundWalnutsCount));
            }
            else
            {
                Game1.playSound("doorClose");
                Game1.warpFarmer("QiNutRoom", 7, 8, 0);
            }
            return true;
        }


        private bool HandleQuestionmarkEmote(GameLocation location, string[] args, Farmer who, Point point)
        {
            who.doEmote(8);
            return true;
        }

        private bool HandleTotemRecipePickup(GameLocation location, string[] args, Farmer who, Point point)
        {
            who.completelyStopAnimatingOrDoingAction();
            Game1.MusicDuckTimer = 2000f;
            DelayedAction.playSoundAfterDelay("getNewSpecialItem", 750);
            who.faceDirection(2);
            who.freezePause = 4000;

            who.FarmerSprite.animateOnce(
            [
                new FarmerSprite.AnimationFrame(57, 0),
                new FarmerSprite.AnimationFrame(57, 2500, secondaryArm: false, flip: false, delegate(Farmer who)
                {
                    Game1.currentLocation.temporarySprites.Add(new TemporaryAnimatedSprite("Mods\\ResoNight.IslandExpansion\\TotemRecipe_Blueprint", new Microsoft.Xna.Framework.Rectangle(0, 0, 25, 18), 2500f, 1, 0, who.Position + new Vector2(-20f, -152f), flicker: false, flipped: false)
                    {
                       motion = new Vector2(0f, -0.1f),
                       scale = 4f,
                       layerDepth = 1f
                    });
                }),
                new FarmerSprite.AnimationFrame((short)who.FarmerSprite.CurrentFrame, 500, secondaryArm: false, flip: false, delegate(Farmer who)
                {
                    Game1.drawObjectDialogue(["Found the Recipe for a warp totem"]);
                    who.completelyStopAnimatingOrDoingAction();
                }, behaviorAtEndOfFrame: true)
            ]);
            who.canMove = false;
            who.mailReceived.Add("ResoNight.IslandExpansion_Received_WarpTotemRecipe");
            who.craftingRecipes.Add("ResoNight.IslandExpansion_MoonscytheIslandTotem", 0);
            Game1.getLocationFromName("ResoNight.IslandExpansion_islandNorthWest").removeMapTile(84, 14, "Buildings");
            who.addQuest("ResoNight.IslandExpansion_CraftTotemQuest");
            return true;
        }

        private void World_ObjectListChanged(object? sender, ObjectListChangedEventArgs e)
        {
            foreach (var removedObj in e.Removed)
            {
                if (removedObj.Value.ItemId.ToString() == "ResoNight.IslandExpansion_ExpStoneNode")
                {
                    Game1.createItemDebris(ItemRegistry.Create("ResoNight.IslandExpansion_ExpStone"), new Vector2(removedObj.Key.X * 64f, removedObj.Key.Y * 64f), Game1.random.Next(4));
                }
            }
        }
    }




    internal static class TotemHarmonyPatches
    {
        private static void totemWarp(Farmer who)
        {
            who.playNearbySoundAll("wand");
            Game1.displayFarmer = false;
            Game1.player.temporarilyInvincible = true;
            Game1.player.temporaryInvincibilityTimer = -2000;
            Game1.player.freezePause = 1000;
            Game1.flashAlpha = 1f;
            DelayedAction.fadeAfterDelay(totemWarpForReal, 1000);
            Microsoft.Xna.Framework.Rectangle rectangle = who.GetBoundingBox();
            new Microsoft.Xna.Framework.Rectangle(rectangle.X, rectangle.Y, 64, 64).Inflate(192, 192);
            Point tilePoint = who.TilePoint;
        }

        private static void totemWarpForReal()
        {
            Game1.warpFarmer("ResoNight.IslandExpansion_Moonscythe_Island", 80, 60, false);
            Game1.fadeToBlackAlpha = 0.99f;
            Game1.screenGlow = false;
            Game1.player.temporarilyInvincible = false;
            Game1.player.temporaryInvincibilityTimer = 0;
            Game1.displayFarmer = true;
        }


        public static void performUseAction_Postfix()
        {

            var location = Game1.currentLocation;
            var HeldItem = Game1.player.ActiveItem.ItemId;
            var who = Game1.player;
            if (HeldItem == "ResoNight.IslandExpansion_MoonscytheIslandTotem")
            {
                Game1.player.jitterStrength = 1f;
                var glowColor = Color.DeepPink;
                location.playSound("warrior");
                Game1.player.faceDirection(2);
                Game1.player.CanMove = false;
                Game1.player.temporarilyInvincible = true;
                Game1.player.temporaryInvincibilityTimer = -4000;
                Game1.changeMusicTrack("silence");
                Game1.player.FarmerSprite.animateOnce(new FarmerSprite.AnimationFrame[2]
                {
                        new FarmerSprite.AnimationFrame(57, 2000, secondaryArm: false, flip: false),
                        new FarmerSprite.AnimationFrame((short)Game1.player.FarmerSprite.CurrentFrame, 0, secondaryArm: false, flip: false, totemWarp, behaviorAtEndOfFrame: true)
                });
                TemporaryAnimatedSprite temporaryAnimatedSprite = new TemporaryAnimatedSprite(0, 9999f, 1, 999, Game1.player.Position + new Vector2(0f, -96f), flicker: false, flipped: false, verticalFlipped: false, 0f)
                {
                    motion = new Vector2(0f, -1f),
                    scaleChange = 0.01f,
                    alpha = 1f,
                    alphaFade = 0.0075f,
                    shakeIntensity = 1f,
                    initialPosition = Game1.player.Position + new Vector2(0f, -96f),
                    xPeriodic = true,
                    xPeriodicLoopTime = 1000f,
                    xPeriodicRange = 4f,
                    layerDepth = 1f
                };
                temporaryAnimatedSprite.CopyAppearanceFromItemId(HeldItem);
                location.temporarySprites.Add(temporaryAnimatedSprite);
                temporaryAnimatedSprite = new TemporaryAnimatedSprite(0, 9999f, 1, 999, Game1.player.Position + new Vector2(-64f, -96f), flicker: false, flipped: false, verticalFlipped: false, 0f)
                {
                    motion = new Vector2(0f, -0.5f),
                    scaleChange = 0.005f,
                    scale = 0.5f,
                    alpha = 1f,
                    alphaFade = 0.0075f,
                    shakeIntensity = 1f,
                    delayBeforeAnimationStart = 10,
                    initialPosition = Game1.player.Position + new Vector2(-64f, -96f),
                    xPeriodic = true,
                    xPeriodicLoopTime = 1000f,
                    xPeriodicRange = 4f,
                    layerDepth = 0.9999f
                };
                temporaryAnimatedSprite.CopyAppearanceFromItemId(HeldItem);
                location.temporarySprites.Add(temporaryAnimatedSprite);
                temporaryAnimatedSprite = new TemporaryAnimatedSprite(0, 9999f, 1, 999, Game1.player.Position + new Vector2(64f, -96f), flicker: false, flipped: false, verticalFlipped: false, 0f)
                {
                    motion = new Vector2(0f, -0.5f),
                    scaleChange = 0.005f,
                    scale = 0.5f,
                    alpha = 1f,
                    alphaFade = 0.0075f,
                    delayBeforeAnimationStart = 20,
                    shakeIntensity = 1f,
                    initialPosition = Game1.player.Position + new Vector2(64f, -96f),
                    xPeriodic = true,
                    xPeriodicLoopTime = 1000f,
                    xPeriodicRange = 4f,
                    layerDepth = 0.9988f
                };
                temporaryAnimatedSprite.CopyAppearanceFromItemId(HeldItem);
                location.temporarySprites.Add(temporaryAnimatedSprite);
                Game1.screenGlowOnce(glowColor, hold: false);
                Utility.addSprinklesToLocation(location, Game1.player.TilePoint.X, Game1.player.TilePoint.Y, 16, 16, 1300, 20, Color.White, null, motionTowardCenter: true);
                Game1.delayedActions.Add(new DelayedAction(1, Game1.player.reduceActiveItemByOne));
            }
        }
    }

    public class GorillaAnimations
    {
        public static bool HandleBananaShrine(GameLocation location, string[] args, Farmer who, Point point)
        {
            IslandEast islandEast = (IslandEast)Game1.getLocationFromName("IslandEast");
            if (who.CurrentItem?.QualifiedItemId == "(O)91" && location.getTemporarySpriteByID(777) == null && !islandEast.bananaShrineComplete.Value)
            {
                location.temporarySprites.Add(new TemporaryAnimatedSprite("Maps\\springobjects", new Microsoft.Xna.Framework.Rectangle(304, 48, 16, 16), new Vector2(61f, 34f) * 64f, flipped: false, 0f, Color.White)
                {
                    id = 88976,
                    scale = 4f,
                    layerDepth = (36.2f) * 64f / 10000f,
                    dontClearOnAreaEntry = true
                });
                location.temporarySprites.Add(new TemporaryAnimatedSprite("TileSheets\\critters", new Microsoft.Xna.Framework.Rectangle(32, 352, 32, 32), 400f, 2, 999, new Vector2(60.5f, 27f) * 64f, flicker: false, flipped: false, 0.228f, 0f, Color.White, 4f, 0f, 0f, 0f)
                {
                    id = 777,
                    yStopCoordinate = 2083,
                    motion = new Vector2(0f, 2f),
                    reachedStopCoordinate = gorillaReachedShrine,
                    delayBeforeAnimationStart = 1000,
                    dontClearOnAreaEntry = true
                });
                if (Game1.currentLocation == location)
                {
                    location.playSound("coin");
                    DelayedAction.playSoundAfterDelay("fireball", 800);
                }
                AddGorillaShrineTorches(800);
                DelayedAction.playSoundAfterDelay("grassyStep", 1400);
                DelayedAction.playSoundAfterDelay("grassyStep", 1800);
                DelayedAction.playSoundAfterDelay("grassyStep", 2200);
                DelayedAction.playSoundAfterDelay("grassyStep", 2600);
                DelayedAction.playSoundAfterDelay("grassyStep", 3000);
                islandEast.bananaShrineComplete.Value = true;
                who.reduceActiveItemByOne();
                Game1.changeMusicTrack("none", track_interruptable: false, (MusicContext)0);
                DelayedAction.playSoundAfterDelay("gorilla_intro", 2000);
                return false;
            }
            if (location.getTemporarySpriteByID(777) == null && !islandEast.bananaShrineComplete.Value)
            {
                who.doEmote(8);
            }
            return true;
        }
        private static void gorillaReachedShrine(int extra)
        {
            IslandSecret islandSecret = (IslandSecret)Game1.getLocationFromName("ResoNight.IslandExpansion_Moonscythe_Island");
            TemporaryAnimatedSprite temporarySpriteByID = islandSecret.getTemporarySpriteByID(777);
            temporarySpriteByID.sourceRect = new Microsoft.Xna.Framework.Rectangle(0, 352, 32, 32);
            temporarySpriteByID.sourceRectStartingPos = Utility.PointToVector2(temporarySpriteByID.sourceRect.Location);
            temporarySpriteByID.currentNumberOfLoops = 0;
            temporarySpriteByID.totalNumberOfLoops = 1;
            temporarySpriteByID.interval = 1000f;
            temporarySpriteByID.timer = 0f;
            temporarySpriteByID.motion = Vector2.Zero;
            temporarySpriteByID.animationLength = 1;
            temporarySpriteByID.endFunction = gorillaGrabBanana;
        }

        private static void gorillaGrabBanana(int extra)
        {
            IslandSecret islandSecret = (IslandSecret)Game1.getLocationFromName("ResoNight.IslandExpansion_Moonscythe_Island");
            TemporaryAnimatedSprite gorilla = islandSecret.getTemporarySpriteByID(777);
            DelayedAction.functionAfterDelay(() =>
            {
                islandSecret.removeTemporarySpritesWithID(88976);
            }, 50);
            islandSecret.playSound("slimeHit");
            gorilla.sourceRect = new Microsoft.Xna.Framework.Rectangle(96, 352, 32, 32);
            gorilla.sourceRectStartingPos = Utility.PointToVector2(gorilla.sourceRect.Location);
            gorilla.currentNumberOfLoops = 0;
            gorilla.totalNumberOfLoops = 1;
            gorilla.interval = 1000f;
            gorilla.timer = 0f;
            gorilla.animationLength = 1;
            gorilla.endFunction = gorillaEatBanana;
            islandSecret.temporarySprites.Add(gorilla);
        }

        private static void gorillaEatBanana(int extra)
        {
            IslandSecret islandSecret = (IslandSecret)Game1.getLocationFromName("ResoNight.IslandExpansion_Moonscythe_Island");
            TemporaryAnimatedSprite gorilla = islandSecret.getTemporarySpriteByID(777);
            gorilla.sourceRect = new Microsoft.Xna.Framework.Rectangle(128, 352, 32, 32);
            gorilla.sourceRectStartingPos = Utility.PointToVector2(gorilla.sourceRect.Location);
            gorilla.currentNumberOfLoops = 0;
            gorilla.totalNumberOfLoops = 5;
            gorilla.interval = 300f;
            gorilla.timer = 0f;
            gorilla.animationLength = 2;
            gorilla.endFunction = gorillaAfterEat;
            islandSecret.playSound("eat");
            DelayedAction.playSoundAfterDelay("eat", 600);
            DelayedAction.playSoundAfterDelay("eat", 1200);
            DelayedAction.playSoundAfterDelay("eat", 1800);
            DelayedAction.playSoundAfterDelay("eat", 2400);
            islandSecret.temporarySprites.Add(gorilla);
        }

        private static void gorillaAfterEat(int extra)
        {
            IslandSecret islandSecret = (IslandSecret)Game1.getLocationFromName("ResoNight.IslandExpansion_Moonscythe_Island");
            TemporaryAnimatedSprite gorilla = islandSecret.getTemporarySpriteByID(777);
            gorilla.sourceRect = new Microsoft.Xna.Framework.Rectangle(0, 352, 32, 32);
            gorilla.sourceRectStartingPos = Utility.PointToVector2(gorilla.sourceRect.Location);
            gorilla.currentNumberOfLoops = 0;
            gorilla.totalNumberOfLoops = 1;
            gorilla.interval = 1000f;
            gorilla.timer = 0f;
            gorilla.motion = Vector2.Zero;
            gorilla.animationLength = 1;
            gorilla.endFunction = gorillaSpawnNut;
            gorilla.shakeIntensity = 1f;
            gorilla.shakeIntensityChange = -0.01f;
            islandSecret.temporarySprites.Add(gorilla);
        }

        private static void gorillaSpawnNut(int extra)
        {
            IslandSecret islandSecret = (IslandSecret)Game1.getLocationFromName("ResoNight.IslandExpansion_Moonscythe_Island");
            TemporaryAnimatedSprite gorilla = islandSecret.getTemporarySpriteByID(777);
            gorilla.sourceRect = new Microsoft.Xna.Framework.Rectangle(0, 352, 32, 32);
            gorilla.sourceRectStartingPos = Utility.PointToVector2(gorilla.sourceRect.Location);
            gorilla.currentNumberOfLoops = 0;
            gorilla.totalNumberOfLoops = 1;
            gorilla.interval = 1000f;
            gorilla.shakeIntensity = 2f;
            gorilla.shakeIntensityChange = -0.01f;
            islandSecret.playSound("grunt");
            Game1.createItemDebris(ItemRegistry.Create("(O)73"), new Vector2(61f, 33f) * 64f, 0, islandSecret);
            Game1.createItemDebris(ItemRegistry.Create("(O)73"), new Vector2(61f, 33f) * 64f, 0, islandSecret);
            Game1.createItemDebris(ItemRegistry.Create("(O)73"), new Vector2(61f, 33f) * 64f, 0, islandSecret);
            gorilla.timer = 0f;
            gorilla.motion = Vector2.Zero;
            gorilla.animationLength = 1;
            gorilla.endFunction = gorillaReturn;
            islandSecret.temporarySprites.Add(gorilla);
        }

        private static void gorillaReturn(int extra)
        {
            IslandSecret islandSecret = (IslandSecret)Game1.getLocationFromName("ResoNight.IslandExpansion_Moonscythe_Island");
            TemporaryAnimatedSprite gorilla = islandSecret.getTemporarySpriteByID(777);
            gorilla.sourceRect = new Microsoft.Xna.Framework.Rectangle(32, 352, 32, 32);
            gorilla.sourceRectStartingPos = Utility.PointToVector2(gorilla.sourceRect.Location);
            gorilla.currentNumberOfLoops = 0;
            gorilla.totalNumberOfLoops = 6;
            gorilla.interval = 200f;
            gorilla.timer = 0f;
            gorilla.motion = new Vector2(0f, -3f);
            gorilla.animationLength = 2;
            gorilla.yStopCoordinate = 1280;
            gorilla.reachedStopCoordinate = delegate
            {
                islandSecret.removeTemporarySpritesWithID(777);
            };
            islandSecret.temporarySprites.Add(gorilla);
            DelayedAction.functionAfterDelay(delegate
            {
                Game1.playMorningSong();
            }, 3000);
        }

        public static void AddGorillaShrineTorches(int delay)
        {
            IslandSecret islandSecret = (IslandSecret)Game1.getLocationFromName("ResoNight.IslandExpansion_Moonscythe_Island");
            if (islandSecret.getTemporarySpriteByID(12038) == null)
            {
                islandSecret.temporarySprites.Add(new TemporaryAnimatedSprite("LooseSprites\\Cursors", new Microsoft.Xna.Framework.Rectangle(276, 1985, 12, 11), new Vector2(60f, 33f) * 64f + new Vector2(8f, -16f), flipped: false, 0f, Color.White)
                {
                    interval = 50f,
                    totalNumberOfLoops = 99999,
                    animationLength = 4,
                    lightId = "IslandSecret_GorillaTorch_1",
                    lightRadius = 2f,
                    delayBeforeAnimationStart = delay,
                    scale = 4f,
                    layerDepth = 0.16704f,
                    id = 12038
                });
                islandSecret.temporarySprites.Add(new TemporaryAnimatedSprite("LooseSprites\\Cursors", new Microsoft.Xna.Framework.Rectangle(276, 1985, 12, 11), new Vector2(62f, 33f) * 64f + new Vector2(8f, -16f), flipped: false, 0f, Color.White)
                {
                    interval = 50f,
                    totalNumberOfLoops = 99999,
                    animationLength = 4,
                    lightId = "IslandSecret_GorillaTorch_2",
                    lightRadius = 2f,
                    delayBeforeAnimationStart = delay,
                    scale = 4f,
                    layerDepth = 0.16704f,
                    id = 12097
                });
            }
        }

        public static void AddQiRoomTorches(int delay)
        {
            IslandEast islandEast = (IslandEast)Game1.getLocationFromName("IslandEast");
            if (islandEast.getTemporarySpriteByID(13038) == null)
            {
                islandEast.temporarySprites.Add(new TemporaryAnimatedSprite("LooseSprites\\Cursors", new Microsoft.Xna.Framework.Rectangle(276, 1985, 12, 11), new Vector2(15f, 24f) * 64f + new Vector2(8f, -16f), flipped: false, 0f, Color.White)
                {
                    interval = 50f,
                    totalNumberOfLoops = 99999,
                    animationLength = 4,
                    lightId = "IslandEast_QiRoomTorch_1",
                    lightRadius = 2f,
                    delayBeforeAnimationStart = delay,
                    scale = 4f,
                    layerDepth = 0.16704f,
                    id = 13038
                });
                islandEast.temporarySprites.Add(new TemporaryAnimatedSprite("LooseSprites\\Cursors", new Microsoft.Xna.Framework.Rectangle(276, 1985, 12, 11), new Vector2(17f, 24f) * 64f + new Vector2(8f, -16f), flipped: false, 0f, Color.White)
                {
                    interval = 50f,
                    totalNumberOfLoops = 99999,
                    animationLength = 4,
                    lightId = "IslandEast_QiRoomTorch_2",
                    lightRadius = 2f,
                    delayBeforeAnimationStart = delay,
                    scale = 4f,
                    layerDepth = 0.16704f,
                    id = 13097
                });
            }
        }
    }

    internal static class HarmonyPatches
    {

        public static void IslandSecretResetLocalStateHarmony_Postfix(GameLocation __instance)
        {
            IslandEast islandEast = (IslandEast)Game1.getLocationFromName("IslandEast");
            if (islandEast.bananaShrineComplete.Value)
            {
                GorillaAnimations.AddGorillaShrineTorches(0);
            }
            if (Game1.timeOfDay > 1700 && ModEntry.Instance!.MoveBirdieToMSIsland)
            {
                __instance.temporarySprites.Add(new TemporaryAnimatedSprite("LooseSprites\\Cursors", new Microsoft.Xna.Framework.Rectangle(276, 1985, 12, 11), new Vector2(91f, 57f) * 64f + new Vector2(-16f, -32f), flipped: false, 0f, Color.White)
                {
                    interval = 50f,
                    totalNumberOfLoops = 99999,
                    animationLength = 4,
                    lightId = "Moonscythe_Island_Campfire",
                    id = 987654,
                    lightRadius = 2f,
                    scale = 4f,
                    layerDepth = 0.17824f
                });
                AmbientLocationSounds.addSound(new Vector2(92f, 57f), 1);
            }
        }

        public static void IslandEastResetLocalStateHarmony_Postfix()
        {
            if (Game1.netWorldState.Value.GoldenWalnutsFound > 100) { GorillaAnimations.AddQiRoomTorches(0); }
        }

        public static void IslandWestResetLocalStateHarmony_Postfix(GameLocation __instance)
        {
            __instance.temporarySprites.RemoveWhere(sprite => sprite.position == new Vector2(23f, 58f) * 64f + new Vector2(-16f, -32f));
            AmbientLocationSounds.removeSound(new Vector2(23f, 58f));
        }

        public static void GameLocationResetLocalStateHarmony_Postfix(GameLocation __instance)
        {
            var m = ModEntry.Instance!;
            m.suspensionBridges.Clear();
            if (Game1.MasterPlayer.mailReceived.Contains("ResoNight.IslandExpansion_Island_NW_Bridge_Repaired") && __instance.Name == "ResoNight.IslandExpansion_islandNorthWest")
            {
                m.suspensionBridges.Add(new SuspensionBridge(98, 96));
            }
            if (__instance.Name == "ResoNight.IslandExpansion_Farming_Island")
            {
                m.suspensionBridges.Add(new SuspensionBridge(83, 105));
                m.suspensionBridges.Add(new SuspensionBridge(64, 104));
                m.suspensionBridges.Add(new SuspensionBridge(51, 111));
                m.suspensionBridges.Add(new SuspensionBridge(71, 114));
                m.suspensionBridges.Add(new SuspensionBridge(88, 118));
                m.suspensionBridges.Add(new SuspensionBridge(65, 129));
                m.suspensionBridges.Add(new SuspensionBridge(54, 144));
                m.suspensionBridges.Add(new SuspensionBridge(54, 144));
            }
        }

        public static void GameLocationUpdateWhenCurrentLocationHarmony_Postfix(GameTime time, GameLocation __instance)
        {
            if (ModEntry.Instance!.suspensionBrigdeLocations.Contains(__instance.Name))
            {
                foreach (SuspensionBridge suspensionBridge in ModEntry.Instance!.suspensionBridges)
                {
                    suspensionBridge.Update(time);
                }
            }
        }

        public static void GameLocationDrawHarmony_Postfix(SpriteBatch b, GameLocation __instance)
        {
            if (ModEntry.Instance!.suspensionBrigdeLocations.Contains(__instance.Name))
            {
                foreach (SuspensionBridge suspensionBridge in ModEntry.Instance!.suspensionBridges)
                {
                    suspensionBridge.Draw(b);
                }
            }
        }

        public static void GameLocationDayUpdateHarmony_Postfix(GameLocation __instance)
        {
            if (__instance.Name != "IslandWest") { return; }
            __instance.largeTerrainFeatures.RemoveWhere(b => b.Tile == new Vector2(71, 4));
            //this is necessary so the bush is not getting regenerated with the ResetTerrainFeatures Mod
        }

        public static bool IslandSecretCheckAction_Prefix(Location tileLocation, Farmer who, GameLocation __instance, ref bool __result)
        {
            NPC birdie = Game1.getCharacterFromName("Birdie");
            if (birdie != null && !birdie.IsInvisible && birdie.Tile == new Vector2(tileLocation.X, tileLocation.Y))
            {
                if (who.mailReceived.Add("birdieQuestBegun"))
                {
                    who.Halt();
                    Game1.globalFadeToBlack(delegate
                    {
                        __instance.startEvent(new Event(Game1.content.LoadString("Strings\\Locations:IslandSecret_Event_BirdieIntro"), null, "-888999"));
                    });
                    __result = true;
                    return false;
                }
                if (who.hasQuest("130") && who.ActiveObject?.QualifiedItemId == "(O)870" && who.mailReceived.Add("birdieQuestFinished"))
                {
                    who.Halt();
                    Game1.globalFadeToBlack(delegate
                    {
                        who.reduceActiveItemByOne();
                        __instance.startEvent(new Event(Game1.content.LoadString("Strings\\Locations:IslandSecret_Event_BirdieFinished"), null, "-666777"));
                    });
                    __result = true;
                    return false;
                }
                if (who.mailReceived.Contains("birdieQuestFinished"))
                {
                    if (who.ActiveObject != null)
                    {
                        Game1.DrawDialogue(birdie, "Data\\ExtraDialogue:Birdie_NoGift");
                    }
                    else
                    {
                        Dialogue possible = Dialogue.TryGetDialogue(birdie, "Data\\ExtraDialogue:Birdie" + Game1.dayOfMonth);
                        if (possible != null)
                        {
                            Game1.DrawDialogue(possible);
                        }
                        else
                        {
                            Game1.DrawDialogue(birdie, "Data\\ExtraDialogue:Birdie" + Game1.dayOfMonth % 7);
                        }
                    }
                }
                __result = true;
                return false;
            }
            return true;
        }

        public static void GameLocationIsActionableTile_Postfix(int xTile, int yTile, Farmer who, GameLocation __instance, ref bool __result)
        {
            if (__instance is IslandSecret)
            {
                if (!Game1.eventUp)
                {
                    NPC birdie = Game1.getCharacterFromName("Birdie");
                    if (birdie != null && !birdie.IsInvisible && birdie.Tile == new Vector2(xTile, yTile) && (!who.mailReceived.Contains("birdieQuestBegun") || who.mailReceived.Contains("birdieQuestFinished")))
                    {
                        Game1.isSpeechAtCurrentCursorTile = true;
                        __result = true;
                    }
                }
            }
        }
        public static bool BlockIslandSecretFunction()
        {
            return false;
        }  
    }
}

    