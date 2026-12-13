// Deobfuscated & cleaned from Progress/丄万上万专与不东丌.cs (ProgressUpdater) — enums: SlotIDs, CommandsID
// Assembly: Assembly-CSharp.dll
// Namespace: Progress

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BestHTTP.JSON;
using DataSystem;
using ExitGames.Client.Photon;
using LogsSystem;
using PGCompany;
using PGCompany.Analytics;
using PGCompany.AttributeSystem;
using PGCompany.AttributeSystem.Providers;
using PGCompany.BM;
using PGCompany.ConfrontationEventV2;
using PGCompany.ContentPool;
using PGCompany.DataObjects;
using PGCompany.GameModeEvents;
using PGCompany.GameModeHub;
using PGCompany.GiftSystem;
using PGCompany.HealthMetrics;
using PGCompany.Inapps;
using PGCompany.LeaderboardNewYear2023;
using PGCompany.MainStore;
using PGCompany.Offerwall;
using PGCompany.Piggy;
using PGCompany.PixelPass;
using PGCompany.ShopSystem.Progress;
using Rilisoft;
using Rilisoft.MiniJson;
using Rilisoft.Offers;
using Rilisoft.WebSocket;
using Subscription20;
using UnityEngine;
using WearSkins;

namespace Progress
{
	internal sealed class ProgressUpdater
	{
		#region Nested Types & Enums

		internal enum AddCurrencyCause
		{
			None = 0,
			OfferWall = 1,
			fortItem = 3,
			VideoFreeAward = 4,
			Leprechaunt = 5,
			lobbyItem = 6,
			maxUpPet = 7,
			inappBonus = 8,
			GiftControllerGiveReward = 9,
			ProvideOfferItem = 10,
			DuelReturnBet = 11,
			RewardedLikeButton = 12,
			StoreKitAmazon = 13,
			StoreKitAndroid = 14,
			StoreKit = 15,
			Bank = 16,
			ItemSystem = 19,
			BattlePassRewardWindowController = 20,
			BattlePassSeeNewChallenge = 21,
			RewardSubscriptionNewsEmail = 22,
			ModulesMigrationToV2 = 23,
			TrainingCapital = 24,
			EndSeasonChestsGameEvent = 25,
			ClanChest = 26,
			GameEventReward = 27,
			Gift = 28,
			Offer = 29,
			GameEventBloggerButton = 30,
			returnDuelBet = 31,
			SubscribeToBlogger = 32,
			ModuleChest = 33,
			Almanach = 34,
			BattlePass = 35,
			EventTournament = 36,
			GameTask = 37,
			Battle = 38,
			BattleBonus = 39,
			Tournament = 40,
			BattlePassEndSeason = 41,
			LevelUp = 43,
			Campaing = 44,
			BrawlReward = 45,
			StorePromotionPurchase = 46,
			ClanWarGiveTributeReward = 47,
			ClanWarGiveRewardEventMonsterSiege = 48,
			ClanWarGiveRewardEventFortRaid = 49,
			ClanWarGiveRewardCaptureCell = 50,
			ClanWarGiveRewardWinEvent = 51,
			OpenLootBox = 52,
			SubscriptionOfferTrial = 53,
			SubscriptionOfferPaid = 54,
			ClanWarGiveEndReward = 55,
			UnpackGift = 56,
			ClanItemFinishUpgradeRefund = 57,
			ClanSilverDirectBuy = 58,
			ClanLootBoxFreeInStorePromotion = 59,
			ClanLootBoxPurchaseInStorePromotion = 60,
			RewardSubcribeMailBox = 61,
			RewardDeveloperMessageMailbox = 62,
			ClanWarGiveAutoTributeReward = 63,
			ClanRankPromoteReward = 64,
			BlackMarketBuyCell = 66,
			ConnectSceneChestOpen = 67,
			ConnectSceneModeTapReward = 68,
			ExtraRewardForVideoAfterMatch = 71,
			GameEventsChestsMigration = 72,
			MatchRewards = 73,
			MainStore = 74,
			TrophyRoadGiveReward = 75,
			ConnectSceneRollbackMigration = 76,
			ConstructableOffersPromotionBuy = 77,
			Marathon = 78,
			GameEventSuperSpin = 79,
			PiggyPromotion = 80,
			ClanPromotionRefund = 81,
			DoubleOffers = 82,
			ManualPromotion = 83,
			Vip20 = 84,
			FreeDailyGift = 85,
			Vip20Rewards = 86,
			PiggyRewards = 87,
			RewardForPickupsInFreeMode = 88,
			NoviceDoubleOffers = 89,
			ChangeLogCollectReward = 90,
			ProgressRoad = 91,
			TutorialGameEventChest = 92,
			VeteranLootBox = 93,
			GameOffer = 94,
			V2V3TournamentMigration = 95,
			CleanLobbyMigrate = 96,
			GameModeHubTapReward = 97,
			AutoOpenLootBox = 98,
			TournamentV3 = 99,
			ShopCompetition = 100,
			PixelPassEndSeason = 101,
			PixelPassGiveEliteReward = 102,
			PixelPassGiveLevelReward = 103,
			PixelPassStore = 104,
			PixelPassTask = 105,
			FreePlayTask = 106,
			PixelPassStore_inapp = 107,
			PixelPassStore_exchange = 108,
			LackBuy = 109,
			Subscription20 = 110,
			RewardedInterstitial = 111,
			Promocode = 112,
			FreeStuff = 113,
			SocialReward = 114,
			Refund = 115,
			RouletteAdsSpin = 116,
			RouletteAdsProgressBar = 117,
			RouletteAds = 118,
			RouletteAdsStore = 119,
			RouletteAdsBanner = 120,
			ClanWarV2Task = 121,
			ClanWarV2EventBattle = 122,
			CardRouletteObtainReward = 123,
			ConfrontationEventGiveRewards = 127,
			Leaderboard2023WinterGameModeGiveRewards = 128,
			TemplateEventPurchaseCell = 129,
			OfferWallV2 = 130,
			AutoOpenPackagedItem = 131,
			TemplateEventRewardVideo = 134,
			WebShop = 135,
			Leaderboard2023AutumnGameModeGiveRewards = 136,
			TemplateEventMechanicReward = 137,
			LotteryObtainReward = 138,
			RouletteObtainReward = 139,
			GemsHarvester = 140,
			CodaShop = 141,
			Leaderboard2023HalloweenGameModeGiveRewards = 142,
			TemplateEventTaskReward = 143,
			Leaderboard2023Winter2024GameModeGiveRewards = 144,
			TutorialTaskReward = 145,
			RegularTaskReward = 146,
			Leaderboard2023Brawl2024GameModeGiveRewards = 147,
			TaskHubMigrationAndFirstEnter = 148,
			GMHTournamentTrophyRoadGiveLevelReward = 149,
			GMHTournamentMigration = 150,
			GmhTournamentFirstMatchReward = 151,
			GmhTournamentLocal = 152,
			SteamDlcShop = 153,
			TemplateEventGiveMainRewards = 154,
			ServerRewards = 155,
			TemplateEventProgressGiveMainRewards = 156,
			GMHTournamentTrophyRoadBonusCellRewards = 157,
			TemplateEventPremiumOffer = 158,
			TemplateEventBoosterOffer = 159,
			AghanimShop = 160,
			Leaderboard2023Brawl2025GameModeGiveRewards = 161,
			TemplateEventBuySpin = 162,
			EpicDlcShop = 163,
			PixelPassTokenConversion = 166,
			Leaderboard2023ArmsRaceGiveRewards = 167,
			ArmsRaceRoadReward = 168,
			Leaderboard2023DefendTheTower2026GiveRewards = 169,
			TournamentTaskReward = 164,
			PixelPassPremiumBonus = 165
		}

		internal enum SpendCurrencyCause
		{
			None = 0,
			Shop = 1,
			Bank = 2,
			Duel = 3,
			BuyNewClan = 4,
			BuyExtendClan = 5,
			ItemSystem = 19,
			BattlePassBuyPremium = 20,
			BattlePassBuyLevel = 21,
			BuyPrimaryItem = 30,
			UpgredeLevelPrimaryItem = 31,
			UpgradeRarityPrimaryItem = 32,
			BuyBackupItem = 33,
			UpgredeLevelBackupItem = 34,
			UpgradeRarityBackupItem = 35,
			BuyMeleeItem = 36,
			UpgredeLevelMeleeItem = 37,
			UpgradeRarityMeleeItem = 38,
			BuySpecilItem = 39,
			UpgredeLevelSpecilItem = 40,
			UpgradeRaritySpecilItem = 41,
			BuySniperItem = 42,
			UpgredeLevelSniperItem = 43,
			UpgradeRaritySniperItem = 44,
			BuyPremiumItem = 45,
			UpgredeLevelPremiumItem = 46,
			UpgradeRarityPremiumItem = 47,
			BuyHatsItem = 48,
			UpgredeHatsItem = 49,
			BuyArmorItem = 50,
			UpgredeArmorItem = 51,
			BuySkinsItem = 52,
			UpgredeSkinsItem = 53,
			BuyCapesItem = 54,
			UpgredeCapesItem = 55,
			BuyBootsItem = 56,
			UpgredeBootsItem = 57,
			BuyMaskItem = 58,
			UpgredeMaskItem = 59,
			BuyThrowingItem = 60,
			UpgredeThrowingItem = 61,
			BuyToolsItem = 62,
			UpgredeToolsItem = 63,
			BuySupportItem = 64,
			UpgredeSupportItem = 65,
			BuyGlidersItem = 66,
			UpgredeGlidersItem = 67,
			BuyTrailItem = 68,
			UpgredeTrailItem = 69,
			BuyTransportItem = 70,
			UpgredeTransportItem = 71,
			UpgradeModule = 72,
			OpenModuleChest = 73,
			BuyOffer = 74,
			SpinGatcha = 75,
			UpgredePet = 76,
			CreateClan = 77,
			ExpansionClan = 78,
			AddFortItem = 79,
			SpeedUpFortItem = 80,
			TryBuyFort = 81,
			UnlockPremiumMap = 82,
			SpinSetsGameEvent = 83,
			DropItemGameEvent = 84,
			SpinGameEvent = 85,
			ResetChestState = 86,
			RefreshProgressEventTournament = 87,
			AddDaterGear = 88,
			BuyLobbyItem = 89,
			SpeedUpCraft = 90,
			BuySuperIncubator = 91,
			BuySecondCharacter = 92,
			SloseRespawnWindow = 93,
			BuyWeaponSkin = 94,
			BuyStickersPack = 95,
			BuyAmmo = 96,
			BuyCheckpoint = 97,
			GoToDoel = 98,
			GoToHunger = 99,
			BuyShield = 100,
			MiniGameGo = 101,
			MiniGameRetry = 102,
			UnlockButton = 103,
			DuelBet = 104,
			BuyShovelItem = 105,
			BuyHatsRoyaleItem = 106,
			BuyRoyaleAvatarsItem = 107,
			TryGunWindow = 108,
			SendGift = 109,
			ClanLootBoxPurchaseInStorePromotion = 110,
			StoreUpgradeItem = 111,
			StorePromotionPurchase = 112,
			StoreItemPurchase = 113,
			StoreItemRefreshPromotions = 114,
			OpenLootBox = 115,
			PlaceableItem_Buy = 116,
			PlaceableItem_SpeedUpUpgrade = 117,
			PlaceableItem_FinishUpgrade = 118,
			ResetLootBoxPoints = 119,
			ClanItemFinishUpgradeRefund = 120,
			ClanWarRegistration = 121,
			ClanLootBoxFreeInStorePromotion = 122,
			BlackMarketBuyCell = 123,
			BuyArmorSkin = 124,
			BlackMarketRefresh = 125,
			ClanBuildingAddPayment = 127,
			ConnectSceneChestOpen = 128,
			AdsGunByWeapon = 129,
			InstantHatchEgg = 130,
			SpeedupEgg = 131,
			CombatTokensReset = 132,
			GameEventsChestsMigration = 133,
			BuyChest = 134,
			MatchRewards = 135,
			KeysAdvert = 136,
			StatsKeySmallChestBonus = 137,
			MainStore = 138,
			Marathon = 139,
			GameEventSuperSpinNewSeason = 140,
			ClanPromote = 141,
			GameOffer = 142,
			PixelPassBuyLevel = 143,
			PixelPassBuyPremium = 144,
			PixelPassStore = 145,
			PurchaseTransport = 146,
			ShopCompetition = 147,
			LackBuy = 148,
			BuyGraffiti = 149,
			Refund = 150,
			RouletteAdsStore = 151,
			ObtainWearSkin = 152,
			ObtainWearItem = 153,
			RouletteAds = 154,
			WeapGadChest = 155,
			ModChest = 156,
			EngChest = 157,
			CardRouletteObtainReward = 158,
			CampaignBuyUpgrade = 162,
			PowerUpReroll = 163,
			TemplateEventBuyExpForUnlockCell = 164,
			TraderVan = 165,
			GameModeShopBuyItem = 166,
			ChainOfferEventBuyCell = 167,
			TemplateEventPurchaseCell = 168,
			TemplateEventEnd = 169,
			GMHRecommendationBuyItem = 170,
			GMHRecommendationUpgradeItem = 171,
			GMHTournamentMigration = 172,
			TemplateEventProgressMapUnlockCell = 173,
			TemplateEventPremiumOffer = 174,
			TemplateEventBoosterOffer = 175,
			TemplateEventBuySpin = 176,
			TemplateEventCompleteQuest = 177,
			CardRouletteSeasonEnd = 178,
			PixelPassTokenConversion = 179
		}

		internal class CurrencyEventArgs : EventArgs
		{
			internal bool IsBuy;

			internal string Currency { get; private set; }

			internal int Value { get; private set; }

			internal AddCurrencyCause AddCause { get; private set; }

			internal SpendCurrencyCause SpendCause { get; private set; }

			internal CurrencyEventArgs(string key60, int id98, bool flag14, AddCurrencyCause addCause = AddCurrencyCause.None, SpendCurrencyCause spendCause = SpendCurrencyCause.None)
			{
				Currency = key60;
				AddCause = addCause;
				Value = id98;
				IsBuy = flag14;
				SpendCause = spendCause;
			}

		}

		internal static class ProgressSource
		{
			internal const string ProgressRoad = "progress_road";

			internal const string Store = "store";

			internal const string PixelPass = "pixel_pass";

			internal const string Task = "task";

			internal const string TeCell = "te_cell";

			internal const string HubTap = "hub_tap";

			internal const string Mailbox = "mailbox";

			internal const string Social = "social";

			internal const string Almanach = "almanach";

			internal const string Offer = "offer";

			internal const string Gift = "gift";

			internal const string Roll = "roll";

			internal const string Purchase = "purchase";

			internal const string Battle = "battle";

			internal const string Vip20 = "vip20";

			internal const string TrophyRoadEnd = "trophy_road_end";

			internal const string Leaderboard = "leaderboard";

			internal const string Other = "other";

			internal const string EventLap = "event_lap";

			internal const string EventBuy = "event_buy";

			internal const string ShopBuy = "shop_buy";

			internal const string LobbyBuy = "lobby_buy";

			internal const string LobbyFree = "lobby_free";

			internal const string StorePack = "store_pack";

			internal const string ClanBank = "clan_bank";

			internal const string Ads = "ads";

			internal const string GmhSeason = "gmh_season";

			internal const string GmhTr = "gmh_tr";

			internal const string GmhBonus = "gmh_bonus";

			internal const string GmhTask = "gmh_task";

			internal const string Nest = "nest";

			internal const string ShopPos = "shop_pos";

			internal const string ModuleChest = "module_chest";

			internal const string TrophyRoad = "trophy_road";

			internal const string Sub20 = "sub20";

			internal const string Piggy = "piggy";

			internal const string TeMain = "te_main";

			internal const string TeTask = "te_task";

			internal const string TePass = "te_pass";

			internal const string TeLapxp = "te_lapxp";

			internal const string Confrontation = "confrontation";

			internal const string Interstitial = "interstitial";

			internal const string GmhFirstMatch = "gmh_first_match";

			internal const string BlackMarket = "black_market";

			internal const string Offerwall = "offerwall";

			internal const string PpTask = "pp_task";

			internal const string PpElite = "pp_elite";

			internal const string PpEnd = "pp_end";

			internal const string PpBuy = "pp_buy";

			internal const string LackBuy = "lack_buy";

			internal const string ClanStore = "clan_store";

			internal const string ArmsRaceRoad = "arms_race_road";

			internal const string TwAlt = "tw_alt";
		}

		internal struct CommandSourceTag
		{
			internal string Source;

			internal readonly string Detail;

			internal int? Value;

			internal bool IsValid
			{
				get
				{
					if (string.IsNullOrEmpty(Source))
					{
						return false;
					}
					return !(string.IsNullOrEmpty(Detail) );
				}
			}

			internal CommandSourceTag(string key6, string CommandIndex, int? id38 = null)
				: this()
			{
				Source = key6;
				Detail = CommandIndex;
				Value = id38;
			}

			internal Dictionary<string, object> Select()
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("k", Source);
				dictionary.Add("id", Detail);
				if (Value.HasValue)
				{
					dictionary["n"] = Value.Value;
				}
				return dictionary;
			}
		}

		internal readonly struct CommandSourceScope : IDisposable
		{
			private readonly List<CommandSourceTag> _stack;

			internal CommandSourceScope(List<CommandSourceTag> items10, CommandSourceTag commandSourceTag)
				: this()
			{
				_stack = items10;
				_stack.Add(commandSourceTag);
			}

			public void Dispose()
			{
				if (_stack != null)
				{
					List<CommandSourceTag> list = _stack;
					if (list.Count > 0)
					{
						list.RemoveAt(list.Count - 1);
					}
				}
			}
		}

		private enum UpdateAction
		{
			None,
			Add,
			Remove,
			Replace
		}

		public enum PetUpdateCause
		{
			None,
			EggHatch,
			ByUser,
			InAppBonuse,
			Reward
		}

		internal readonly struct SlotItemDiff
		{
			internal readonly IList<int> AddedIds;

			internal readonly IList<int> RemovedIds;

			internal SlotItemDiff(IList<int> items11, IList<int> items7)
				: this()
			{
				AddedIds = items11;
				RemovedIds = items7;
			}
		}

		internal enum AddRatingCause
		{
			inMatch = 1,
			ratingTake,
			backupLastRatingTake,
			tournament
		}

		internal class CommandRequest
		{
			internal enum CommandRequestStatus
			{
				None,
				Success,
				Fail
			}

			internal CommandRequestStatus Status;

			internal uint RequestId;

			internal Action OnSuccess;

			internal Action<CommandRequest> OnCompleted;

			internal Dictionary<string, object> ResponseData;

			internal uint CommandIndex;

			public CommandRequest()
			{
			}
		}

		internal enum GiveItemCause
		{
			None = 0,
			Armory = 1,
			BattlePassRibbonRewards = 2,
			Roulette = 3,
			ThreeChestsFreeSpin = 4,
			BattlePassCompleteSeason = 5,
			BattlePassSpecialRewards = 6,
			Fps = 7,
			Default = 8,
			ClanStore = 9,
			Tutorial = 10,
			RespawnWindow = 11,
			Gift = 12,
			GiftNovice = 13,
			Almanach = 14,
			MailBox = 16,
			Offer = 17,
			Battle = 18,
			BlackMarket = 19,
			Tournament = 20,
			InappBonuses = 21,
			GameTask = 22,
			OpenLootBox = 23,
			UnpackGift = 24,
			StorePromotionPurchase = 25,
			ConstructableOffer = 26,
			DoubleOffers = 27,
			Marathon = 28,
			ManualOffers = 29,
			BonusOffers = 30,
			EventStoreOffers = 31,
			TutorialBuy = 32,
			TutorialUpgrade = 33,
			Craft = 34,
			BlackMarketUpgrade = 35,
			VeteranChest = 36,
			BattlePassRibbonRewardChest = 37,
			BlackMarketFinalReward = 38,
			ProgressRoad = 39,
			ProgressRoadMigration = 40,
			ThreeChestsRegularSpin = 41,
			AutoOpenLootBox = 42,
			ShopCompetition = 43,
			PixelPassEndSeason = 44,
			PixelPassGiveEliteReward = 45,
			PixelPassGiveLevelReward = 46,
			PixelPassShop = 47,
			RewardedVideo = 48,
			PixelPassShopReal = 49,
			ThreeChestsOpenBanner = 50,
			FreeStaff = 51,
			RouletteAdsSpin = 52,
			RouletteAdsStore = 53,
			RouletteAdsStoreReal = 54,
			UniversalPromotionPurchase = 55,
			ArmoryFreeUp = 56,
			ThreeChestsSuperChestSpin = 57,
			CardRouletteObtainReward = 58,
			CampaignBuyUpgrade = 61,
			ArmoryCellBuy = 62,
			TemplateEventPurchaseCell = 63,
			WebShop = 65,
			CodaShop = 66,
			GMHRecommendation = 67,
			GMHTournamentTrophyRoadGiveLevelReward = 68,
			SteamDlcShop = 69,
			TemplateEventGiveMainRewards = 70,
			ServerRewards = 71,
			TemplateEventProgressGiveMainRewards = 72,
			GMHTournamentTrophyRoadBonusCellRewards = 73,
			GmhTournamentLocal = 74,
			TemplateEventPremiumOffer = 75,
			TemplateEventBoosterOffer = 76,
			AghanimShop = 77,
			EpicDlcShop = 78,
			TemporaryWeapon = 79,
			Dev = 9999
		}

		internal enum RemoveWeaponCause
		{
			None,
			TemporaryWeaponExpired,
			TemporaryWeaponTakenByServer
		}

		[Serializable]
		private sealed class CachedLambdas
		{
			public static readonly CachedLambdas Instance = new CachedLambdas();

			public static Func<BMCellIdService.BMCellIdServiceNested, Dictionary<string, object>> CachedDelegate_35_0;

			public static Func<ItemIndexManager, Dictionary<string, object>> CachedDelegate_62_0;

			public static Func<KeyValuePair<int, string>, string> CachedDelegate_97_0;

			public static Func<int, bool> CachedDelegate_105_0;

			public static Func<long> CachedDelegate_243_0;

			public static Func<KeyValuePair<int, int>, int> CachedDelegate_262_0;

			public static Func<KeyValuePair<int, int>, int> CachedDelegate_262_1;

			public static Func<KeyValuePair<CurrencySmallEnum, int>, int> CachedDelegate_268_0;

			public static Func<KeyValuePair<CurrencySmallEnum, int>, int> CachedDelegate_268_1;

			public static Func<KeyValuePair<string, string>, string> CachedDelegate_300_0;

			public static Func<KeyValuePair<string, string>, string> CachedDelegate_300_1;

			public static Func<GiftSystemFromManager, Dictionary<string, object>> CachedDelegate_306_0;

			public static Func<GiftSystemFromManager, Dictionary<string, object>> CachedDelegate_307_0;

			public static Action<string> CachedDelegate_309_2;

			public static Func<string, string> CachedDelegate_348_0;

			public static Action<ProgressLoadService> CachedDelegate_389_0;

			public static Func<int, bool> CachedDelegate_425_1;

			public static Func<int, bool> CachedDelegate_492_1;

			public static Func<List<string>, IEnumerable<string>> CachedDelegate_494_3;

			public static Func<List<CommandRequest>, IEnumerable<CommandRequest>> CachedDelegate_503_0;

			public static Func<CommandRequest, uint> CachedDelegate_503_1;

			public static Func<int, bool> CachedDelegate_612_3;

			public static Func<int, bool> CachedDelegate_614_2;

			public static Action<ProgressLoadService> CachedDelegate_849_0;

			public static Func<Dictionary<object, object>, object> CachedDelegate_882_0;

			internal Dictionary<string, object> Select(BMCellIdService.BMCellIdServiceNested p)
			{
				return p.GetObject();
			}

			internal Dictionary<string, object> Select2(ItemIndexManager x)
			{
				return x.GetObject();
			}

			internal string Select3(KeyValuePair<int, string> slotHash)
			{
				return $"{slotHash.Key}:{slotHash.Value}";
			}

			internal bool Predicate(int _)
			{
				return false;
			}

			internal long Select4()
			{
				return PixelTime.Id;
			}

			internal int Select5(KeyValuePair<int, int> kvp)
			{
				return kvp.Key;
			}

			internal int Select6(KeyValuePair<int, int> kvp)
			{
				return kvp.Value;
			}

			internal int Select7(KeyValuePair<CurrencySmallEnum, int> pair)
			{
				return (int)pair.Key;
			}

			internal int Select8(KeyValuePair<CurrencySmallEnum, int> pair)
			{
				return pair.Value;
			}

			internal string Select9(KeyValuePair<string, string> x)
			{
				return x.Key;
			}

			internal string Select10(KeyValuePair<string, string> x)
			{
				return x.Value;
			}

			internal Dictionary<string, object> Select11(GiftSystemFromManager x)
			{
				return x.GetObject();
			}

			internal Dictionary<string, object> Select12(GiftSystemFromManager x)
			{
				return x.GetObject();
			}

			internal void Invoke(string _)
			{
				InfoWindowController.Execute(EnglishManager.GetString("Key_1528"));
			}

			internal string Select13(string x)
			{
				return x.ToString();
			}

			internal void Invoke2(ProgressLoadService slot)
			{
				slot.Execute();
			}

			internal bool Predicate2(int _)
			{
				return false;
			}

			internal bool Predicate3(int _)
			{
				return false;
			}

			internal IEnumerable<string> Select14(List<string> group)
			{
				return group;
			}

			internal IEnumerable<CommandRequest> Select15(List<CommandRequest> callbacks)
			{
				return callbacks;
			}

			internal uint Select16(CommandRequest callback)
			{
				return callback.CommandIndex;
			}

			internal bool Predicate4(int _)
			{
				return false;
			}

			internal bool Predicate5(int _)
			{
				return false;
			}

			internal void Invoke3(ProgressLoadService slot)
			{
				slot.Execute();
			}

			internal object Select17(Dictionary<object, object> c)
			{
				object value = null;
				bool flag = c.TryGetValue(idKey, out value);
				object obj = value;
				if (!flag)
				{
					return "?";
				}
				return (string)obj;
			}

			public CachedLambdas()
			{
			}
		}

		private sealed class Closure_Helper
		{
			public ProgressUpdater _this;

			public SnapshotCause cause;

			public Closure_Helper()
			{
			}

			internal void Invoke()
			{
				_this.UpdateSnapshotCause(cause);
			}

			internal void Invoke2(Action show)
			{
				_this.GetAction(show);
			}

			internal void Invoke3()
			{
				_this.UpdateDictionarystring_8();
			}

			internal void Invoke4(Action<string> refused)
			{
				_this.GetAction_2((CommandRequest callback) =>
				{
					refused(GetReasonKey(callback));
				}, CommandRequest.CommandRequestStatus.Fail);
			}
		}

		private sealed class Closure_Helper2
		{
			public Action<string> refused;

			public Closure_Helper2()
			{
			}

			internal void Invoke(CommandRequest callback)
			{
				refused(GetReasonKey(callback));
			}
		}

		private sealed class Closure_Helper3
		{
			public GMHTournamentTrophyRoadSManager slot;

			public Closure_Helper3()
			{
			}

			internal void Invoke()
			{
				slot.Execute9(IsValid: false);
			}

			internal void Invoke2()
			{
				slot.Execute9(IsValid: false);
			}
		}

		private sealed class Closure_Helper4
		{
			public string eventKey;

			public Closure_Helper4()
			{
			}

			internal Dictionary<string, object> Select()
			{
				return new Dictionary<string, object> { ["i"] = eventKey };
			}
		}

		private sealed class Closure_Helper5
		{
			public int chestId;

			public PgBirthdayManager.FreeSpin.SpinRule type;

			public Closure_Helper5()
			{
			}

			internal bool Predicate(PgBirthdayManager.FreeSpin x)
			{
				if (x.ChestId != chestId)
				{
					return false;
				}
				return x.Type == type;
			}
		}

		private sealed class Closure_Helper6
		{
			public Action<WargiftManager, List<LegacyParameterData>> onClanLootBoxOpened;

			public GameData2 itemObtainParams;

			public Closure_Helper6()
			{
			}

			internal void Invoke(LegacyParameterData x)
			{
				ResultItemsService ValueN2 = ResultItemsService.Instance;
				GameData2? ValueN32 = default;
				GameData2? ValueN2 = ValueN32;
				GameData2? ValueN49 = ValueN2.GetValueOrDefault();
				ValueN2.Execute(x, ValueN32);
			}
		}

		private sealed class Closure_Helper7
		{
			public WargiftManager clanLootBox;

			public Closure_Helper6 closure;

			public Closure_Helper7()
			{
			}

			internal void Invoke(List<LegacyParameterData> rewards)
			{
				HandleLeader(clanLootBox, rewards);
				closure.onClanLootBoxOpened?.Invoke(clanLootBox, rewards);
			}
		}

		private sealed class Closure_Helper8
		{
			public List<string> giftIdsList;

			public Closure_Helper8()
			{
			}

			internal bool Predicate(GiftSystemFromManager x)
			{
				return giftIdsList.Contains(x.UniqueClientId);
			}

			internal bool Predicate2(GiftSystemFromManager x)
			{
				return giftIdsList.Contains(x.UniqueClientId);
			}

			internal bool Predicate3(GiftSystemFromManager x)
			{
				return giftIdsList.Contains(x.UniqueClientId);
			}

			internal bool Predicate4(GiftSystemFromManager x)
			{
				return giftIdsList.Contains(x.UniqueClientId);
			}
		}

		private sealed class Closure_Helper9
		{
			public GiftSystemFromManager giftToReturn;

			public Closure_Helper9()
			{
			}

			internal bool Predicate(GiftSystemFromManager x)
			{
				return x.UniqueClientId == giftToReturn.UniqueClientId;
			}
		}

		private sealed class Closure_Helper10
		{
			public ProgressUpdater _this;

			public ProgressHelper request;

			public Closure_Helper10()
			{
			}

			internal void Invoke()
			{
				_this.HandleReceipt(request);
			}

			internal void Invoke2()
			{
				_this.HandleReceipt(request);
			}
		}

		private sealed class Closure_Helper11
		{
			public RewardsService tmpSave;

			public Closure_Helper11()
			{
			}

			internal bool Predicate(RewardsService tr)
			{
				return tr.GetString() == tmpSave.GetString();
			}
		}

		private sealed class Closure_Helper12
		{
			public RewardsService2 tmpSave;

			public Closure_Helper12()
			{
			}

			internal bool Predicate(RewardsService2 tr)
			{
				return tr.GetString() == tmpSave.GetString();
			}
		}

		private sealed class Closure_Helper13
		{
			public KeyValuePair<int, BMCellIdService.BMCellIdServiceNested> existsProgresses;

			public Closure_Helper13()
			{
			}

			internal bool Predicate(BMHelper p)
			{
				return p.Detail != existsProgresses.Key;
			}
		}

		private sealed class Closure_Helper14
		{
			public Dictionary<int, int> dictionaryRewards;

			public Closure_Helper14()
			{
			}

			internal void Invoke(LegacyParameterData reward)
			{
				Dictionary<int, int> dictionary = dictionaryRewards;
				int key = reward.ValueItem;
				SaltedInt ValueItem2 = reward.ValueItem2;
				LegacyParameterData legacyParameterDat5 = reward;
				legacyParameterDat5.ValueItem = reward.ValueItem;
				legacyParameterDat5.ValueItem2 = ValueItem2;
				dictionary[key] = legacyParameterDat5.GetInt();
			}
		}

		private sealed class Closure_Helper15
		{
			public ProgressUpdater _this;

			public string index;

			public Closure_Helper15()
			{
			}

			internal bool Predicate(int slotId)
			{
				return _this.CheckBool_5(index, slotId);
			}
		}

		private sealed class Closure_Helper16
		{
			public Func<string, List<int>> slotsOf;

			public ISet<string> refusedCommands;

			public Func<int, bool> laterPending;

			public Closure_Helper16()
			{
			}

			internal bool Predicate(string commandIndex)
			{
				List<int> list = slotsOf(commandIndex);
				if (list != null && !refusedCommands.Contains(commandIndex))
				{
					return list.Any(laterPending);
				}
				return true;
			}

			internal IEnumerable<int> Select(string commandIndex)
			{
				List<int> list = slotsOf(commandIndex);
				if (list == null)
				{
					list = (List<int>)Enumerable.Empty<int>();
				}
				return list;
			}

			internal bool Predicate2(List<string> group)
			{
				return group.Any((string commandIndex) =>
				{
					List<int> list = slotsOf(commandIndex);
					return list == null || refusedCommands.Contains(commandIndex) || list.Any(laterPending);
				});
			}
		}

		private sealed class Closure_Helper17
		{
			public Dictionary<string, IDictionary> subcommands;

			public Func<int, bool> laterPending;

			public List<List<string>> replayed;

			public Func<string, IEnumerable<int>> CachedDelegate_4;

			public Func<string, IDictionary> CachedDelegate_6;

			public Closure_Helper17()
			{
			}

			internal IEnumerable<int> Select(string commandIndex)
			{
				IDictionary value = null;
				if (subcommands.TryGetValue(commandIndex, out value))
				{
					return GetIDictionary_4(value);
				}
				return Enumerable.Empty<int>();
			}

			internal SlotItemDiff Select2(string commandIndex)
			{
				IDictionary value = null;
				return (!subcommands.TryGetValue(commandIndex, out value)) ? default : GetIDictionary_5(value);
			}

			internal bool Predicate(List<string> group)
			{
				bool flag = group.All((Func<string, bool>)RuntimeHelpers.GetUninitializedObject(typeof(Func<string, bool>)));
				if (flag)
				{
					flag = !(group.SelectMany((string commandIndex) => GetIDictionary_4(subcommands[commandIndex])).Any(laterPending) );
				}
				return flag;
			}

			internal IEnumerable<int> Select3(string commandIndex)
			{
				return GetIDictionary_4(subcommands[commandIndex]);
			}

			internal bool Predicate2(string commandIndex)
			{
				return !(replayed.Any((List<string> group) => group.Contains(commandIndex)) );
			}

			internal IDictionary Select4(string commandIndex)
			{
				return subcommands[commandIndex];
			}
		}

		private sealed class Closure_Helper18
		{
			public string commandIndex;

			public Closure_Helper18()
			{
			}

			internal bool Predicate(List<string> group)
			{
				return group.Contains(commandIndex);
			}
		}

		private sealed class Closure_Helper19
		{
			public Dictionary<string, IDictionary> subcommands;

			public List<string> rolledBack;

			public Closure_Helper19()
			{
			}

			internal List<int> Select(string commandIndex)
			{
				IDictionary value = null;
				if (subcommands.TryGetValue(commandIndex, out value))
				{
					return GetIDictionary_4(value).ToList();
				}
				return null;
			}

			internal SlotItemDiff Select2(string commandIndex)
			{
				IDictionary value = null;
				return (!subcommands.TryGetValue(commandIndex, out value)) ? default : GetIDictionary_5(value);
			}

			internal bool Predicate(string commandIndex)
			{
				return !(rolledBack.Contains(commandIndex) );
			}

			internal IDictionary Select3(string commandIndex)
			{
				return subcommands[commandIndex];
			}
		}

		[System.Runtime.InteropServices.StructLayout(LayoutKind.Auto)]
		internal struct ParentData
		{
			public int[] parent;
		}

		private sealed class Closure_Helper20
		{
			public string index;

			public Closure_Helper20()
			{
			}

			internal bool Predicate(Dictionary<string, object> c)
			{
				return Convert.ToString(c[indexKey]) == index;
			}
		}

		private sealed class Closure_Helper21
		{
			public HashSet<uint> liveIds;

			public Func<uint, bool> CachedDelegate_2;

			public Closure_Helper21()
			{
			}

			internal bool Predicate(uint id)
			{
				return !(liveIds.Contains(id) );
			}
		}

		private sealed class Closure_Helper22
		{
			public IDictionary<uint, string> commandCallbacks;

			public ICollection<string> groupIndexes;

			public Closure_Helper22()
			{
			}

			internal bool Predicate(CommandRequest callback)
			{
				string value = null;
				if (!commandCallbacks.TryGetValue(callback.CommandIndex, out value))
				{
					return false;
				}
				return groupIndexes.Contains(value);
			}
		}

		private sealed class Closure_Helper23
		{
			public int seasonId;

			public Closure_Helper23()
			{
			}

			internal Dictionary<string, object> Select()
			{
				return new Dictionary<string, object> { ["i"] = seasonId };
			}
		}

		private sealed class Closure_Helper24
		{
			public Action onSuccess;

			public Action<string> onRefused;

			public Closure_Helper24()
			{
			}

			internal void Invoke(CommandRequest _)
			{
				onSuccess?.Invoke();
			}

			internal void Invoke2(CommandRequest callback)
			{
				onRefused?.Invoke(GetReasonKey(callback));
			}
		}

		private sealed class Closure_Helper25
		{
			public Coroutine timeout;

			public ProgressTimeoutManager delivery;

			public string index;

			public ProgressUpdater _this;

			public string position;

			public GiveItemCause weaponCause;

			public Action<ProgressKey1528Manager> finish;

			public Closure_Helper25()
			{
			}

			internal void Invoke(ProgressKey1528Manager result)
			{
				if (timeout != null)
				{
					CoroutineRunner.Execute(timeout);
					timeout = null;
				}
				delivery.Execute(result);
			}

			internal void Invoke2(CommandRequest callback)
			{
				List<Dictionary<string, object>> items17 = _this.GetItems(position, index, callback.ResponseData);
				Dictionary<string, object> rollData = ProgressKey1528Manager.GetObject(GetRoll(position, callback.ResponseData))
					?? _this.GetObject_11(index);
				Dictionary<string, object> slotsDict = null;
				if (callback.ResponseData != null && callback.ResponseData.TryGetValue("slots", out object slotsObj))
				{
					slotsDict = slotsObj as Dictionary<string, object>;
				}
				ProgressKey1528Manager result = ProgressKey1528Manager.GetInstance2(index, items17, rollData, slotsDict);
				if (result.IsEnabled)
				{
					UpdateListDictionarystring(result.WeaponTag, weaponCause);
					UpdateListDictionarystring_2(result.WeaponTag);
				}
				finish(result);
			}

			internal void Invoke3(CommandRequest callback)
			{
				finish(ProgressKey1528Manager.GetInstance3(index, ProgressKey1528Manager.GetString(callback.ResponseData)));
			}

			internal void Invoke4()
			{
				timeout = null;
				finish(ProgressKey1528Manager.GetInstance3(index, "timeout"));
			}
		}

		private sealed class Closure_Helper26
		{
			public ProgressHelper4 batch;

			public Action<ProgressKey1528Manager> onResult;

			public Closure_Helper26()
			{
			}
		}

		private sealed class Closure_Helper27
		{
			public int rollIndex;

			public Closure_Helper26 closure;

			public Closure_Helper27()
			{
			}

			internal void Invoke(ProgressKey1528Manager result)
			{
				ProgressKey1528Manager ValueN23 = closure.batch.GetVector3(rollIndex, result);
				if (ValueN23 != null)
				{
					closure.onResult?.Invoke(ValueN23);
				}
			}
		}

		private sealed class Closure_Helper28
		{
			public HealthMetricsSpinManager action;

			public Action<ProgressKey1528Manager> onResult;

			public Closure_Helper28()
			{
			}

			internal void Invoke(ProgressKey1528Manager result)
			{
				action.Execute(result.IsEnabled, result.Name);
				onResult?.Invoke(result);
			}
		}

		private sealed class Closure_Helper29
		{
			public uint uniqId;

			public Predicate<CommandRequest> CachedDelegate_1;

			public Closure_Helper29()
			{
			}

			internal bool Predicate(CommandRequest x)
			{
				return x.CommandIndex == uniqId;
			}

			internal bool Predicate2(CommandRequest x)
			{
				return x.CommandIndex == uniqId;
			}
		}

		private sealed class Closure_Helper30
		{
			public string message;

			public Closure_Helper30()
			{
			}

			internal void Invoke()
			{
				InhouseAnalytics.Instance.Execute5(message);
			}
		}

		private sealed class Closure_Helper31
		{
			public int eventId;

			public Closure_Helper31()
			{
			}

			internal void Invoke(CommandRequest callback)
			{
				HandleSlots_2(eventId, callback.ResponseData);
			}
		}

		private sealed class Closure_Helper32
		{
			public Coroutine timeout;

			public ProgressTimeoutManager2 delivery;

			public ProgressUpdater _this;

			public string index;

			public Action<ProgressStaleDrawManager> finish;

			public string position;

			public Closure_Helper32()
			{
			}

			internal void Invoke(ProgressStaleDrawManager answer)
			{
				if (timeout != null)
				{
					CoroutineRunner.Execute(timeout);
					timeout = null;
				}
				delivery.Execute(answer);
			}

			internal void Invoke2(CommandRequest callback)
			{
				List<Dictionary<string, object>> list = _this.GetObject_19(index);
				UpdateListDictionarystring(list, GiveItemCause.TemplateEventPurchaseCell);
				Dictionary<string, object> ResponseData = callback.ResponseData;
				finish(ProgressStaleDrawManager.GetInstance2(ResponseData, GetRoll_2(position, ResponseData), list));
			}

			internal void Invoke3(CommandRequest callback)
			{
				finish(ProgressStaleDrawManager.GetInstance3(ProgressKey1528Manager.GetString(callback.ResponseData), callback.ResponseData));
			}

			internal void Invoke4()
			{
				timeout = null;
				finish(ProgressStaleDrawManager.GetInstance3("timeout"));
			}
		}

		private sealed class Closure_Helper33
		{
			public List<ClanStorePromotionSave> promotionSaves;

			public Closure_Helper33()
			{
			}

			internal void Invoke(DisableManager p)
			{
				promotionSaves.Add(new ClanStorePromotionSave(p));
			}
		}

		private sealed class Closure_Helper34
		{
			public Dictionary<int, int> priceData;

			public Closure_Helper34()
			{
			}

			internal void Invoke(LegacyParameterData it)
			{
				Dictionary<int, int> dictionary = priceData;
				int key = it.ValueItem;
				SaltedInt ValueItem2 = it.ValueItem2;
				LegacyParameterData legacyParameterDat5 = it;
				legacyParameterDat5.ValueItem = it.ValueItem;
				legacyParameterDat5.ValueItem2 = ValueItem2;
				dictionary[key] = legacyParameterDat5.GetInt();
			}
		}

		private sealed class Closure_Helper35
		{
			public Dictionary<int, int> rewardsData;

			public Closure_Helper35()
			{
			}

			internal void Invoke(LegacyParameterData it)
			{
				Dictionary<int, int> dictionary = rewardsData;
				int key = it.ValueItem;
				SaltedInt ValueItem2 = it.ValueItem2;
				LegacyParameterData legacyParameterDat5 = it;
				legacyParameterDat5.ValueItem = it.ValueItem;
				legacyParameterDat5.ValueItem2 = ValueItem2;
				dictionary[key] = legacyParameterDat5.GetInt();
			}
		}

		private sealed class Closure_Helper36
		{
			public string profileKey;

			public int version;

			public Closure_Helper36()
			{
			}

			internal void Invoke(Dictionary<string, object> response, Dictionary<object, object> request, List<byte[]> attachments)
			{
				HandleErrCode(profileKey, version, response);
			}
		}

		private sealed class Closure_Helper37
		{
			public ProgressUpdater _this;

			public string index;

			public Closure_Helper37()
			{
			}

			internal bool Predicate(int slotId)
			{
				return _this.CheckBool_5(index, slotId);
			}
		}

		private sealed class Closure_Helper38
		{
			public string index;

			public ProgressUpdater _this;

			public int generation;

			public Closure_Helper38()
			{
			}

			internal bool Predicate(Dictionary<string, object> c)
			{
				return Convert.ToString(c[indexKey]) == index;
			}

			internal void Invoke()
			{
				_this.UpdateProgress_40(index, generation);
			}
		}

		private sealed class Closure_Helper39
		{
			public string index;

			public Closure_Helper39()
			{
			}

			internal bool Predicate(Dictionary<string, object> c)
			{
				return Convert.ToString(c[indexKey]) == index;
			}
		}

		private sealed class Closure_Helper40
		{
			public string _index;

			public Closure_Helper40()
			{
			}

			internal bool Predicate(Dictionary<string, object> c)
			{
				return c[indexKey].ToString() == _index;
			}
		}

		private sealed class Closure_Helper41
		{
			public string _index;

			public Closure_Helper41()
			{
			}

			internal bool Predicate(Dictionary<string, object> c)
			{
				return c[indexKey].ToString() == _index;
			}

			internal bool Predicate2(Dictionary<string, object> c)
			{
				return c[indexKey].ToString() == _index;
			}
		}

		private sealed class Closure_Helper42
		{
			public string _index;

			public Closure_Helper42()
			{
			}

			internal bool Predicate(Dictionary<string, object> c)
			{
				return c[indexKey].ToString() == _index;
			}
		}

		#endregion

		#region Constants & Fields

		private List<AchievementProgressData> _notSendProgressData;

		private static List<string> _trackedSlotKeys = new List<string>
		{
			"Armor_Army_2", "Armor_Army_3", "Armor_Steel_1", "Armor_Steel_2", "Armor_Steel_3", "Armor_Royal_1", "Armor_Royal_2", "Armor_Royal_3", "Armor_Almaz_1", "Armor_Almaz_2",
			"Armor_Almaz_3", "Armor_Rubin_1", "Armor_Rubin_2", "Armor_Rubin_3", "Armor_Adamant_Const_1", "Armor_Adamant_Const_2", "Armor_Adamant_Const_3", "Light_Champion_Armor", "Medium_Champion_Armor", "heavy_champion_armor"
		};

		internal const string KEY_S = "s";

		internal const string KEY_P = "p";

		internal const string KEY_ChainOffer = "chain_offer";

		internal const string KEY_ClanBuildingUpgrade = "ClanBuildingUpgrade";

		internal static readonly string KEY_Index = "index";

		internal static readonly string KEY_Type = "type";

		internal static readonly string KEY_Sec = "sec";

		internal const string KEY_N = "n";

		internal const string KEY_Sc = "sc";

		internal const string KEY_Lcn = "lcn";

		private const int ERROR_CODE_1411 = 1411;

		private const string KEY_Cause = "cause";

		private bool _isFlag;

		private string _cachedKey;

		private string _cachedKey_2;

		private string _cachedKey_3;

		private static readonly HashSet<int> _setInt = new HashSet<int> { 777, 106 };

		private const string KEY_R = "r";

		private const string KEY_L = "l";

		private const string KEY_S_2 = "s";

		private const string KEY_T = "t";

		private const string KEY_I = "i";

		private bool _isFlag_2;

		private readonly List<CommandSourceTag> _sourceTagsStack;

		private const string KEY_MatchId = "match_id";

		private const int CONST_LIMIT_32 = 32;

		private const string KEY_Mre = "mre";

		private const string KEY_MatchKeys = "MatchKeys";

		private static Dictionary<ItemRarity, ItemRarityUpgradeTier> _itemRarityUpgradeMap = new Dictionary<ItemRarity, ItemRarityUpgradeTier>
		{
			{
				ItemRarity.Common,
				new ItemRarityUpgradeTier(1f)
			},
			{
				ItemRarity.Uncommon,
				new ItemRarityUpgradeTier(2.6f)
			},
			{
				ItemRarity.Rare,
				new ItemRarityUpgradeTier(3.2f)
			},
			{
				ItemRarity.Epic,
				new ItemRarityUpgradeTier(4.3f)
			},
			{
				ItemRarity.Legendary,
				new ItemRarityUpgradeTier(6.5f)
			},
			{
				ItemRarity.Mythic,
				new ItemRarityUpgradeTier(25f)
			}
		};

		private static readonly List<int> _specialCommandIds = new List<int>
		{
			650001, 652001, 665001, 651001, 648001, 649001, 654001, 657001, 661001, 663001,
			662001, 658001, 659001, 664001, 655001, 653001, 656001, 660001, 673001, 674001,
			671001, 804001, 805001, 806001, 807001, 808001
		};

		private const string KEY_S_3 = "s";

		private const string KEY_E = "e";

		private const string KEY_T_2 = "t";

		private const long DURATION_2592000 = 2592000L;

		private bool _isFlag_3;

		private Dictionary<int, List<int>> _field;

		private const string KEY_Tg = "tg";

		private Dictionary<int, ProgressHelper> _mapIntItem;

		private const int CONST_LIMIT_20 = 20;

		private const int MAX_INT_VALUE = 2147483647;

		private const int ERROR_CODE_1903 = 1903;

		private const int ERROR_CODE_1901 = 1901;

		private static readonly string PARAMS_OFFER_ITEM_TYPE = "t";

		private static readonly string PARAMS_ITEM_INDEX = "i";

		private static readonly string PARAMS_ITEM_UNIQUE_ID = "u";

		private static readonly string PARAMS_ITEM_COUNT = "c";

		private static readonly string PARAMS_STORAGE_ID = "s";

		private static readonly string PARAMS_SLOT_TYPE = "st";

		private static readonly string PARAMS_UNIQUE_GENERATE_ID = "g";

		private static readonly string PARAMS_CAUSE = "ca";

		private static readonly string PARAMS_OFFER_ID = "oi";

		private static readonly string PARAMS_SOURCE = "sc";

		internal const string KEY_Auto = "auto";

		internal const string KEY_Veteran = "veteran";

		internal const string KEY_Key1528 = "Key_1528";

		private const string KEY_Box = "box";

		private const string KEY_Kind = "kind";

		private const string KEY_Src = "src";

		private const string KEY_Rid = "rid";

		private const string KEY_Reason = "reason";

		private const string KEY_T_3 = "t";

		private const string KEY_Id = "id";

		private const string KEY_C = "c";

		private static readonly string KEY_S_4 = "s";

		private readonly Queue<object> _queueObject;

		private const string KEY_Refused = "refused";

		private readonly HashSet<string> _setString;

		private readonly Dictionary<uint, string> _mapUintString;

		private const string KEY_E_2 = "e";

		private const string KEY_P_2 = "p";

		private const string KEY_C_2 = "c";

		private const string KEY_T_4 = "t";

		private const string KEY_I_2 = "i";

		private const string KEY_R_2 = "r";

		private const string KEY_M = "m";

		private const string KEY_Ks = "ks";

		private const string KEY_Rs = "rs";

		private const string KEY_Win = "win";

		private const string KEY_Loss = "loss";

		private const string KEY_Retreat = "retreat";

		private const string KEY_Complete = "complete";

		private const float TIMEOUT_30_SEC = 30f;

		private const string KEY_Roll = "roll";

		private const string KEY_Items = "items";

		private bool _isFlag_4;

		private readonly Dictionary<string, Dictionary<string, object>> _field_2;

		private const string KEY_CAUSE = "u";

		private const string KEY_COMMANDS = "c";

		private const string KEY_ADDITIONAL_DATA = "a";

		private Dictionary<string, object> _currentSnapshot;

		private List<string> _listString;

		private List<int> _actualCauses;

		private int _countStartedSnapshots;

		private int _snapshotInitFrame;

		private Dictionary<string, List<CommandRequest>> _pendingCommandRequestsByIndex;

		private List<CommandRequest> _activeCommandRequests;

		private Coroutine _snapshotValidate;

		private static uint _nextRequestId = 0u;

		private const float TIMEOUT_20_SEC = 20f;

		private static readonly ProgressHelper2 _field_3 = new ProgressHelper2();

		private static readonly List<int> _listInt = new List<int> { 3 };

		private bool _isFlag_5;

		private bool _isFlag_6;

		private bool _isFlag_7;

		private static readonly string KEY_I_3 = "i";

		private static readonly string KEY_T_5 = "t";

		private static readonly string KEY_S_5 = "s";

		private static readonly string KEY_Id_2 = "id";

		private static readonly string KEY_Bind = "bind";

		private const long DURATION_3600000 = 3600000L;

		private static readonly Dictionary<UtilityKey, string> _clientProfileKeyMap = new Dictionary<UtilityKey, string>
		{
			{
				UtilityKey.AFUserKey,
				"AFUserKey"
			},
			{
				UtilityKey.LastSelectedLanguage,
				"LastSelectedLanguage"
			},
			{
				UtilityKey.AgeConfirmationServerTime,
				"AgeConfirmationServerTime"
			},
			{
				UtilityKey.ClanContinent,
				"ClanContinent"
			},
			{
				UtilityKey.GamepadMapperData,
				"GamepadMapperData"
			},
			{
				UtilityKey.LobbyMusic,
				"LobbyMusic"
			},
			{
				UtilityKey.MailBoxNotifSettings,
				"MailBoxNotifSettings"
			}
		};

		internal static readonly HashSet<int> _setInt_2 = GetHashSetint();

		private const string KEY_ClientProfilePending = "ClientProfilePending";

		private static readonly ProgressKeysManager _field_4 = new ProgressKeysManager();

		private static ProgressUpdater _instance = null;

		private const int SERVER_DISABLED_ERROR_CODE = 1603;

		internal const int MAX_RETRY_COUNT = 9;

		private const int ERROR_CODE_1402 = 1402;

		internal const int ERROR_CODE_1409 = 1409;

		private const int ERROR_CODE_1410 = 1410;

		private const int CONST_LIMIT_3 = 3;

		private static readonly string idKey = "id";

		private static readonly string indexKey = "i";

		private static readonly string commandIndexKey = "ci";

		private static readonly string parametersKey = "p";

		private static readonly string hashesKey = "h";

		private static readonly string dataKey = "d";

		private static readonly string versionKey = "v";

		internal const string PROTOCOL_VERSION_KEY = "pv";

		internal const string SOURCE_KEY = "src";

		internal const int CONST_LIMIT_2 = 2;

		internal const string CONFLICT_KEY = "cf";

		internal const string CONFLICT_REASON_KEY = "cfr";

		private const string RESYNC_CONFIGS_KEY = "resync_configs";

		private const string slotsKey = "slots";

		private const string KEY_Roll_2 = "roll";

		private const string KEY_Items_2 = "items";

		private const string KEY_Cell = "cell";

		private const string KEY_Reason_2 = "reason";

		private const int CONST_LIMIT_64 = 64;

		private const int CONST_LIMIT_24 = 24;

		private const int CONST_LIMIT_1000 = 1000;

		private const int CONST_LIMIT_80 = 80;

		private const string KEY_Message = "message";

		private readonly Queue<string> _queueString;

		private string _cachedKey_4;

		internal static bool LastDeviceIdUpdated;

		internal static bool isLastIndexChecked = true;

		private readonly Queue<Dictionary<object, object>> _field_5;

		private const int CONST_LIMIT_200 = 200;

		private readonly List<CommandsID> _listItem;

		private List<Dictionary<string, object>> commands;

		private readonly HashSet<string> _setString_2;

		private Dictionary<string, List<string>> _field_6;

		private Dictionary<string, Dictionary<ProgressLoadService, string[]>> _field_7;

		private readonly Dictionary<string, List<Dictionary<string, object>>> _field_8;

		private readonly Queue<string> _queueString_2;

		private readonly Dictionary<string, int> _mapStringInt;

		private readonly Dictionary<string, object> _mapStringObject;

		private bool _isFlag_8;

		private int _counter;

		private int _counter_2;

		private readonly HashSet<string> _setString_3;

		private readonly HashSet<string> _setString_4;

		private static PrefsBoolFlag _paymentStateReachedFlag = new PrefsBoolFlag("_paymentStateReached");

		private string currentCommandIndexKey;

		private bool isInitCurrentCommandIndex;

		private int currentCommandIndex;

		private string suffixCommandIndexKey;

		private bool isInitSuffixCommandIndex;

		private string suffixCommandIndex;

		private bool isInitLastValidIndex;

		private string _lastValidIndex;

		private WeaponManager SlotsController
		{
			get
			{
				return ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.WeaponManager;
			}
		}

		internal static int CurrentCommandBatchSize { get; private set; }

		internal int PendingCommandsCount
		{
			get
			{
				return _queueObject.Count;
			}
		}

		internal bool HasPendingCommands
		{
			get
			{
				return _countStartedSnapshots > 0;
			}
		}

		internal bool IsSendingCommands
		{
			get
			{
				return _currentSnapshot.ContainsKey("c");
			}
		}

		internal static ProgressUpdater Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new ProgressUpdater();
				}
				return _instance;
			}
		}

		internal bool IsProgressInitialized { get; set; }

		internal string LastValidIndexFromServer { get; private set; }

		internal int MaxCommandsPerRequest
		{
			get
			{
				return commands.Count;
			}
		}

		internal string DeviceOfLastValidIndexFromServer { get; private set; }

		private string SuffixCommandIndex
		{
			get
			{
				if (!isInitSuffixCommandIndex)
				{
					if (!Storager.IsValid(suffixCommandIndexKey))
					{
						Storager.Execute2(suffixCommandIndexKey, DeviceIdProvider.Name);
					}
					suffixCommandIndex = Storager.GetString2(suffixCommandIndexKey);
					isInitSuffixCommandIndex = true;
				}
				string arg = suffixCommandIndex;
				if (!isInitCurrentCommandIndex)
				{
					currentCommandIndex = Storager.GetInt(currentCommandIndexKey);
					isInitCurrentCommandIndex = true;
				}
				int num = currentCommandIndex + 1;
				string utilityKey2 = currentCommandIndexKey;
				currentCommandIndex = num;
				Storager.Execute(utilityKey2, num);
				isInitCurrentCommandIndex = true;
				return ProgressHelper7.GetString($"{arg}{num}");
			}
		}

		private int CurrentCommandIndex
		{
			get
			{
				if (!isInitCurrentCommandIndex)
				{
					int result = (currentCommandIndex = Storager.GetInt(currentCommandIndexKey));
					isInitCurrentCommandIndex = true;
					return result;
				}
				return currentCommandIndex;
			}
			set
			{
				string utilityKey2 = currentCommandIndexKey;
				currentCommandIndex = value;
				Storager.Execute(utilityKey2, value);
				isInitCurrentCommandIndex = true;
			}
		}

		internal int NextCommandIndex
		{
			get
			{
				string text = AccountCreatedManager.Name;
				if (text == null)
				{
					text = string.Empty;
				}
				return Storager.GetInt("lcnKey-" + text);
			}
			set
			{
				string text = AccountCreatedManager.Name;
				if (text == null)
				{
					text = string.Empty;
				}
				Storager.Execute("lcnKey-" + text, value);
			}
		}

		internal string LastValidIndex
		{
			get
			{
				if (!isInitSuffixCommandIndex)
				{
					if (!Storager.IsValid(suffixCommandIndexKey))
					{
						Storager.Execute2(suffixCommandIndexKey, DeviceIdProvider.Name);
					}
					suffixCommandIndex = Storager.GetString2(suffixCommandIndexKey);
					isInitSuffixCommandIndex = true;
				}
				return suffixCommandIndex;
			}
		}

		internal static event Action<CurrencyEventArgs> OnCurrencyAdded;

		internal static event Action<CurrencyEventArgs> OnCurrencySpent;

		internal static event Action<CurrencyEventArgs> OnCurrencyChanged;

		internal static event Action ProgressUpdated;

		internal static event Action OnLastDeviceIdUpdated;

		internal static event Action OnCommandsSent;

		internal static event Action OnProgressReset;

		internal void UpdateAchivements(AchievementProgressData achievementProgres)
		{
			if (GeneralErrorManager.IsEnabled)
			{
				return;
			}
			bool flag = WeaponManager.ValueItem.myPlayerMoveC != null || MainMenuController.ArmoryInfoScreenContro == null || (PolygonController.Instance != null && PolygonController.Instance.inPolygon);
			ProgressVersionSlotManager.ProgressAchievementsSlotManager.UpdateAchivements(achievementProgres, !flag);
			UpdateAchievement(achievementProgres);
			if (!flag && !GeneralErrorManager.IsEnabled)
			{
				List<AchievementProgressData> list = _notSendProgressData;
				if (list.Count != 0)
				{
					Dictionary<string, object> data4 = GetAchievementParameters(list);
					_notSendProgressData.Clear();
					UpdateCommandsID_6(CommandsID.UpdateAchivements, data4, ProgressVersionSlotManager.ProgressAchievementsSlotManager);
				}
			}
		}

		#endregion

		#region Progress Command Handlers

		private void UpdateAchievement(AchievementProgressData achievementProgres)
		{
			foreach (AchievementProgressData item in _notSendProgressData)
			{
				if (!item.AchievementId.Equals(achievementProgres.AchievementId))
				{
					continue;
				}
				item.Points = achievementProgres.Points;
				item.Stage = achievementProgres.Stage;
				item.CustomData.Clear();
				foreach (var entry in achievementProgres.CustomData)
				{
					item.CustomData[entry.Key] = entry.Value;
				}
				return;
			}
			AchievementProgressData achievementProgressData = new AchievementProgressData
			{
				AchievementId = achievementProgres.AchievementId,
				Points = achievementProgres.Points,
				Stage = achievementProgres.Stage
			};
			achievementProgressData.CustomData.Clear();
			foreach (var entry in achievementProgres.CustomData)
			{
				achievementProgressData.CustomData[entry.Key] = entry.Value;
			}
			_notSendProgressData.Add(achievementProgressData);
		}

		internal void UpdateAchivements_2()
		{
			if (!GeneralErrorManager.IsEnabled)
			{
				List<AchievementProgressData> list = _notSendProgressData;
				if (list.Count != 0)
				{
					Dictionary<string, object> data4 = GetAchievementParameters(list);
					_notSendProgressData.Clear();
					UpdateCommandsID_6(CommandsID.UpdateAchivements, data4, ProgressVersionSlotManager.ProgressAchievementsSlotManager);
				}
			}
		}

		private Dictionary<string, object> GetAchievementParameters(List<AchievementProgressData> items30)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (AchievementProgressData item in items30)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.Add("p", item.Points);
				dictionary2.Add("s", item.Stage);
				if (item.CustomData != null && item.CustomData.Count > 0)
				{
					dictionary2.Add("c", new Dictionary<string, object>(item.CustomData));
				}
				dictionary[item.AchievementId.ToString()] = dictionary2;
			}
			return dictionary;
		}

		internal void SendAlmanach_SetRewarded_WeaponsBatch(List<Key5531Manager> items27)
		{
			if (items27 == null || items27.Count == 0)
			{
				return;
			}
			List<string> list = new List<string>(items27.Count);
			foreach (Key5531Manager item in items27)
			{
				if (item != null)
				{
					HashSet<string> HashSetstring = ProgressVersionSlotManager.ProgressAlmanachSlotManager.HashSetstring;
					if (!HashSetstring.Contains(item.ValueItem.ToString()))
					{
						list.Add(item.ItemRecord.Index.ToString());
						ProgressVersionSlotManager.ProgressAlmanachSlotManager.HashSetstring.Add(item.ItemRecord.Index.ToString());
					}
				}
			}
			UpdateCommandsID_6(CommandsID.Almanach_SetRewarded_Weapons, list, ProgressVersionSlotManager.ProgressAlmanachSlotManager);
		}

		internal void SendAlmanach_SetRewarded_WeaponsBatch(List<AlmanachWeaponSet> items31)
		{
			if (items31 == null || items31.Count == 0)
			{
				return;
			}
			List<string> list = new List<string>(items31.Count);
			foreach (AlmanachWeaponSet item in items31)
			{
				if (item != null && !ProgressVersionSlotManager.ProgressAlmanachSlotManager.HashSetstring2.Contains(item.id))
				{
					list.Add(item.id);
					ProgressVersionSlotManager.ProgressAlmanachSlotManager.HashSetstring2.Add(item.id);
				}
			}
			UpdateCommandsID_6(CommandsID.Almanach_SetRewarded_WeaponSets, list, ProgressVersionSlotManager.ProgressAlmanachSlotManager);
		}

		internal void SendAlmanach_SetRewarded_WeaponsBatch(List<AlmanachCollectWeaponsStep> items)
		{
			if (items == null || items.Count == 0)
			{
				return;
			}
			List<string> list = new List<string>(items.Count);
			foreach (AlmanachCollectWeaponsStep item in items)
			{
				if (item != null && !ProgressVersionSlotManager.ProgressAlmanachSlotManager.HashSetstring3.Contains(item.id.ToString()))
				{
					list.Add(item.id.ToString());
					ProgressVersionSlotManager.ProgressAlmanachSlotManager.HashSetstring3.Add(item.id.ToString());
				}
			}
			UpdateCommandsID_6(CommandsID.Almanach_SetRewarded_CollectWeaponsSteps, list, ProgressVersionSlotManager.ProgressAlmanachSlotManager);
		}

		internal void SendAlmanach_SetCount_CollectWeaponsStep(AlmanachCollectWeaponsStep almanachCollectWea, int id98)
		{
			if (almanachCollectWea != null)
			{
				ProgressVersionSlotManager.ProgressAlmanachSlotManager.ItemCountsById[almanachCollectWea.id.ToString()] = id98;
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				dictionary.Add("i", almanachCollectWea.id);
				dictionary.Add("c", id98);
				UpdateCommandsID_6(CommandsID.Almanach_SetCount_CollectWeaponsStep, dictionary, ProgressVersionSlotManager.ProgressAlmanachSlotManager);
			}
		}

		internal bool IsParams(int id4, Dictionary<string, object> objectVal13)
		{
			string key52 = SuffixCommandIndex;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("eid", id4);
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			if (objectVal13 != null)
			{
				foreach (var entry in objectVal13)
				{
					object value = entry.Value;
					if (value != null)
					{
						dictionary2[entry.Key] = value;
					}
				}
			}
			dictionary.Add("params", dictionary2);
			List<ProgressLoadService> objectVal27 = new List<ProgressLoadService>();
			AddPurhasedGadget(key52, GetPv_2(777, key52, dictionary, objectVal27));
			return true;
		}

		internal void BuyArmor(int id73, int id95, string key26 = "", GameData2 gameData22 = default)
		{
			string text = key26;
			ProgressVersionSlotManager.ProgressArmorSlotManager.Execute(id73, id95);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("a", id73);
			dictionary.Add("u", id95);
			GameData2 gameData2 = default;
			if (!string.IsNullOrEmpty(text))
			{
				dictionary.Add("c", text);
				SaltedInt ValueN2 = default;
				gameData2.LegacyParameterData.ValueN2 = ValueN2;
				GameData ValueN8 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN8;
				if (gameData22.Value != AddCurrencyCause.None)
				{
					gameData2.LegacyParameterData.ValueN2 = default;
					GameData ValueN2 = default;
					gameData2.LegacyParameterData.ValueN8 = ValueN2;
					dictionary["ca"] = (int)gameData22.Value;
				}
			}
			gameData2.LegacyParameterData.ValueN2 = default;
			GameData ValueN3 = default;
			gameData2.LegacyParameterData.ValueN8 = ValueN3;
			string GetIEnumerablestring = default;
			if (!GetIEnumerablestring.IsValid2())
			{
				gameData2.LegacyParameterData.ValueN2 = default;
				GameData ValueN4 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN4;
				dictionary["oi"] = default;
				gameData2.LegacyParameterData.ValueN2 = default;
				gameData2.LegacyParameterData.ValueN8 = default;
				if (gameData22.Value != AddCurrencyCause.None)
				{
					gameData2.LegacyParameterData.ValueN2 = default;
					gameData2.LegacyParameterData.ValueN8 = default;
					dictionary["ca"] = (int)gameData22.Value;
				}
			}
			bool flag = string.IsNullOrEmpty(text);
			string key = "src";
			if (flag)
			{
				text = "BuyArmor";
			}
			gameData2.LegacyParameterData.ValueN2 = default;
			gameData2.LegacyParameterData.ValueN8 = default;
			string key13 = GetGameData2_2(gameData2, text);
			gameData2.LegacyParameterData.ValueN2 = default;
			gameData2.LegacyParameterData.ValueN8 = default;
			dictionary[key] = GetOther_2(gameData2, key13);
			UpdateCommandsID_6(CommandsID.BuyArmor, dictionary, ProgressVersionSlotManager.ProgressArmorSlotManager);
		}

		internal void RemoveLegacyArmors()
		{
			try
			{
				Dictionary<string, object> data4 = new Dictionary<string, object>();
				UpdateCommandsID_6(CommandsID.RemoveLegacyArmors, data4, ProgressVersionSlotManager.ProgressWearSlotManager);
				if (ProgressVersionSlotManager.ProgressArmorSlotManager.GetInt("Armor_Army_1") != ExperienceController.Id)
				{
					int id73 = HatAdamant3Manager.GetInt("Armor_Army_1");
					int id95 = ExperienceController.Id;
					GameData2 gameData22 = default;
					SaltedInt ValueN2 = default;
					gameData22.LegacyParameterData.ValueN2 = ValueN2;
					GameData ValueN8 = default;
					gameData22.LegacyParameterData.ValueN8 = ValueN8;
					BuyArmor(id73, id95, "migr", gameData22);
				}
				if ((uint)(ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.GetInt() - 76002) <= 21000u)
				{
					UpdatePlayerEquipment(PlayerEquipmentType.Wears, CategoryNames.ArmorCategory.ToString(), "Armor_Army_1");
				}
				UpdateProgress();
				HandleBootsCyberSanta();
				SlotDataEntry ValueN2 = default;
				LegacyParameterData ValueN2 = default;
				LegacyParameterData legacyParameterDat5 = default;
				switch (ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.GetInt2())
				{
				case 131002:
				{
					SlotDataEntry gameHelper34 = SlotDataEntry.Instance;
					ValueN2 = LegacyParameterData.GetInstance2(OfferItemType.ArmorSkin, "Armor_Halloween");
					legacyParameterDat5 = ValueN2;
					gameHelper34.Execute2(legacyParameterDat5);
					return;
				}
				case 132002:
				{
					SlotDataEntry gameHelper33 = SlotDataEntry.Instance;
					ValueN2 = LegacyParameterData.GetInstance2(OfferItemType.ArmorSkin, "pilgrim_armor");
					legacyParameterDat5 = ValueN2;
					gameHelper33.Execute2(legacyParameterDat5);
					return;
				}
				case 129002:
					ValueN2 = SlotDataEntry.Instance;
					ValueN2 = LegacyParameterData.GetInstance2(OfferItemType.ArmorSkin, "cyber_santa_armor");
					break;
				case 130002:
					ValueN2 = SlotDataEntry.Instance;
					ValueN2 = LegacyParameterData.GetInstance2(OfferItemType.ArmorSkin, "exoskeleton_pilot_avatar_armor");
					break;
				default:
					return;
				}
				legacyParameterDat5 = ValueN2;
				ValueN2.Execute2(legacyParameterDat5);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogErrorFormat("Exception in MigrateAr_morToCel_lsInArmoryMa_rch2020: {0}", ex);
			}
		}

		internal static void HandleBootsCyberSanta()
		{
			if (ProgressVersionSlotManager.ProgressWearSlotManager.IsValid(CategoryNames.BootsCategory, "boots_cyber_santa"))
			{
				LegacyParameterData ValueN2 = LegacyParameterData.GetInstance2(OfferItemType.ArmorSkin, "cyber_santa_armor");
				LegacyParameterData ValueN3 = ValueN2;
				ResultItemsService ValueN2 = ResultItemsService.Instance;
				ValueN2 = ValueN3;
				ValueN2.Execute(ValueN2);
			}
			if (ProgressVersionSlotManager.ProgressWearSlotManager.IsValid(CategoryNames.BootsCategory, "boots_piligrim"))
			{
				LegacyParameterData ValueN2 = LegacyParameterData.GetInstance2(OfferItemType.ArmorSkin, "pilgrim_armor");
				LegacyParameterData ValueN43 = ValueN2;
				ResultItemsService ValueN3 = ResultItemsService.Instance;
				ValueN2 = ValueN43;
				ValueN3.Execute(ValueN2);
			}
			if (ProgressVersionSlotManager.ProgressWearSlotManager.IsValid(CategoryNames.BootsCategory, "boots_exoskeleton_pilot_avatar"))
			{
				LegacyParameterData ValueN2 = LegacyParameterData.GetInstance2(OfferItemType.ArmorSkin, "exoskeleton_pilot_avatar_armor");
				LegacyParameterData ValueN43 = ValueN2;
				ResultItemsService ValueN4 = ResultItemsService.Instance;
				ValueN2 = ValueN43;
				ValueN4.Execute(ValueN2);
			}
			if (ProgressVersionSlotManager.ProgressWearSlotManager.IsValid(CategoryNames.BootsCategory, "boots_halloween"))
			{
				LegacyParameterData ValueN2 = LegacyParameterData.GetInstance2(OfferItemType.ArmorSkin, "Armor_Halloween");
				LegacyParameterData ValueN43 = ValueN2;
				ResultItemsService ValueN5 = ResultItemsService.Instance;
				ValueN2 = ValueN43;
				ValueN5.Execute(ValueN2);
			}
		}

		internal void RemoveLegacyArmors_2()
		{
			Dictionary<string, object> data4 = new Dictionary<string, object>();
			UpdateCommandsID_6(CommandsID.RemoveLegacyArmors, data4, ProgressVersionSlotManager.ProgressWearSlotManager);
		}

		internal void UpdateProgress()
		{
			OfferIconsManager ValueN22 = null;
			int i = 0;
			try
			{
				for (; i < _trackedSlotKeys.Count; i++)
				{
					LegacyParameterData ValueN2 = LegacyParameterData.GetInstance2(OfferItemType.ArmorSkin, _trackedSlotKeys[i]);
					LegacyParameterData ValueN3 = ValueN2;
					if (ValueN3.ValueItem != ClanLootboxPointBuffManager.Id && BalanceController.GetInt(ValueN3.ValueItem) <= ExperienceController.Id)
					{
						ResultItemsService ValueN2 = ResultItemsService.Instance;
						ValueN2 = ValueN3;
						ValueN2.ValueItem = null;
						ValueN2.ValueItem2 = default;
						if (!ValueN2.IsValid(ValueN2))
						{
							ResultItemsService ValueN3 = ResultItemsService.Instance;
							ValueN2 = ValueN3;
							ValueN2.ValueItem = null;
							ValueN2.ValueItem2 = default;
							ValueN22 = ValueN3.Execute(ValueN2);
						}
					}
				}
				if (ValueN22 != null)
				{
					SlotDataEntry.Instance.Execute2(ValueN22);
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogErrorFormat("Exception in GiveArmo_rSkinsForCur_rentLevel: {0}", ex);
			}
		}

		internal void EquipArmorSkin(int id28, int id23)
		{
			int num = id23;
			int count = id28;
			if (!count.Equals(ClanLootboxPointBuffManager.Id) && !num.Equals(ClanLootboxPointBuffManager.Id))
			{
				ProgressArmorSkinsSlotManager progressArmorSkinsSlotManager2 = ProgressVersionSlotManager.ProgressArmorSkinsSlotManager;
				int index = num;
				int val = count;
				if (!progressArmorSkinsSlotManager2.IsValid(val, index))
				{
					ProgressArmorSkinsSlotManager progressArmorSkinsSlotManager3 = ProgressVersionSlotManager.ProgressArmorSkinsSlotManager;
					int total = index;
					progressArmorSkinsSlotManager3.Execute2(val, index);
					Dictionary<string, int> dictionary = new Dictionary<string, int>(2);
					dictionary.Add("w", val);
					dictionary.Add("s", total);
					UpdateCommandsID_6(CommandsID.EquipArmorSkin, dictionary, ProgressVersionSlotManager.ProgressArmorSkinsSlotManager);
					ProgressVersionSlotManager.ProgressArmorSkinsSlotManager.UpdateSlotCounter(val, total);
					FriendsController.ArmoryInfoScreenContro.SendAccessories();
				}
			}
		}

		internal void SendUnequipArmorSkin(int id28, int id23)
		{
			int id232 = id23;
			int num = id28;
			if (num.Equals(ClanLootboxPointBuffManager.Id) || id232.Equals(ClanLootboxPointBuffManager.Id))
			{
				return;
			}
			ProgressArmorSkinsSlotManager progressArmorSkinsSlotManager2 = ProgressVersionSlotManager.ProgressArmorSkinsSlotManager;
			int count = num;
			if (!progressArmorSkinsSlotManager2.IsValid(count, id232))
			{
				return;
			}
			int index = count;
			if (!index.Equals(ClanLootboxPointBuffManager.Id))
			{
				ProgressArmorSkinsSlotManager progressArmorSkinsSlotManager3 = ProgressVersionSlotManager.ProgressArmorSkinsSlotManager;
				int val = index;
				if (progressArmorSkinsSlotManager3.IsValid(val))
				{
					ProgressVersionSlotManager.ProgressArmorSkinsSlotManager.Execute2(val);
					int Execute = val;
					UpdateCommandsID_6(CommandsID.UnequipArmorSkin, val, ProgressVersionSlotManager.ProgressArmorSkinsSlotManager);
					ProgressVersionSlotManager.ProgressArmorSkinsSlotManager.ApplySlotUpdate(Execute);
					FriendsController.ArmoryInfoScreenContro.SendAccessories();
				}
			}
		}

		internal void SendUnequipArmorSkin(int id28)
		{
			int num = id28;
			if (!num.Equals(ClanLootboxPointBuffManager.Id))
			{
				ProgressArmorSkinsSlotManager progressArmorSkinsSlotManager2 = ProgressVersionSlotManager.ProgressArmorSkinsSlotManager;
				int count = num;
				if (progressArmorSkinsSlotManager2.IsValid(count))
				{
					ProgressVersionSlotManager.ProgressArmorSkinsSlotManager.Execute2(count);
					int Execute = count;
					UpdateCommandsID_6(CommandsID.UnequipArmorSkin, count, ProgressVersionSlotManager.ProgressArmorSkinsSlotManager);
					ProgressVersionSlotManager.ProgressArmorSkinsSlotManager.ApplySlotUpdate(Execute);
					FriendsController.ArmoryInfoScreenContro.SendAccessories();
				}
			}
		}

		internal bool TryArmsRaceRoadClaim(int id100, int id62)
		{
			if (id100 > 0 && id62 > 0 && ProgressVersionSlotManager.ProgressArmsRaceRoadSlotManager.IsValid(id100, id62))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("s", id100);
				dictionary.Add("p", id62);
				UpdateCommandsID_6(CommandsID.ArmsRaceRoadClaim, dictionary, ProgressVersionSlotManager.ProgressArmsRaceRoadSlotManager);
				return true;
			}
			return false;
		}

		internal void SendAttributeChange(int id66, object data6)
		{
			int num = id66;
			string ValueItem = null;
			if (AttributeSystemAttributesSlotManager.IsValid(data6, out ValueItem))
			{
				string key = AttributeSystemAttributesSlotManager.GetString(data6);
				if (!ProgressVersionSlotManager.AttributeSystemAttributesSlotManager.IsValid2(id66, data6, out ValueItem))
				{
					UnityEngine.Debug.LogError($"cant update attribute '{id66}', {ValueItem}");
					return;
				}
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.Add(num.ToString(), data6);
				dictionary[key] = dictionary2;
				UpdateCommandsID_6(CommandsID.AttributeChange, dictionary, ProgressVersionSlotManager.AttributeSystemAttributesSlotManager);
			}
			else
			{
				UnityEngine.Debug.LogError($"cant update attribute '{id66}', {ValueItem}");
			}
		}

		internal void UpdateBattleRoyaleList(string CommandIndex, GameData2 gameData22 = default)
		{
			int num = EMPTYROYALEAVATARManager.GetInt(CommandIndex);
			if (!ProgressVersionSlotManager.ProgressBattleRoyAleIdsSlotIdSlotManager.IsValid3(num))
			{
				HandleOi(CommandsID.UpdateBattleRoyaleList, UpdateAction.Add, ProgressVersionSlotManager.ProgressBattleRoyAleIdsSlotIdSlotManager, num, null, gameData22);
			}
		}

		internal void UpdateBattleRoyaleList_2(string CommandIndex)
		{
			int num = EMPTYROYALEAVATARManager.GetInt(CommandIndex);
			if (ProgressVersionSlotManager.ProgressBattleRoyAleIdsSlotIdSlotManager.IsValid3(num))
			{
				ProgressBattleRoyAleIdsSlotIdSlotManager progressStrSlotVal = ProgressVersionSlotManager.ProgressBattleRoyAleIdsSlotIdSlotManager;
				GameData2 gameData22 = default;
				SaltedInt ValueN2 = default;
				gameData22.LegacyParameterData.ValueN2 = ValueN2;
				GameData ValueN8 = default;
				gameData22.LegacyParameterData.ValueN8 = ValueN8;
				HandleOi(CommandsID.UpdateBattleRoyaleList, UpdateAction.Remove, progressStrSlotVal, num, null, gameData22);
			}
		}

		internal void UpdateBattleRoyaleList_3(string key57, string key14)
		{
			int num = EMPTYROYALEAVATARManager.GetInt(key57);
			int value = EMPTYROYALEAVATARManager.GetInt(key14);
			ProgressBattleRoyAleIdsSlotIdSlotManager progressBattleRoyAleIdsSlotIdSlotManager3 = default;
			UpdateAction updateAction2 = default;
			int num6 = default;
			if (!ProgressVersionSlotManager.ProgressBattleRoyAleIdsSlotIdSlotManager.IsValid3(num))
			{
				ProgressBattleRoyAleIdsSlotIdSlotManager progressBattleRoyAleIdsSlotIdSlotManager2 = ProgressVersionSlotManager.ProgressBattleRoyAleIdsSlotIdSlotManager;
				int? tier = value;
				long num4 = default;
				float num3 = num4;
				progressBattleRoyAleIdsSlotIdSlotManager3 = progressBattleRoyAleIdsSlotIdSlotManager2;
				updateAction2 = UpdateAction.Replace;
				long num5 = (long)num3;
				num6 = num;
				long num8 = default;
				long num7 = num8;
				long count = default;
				long num9 = count;
				long val = default;
				long index = val;
				long offset = default;
				long total = offset;
				long limit = default;
				long step = limit;
				long code = default;
				long amount = code;
				long size = default;
				long score = size;
				long num22 = default;
				long num21 = num22;
				long num24 = default;
				long num23 = num24;
				long num26 = default;
				long num25 = num26;
				long num28 = default;
				long num27 = num28;
				long num30 = default;
				long num29 = num30;
				long num32 = default;
				long num31 = num32;
			}
			else
			{
				int num33 = EMPTYROYALEAVATARManager.GetInt(key14);
				if (!ProgressVersionSlotManager.ProgressBattleRoyAleIdsSlotIdSlotManager.IsValid3(num33))
				{
					return;
				}
				ProgressBattleRoyAleIdsSlotIdSlotManager progressBattleRoyAleIdsSlotIdSlotManager4 = ProgressVersionSlotManager.ProgressBattleRoyAleIdsSlotIdSlotManager;
				long num5 = default;
				float num34 = num5;
				progressBattleRoyAleIdsSlotIdSlotManager3 = progressBattleRoyAleIdsSlotIdSlotManager4;
				updateAction2 = UpdateAction.Remove;
				long num4 = (long)num34;
				long num7 = default;
				long num8 = num7;
				num6 = num33;
				long num9 = default;
				long count = num9;
				long index = default;
				long val = index;
				long total = default;
				long offset = total;
				long step = default;
				long limit = step;
				long amount = default;
				long code = amount;
				long score = default;
				long size = score;
				long num21 = default;
				long num22 = num21;
				long num23 = default;
				long num24 = num23;
				long num25 = default;
				long num26 = num25;
				long num27 = default;
				long num28 = num27;
				long num29 = default;
				long num30 = num29;
				long num31 = default;
				long num32 = num31;
			}
			UpdateAction action = updateAction2;
			ProgressBattleRoyAleIdsSlotIdSlotManager progressStrSlotVal = progressBattleRoyAleIdsSlotIdSlotManager3;
			int id146 = num6;
			SnapshotCause ValueN2 = (SnapshotCause)(nint)default;
			HandleOi(CommandsID.UpdateBattleRoyaleList, action, progressStrSlotVal, id146, null, new GameData2
			{
				SnapshotCause = ValueN2
			});
		}

		internal void UpdateBRVehicle(CategoryNames categoryNames3, int id15, int id35, GameData2 gameData22 = default)
		{
			if (!ProgressVersionSlotManager.ProgressBRVSlotManager.IsValid5(categoryNames3) || !ProgressVersionSlotManager.ProgressBRVSlotManager.IsValid(id15, id35, IsValid2: false))
			{
				return;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add(BattleRoyaleParams.I, id15);
			dictionary.Add(BattleRoyaleParams.U, id35);
			GameData2 gameData2 = default;
			SaltedInt ValueN2 = default;
			gameData2.LegacyParameterData.ValueN2 = ValueN2;
			GameData ValueN8 = default;
			gameData2.LegacyParameterData.ValueN8 = ValueN8;
			string GetIEnumerablestring = default;
			if (!GetIEnumerablestring.IsValid2())
			{
				gameData2.LegacyParameterData.ValueN2 = default;
				GameData ValueN2 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN2;
				dictionary["oi"] = default;
				gameData2.LegacyParameterData.ValueN2 = default;
				GameData ValueN3 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN3;
				if (gameData22.Value != AddCurrencyCause.None)
				{
					gameData2.LegacyParameterData.ValueN2 = default;
					GameData ValueN4 = default;
					gameData2.LegacyParameterData.ValueN8 = ValueN4;
					dictionary["ca"] = (int)gameData22.Value;
				}
			}
			gameData2.LegacyParameterData.ValueN2 = default;
			gameData2.LegacyParameterData.ValueN8 = default;
			string key13 = GetGameData2_2(gameData2, "UpdateBRVehicle");
			gameData2.LegacyParameterData.ValueN2 = default;
			gameData2.LegacyParameterData.ValueN8 = default;
			dictionary["src"] = GetOther_2(gameData2, key13);
			UpdateCommandsID_6(CommandsID.UpdateBRVehicle, dictionary, ProgressVersionSlotManager.ProgressBRVSlotManager);
		}

		internal void RemoveBRVehicle(CategoryNames categoryNames3, int id15)
		{
			if (ProgressVersionSlotManager.ProgressBRVSlotManager.IsValid5(categoryNames3) && ProgressVersionSlotManager.ProgressBRVSlotManager.IsValid3(id15))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(BattleRoyaleParams.I, id15);
				UpdateCommandsID_6(CommandsID.RemoveBRVehicle, dictionary, ProgressVersionSlotManager.ProgressBRVSlotManager);
			}
		}

		internal void UpdateUpgradingBRVehicle(CategoryNames categoryNames3, long timestamp2 = -1L, int id15 = -1, int id35 = -1)
		{
			if (ProgressVersionSlotManager.ProgressBRVSlotManager.IsValid5(categoryNames3) && ProgressVersionSlotManager.ProgressBRVSlotManager.UpdateUpgradingBRVehicle(categoryNames3, timestamp2, id15, id35, IsValid2: false))
			{
				new object();
				string text = default;
				if (!ProgressVersionSlotManager.ProgressBRVSlotManager.IsValid4())
				{
					text = BattleRoyaleParams.D;
				}
				else
				{
					ProgressBRVSlotManager.Value Value = ProgressVersionSlotManager.ProgressBRVSlotManager.GetValue();
					text = (string)(object)new Dictionary<string, object>();
					((Dictionary<string, object>)(object)text)[BattleRoyaleParams.C] = Value.Id;
					((Dictionary<string, object>)(object)text)[BattleRoyaleParams.T] = Value.Id4;
					((Dictionary<string, object>)(object)text)[BattleRoyaleParams.I] = Value.Id2;
					((Dictionary<string, object>)(object)text)[BattleRoyaleParams.U] = Value.Id3;
				}
				UpdateCommandsID_6(CommandsID.UpdateUpgradingBRVehicle, text, ProgressVersionSlotManager.ProgressBRVSlotManager);
			}
		}

		internal void SendBattleStatisticEndMatch(long timestamp5, bool flag6)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			ProgressVersionSlotManager.ProgressBattleStatisticSlotManager.Execute(timestamp5, isValid);
			dictionary["u"] = timestamp5;
			short num = Convert.ToInt16(isValid);
			dictionary["w"] = (int)num;
			UpdateCommandsID_6(CommandsID.BattleStatisticEndMatch, dictionary, ProgressVersionSlotManager.ProgressBattleStatisticSlotManager);
		}

		internal void SendBlackMarketFirstSetClanWarSeasonId(int id17)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["ws"] = id17;
			ProgressVersionSlotManager.ProgressBlackMarketSlotManager.Execute6(id17);
			UpdateCommandsID_6(CommandsID.BlackMarketFirstSetClanWarSeasonId, dictionary, ProgressVersionSlotManager.ProgressBlackMarketSlotManager);
		}

		internal void SendBlackMarketReset(int id143, int id17)
		{
			BMCellIdService bMCellIdService2 = new BMCellIdService
			{
				SeasonId = id143,
				ClanWarSeasonId = id17
			};
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["s"] = bMCellIdService2.SeasonId;
			dictionary["ws"] = bMCellIdService2.ClanWarSeasonId;
			ProgressVersionSlotManager.ProgressBlackMarketSlotManager.Execute(bMCellIdService2);
			UpdateCommandsID_6(CommandsID.BlackMarketReset, dictionary, ProgressVersionSlotManager.ProgressBlackMarketSlotManager);
		}

		internal void SendBlackMarketOpenCell(int id55)
		{
			if (ProgressVersionSlotManager.ProgressBlackMarketSlotManager.Call(id55) != null)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["o"] = id55;
				ProgressVersionSlotManager.ProgressBlackMarketSlotManager.Execute2(id55);
				UpdateCommandsID_6(CommandsID.BlackMarketOpenCell, dictionary, ProgressVersionSlotManager.ProgressBlackMarketSlotManager);
			}
		}

		internal void SendBlackMarketUpdateRefreshCounter(int id146)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["rc"] = id146;
			ProgressVersionSlotManager.ProgressBlackMarketSlotManager.Execute5(id146);
			UpdateCommandsID_6(CommandsID.BlackMarketUpdateRefreshCounter, dictionary, ProgressVersionSlotManager.ProgressBlackMarketSlotManager);
		}

		internal void UpdateBMHelper(BMHelper bMHelper)
		{
			if (bMHelper != null)
			{
				List<BMHelper> list = PGCompany.ListObjectPool<BMHelper>.PGCompanyT.Rent(1);
				list.Add(bMHelper);
				SendBlackMarketUpdateCells(list);
				PGCompany.ListObjectPool<BMHelper>.PGCompanyT.Return(list);
			}
		}

		internal void SendBlackMarketUpdateCells(List<BMHelper> items13)
		{
			List<BMCellIdService.BMCellIdServiceNested> updatedCells = PGCompany.ListObjectPool<BMCellIdService.BMCellIdServiceNested>.PGCompanyT.Rent(50);
			foreach (BMHelper current in items13)
			{
				BMCellIdService.BMCellIdServiceNested cell = ProgressVersionSlotManager.ProgressBlackMarketSlotManager.Call(current.Detail);
				if (cell != null)
				{
					List<LegacyParameterData> existingRewards = PGCompany.ListObjectPool<LegacyParameterData>.PGCompanyT.Rent(5);
					if (cell.Reward.IsValid)
					{
						existingRewards.Add(cell.Reward);
					}
					if (cell.BuildReward.IsValid)
					{
						existingRewards.Add(cell.BuildReward);
					}
					bool unchanged = current.List.SequenceEqual(existingRewards) && current.ItemData.Equals(cell.Price);
					if (!unchanged)
					{
						cell.Reward = current.List.First();
						cell.Price = current.ItemData;
						if (current.List.Count > 1)
						{
							LegacyParameterData secondReward = current.List.Last();
							cell.BuildReward = new LegacyParameterData
							{
								CompareToStruct = secondReward.CompareToStruct,
								ValueItem = secondReward.ValueItem,
								ValueItem2 = secondReward.ValueItem2
							};
						}
						else
						{
							cell.BuildReward = default;
						}
						updatedCells.Add(cell);
					}
					ProgressVersionSlotManager.ProgressBlackMarketSlotManager.Execute3(cell);
					PGCompany.ListObjectPool<LegacyParameterData>.PGCompanyT.Return(existingRewards);
				}
				else
				{
					LegacyParameterData firstReward = current.List.First();
					LegacyParameterData secondReward = default;
					if (current.List.Count > 1)
					{
						LegacyParameterData last = current.List.Last();
						secondReward.CompareToStruct = last.CompareToStruct;
						secondReward.ValueItem = last.ValueItem;
						secondReward.ValueItem2 = last.ValueItem2;
					}
					LegacyParameterData priceData = current.ItemData;
					BMCellIdService.BMCellIdServiceNested newCell = new BMCellIdService.BMCellIdServiceNested(current.Detail, firstReward, secondReward, priceData);
					updatedCells.Add(newCell);
					ProgressVersionSlotManager.ProgressBlackMarketSlotManager.Execute3(newCell);
				}
			}
			List<string> removedCellIds = PGCompany.ListObjectPool<string>.PGCompanyT.Rent(50);
			foreach (KeyValuePair<int, BMCellIdService.BMCellIdServiceNested> existing in ProgressVersionSlotManager.ProgressBlackMarketSlotManager.ChestProgressDataObjec.Cells.ToList())
			{
				if (items13.All((BMHelper p) => p.Detail != existing.Key))
				{
					removedCellIds.Add(existing.Key.ToString());
					ProgressVersionSlotManager.ProgressBlackMarketSlotManager.Execute4(existing.Key);
				}
			}
			Dictionary<string, object> payload = new Dictionary<string, object>();
			if (updatedCells.Any())
			{
				payload.Add("u", updatedCells.Select((BMCellIdService.BMCellIdServiceNested p) => p.GetObject()).ToList());
			}
			if (removedCellIds.Any())
			{
				payload.Add("r", removedCellIds.ToList());
			}
			PGCompany.ListObjectPool<BMCellIdService.BMCellIdServiceNested>.PGCompanyT.Return(updatedCells);
			PGCompany.ListObjectPool<string>.PGCompanyT.Return(removedCellIds);
			UpdateCommandsID_6(CommandsID.BlackMarketUpdateCells, payload, ProgressVersionSlotManager.ProgressBlackMarketSlotManager);
		}

		internal void SendGetGemOrCoinInCompany(string key33, string key22, CoinEnum coinEnum)
		{
			int num = (ProgressCampaignSlotManager.CurrencyBalanceMap.ContainsKey(key33) ? ProgressCampaignSlotManager.CurrencyBalanceMap[key33] : 0);
			int count = (ProgressCampaignSlotManager.CurrencyBalanceMap.ContainsKey(key22) ? ProgressCampaignSlotManager.CurrencyBalanceMap[key22] : 0);
			if (ProgressVersionSlotManager.ProgressCampaignSlotManager.GetProgressCampaignSlot2(num, count) != null)
			{
				if (coinEnum != CoinEnum.Coin)
				{
				}
				if (default.Id2 == 1)
				{
					return;
				}
			}
			ProgressVersionSlotManager.ProgressCampaignSlotManager.Execute2(num, count, coinEnum);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("b", num);
			dictionary.Add("l", count);
			dictionary.Add("t", (int)coinEnum);
			UpdateCommandsID_6(CommandsID.GetGemOrCoinInCompany, dictionary, ProgressVersionSlotManager.ProgressCampaignSlotManager);
		}

		internal void SendShowComicsInCompanyBatch(string key33, string key22)
		{
			int num = (ProgressCampaignSlotManager.CurrencyBalanceMap.ContainsKey(key33) ? ProgressCampaignSlotManager.CurrencyBalanceMap[key33] : 0);
			int count = (ProgressCampaignSlotManager.CurrencyBalanceMap.ContainsKey(key22) ? ProgressCampaignSlotManager.CurrencyBalanceMap[key22] : 0);
			ProgressCampaignSlotManager.ProgressCampaignSlotNested2 ProgressCampaignSlotNested2 = ProgressVersionSlotManager.ProgressCampaignSlotManager.GetProgressCampaignSlot(key33, key22);
			if (ProgressCampaignSlotNested2 == null || (ProgressCampaignSlotNested2.CompareToStruct.Id2 != 1 && ProgressCampaignSlotNested2.id86.Id2 <= 0))
			{
				ProgressVersionSlotManager.ProgressCampaignSlotManager.Execute5(num, count);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("b", num);
				dictionary.Add("l", count);
				UpdateCommandsID_6(CommandsID.ShowComicsInCompany, dictionary, ProgressVersionSlotManager.ProgressCampaignSlotManager);
			}
		}

		internal void SendShowComicsInCompanyBatch(string key33)
		{
			int num = (ProgressCampaignSlotManager.CurrencyBalanceMap.ContainsKey(key33) ? ProgressCampaignSlotManager.CurrencyBalanceMap[key33] : 0);
			ProgressCampaignSlotManager.ProgressCampaignSlotNested ProgressCampaignSlotNested = ProgressVersionSlotManager.ProgressCampaignSlotManager.GetProgressCampaignSlot3(key33);
			if (ProgressCampaignSlotNested == null || ProgressCampaignSlotNested.CompareToStruct.Id2 != 1)
			{
				ProgressVersionSlotManager.ProgressCampaignSlotManager.Execute6(num);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("b", num);
				UpdateCommandsID_6(CommandsID.ShowComicsInBox, dictionary, ProgressVersionSlotManager.ProgressCampaignSlotManager);
			}
		}

		internal void CompleteLevelInCompany(string key33, string key22, int id86, bool flag17, bool flag10)
		{
			string text = ProgressCampaignSlotManager.GetString(key22);
			int num = (ProgressCampaignSlotManager.CurrencyBalanceMap.ContainsKey(key33) ? ProgressCampaignSlotManager.CurrencyBalanceMap[key33] : 0);
			int count = (ProgressCampaignSlotManager.CurrencyBalanceMap.ContainsKey(text) ? ProgressCampaignSlotManager.CurrencyBalanceMap[text] : 0);
			ProgressCampaignSlotManager.ProgressCampaignSlotNested ProgressCampaignSlotNested = ProgressVersionSlotManager.ProgressCampaignSlotManager.GetProgressCampaignSlot3(key33);
			ProgressCampaignSlotManager.ProgressCampaignSlotNested2 ProgressCampaignSlotNested2 = ProgressVersionSlotManager.ProgressCampaignSlotManager.GetProgressCampaignSlot(key33, text);
			if (ProgressCampaignSlotNested2 != null && id86 < ProgressCampaignSlotNested2.id86.Id2)
			{
				short index = Convert.ToInt16(hasValue);
				if (index == ProgressCampaignSlotNested2.CompareToStruct2.Id2 && ProgressCampaignSlotNested != null)
				{
					short val = Convert.ToInt16(isValid);
					if (val == ProgressCampaignSlotNested.CompareToStruct2.Id2)
					{
						return;
					}
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("b", num);
			dictionary.Add("l", count);
			long total = 0L;
			if (ProgressCampaignSlotNested2 == null || id86 > ProgressCampaignSlotNested2.id86.Id2)
			{
				dictionary.Add("s", id86);
				total = 1L;
			}
			if (hasValue)
			{
				dictionary.Add("z", "1");
				total = 1L;
			}
			if (isValid)
			{
				dictionary.Add("x", "1");
			}
			else if (total == 0L)
			{
				return;
			}
			ProgressVersionSlotManager.ProgressCampaignSlotManager.Execute3(num, count, id86, hasValue, isValid);
			UpdateCommandsID_6(CommandsID.CompleteLevelInCompany, dictionary, ProgressVersionSlotManager.ProgressCampaignSlotManager);
		}

		internal void UpdateBestScore(int id94, BestScoreType bestScoreType)
		{
			if (bestScoreType == BestScoreType.Arena)
			{
				ProgressVersionSlotManager.ProgressCampaignSlotManager.CompareToStruct4 = SaltedInt.GetInstance(id94);
			}
			else if (bestScoreType == BestScoreType.Runner)
			{
				ProgressVersionSlotManager.ProgressCampaignSlotManager.CompareToStruct5 = SaltedInt.GetInstance(id94);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("s", id94);
			dictionary.Add("t", 0 - bestScoreType);
			UpdateCommandsID_6(CommandsID.UpdateBestScore, dictionary, ProgressVersionSlotManager.ProgressCampaignSlotManager);
		}

		internal void UpdateWeaponsGotInCampaing(string key41)
		{
			if (!key41.Equals(ProgressVersionSlotManager.ProgressCampaignSlotManager.Name))
			{
				ProgressVersionSlotManager.ProgressCampaignSlotManager.Execute(key41);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("-3", key41);
				UpdateCommandsID_6(CommandsID.UpdateWeaponsGotInCampaing, dictionary, ProgressVersionSlotManager.ProgressCampaignSlotManager);
			}
		}

		internal void SendSaveStarsRewardInCompany(string key33, string key22, int id42)
		{
			int num = (ProgressCampaignSlotManager.CurrencyBalanceMap.ContainsKey(key33) ? ProgressCampaignSlotManager.CurrencyBalanceMap[key33] : 0);
			int count = (ProgressCampaignSlotManager.CurrencyBalanceMap.ContainsKey(key22) ? ProgressCampaignSlotManager.CurrencyBalanceMap[key22] : 0);
			ProgressCampaignSlotManager.ProgressCampaignSlotNested2 ProgressCampaignSlotNested2 = ProgressVersionSlotManager.ProgressCampaignSlotManager.GetProgressCampaignSlot(key33, key22);
			if (ProgressCampaignSlotNested2 == null || ProgressCampaignSlotNested2.CompareToStruct3.Id2 < id42)
			{
				ProgressVersionSlotManager.ProgressCampaignSlotManager.Execute4(key33, key22, id42);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("b", num);
				dictionary.Add("l", count);
				dictionary.Add("t", id42);
				UpdateCommandsID_6(CommandsID.SaveStarsRewardInCompany, dictionary, ProgressVersionSlotManager.ProgressCampaignSlotManager);
			}
		}

		internal void MergeCampaingSlot(Dictionary<string, object> objectVal21)
		{
			UpdateCommandsID_6(CommandsID.MergeCampaingSlot, objectVal21, ProgressVersionSlotManager.ProgressCampaignSlotManager);
		}

		internal void SendCardRouletteV2Start(int id41)
		{
			ProgressVersionSlotManager.ProgressCardRouletteSlotV2Manager.Execute(id41);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			UpdateCommandsID_6(CommandsID.CardRouletteV2Start, dictionary, ProgressVersionSlotManager.ProgressCardRouletteSlotV2Manager);
		}

		internal void SendCardRouletteV2SaveShuffleCards(int id41, int id114)
		{
			if (ProgressVersionSlotManager.ProgressCardRouletteSlotV2Manager.IsValid(id41, id114))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = id41;
				dictionary["ch"] = id114;
				UpdateCommandsID_6(CommandsID.CardRouletteV2SaveShuffleCards, dictionary, ProgressVersionSlotManager.ProgressCardRouletteSlotV2Manager);
			}
		}

		internal void SendCardRouletteV2ObtainReward(int id41, int id114, int id92, Action<ProgressKey1528Manager> callback2)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["ch"] = id114;
			dictionary["cl"] = id92;
			HandleSlots(CommandsID.CardRouletteV2ObtainReward, dictionary, ProgressVersionSlotManager.ProgressCardRouletteSlotV2Manager, SnapshotCause.CardRouletteObtainReward, GiveItemCause.CardRouletteObtainReward, callback2);
		}

		internal void UpdateLegacyParameterData(int id41, int id114, int id123, LegacyParameterData legacyParameterDat4, int id92)
		{
			if (ProgressVersionSlotManager.ProgressCardRouletteSlotV2Manager.IsValid2(id41, id114, id123, legacyParameterDat4, id92))
			{
				ProgressVersionSlotManager.ProgressCardRouletteSlotV2Manager.Execute();
			}
		}

		internal void SendCardRouletteV2Stop(int id41)
		{
			ProgressVersionSlotManager.ProgressCardRouletteSlotV2Manager.Execute2(id41);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			UpdateCommandsID_6(CommandsID.CardRouletteV2Stop, dictionary, ProgressVersionSlotManager.ProgressCardRouletteSlotV2Manager);
		}

		internal void SendCardRouletteV2MigrateBatch()
		{
			PlayerInventoryService gameHelper92 = ProgressVersionSlotManager.ProgressCardRouletteSlotManager.PlayerInventoryService;
			if (gameHelper92 != null)
			{
				UpdateSnapshotCause(SnapshotCause.CardRouletteMigrate);
				if (ProgressVersionSlotManager.ProgressCardRouletteSlotV2Manager.IsValid3(gameHelper92))
				{
					Dictionary<string, object> data4 = new Dictionary<string, object>();
					UpdateCommandsID_6(CommandsID.CardRouletteV2Migrate, data4, ProgressVersionSlotManager.ProgressCardRouletteSlotV2Manager);
				}
				if (ProgressVersionSlotManager.ProgressCardRouletteSlotManager.PlayerInventoryService != null)
				{
					ProgressVersionSlotManager.ProgressCardRouletteSlotManager.Execute4();
					Dictionary<string, object> data42 = new Dictionary<string, object>();
					UpdateCommandsID_6(CommandsID.CardRouletteClear, data42, ProgressVersionSlotManager.ProgressCardRouletteSlotManager);
				}
				UpdateDictionarystring_8();
			}
		}

		internal void SendCardRouletteClear()
		{
			if (ProgressVersionSlotManager.ProgressCardRouletteSlotManager.PlayerInventoryService != null)
			{
				ProgressVersionSlotManager.ProgressCardRouletteSlotManager.Execute4();
				Dictionary<string, object> data4 = new Dictionary<string, object>();
				UpdateCommandsID_6(CommandsID.CardRouletteClear, data4, ProgressVersionSlotManager.ProgressCardRouletteSlotManager);
			}
		}

		internal static string GetString(int id108, int id148)
		{
			return $"{id108}:{id148}";
		}

		internal void SendUniversalPromotionStartPromotion(int id108, int id111, int id63, int timestamp2, int id106)
		{
			ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.Execute3(id108, id111, id63, timestamp2, id106, Execute2: true);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id108;
			dictionary["s"] = id63;
			dictionary["c"] = id106;
			if (id111 > 0)
			{
				dictionary["p"] = id111;
			}
			if (timestamp2 > 0)
			{
				dictionary["e"] = timestamp2;
			}
			UpdateCommandsID_6(CommandsID.UniversalPromotionStartPromotion, dictionary, ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager);
		}

		internal string ProcessUniversalPromotionChainTakeFree(int id108, int id148, LegacyParameterData legacyParameterDat2, int id5)
		{
			ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.Execute7(id108, id148);
			Dictionary<string, object> data4 = GetLegacyParameterData(id108, id148, legacyParameterDat2, id5);
			List<ProgressLoadService> list = new List<ProgressLoadService>();
			list.Add(ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager);
			return GetCommandsID(CommandsID.UniversalPromotionChainTakeFree, data4, list);
		}

		internal string ProcessUniversalPromotionChainBuyPaid(int id108, int id148, LegacyParameterData legacyParameterDat2, int id5)
		{
			LsptManager ValueN2 = ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.GetLsptManager(id108);
			if (ValueN2 != null && id148 == ValueN2.Id + 1)
			{
				ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.Execute7(id108, id148);
			}
			Dictionary<string, object> data4 = GetLegacyParameterData(id108, id148, legacyParameterDat2, id5);
			List<ProgressLoadService> list = new List<ProgressLoadService>();
			list.Add(ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager);
			return GetCommandsID(CommandsID.UniversalPromotionChainBuyPaid, data4, list);
		}

		private static Dictionary<string, object> GetLegacyParameterData(int id108, int id148, LegacyParameterData legacyParameterDat2, int id5)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id108;
			dictionary["n"] = id148;
			dictionary["r"] = legacyParameterDat2.GetString();
			dictionary["t"] = id5;
			return dictionary;
		}

		internal void SendClanBuildingsAddItems(int id25, int id150, int id98, int id6, int id68, int id22, GameData2 gameData2, string key13)
		{
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id150;
			dictionary["c"] = id98;
			dictionary["sp"] = id6;
			dictionary["ci"] = id25;
			dictionary["up"] = id68;
			dictionary["mu"] = id22;
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			list.Add(dictionary);
			dictionary2["items"] = list;
			GameData2 ValueN2 = default;
			SaltedInt ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN2 = ValueN2;
			GameData ValueN8 = default;
			ValueN2.LegacyParameterData.ValueN8 = ValueN8;
			string key132 = GetGameData2_2(ValueN2, key13);
			ValueN2.LegacyParameterData.ValueN2 = default;
			GameData ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN8 = ValueN2;
			dictionary2["src"] = GetOther_2(ValueN2, key132);
			List<ProgressLoadService> items25 = new List<ProgressLoadService>();
			UpdateCommandsID_6(CommandsID.ClanBuildingsAddItems, dictionary2, items25);
		}

		internal void CreateClanItems(IEnumerable<ItemIndexManager> items17, GameData2 gameData22)
		{
			List<ItemIndexManager> source = items17.ToList();
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			string key = "items";
			Func<ItemIndexManager, Dictionary<string, object>> selector = (ItemIndexManager x) => x.GetObject();
			dictionary[key] = new List<Dictionary<string, object>>(source.Select(selector));
			GameData2 ValueN2 = gameData22;
			SaltedInt ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN2 = ValueN2;
			GameData ValueN8 = default;
			ValueN2.LegacyParameterData.ValueN8 = ValueN8;
			string GetIEnumerablestring = default;
			if (!GetIEnumerablestring.IsValid2())
			{
				ValueN2 = gameData22;
				ValueN2.LegacyParameterData.ValueN2 = default;
				GameData ValueN2 = default;
				ValueN2.LegacyParameterData.ValueN8 = ValueN2;
				dictionary[PARAMS_OFFER_ID] = default;
				ValueN2.LegacyParameterData.ValueN2 = default;
				GameData ValueN3 = default;
				ValueN2.LegacyParameterData.ValueN8 = ValueN3;
				if (gameData22.Value != AddCurrencyCause.None)
				{
					ValueN2.LegacyParameterData.ValueN2 = default;
					GameData ValueN4 = default;
					ValueN2.LegacyParameterData.ValueN8 = ValueN4;
					object value2 = (int)gameData22.Value;
					dictionary[PARAMS_CAUSE] = value2;
				}
			}
			ValueN2 = gameData22;
			ValueN2.LegacyParameterData.ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN8 = default;
			string key13 = GetGameData2_2(ValueN2, "CreateClanItems");
			ValueN2 = gameData22;
			ValueN2.LegacyParameterData.ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN8 = default;
			dictionary["src"] = GetOther_2(ValueN2, key13);
			List<ProgressLoadService> objectVal27 = new List<ProgressLoadService>();
			string key52 = SuffixCommandIndex;
			AddPurhasedGadget(key52, GetPv_2(182, key52, dictionary, objectVal27));
		}

		internal void AddInventoryItemExpiryOnServer(LegacyParameterData legacyParameterDat5, GameData2 gameData22)
		{
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			dictionary[KEY_Index] = legacyParameterDat5.ValueItem;
			dictionary[KEY_Type] = legacyParameterDat5.Id;
			dictionary[KEY_Sec] = legacyParameterDat5.Id2;
			GameData2 ValueN2 = gameData22;
			SaltedInt ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN2 = ValueN2;
			GameData ValueN8 = default;
			ValueN2.LegacyParameterData.ValueN8 = ValueN8;
			string GetIEnumerablestring = default;
			if (!GetIEnumerablestring.IsValid2())
			{
				ValueN2 = gameData22;
				ValueN2.LegacyParameterData.ValueN2 = default;
				GameData ValueN2 = default;
				ValueN2.LegacyParameterData.ValueN8 = ValueN2;
				dictionary[PARAMS_OFFER_ID] = default;
				ValueN2.LegacyParameterData.ValueN2 = default;
				GameData ValueN3 = default;
				ValueN2.LegacyParameterData.ValueN8 = ValueN3;
				if (gameData22.Value != AddCurrencyCause.None)
				{
					ValueN2.LegacyParameterData.ValueN2 = default;
					GameData ValueN4 = default;
					ValueN2.LegacyParameterData.ValueN8 = ValueN4;
					object value5 = (int)gameData22.Value;
					dictionary[PARAMS_CAUSE] = value5;
				}
			}
			ValueN2 = gameData22;
			ValueN2.LegacyParameterData.ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN8 = default;
			string key13 = GetGameData2_2(ValueN2, "InventoryAddItemExpiryOnServer");
			ValueN2 = gameData22;
			ValueN2.LegacyParameterData.ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN8 = default;
			dictionary["src"] = GetOther_2(ValueN2, key13);
			List<ProgressLoadService> objectVal27 = new List<ProgressLoadService>();
			string key52 = SuffixCommandIndex;
			AddPurhasedGadget(key52, GetPv_2(78, key52, dictionary, objectVal27));
		}

		internal void UpdateProgress_2(string key3, int id28)
		{
			ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager.Execute2(key3, id28);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["u"] = key3;
			dictionary["i"] = id28;
			ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager.PendingEventCommands.Add(dictionary);
		}

		internal void UpdateProgress_3(int id83, string key3)
		{
			ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager.Execute(id83, key3);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["a"] = id83;
			dictionary["u"] = key3;
			ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager.CompletedEventCommands.Add(dictionary);
		}

		internal void SendClanStorePromotionSendGenerateData()
		{
			if (ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager.PendingEventCommands.Count != 0 || ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager.CompletedEventCommands.Count != 0)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["g"] = ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager.PendingEventCommands.ToList();
				dictionary["d"] = ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager.CompletedEventCommands.ToList();
				UpdateCommandsID_6(CommandsID.ClanStorePromotionSendGenerateData, dictionary, ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager);
				ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager.PendingEventCommands.Clear();
				ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager.CompletedEventCommands.Clear();
			}
		}

		internal void SendClanStorePromotionReInit(int id143, string id25, WoodenEnum woodenEnum)
		{
			string text = id25;
			ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager.Execute3(id143, text, woodenEnum);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["s"] = id143;
			string key = "c";
			if (text == null)
			{
				text = "";
			}
			dictionary[key] = text;
			dictionary["d"] = (int)woodenEnum;
			UpdateCommandsID_6(CommandsID.ClanStorePromotionReInit, dictionary, ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager);
		}

		internal void SendClanStorePromotionSave(List<DisableManager> items13)
		{
			List<ClanStorePromotionSave> promotionSaves = new List<ClanStorePromotionSave>();
			items13.ForEach((DisableManager p) =>
			{
				promotionSaves.Add(new ClanStorePromotionSave(p));
			});
			ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager.Execute5(promotionSaves);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["s"] = ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager.Name;
			UpdateCommandsID_6(CommandsID.ClanStorePromotionSave, dictionary, ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager);
		}

		internal void SendClanStorePromotionClear()
		{
			ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager.Execute4();
			Dictionary<string, object> data4 = new Dictionary<string, object>();
			UpdateCommandsID_6(CommandsID.ClanStorePromotionClear, data4, ProgressVersionSlotManager.ProgressClanStorePromotionSlotManager);
		}

		internal void AddFinishingClanItemUpgrade(ProgressIndexManager.ProgressIndexManagerNested arg2)
		{
			if (arg2 != null && !ProgressVersionSlotManager.ProgressIndexManager.List.Contains(arg2))
			{
				ProgressVersionSlotManager.ProgressIndexManager.List.Add(arg2);
				Dictionary<object, object> dictionary = new Dictionary<object, object>();
				string key = "items";
				List<object> list = new List<object>();
				list.Add(arg2.GetObject());
				dictionary[key] = list;
				UpdateCommandsID_6(CommandsID.AddFinishingClanItemUpgrade, dictionary, ProgressVersionSlotManager.ProgressIndexManager);
			}
		}

		internal bool TryRemoveFinishingClanItemUpgrade(ProgressIndexManager.ProgressIndexManagerNested arg2)
		{
			if (arg2 != null)
			{
				bool result = ProgressVersionSlotManager.ProgressIndexManager.List.Remove(arg2);
				Dictionary<object, object> dictionary = new Dictionary<object, object>();
				string key = "items";
				List<object> list = new List<object>();
				list.Add(arg2.UniqueId);
				dictionary[key] = list;
				UpdateCommandsID_6(CommandsID.RemoveFinishingClanItemUpgrade, dictionary, ProgressVersionSlotManager.ProgressIndexManager);
				return result;
			}
			return false;
		}

		internal void SendClanWarV2StartSeason(int id143)
		{
			ProgressVersionSlotManager.ClanWarV2SlotManager.Execute(id143);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("i", id143);
			LogsSystemHelper ValueN22 = LogsSystemRuntimeManager.LogsSystemHelper;
			if (ValueN22 != null)
			{
				object arg = CommandsID.ClanWarV2StartSeason;
				string arg2 = Rilisoft.MiniJson.Json.Serialize(dictionary);
				ValueN22.LootBoxManager(LogsSystemNoLoggingType.Display, $"{arg}: {arg2}");
			}
			UpdateCommandsID_6(CommandsID.ClanWarV2StartSeason, dictionary, ProgressVersionSlotManager.ClanWarV2SlotManager);
		}

		internal void SendClanWarV2GeneratePersonalTaskIndexes(int id135, List<int> items3)
		{
			ProgressVersionSlotManager.ClanWarV2SlotManager.Value.Execute(id135, items3);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("d", id135);
			dictionary.Add("t", items3);
			LogsSystemHelper ValueN22 = LogsSystemRuntimeManager.LogsSystemHelper;
			if (ValueN22 != null)
			{
				object arg = CommandsID.ClanWarV2GeneratePersonalTaskIndexes;
				string arg2 = Rilisoft.MiniJson.Json.Serialize(dictionary);
				ValueN22.LootBoxManager(LogsSystemNoLoggingType.Display, $"{arg}: {arg2}");
			}
			UpdateCommandsID_6(CommandsID.ClanWarV2GeneratePersonalTaskIndexes, dictionary, ProgressVersionSlotManager.ClanWarV2SlotManager);
		}

		internal void SendClanWarV2GiveTaskReward(int id56)
		{
			ProgressVersionSlotManager.ClanWarV2SlotManager.Value.Execute2(id56);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("t", id56);
			LogsSystemHelper ValueN22 = LogsSystemRuntimeManager.LogsSystemHelper;
			if (ValueN22 != null)
			{
				object arg = CommandsID.ClanWarV2GiveTaskReward;
				string arg2 = Rilisoft.MiniJson.Json.Serialize(dictionary);
				ValueN22.LootBoxManager(LogsSystemNoLoggingType.Display, $"{arg}: {arg2}");
			}
			UpdateCommandsID_6(CommandsID.ClanWarV2GiveTaskReward, dictionary, ProgressVersionSlotManager.ClanWarV2SlotManager);
		}

		internal void SendClanWarV2SpentEventFuel(int id41, string key9)
		{
			ProgressVersionSlotManager.ClanWarV2SlotManager.Value.Execute4(id41, key9);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("e", id41);
			dictionary.Add("b", key9);
			LogsSystemHelper ValueN22 = LogsSystemRuntimeManager.LogsSystemHelper;
			if (ValueN22 != null)
			{
				object arg = CommandsID.ClanWarV2SpentEventFuel;
				string arg2 = Rilisoft.MiniJson.Json.Serialize(dictionary);
				ValueN22.LootBoxManager(LogsSystemNoLoggingType.Display, $"{arg}: {arg2}");
			}
			UpdateCommandsID_6(CommandsID.ClanWarV2SpentEventFuel, dictionary, ProgressVersionSlotManager.ClanWarV2SlotManager);
		}

		internal void SendClanWarV2SetGoblinCollectSilverAndShields(int id144, int id87)
		{
			ProgressVersionSlotManager.ClanWarV2SlotManager.Execute(id144, id87);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("s", ProgressVersionSlotManager.ClanWarV2SlotManager.Id);
			dictionary.Add("f", ProgressVersionSlotManager.ClanWarV2SlotManager.Id2);
			LogsSystemHelper ValueN22 = LogsSystemRuntimeManager.LogsSystemHelper;
			if (ValueN22 != null)
			{
				object arg = CommandsID.ClanWarV2SetGoblinCollectSilverAndShields;
				string arg2 = Rilisoft.MiniJson.Json.Serialize(dictionary);
				ValueN22.LootBoxManager(LogsSystemNoLoggingType.Display, $"{arg}: {arg2}");
			}
			UpdateCommandsID_6(CommandsID.ClanWarV2SetGoblinCollectSilverAndShields, dictionary, ProgressVersionSlotManager.ClanWarV2SlotManager);
		}

		internal void SendClanWarV2SetGoblinCollectSilverAndShields_2()
		{
			ProgressVersionSlotManager.ClanWarV2SlotManager.Execute2();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("s", 0);
			dictionary.Add("f", 0);
			LogsSystemHelper ValueN22 = LogsSystemRuntimeManager.LogsSystemHelper;
			if (ValueN22 != null)
			{
				object arg = CommandsID.ClanWarV2SetGoblinCollectSilverAndShields;
				string arg2 = Rilisoft.MiniJson.Json.Serialize(dictionary);
				ValueN22.LootBoxManager(LogsSystemNoLoggingType.Display, $"{arg}: {arg2}");
			}
			UpdateCommandsID_6(CommandsID.ClanWarV2SetGoblinCollectSilverAndShields, dictionary, ProgressVersionSlotManager.ClanWarV2SlotManager);
		}

		internal void SendClanWarV2SaveFlagRegistration()
		{
			ProgressVersionSlotManager.ClanWarV2SlotManager.Value.IsEnabled2 = true;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			LogsSystemHelper ValueN22 = LogsSystemRuntimeManager.LogsSystemHelper;
			if (ValueN22 != null)
			{
				object arg = CommandsID.ClanWarV2SaveFlagRegistration;
				string arg2 = Rilisoft.MiniJson.Json.Serialize(dictionary);
				ValueN22.LootBoxManager(LogsSystemNoLoggingType.Display, $"{arg}: {arg2}");
			}
			UpdateCommandsID_6(CommandsID.ClanWarV2SaveFlagRegistration, dictionary, ProgressVersionSlotManager.ClanWarV2SlotManager);
		}

		internal void SendClanWarV2GiveEndWarReward()
		{
			ProgressVersionSlotManager.ClanWarV2SlotManager.Value.IsEnabled = true;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			LogsSystemHelper ValueN22 = LogsSystemRuntimeManager.LogsSystemHelper;
			if (ValueN22 != null)
			{
				object arg = CommandsID.ClanWarV2GiveEndWarReward;
				string arg2 = Rilisoft.MiniJson.Json.Serialize(dictionary);
				ValueN22.LootBoxManager(LogsSystemNoLoggingType.Display, $"{arg}: {arg2}");
			}
			UpdateCommandsID_6(CommandsID.ClanWarV2GiveEndWarReward, dictionary, ProgressVersionSlotManager.ClanWarV2SlotManager);
		}

		internal void SendClanWarV2GiveEventBattleReward(List<string> items12)
		{
			ProgressVersionSlotManager.ClanWarV2SlotManager.Value.Execute3(items12);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("b", items12);
			LogsSystemHelper ValueN22 = LogsSystemRuntimeManager.LogsSystemHelper;
			if (ValueN22 != null)
			{
				object arg = CommandsID.ClanWarV2GiveEventBattleReward;
				string arg2 = Rilisoft.MiniJson.Json.Serialize(dictionary);
				ValueN22.LootBoxManager(LogsSystemNoLoggingType.Display, $"{arg}: {arg2}");
			}
			UpdateCommandsID_6(CommandsID.ClanWarV2GiveEventBattleReward, dictionary, ProgressVersionSlotManager.ClanWarV2SlotManager);
		}

		internal void SendClanWarV2SaveClanId(int id25)
		{
			ProgressVersionSlotManager.ClanWarV2SlotManager.Value.Name2 = id25;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("c", id25);
			LogsSystemHelper ValueN22 = LogsSystemRuntimeManager.LogsSystemHelper;
			if (ValueN22 != null)
			{
				object arg = CommandsID.ClanWarV2SaveClanId;
				string arg2 = Rilisoft.MiniJson.Json.Serialize(dictionary);
				ValueN22.LootBoxManager(LogsSystemNoLoggingType.Display, $"{arg}: {arg2}");
			}
			UpdateCommandsID_6(CommandsID.ClanWarV2SaveClanId, dictionary, ProgressVersionSlotManager.ClanWarV2SlotManager);
		}

		public string GetString_2(string key59)
		{
			string text = GetLvIndxKeyKey_2(key59);
			if (key59 == _cachedKey_2 && text == _cachedKey)
			{
				return _cachedKey_3;
			}
			return text;
		}

		private void UpdateProgress_4(string id73, bool flag11)
		{
			if (flag11 && !string.IsNullOrEmpty(id73))
			{
				string text = AccountCreatedManager.Name;
				string str = GetLvIndxKeyKey_2(text);
				string name = str;
				if (text == _cachedKey_2 && name == _cachedKey)
				{
					name = _cachedKey_3;
				}
				_cachedKey_3 = name;
				_cachedKey = id73;
				_cachedKey_2 = AccountCreatedManager.Name;
			}
			HandleLvIndxKey(id73);
		}

		internal void UpdateDictionarystring(Dictionary<string, object> objectVal24)
		{
			_isFlag = false;
			int num = 0;
			int? count = GetLcn(objectVal24);
			string format = "lcn login srv={0} cli={1}";
			int? index = count;
			string arg = ((!count.HasValue) ? "-" : index.Value.ToString());
			UpdateProgress_43(string.Format(format, arg, NextCommandIndex));
			if (index.HasValue)
			{
				NextCommandIndex = index.Value;
			}
		}

		private void UpdateDictionarystring_2(Dictionary<string, object> objectVal24)
		{
			int? num = GetLcn(objectVal24);
			int? count = num;
			if (num.HasValue && commands.Count == 0)
			{
				NextCommandIndex = count.Value;
			}
		}

		internal static int? GetLcn(Dictionary<string, object> objectVal24)
		{
			object value = null;
			int id146 = 0;
			if (objectVal24 != null && objectVal24.TryGetValue("lcn", out value))
			{
				object obj = value;
				if (obj != null && PathsManager.IsValid(Convert.ToString(obj), out id146))
				{
					int num = id146;
					if (num > 0)
					{
						return num;
					}
				}
			}
			return null;
		}

		internal static int GetIDictionary(IDictionary parameters3, int id36)
		{
			int num = id36;
			foreach (IDictionary item in GetIDictionary_3(parameters3))
			{
				num++;
				item["n"] = num;
			}
			return num;
		}

		internal static string GetIDictionary_2(IDictionary parameters3, IDictionary<int, string> stringVal2 = null)
		{
			IDictionaryEnumerator dictionaryEnumerator = null;
			int id146 = 0;
			SortedDictionary<int, string> sortedDictionary = new SortedDictionary<int, string>();
			object obj = default;
			foreach (IDictionary item in GetIDictionary_3(parameters3))
			{
				if (!item.Contains(hashesKey) || !(item[hashesKey] is IDictionary dictionary))
				{
					continue;
				}
				dictionaryEnumerator = dictionary.GetEnumerator();
				try
				{
					while (dictionaryEnumerator.MoveNext())
					{
						if (PathsManager.IsValid(Convert.ToString(((DictionaryEntry)dictionaryEnumerator.Current).Key), out id146))
						{
							sortedDictionary[id146] = Convert.ToString(obj);
						}
					}
				}
				finally
				{
					(dictionaryEnumerator as IDisposable).Dispose();
				}
			}
			if (sortedDictionary.Count != 0)
			{
				if (stringVal2 != null)
				{
					foreach (KeyValuePair<int, string> item2 in stringVal2)
					{
						int key = item2.Key;
						if (sortedDictionary.ContainsKey(key))
						{
							sortedDictionary[key] = (string)obj;
						}
					}
				}
				Func<KeyValuePair<int, string>, string> selector = (KeyValuePair<int, string> slotHash) => $"{slotHash.Key}:{slotHash.Value}";
				return ProgressHelper6.GetString(string.Join(";", sortedDictionary.Select(selector)));
			}
			return null;
		}

		internal static bool CheckIDictionary(IDictionary parameters3)
		{
			int num = Convert.ToInt32(parameters3[idKey]);
			if (num == 63)
			{
				return false;
			}
			return !(_setInt.Contains(num) );
		}

		internal static Dictionary<object, object> GetPv(Dictionary<object, object> parameters3, string key50, string key17)
		{
			parameters3.Remove(indexKey);
			parameters3[commandIndexKey] = key50;
			parameters3["u"] = new int[0];
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			object value = 63;
			dictionary.Add(idKey, value);
			dictionary.Add(indexKey, key17);
			dictionary.Add("pv", 2);
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			List<Dictionary<object, object>> list = new List<Dictionary<object, object>>();
			list.Add(parameters3);
			dictionary2.Add("c", list);
			dictionary.Add(parametersKey, dictionary2);
			return dictionary;
		}

		private void UpdateDictionaryobject(string key50, Dictionary<object, object> parameters3)
		{
			string text = SuffixCommandIndex;
			Dictionary<string, List<string>> dictionary = _field_6;
			List<string> list = new List<string>();
			list.Add(key50);
			dictionary[text] = list;
			AddPurhasedGadget(text, GetPv(parameters3, key50, text));
		}

		private static List<IDictionary> GetIDictionary_3(IDictionary parameters3)
		{
			if (Convert.ToInt32(parameters3[idKey]) == 63)
			{
				List<IDictionary> list = new List<IDictionary>();
				if (!(parameters3[parametersKey] is IDictionary dictionary))
				{
					return list;
				}
				if (!dictionary.Contains("c"))
				{
					return list;
				}
				if (!(dictionary["c"] is IEnumerable enumerable))
				{
					return list;
				}
				IEnumerator enumerator = enumerable.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (enumerator.Current is IDictionary item)
					{
						list.Add(item);
					}
				}
				if (!(enumerator is IDisposable disposable))
				{
					return list;
				}
				disposable.Dispose();
				return list;
			}
			return new List<IDictionary>();
		}

		private void HandleSc(Dictionary<object, object> parameters3)
		{
			NextCommandIndex = GetIDictionary(parameters3, NextCommandIndex);
			ProgressUtDiSlManager ValueN2 = ProgressVersionSlotManager.ProgressUtDiSlManager;
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary.Add(ValueN2.GetInt(), ValueN2.GetString2(_setInt_2));
			string text = GetIDictionary_2(parameters3, dictionary);
			if (text != null)
			{
				parameters3["sc"] = text;
			}
		}

		internal static List<string> GetIDictionarystring(string id73, IDictionary<string, List<string>> items35)
		{
			List<string> value = null;
			List<string> list = default;
			if (items35.TryGetValue(id73, out value))
			{
				list = value.ToList();
			}
			else
			{
				list = new List<string>();
				list.Add(id73);
			}
			list.Reverse();
			return list;
		}

		private void HandleRb(string id73)
		{
			string text = id73;
			UpdateIEnumerablestring(GetIDictionarystring(text, _field_6), (int _) => false);
			if (string.IsNullOrEmpty(text))
			{
				text = "-";
			}
			else if (text.Length > 6)
			{
				text = text.Substring(0, 6);
			}
			UpdateProgress_43("rb " + text);
		}

		private void UpdateIEnumerablestring(IEnumerable<string> items8, Func<int, bool> boolVal2)
		{
			Dictionary<ProgressLoadService, string[]> value = null;
			IEnumerator<string> enumerator = items8.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!_field_7.TryGetValue(enumerator.Current, out value))
				{
					continue;
				}
				using (Dictionary<ProgressLoadService, string[]>.Enumerator enumerator2 = value.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						KeyValuePair<ProgressLoadService, string[]> current2 = enumerator2.Current;
						ProgressLoadService key = enumerator2.Current.Key;
						KeyValuePair<ProgressLoadService, string[]> keyValuePair = current2;
						if (!boolVal2(key.GetInt()))
						{
							ProgressLoadService key2 = keyValuePair.Key;
							string GetObject = keyValuePair.Value[0];
							ProgressLoadService progressLoadService2 = key2;
							progressLoadService2.Execute3(progressLoadService2.GetObject(GetObject));
							progressLoadService2.Execute();
						}
					}
				}
			}
			enumerator?.Dispose();
		}

		private bool IsCause(uint index2, string id73, Dictionary<string, object> objectVal24)
		{
			string text = id73;
			object value = null;
			if (index2 == 1411)
			{
				if (!_isFlag)
				{
					_isFlag = true;
					string str = ((!objectVal24.TryGetValue("cause", out value)) ? string.Empty : Convert.ToString(value));
					UnityEngine.Debug.LogWarning($"[Progress] update_progress 1411 state_diverged cause={str} i={text} lcn={GetLcn(objectVal24)} n={NextCommandIndex}");
					AsyncTaskMethodBuilder.Execute("[Progress] update_progress state_diverged cause=" + str + " i=" + text);
					if (string.IsNullOrEmpty(text))
					{
						text = "-";
					}
					else if (text.Length > 6)
					{
						text = text.Substring(0, 6);
					}
					UpdateProgress_43("sd " + text + " " + str);
					if (_cachedKey_4 == null)
					{
						object arg = 1411u;
						_cachedKey_4 = GetString_4($"fail{arg} {str}");
					}
					isLastIndexChecked = false;
					UpdateProgress_41();
					UpdateProgress_30();
					UpdateProgress_29();
					ReplacedManager.Execute("state_diverged " + str);
					return true;
				}
				return true;
			}
			return false;
		}

		internal void SendConfrontationEventStartSeason(int id72)
		{
			if (ProgressVersionSlotManager.ProgressConfrontationEventSlotManager.Execute(id72))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("i", id72);
				UpdateCommandsID_6(CommandsID.ConfrontationEventStartSeason, dictionary, ProgressVersionSlotManager.ProgressConfrontationEventSlotManager);
			}
		}

		internal void SendConfrontationEventEndSeason(int id72)
		{
			if (ProgressVersionSlotManager.ProgressConfrontationEventSlotManager.Execute2(id72))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("i", id72);
				UpdateCommandsID_6(CommandsID.ConfrontationEventEndSeason, dictionary, ProgressVersionSlotManager.ProgressConfrontationEventSlotManager);
			}
		}

		internal void SendConfrontationEventAcceptEvent()
		{
			if (ProgressVersionSlotManager.ProgressConfrontationEventSlotManager.IsValid2())
			{
				Dictionary<string, object> data4 = new Dictionary<string, object>();
				UpdateCommandsID_6(CommandsID.ConfrontationEventAcceptEvent, data4, ProgressVersionSlotManager.ProgressConfrontationEventSlotManager);
			}
		}

		internal void SendConfrontationEventUpdateLastTimePresentationBanner(int id67)
		{
			if (ProgressVersionSlotManager.ProgressConfrontationEventSlotManager.IsValid(id67))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("t", id67);
				UpdateCommandsID_6(CommandsID.ConfrontationEventUpdateLastTimePresentationBanner, dictionary, ProgressVersionSlotManager.ProgressConfrontationEventSlotManager);
			}
		}

		internal void SendConfrontationEventUpdateLastTimeFirstBanner(int id67)
		{
			if (ProgressVersionSlotManager.ProgressConfrontationEventSlotManager.IsValid2(id67))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("t", id67);
				UpdateCommandsID_6(CommandsID.ConfrontationEventUpdateLastTimeFirstBanner, dictionary, ProgressVersionSlotManager.ProgressConfrontationEventSlotManager);
			}
		}

		internal void SendConfrontationEventUpdateLastTimeEndBanner(int id67)
		{
			if (ProgressVersionSlotManager.ProgressConfrontationEventSlotManager.IsValid4(id67))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("t", id67);
				UpdateCommandsID_6(CommandsID.ConfrontationEventUpdateLastTimeEndBanner, dictionary, ProgressVersionSlotManager.ProgressConfrontationEventSlotManager);
			}
		}

		internal void SendConfrontationEventUpdateLastTimeAboutToEndBanner(int id67)
		{
			if (ProgressVersionSlotManager.ProgressConfrontationEventSlotManager.IsValid3(id67))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("t", id67);
				UpdateCommandsID_6(CommandsID.ConfrontationEventUpdateLastTimeAboutToEndBanner, dictionary, ProgressVersionSlotManager.ProgressConfrontationEventSlotManager);
			}
		}

		internal void SendConfrontationEventUpdateStateTutorial(bool id146)
		{
			if (ProgressVersionSlotManager.ProgressConfrontationEventSlotManager.IsValid5(id146))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("v", id146 ? 1 : 0);
				UpdateCommandsID_6(CommandsID.ConfrontationEventUpdateStateTutorial, dictionary, ProgressVersionSlotManager.ProgressConfrontationEventSlotManager);
			}
		}

		internal void UpdateProgress_5()
		{
		}

		internal void SendConfrontationEventGiveEventRewards(int id58, List<LegacyParameterData> items16)
		{
			if (ProgressVersionSlotManager.ProgressConfrontationEventSlotManager.IsValid6(id58, items16))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("i", id58);
				UpdateCommandsID_6(CommandsID.ConfrontationEventGiveEventRewards, dictionary, ProgressVersionSlotManager.ProgressConfrontationEventSlotManager);
			}
		}

		internal void SendConfrontationEventV2StartSeason(string id41, int id72)
		{
			if (ProgressVersionSlotManager.ProgressConfrontationEventV2SlotManager.Execute(id41, id72))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("ei", id41);
				dictionary.Add("ci", id72);
				UpdateCommandsID_6(CommandsID.ConfrontationEventV2StartSeason, dictionary, ProgressVersionSlotManager.ProgressConfrontationEventV2SlotManager);
			}
		}

		internal void SendConfrontationEventV2EndSeason(string id41)
		{
			if (ProgressVersionSlotManager.ProgressConfrontationEventV2SlotManager.IsValid(id41))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("i", id41);
				UpdateCommandsID_6(CommandsID.ConfrontationEventV2EndSeason, dictionary, ProgressVersionSlotManager.ProgressConfrontationEventV2SlotManager);
			}
		}

		internal void SendConfrontationEventV2AcceptEvent(string id41)
		{
			if (ProgressVersionSlotManager.ProgressConfrontationEventV2SlotManager.IsValid2(id41))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("i", id41);
				UpdateCommandsID_6(CommandsID.ConfrontationEventV2AcceptEvent, dictionary, ProgressVersionSlotManager.ProgressConfrontationEventV2SlotManager);
			}
		}

		internal void SendConfrontationEventV2ShowBanner(string id41, ConfrontationEventV2InfoType confrontationEvent)
		{
			if (ProgressVersionSlotManager.ProgressConfrontationEventV2SlotManager.IsValid3(id41, confrontationEvent))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = id41;
				dictionary["b"] = (int)confrontationEvent;
				UpdateCommandsID_6(CommandsID.ConfrontationEventV2ShowBanner, dictionary, ProgressVersionSlotManager.ProgressConfrontationEventV2SlotManager);
			}
		}

		internal void SendConfrontationEventV2CollectRewards(string id41, int id58)
		{
			if (ProgressVersionSlotManager.ProgressConfrontationEventV2SlotManager.IsValid4(id41, id58))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = id41;
				dictionary["p"] = id58;
				UpdateCommandsID_6(CommandsID.ConfrontationEventV2CollectRewards, dictionary, ProgressVersionSlotManager.ProgressConfrontationEventV2SlotManager);
			}
		}

		internal void SendConstructableAdsOffersGenerate(int id108)
		{
			ProgressVersionSlotManager.ProgressConstructableAdsOffersSlotManager.Execute(id108);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id108;
			UpdateCommandsID_6(CommandsID.ConstructableAdsOffersGenerate, dictionary, ProgressVersionSlotManager.ProgressConstructableAdsOffersSlotManager);
		}

		internal void SendConstructableAdsOffersSelectItem(int id108, int id34, LegacyParameterData legacyParameterDat5)
		{
			ClanBuildingDescriptor gameHelper172 = ProgressVersionSlotManager.ProgressConstructableAdsOffersSlotManager.GetGameHelper17(id108);
			if (gameHelper172 != null)
			{
				LegacyParameterData ValueN2 = legacyParameterDat5;
				gameHelper172.Execute(id34, ValueN2);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = id108;
				dictionary["s"] = id34;
				ValueN2 = legacyParameterDat5;
				dictionary["r"] = ValueN2.GetString();
				UpdateCommandsID_6(CommandsID.ConstructableAdsOffersSelectItem, dictionary, ProgressVersionSlotManager.ProgressConstructableAdsOffersSlotManager);
			}
		}

		internal void SendConstructableAdsOffersIncrementWatchedVideoCount(int id108, long timestamp13)
		{
			ClanBuildingDescriptor gameHelper172 = ProgressVersionSlotManager.ProgressConstructableAdsOffersSlotManager.GetGameHelper17(id108);
			if (gameHelper172 != null)
			{
				gameHelper172.Id4++;
				gameHelper172.Id3 = timestamp13;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = id108;
				dictionary["c"] = gameHelper172.Id4;
				dictionary["t"] = timestamp13;
				UpdateCommandsID_6(CommandsID.ConstructableAdsOffersIncrementWatchedVideoCount, dictionary, ProgressVersionSlotManager.ProgressConstructableAdsOffersSlotManager);
			}
		}

		internal void SendConstructableOffersSaveGeneratedOffers(Dictionary<int, EventRewardEntry> arg4, int id116)
		{
			ProgressVersionSlotManager.ProgressConstructableOffersSlotManager.Id = id116;
			ProgressVersionSlotManager.ProgressConstructableOffersSlotManager.Execute(arg4);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["v"] = id116;
			dictionary["o"] = ProgressVersionSlotManager.ProgressConstructableOffersSlotManager.GetObject();
			UpdateCommandsID_6(CommandsID.ConstructableOffersSaveGeneratedOffers, dictionary, ProgressVersionSlotManager.ProgressConstructableOffersSlotManager);
		}

		internal void SendConstructableOffersSelectItemInCell(int id52, int id92, LegacyParameterData legacyParameterDat5)
		{
			ProgressConstructableOffersSlotManager progressConstructableOffersSlotManager2 = ProgressVersionSlotManager.ProgressConstructableOffersSlotManager;
			LegacyParameterData ValueN2 = legacyParameterDat5;
			progressConstructableOffersSlotManager2.Execute2(id52, id92, ValueN2);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["o"] = id52;
			dictionary["c"] = id92;
			ValueN2 = legacyParameterDat5;
			dictionary["i"] = ValueN2.GetString();
			UpdateCommandsID_6(CommandsID.ConstructableOffersSelectItemInCell, dictionary, ProgressVersionSlotManager.ProgressConstructableOffersSlotManager);
		}

		internal void SendConstructableOffersIncrementPurchasedCount(int id52)
		{
			ProgressVersionSlotManager.ProgressConstructableOffersSlotManager.Execute4(id52);
			ProgressVersionSlotManager.ProgressConstructableOffersSlotManager.Execute3(id52);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["o"] = id52;
			UpdateCommandsID_6(CommandsID.ConstructableOffersIncrementPurchasedCount, dictionary, ProgressVersionSlotManager.ProgressConstructableOffersSlotManager);
		}

		internal void SendConstructableOffersViewBanner(int id67)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (ProgressVersionSlotManager.ProgressConstructableOffersSlotManager.IsValid5(id67))
			{
				dictionary[ProgressConstructableOffersSlotManager.T] = id67;
			}
			if (dictionary.Count != 0)
			{
				UpdateCommandsID_6(CommandsID.ConstructableOffersViewBanner, dictionary, ProgressVersionSlotManager.ProgressConstructableOffersSlotManager);
			}
		}

		internal void SendConstructableOffersViewPresentationBanner(int id67)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (ProgressVersionSlotManager.ProgressConstructableOffersSlotManager.IsValid(id67))
			{
				dictionary[ProgressConstructableOffersSlotManager.T] = id67;
			}
			if (dictionary.Count != 0)
			{
				UpdateCommandsID_6(CommandsID.ConstructableOffersViewPresentationBanner, dictionary, ProgressVersionSlotManager.ProgressConstructableOffersSlotManager);
			}
		}

		internal void UpdateLegacyParameterData_2(string key29, int id34, LegacyParameterData legacyParameterDat3, TypeService commandSourceTag)
		{
			int num = id34;
			if (!string.IsNullOrEmpty(key29))
			{
				UpdateUtilityKey(UtilityKey.ContentPoolResolutions);
				Dictionary<string, object> dictionary = GetObject_4(key29);
				Dictionary<string, object> dictionary2 = GetDictionarystring(dictionary, "r");
				dictionary2[num.ToString(CultureInfo.InvariantCulture)] = GetLegacyParameterData_2(legacyParameterDat3);
				if (commandSourceTag != null && commandSourceTag.IsValid())
				{
					Dictionary<string, object> dictionary3 = GetDictionarystring(dictionary, "s");
					string key = num.ToString(CultureInfo.InvariantCulture);
					object arg = (int)commandSourceTag.CommandRequestStatus;
					dictionary3[key] = $"{arg}:{commandSourceTag.Detail}";
				}
				long count = PixelTime.Id;
				if (count > 0L)
				{
					dictionary["t"] = count;
				}
				_isFlag_2 = true;
			}
		}

		internal void UpdateLegacyParameterData_3(string key29, string key49, LegacyParameterData legacyParameterDat3)
		{
			if (!string.IsNullOrEmpty(key29) && !string.IsNullOrEmpty(key49))
			{
				UpdateUtilityKey(UtilityKey.ContentPoolResolutions);
				Dictionary<string, object> objectVal7 = GetObject_4(key29);
				GetDictionarystring(objectVal7, "l")[key49] = GetLegacyParameterData_2(legacyParameterDat3);
				UpdateDictionarystring_3(objectVal7);
				_isFlag_2 = true;
			}
		}

		internal bool CheckBool(string key29)
		{
			string s = null;
			object value = null;
			long result = 0L;
			Dictionary<string, object> dictionary = GetObject_3(key29);
			if (dictionary != null && dictionary.TryGetValue("i", out value))
			{
				object obj = value;
				if (obj != null)
				{
					s = obj.ToString();
				}
				if (long.TryParse(s, out result))
				{
					return (ulong)result > 0uL;
				}
			}
			return false;
		}

		internal void UpdateProgress_6(string key29)
		{
			if (string.IsNullOrEmpty(key29))
			{
				return;
			}
			string s = null;
			object value = null;
			long result = 0L;
			Dictionary<string, object> dictionary = GetObject_3(key29);
			if (dictionary != null && dictionary.TryGetValue("i", out value))
			{
				if (value != null)
				{
					s = default;
				}
				if (long.TryParse(s, out result) && (ulong)result > 0uL)
				{
					return;
				}
			}
			UpdateUtilityKey(UtilityKey.ContentPoolResolutions);
			Dictionary<string, object> dictionary2 = GetObject_4(key29);
			value = 1;
			dictionary2["i"] = 1;
			UpdateDictionarystring_3(dictionary2);
			_isFlag_2 = true;
		}

		internal void UpdateProgress_7(string key29)
		{
			if (_isFlag_2)
			{
				UpdateUtilityDictionaryValue();
				_isFlag_2 = false;
			}
		}

		internal void UpdateProgress_8(string key29)
		{
			if (!string.IsNullOrEmpty(key29))
			{
				Dictionary<string, object> dictionary = GetObject();
				if (dictionary != null && dictionary.Remove(key29))
				{
					UpdateUtilityDictionaryValue();
					_isFlag_2 = false;
				}
			}
		}

		internal void UpdateICollectionstring(ICollection<string> iCollection2)
		{
			if (iCollection2 == null || iCollection2.Count == 0)
			{
				return;
			}
			Dictionary<string, object> dictionary = GetObject();
			if (dictionary == null)
			{
				return;
			}
			long num = 0L;
			foreach (string item in iCollection2)
			{
				if (!string.IsNullOrEmpty(item) && dictionary.Remove(item))
				{
					num = 1L;
				}
			}
			if (num != 0L)
			{
				UpdateUtilityDictionaryValue();
				_isFlag_2 = false;
			}
		}

		private void UpdateUtilityDictionaryValue()
		{
			ProgressVersionSlotManager.ProgressUtDiSlManager.Execute2(UtilityKey.ContentPoolResolutions);
			Dictionary<string, object> dictionary = GetObject();
			if (dictionary != null)
			{
				Dictionary<string, object> value = GetDictionarystring_3(dictionary);
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				string key = 1.ToString();
				Dictionary<int, object> dictionary3 = new Dictionary<int, object>();
				dictionary3.Add(278, value);
				dictionary2.Add(key, dictionary3);
				UpdateCommandsID_6(CommandsID.UpdateUtilityDictionaryValue, dictionary2, ProgressVersionSlotManager.ProgressUtDiSlManager);
			}
		}

		internal bool Checkout(string key29, int id34, out LegacyParameterData legacyParameterDat3)
		{
			legacyParameterDat3 = default;
			int num = id34;
			legacyParameterDat3.CompareToStruct = default;
			string key47 = null;
			legacyParameterDat3.ValueItem = null;
			Dictionary<string, object> objectVal25 = null;
			legacyParameterDat3.ValueItem2 = default;
			object value = null;
			if (Checkout_4(key29, "r", out objectVal25))
			{
				if (objectVal25.TryGetValue(num.ToString(CultureInfo.InvariantCulture), out value))
				{
					object obj = value;
					if (obj != null)
					{
						key47 = obj.ToString();
					}
					legacyParameterDat3 = LegacyParameterData.Call(key47);
					return legacyParameterDat3.IsValid;
				}
			}
			return false;
		}

		internal bool Checkout_2(string key29, int id34, out TypeService commandSourceTag)
		{
			commandSourceTag = default;
			int num = id34;
			Dictionary<string, object> objectVal25 = null;
			object value = null;
			commandSourceTag = null;
			if (Checkout_4(key29, "s", out objectVal25))
			{
				if (objectVal25.TryGetValue(num.ToString(CultureInfo.InvariantCulture), out value))
				{
					string text = value?.ToString();
					int result = 0;
					commandSourceTag = null;
					if (!string.IsNullOrEmpty(text))
					{
						int count = text.IndexOf(':');
						if (count >= 0 && int.TryParse(text.Substring(0, count), out result))
						{
							string CommandIndex = text.Substring(count + 1);
							commandSourceTag = new TypeService((LootBoxEnum)result, CommandIndex);
							return commandSourceTag.IsValid();
						}
					}
				}
			}
			return false;
		}

		internal bool Checkout_3(string key29, string key49, out LegacyParameterData legacyParameterDat3)
		{
			legacyParameterDat3 = default;
			string key47 = null;
			legacyParameterDat3.CompareToStruct = default;
			legacyParameterDat3.ValueItem = null;
			Dictionary<string, object> objectVal25 = null;
			legacyParameterDat3.ValueItem2 = default;
			object value = null;
			if (!string.IsNullOrEmpty(key49) && Checkout_4(key29, "l", out objectVal25) && objectVal25.TryGetValue(key49, out value))
			{
				object obj = value;
				if (obj != null)
				{
					key47 = obj.ToString();
				}
				legacyParameterDat3 = LegacyParameterData.Call(key47);
				return legacyParameterDat3.IsValid;
			}
			return false;
		}

		internal List<string> GetListstring()
		{
			object obj = ProgressVersionSlotManager.ProgressUtDiSlManager.GetInt(UtilityKey.ContentPoolResolutions);
			if (obj is Dictionary<string, object>)
			{
				return new List<string>(((Dictionary<string, object>)obj).Keys);
			}
			return new List<string>();
		}

		internal List<string> GetListstring_2(long timestamp10)
		{
			object value = null;
			long result = 0L;
			long ValueItem = 0L;
			List<string> list = new List<string>();
			Dictionary<string, object> dictionary = GetObject();
			if (dictionary == null)
			{
				return list;
			}
			using (Dictionary<string, object>.Enumerator enumerator = dictionary.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, object> current = enumerator.Current;
					object value2 = enumerator.Current.Value;
					KeyValuePair<string, object> keyValuePair = current;
					if (value2 is Dictionary<string, object>)
					{
						if (value2 != null && ((Dictionary<string, object>)value2).TryGetValue("t", out value))
						{
							string s = value?.ToString();
							if (long.TryParse(s, out result))
							{
								if (result < timestamp10)
								{
									list.Add(keyValuePair.Key);
								}
								continue;
							}
						}
					}
					string key = keyValuePair.Key;
					if (ContentPoolEventManager.IsValid(key, out ValueItem) && ValueItem < timestamp10)
					{
						list.Add(key);
					}
				}
				return list;
			}
		}

		private Dictionary<string, object> GetObject()
		{
			object obj = ProgressVersionSlotManager.ProgressUtDiSlManager.GetInt(UtilityKey.ContentPoolResolutions);
			Dictionary<string, object> result = null;
			if (obj != null)
			{
				bool flag = true;
				if (!(obj is Dictionary<string, object>))
				{
					flag = false;
				}
				result = (flag ? ((Dictionary<string, object>)obj) : null);
			}
			return result;
		}

		private Dictionary<string, object> GetObject_2()
		{
			Dictionary<string, object> dictionary = GetObject();
			if (dictionary == null)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				ProgressVersionSlotManager.ProgressUtDiSlManager.Execute2(UtilityKey.ContentPoolResolutions, dictionary2);
				dictionary = dictionary2;
			}
			return dictionary;
		}

		private Dictionary<string, object> GetObject_3(string key29)
		{
			Dictionary<string, object> result = null;
			object value = null;
			if (!string.IsNullOrEmpty(key29))
			{
				Dictionary<string, object> dictionary = GetObject();
				if (dictionary != null && dictionary.TryGetValue(key29, out value))
				{
					object obj = value;
					if (obj != null)
					{
						bool flag = true;
						if (!(obj is Dictionary<string, object>))
						{
							flag = false;
						}
						result = (flag ? ((Dictionary<string, object>)obj) : null);
					}
					return result;
				}
			}
			return null;
		}

		private Dictionary<string, object> GetObject_4(string key29)
		{
			object value = null;
			Dictionary<string, object> dictionary = GetObject();
			Dictionary<string, object> dictionary2 = dictionary;
			if (dictionary == null)
			{
				dictionary2 = new Dictionary<string, object>();
				ProgressVersionSlotManager.ProgressUtDiSlManager.Execute2(UtilityKey.ContentPoolResolutions, dictionary2);
			}
			if (dictionary2.TryGetValue(key29, out value))
			{
				object obj = value;
				if (obj is Dictionary<string, object> && obj != null)
				{
					return (Dictionary<string, object>)obj;
				}
			}
			return (Dictionary<string, object>)(dictionary2[key29] = new Dictionary<string, object>());
		}

		private bool Checkout_4(string key29, string key39, out Dictionary<string, object> objectVal25)
		{
			objectVal25 = default;
			Dictionary<string, object> dictionary = null;
			object value = null;
			objectVal25 = null;
			Dictionary<string, object> dictionary2 = GetObject_3(key29);
			if (dictionary2 != null && dictionary2.TryGetValue(key39, out value))
			{
				object obj = value;
				if (obj == null)
				{
					objectVal25 = dictionary;
				}
				else
				{
					int num = 1;
					int count = num;
					if (!(obj is Dictionary<string, object>))
					{
						count = 0;
					}
					Dictionary<string, object> dictionary3 = ((count != 0) ? ((Dictionary<string, object>)obj) : null);
					objectVal25 = dictionary3;
					if (!(obj is Dictionary<string, object>))
					{
						num = 0;
					}
					if (num == 0)
					{
						dictionary = null;
					}
					else
					{
						dictionary = (Dictionary<string, object>)obj;
					}
				}
				return objectVal25 != null;
			}
			return false;
		}

		private static Dictionary<string, object> GetDictionarystring(Dictionary<string, object> objectVal7, string key39)
		{
			object value = null;
			if (objectVal7.TryGetValue(key39, out value))
			{
				object obj = value;
				if (obj is Dictionary<string, object> && obj != null)
				{
					return (Dictionary<string, object>)obj;
				}
			}
			return (Dictionary<string, object>)(objectVal7[key39] = new Dictionary<string, object>());
		}

		private static string GetLegacyParameterData_2(LegacyParameterData legacyParameterDat4)
		{
			object arg = legacyParameterDat4.CommandRequestStatus;
			string arg2 = legacyParameterDat4.Detail;
			SaltedInt ValueItem2 = legacyParameterDat4.ValueItem2;
			LegacyParameterData legacyParameterDat5 = legacyParameterDat4;
			legacyParameterDat5.ValueItem = legacyParameterDat4.ValueItem;
			legacyParameterDat5.ValueItem2 = ValueItem2;
			object arg3 = legacyParameterDat5.GetInt();
			return $"{arg}:{arg2}:{arg3}";
		}

		private static string GetTypeService(TypeService commandSourceTag)
		{
			return $"{(int)commandSourceTag.CommandRequestStatus}:{commandSourceTag.Detail}";
		}

		private static bool Checkout_5(string key47, out TypeService commandSourceTag)
		{
			commandSourceTag = default;
			int result = 0;
			commandSourceTag = null;
			if (!string.IsNullOrEmpty(key47))
			{
				int num = key47.IndexOf(':');
				if (num >= 0 && int.TryParse(key47.Substring(0, num), out result))
				{
					string CommandIndex = key47.Substring(num + 1);
					commandSourceTag = new TypeService((LootBoxEnum)result, CommandIndex);
					return commandSourceTag.IsValid();
				}
			}
			return false;
		}

		private static void UpdateDictionarystring_3(Dictionary<string, object> objectVal7)
		{
			long num = PixelTime.Id;
			if (num > 0L)
			{
				objectVal7["t"] = num;
			}
		}

		internal static void UpdateLegacyParameterData_4(LegacyParameterData legacyParameterDat)
		{
			if (!string.IsNullOrEmpty(legacyParameterDat.Detail) && legacyParameterDat.Value > 0)
			{
				ProgressUpdater.OnCurrencySpent?.Invoke(new CurrencyEventArgs(legacyParameterDat.Detail, legacyParameterDat.Value, isValid: false));
			}
		}

		internal static void HandleOnServerChangeCurrencySubscriber(Dictionary<string, int> intVal4, Dictionary<string, int> intVal)
		{
			Action<CurrencyEventArgs> action = ProgressUpdater.OnCurrencyChanged;
			Action<CurrencyEventArgs> action2 = action;
			if (action == null)
			{
				return;
			}
			List<CurrencyEventArgs>.Enumerator enumerator = GetDictionarystring_2(intVal4, intVal).GetEnumerator();
			while (enumerator.MoveNext())
			{
				CurrencyEventArgs currencyEventArgs2 = enumerator.Current;
				CurrencyEventArgs currencyEventArgs3 = currencyEventArgs2;
				Delegate[] invocationList = action.GetInvocationList();
				Delegate[] array = invocationList;
				int num = 0;
				int count = 0;
				while (num < array.Length)
				{
					Delegate obj = array[num];
					try
					{
						(obj as Action<CurrencyEventArgs>)(currencyEventArgs2);
						num++;
						count = num;
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.LogError("onServerChangeCurrency subscriber exception " + ex.ToString());
						action = action2;
						currencyEventArgs2 = currencyEventArgs3;
						array = invocationList;
						num = count + 1;
						count = num;
					}
				}
			}
		}

		internal static List<CurrencyEventArgs> GetDictionarystring_2(Dictionary<string, int> intVal4, Dictionary<string, int> intVal)
		{
			int value = 0;
			List<CurrencyEventArgs> list = new List<CurrencyEventArgs>();
			foreach (var entry in intVal)
			{
				KeyValuePair<string, int> keyValuePair = entry;
				intVal4.TryGetValue(entry.Key, out value);
				long num = keyValuePair.Value;
				int count = value;
				if (num != count)
				{
					int id98 = (int)num - count;
					list.Add(new CurrencyEventArgs(keyValuePair.Key, id98, isValid: false));
				}
			}
			using (Dictionary<string, int>.Enumerator enumerator2 = intVal4.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					KeyValuePair<string, int> current2 = enumerator2.Current;
					string key = enumerator2.Current.Key;
					int value2 = enumerator2.Current.Value;
					KeyValuePair<string, int> keyValuePair = current2;
					if (value2 != 0)
					{
						string key60 = key;
						if (!intVal.ContainsKey(key))
						{
							list.Add(new CurrencyEventArgs(key60, -keyValuePair.Value, isValid: false));
						}
					}
				}
				return list;
			}
		}

		internal bool TrySpendCurrency(string key60, int id105, SpendCurrencyCause key26, GameData3 gameData3 = default)
		{
			if (id105 >= 0)
			{
				if (id105 != 0)
				{
					if (!(key60 == "Real"))
					{
						UpdateSnapshotCause(SnapshotCause.SpendCurrency);
						int num = ProgressVersionSlotManager.ProgressErrManager.GetInt2(key60);
						int count = ((num >= id105) ? id105 : num);
						ProgressVersionSlotManager.ProgressErrManager.Execute(key60, num - count);
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary.Add("c", ProgressErrManager.GetString(key60));
						dictionary.Add("v", count);
						dictionary.Add("ca", (int)key26);
						UpdateCommandsID_6(CommandsID.SpendCurrency, dictionary, ProgressVersionSlotManager.ProgressErrManager);
						int index = id105 - count;
						if (index > 0)
						{
							int Execute = ProgressVersionSlotManager.ProgressErrManager.GetInt(key60) - index;
							ProgressVersionSlotManager.ProgressErrManager.Execute2(key60, Execute);
							Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
							dictionary2.Add("c", key60);
							dictionary2.Add("v", index);
							dictionary2.Add("ca", (int)key26);
							UpdateCommandsID_6(CommandsID.SpendCurrency, dictionary2, ProgressVersionSlotManager.ProgressErrManager);
						}
						ProgressUpdater.OnCurrencySpent?.Invoke(new CurrencyEventArgs(key60, id105, isValid: false, AddCurrencyCause.None, key26));
						if (key26 != SpendCurrencyCause.ClanLootBoxPurchaseInStorePromotion)
						{
							InhouseAnalytics GetColor = InhouseAnalytics.Instance;
							string commandSourceTag = key26.ToString();
							GetColor.Execute2(id105, index, count, key60, commandSourceTag);
						}
						else
						{
							for (int i = 0; i < InhouseAnalytics.Instance.Id; i++)
							{
								InhouseAnalytics getColor2 = InhouseAnalytics.Instance;
								int Id = InhouseAnalytics.Instance.Id;
								string commandSourceTag2 = SpendCurrencyCause.ClanLootBoxPurchaseInStorePromotion.ToString();
								getColor2.Execute2(id105 / Id, index, count, key60, commandSourceTag2);
							}
							InhouseAnalytics.Instance.Id = 0;
						}
						UpdateDictionarystring_8();
						return true;
					}
					return false;
				}
				return true;
			}
			throw new Exception("Trying to spend negative value of currency " + key60);
		}

		internal CommandSourceScope GetCommandSourceScope(string key6, string CommandIndex, int? id38 = null)
		{
			List<CommandSourceTag> items10 = _sourceTagsStack;
			CommandSourceTag commandSourceTag = default;
			commandSourceTag.Value = new CommandSourceTag(key6, CommandIndex, id38).Value;
			return new CommandSourceScope(items10, commandSourceTag);
		}

		internal CommandSourceScope GetPurchase(string key4)
		{
			if (string.IsNullOrEmpty(key4))
			{
				return default;
			}
			return GetCommandSourceScope("purchase", key4);
		}

		internal static string GetMatchIdKey()
		{
			int num = 0;
			object value = null;
			if (PhotonServerSettingsManager.Value != null || PhotonServerSettingsManager.IsEnabled)
			{
				VisibleManager ValueN23 = PhotonServerSettingsManager.Execute3;
				if (ValueN23 != null)
				{
					ExitGames.Client.Photon.Hashtable hashtable = ValueN23.Hashtable;
					if (hashtable != null && hashtable.TryGetValue("match_id", out value) && value is string { Length: 32 } text)
					{
						while (true)
						{
							if (num < text.Length)
							{
								if (!Uri.IsHexDigit(text[num]))
								{
									break;
								}
								num++;
								continue;
							}
							return text;
						}
					}
				}
			}
			return null;
		}

		internal static void HandleMatchId(string key8)
		{
			if (string.IsNullOrEmpty(key8) || PhotonServerSettingsManager.IsEnabled || PhotonServerSettingsManager.CompareToService == null)
			{
				return;
			}
			string roomMatchId = null;
			if (PhotonServerSettingsManager.Value != null || PhotonServerSettingsManager.IsEnabled)
			{
				ExitGames.Client.Photon.Hashtable props = PhotonServerSettingsManager.Execute3?.Hashtable;
				if (props != null && props.TryGetValue("match_id", out object rawMatchId) && rawMatchId is string candidate && candidate.Length == 32)
				{
					bool allHex = true;
					for (int i = 0; i < candidate.Length; i++)
					{
						if (!Uri.IsHexDigit(candidate[i]))
						{
							allHex = false;
							break;
						}
					}
					if (allHex)
					{
						roomMatchId = candidate;
					}
				}
			}
			if (roomMatchId == key8)
			{
				ExitGames.Client.Photon.Hashtable propsToSet = new ExitGames.Client.Photon.Hashtable();
				propsToSet["mre"] = PhotonServerSettingsManager.id67;
				PhotonServerSettingsManager.CompareToService.Execute(propsToSet);
			}
		}

		internal CommandSourceScope GetBattle(string key8)
		{
			if (string.IsNullOrEmpty(key8))
			{
				return default;
			}
			return GetCommandSourceScope("battle", key8);
		}

		internal static CommandSourceTag GetOther()
		{
			long num = PixelTime.Id / 60L;
			int? id38 = (int)num;
			return new CommandSourceTag("other", "MatchKeys", id38);
		}

		internal CommandSourceScope GetPurchase_2(GameData2 gameData2)
		{
			string GetIEnumerablestring = default;
			string CommandIndex = default;
			string key6 = default;
			int? id38 = default;
			if (GetIEnumerablestring.IsValid2())
			{
				if (!gameData2.ProgressOfferType.IsValid)
				{
					return default;
				}
				CommandIndex = default;
				key6 = default;
				id38 = default;
			}
			else
			{
				key6 = "purchase";
				id38 = null;
				CommandIndex = default;
			}
			return GetCommandSourceScope(key6, CommandIndex, id38);
		}

		internal CommandSourceTag GetGameData2(GameData2 gameData2)
		{
			CommandSourceTag result = default;
			if (!gameData2.ProgressOfferType.IsValid)
			{
				if (_sourceTagsStack.Count > 0)
				{
					result.Value = null;
					return result;
				}
			}
			result.Value = 0;
			return result;
		}

		internal Dictionary<string, object> GetOther_2(GameData2 gameData2, string key13)
		{
			string detail = key13;
			string purchaseKey = default;
			CommandSourceTag sourceTag = default;
			CommandSourceTag resolvedTag = default;
			if (purchaseKey.IsValid2())
			{
				CommandSourceTag currentTag = default;
				int? tagValue = currentTag.IsValid
					? currentTag.Value
					: (_sourceTagsStack.Count > 0 ? _sourceTagsStack[_sourceTagsStack.Count - 1].Value : sourceTag.Value);
				resolvedTag.Value = tagValue;
				if (resolvedTag.IsValid)
				{
					return resolvedTag.Select();
				}
				if (string.IsNullOrEmpty(detail))
				{
					detail = "None";
				}
				sourceTag = new CommandSourceTag("other", detail);
			}
			else
			{
				sourceTag = new CommandSourceTag("purchase", purchaseKey);
			}
			return resolvedTag.Select();
		}

		internal static string GetGameData2_2(GameData2 gameData2, string key16)
		{
			return ((gameData2.Value != AddCurrencyCause.None) ? default : ((gameData2.Value2 != GiveItemCause.None) ? default : default)).ToString();
		}

		internal void UpdateAddCurrencyCause(string key60, int id122, AddCurrencyCause key26, bool flag15 = true, GameData2 gameData2 = default)
		{
			AddCurrency(key60, id122, key26, hasValue, isValid: true, gameData2);
		}

		internal void AddCurrency(string key60, int id122, AddCurrencyCause key26, bool flag15 = true, bool flag14 = false, GameData2 gameData2 = default)
		{
			string text = ((!isValid) ? key60 : ProgressErrManager.GetString(key60));
			if (id122 >= 0)
			{
				if (id122 != 0)
				{
					UpdateSnapshotCause(SnapshotCause.AddCurrency);
					int Execute = id122 + ProgressVersionSlotManager.ProgressErrManager.GetInt(text);
					ProgressVersionSlotManager.ProgressErrManager.Execute2(text, Execute);
					if (ProgressUpdater.OnCurrencyAdded != null)
					{
						Action<CurrencyEventArgs> action = ProgressUpdater.OnCurrencyAdded;
						CurrencyEventArgs obj = new CurrencyEventArgs(key60, id122, isValid, key26);
						action(obj);
					}
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("c", text);
					dictionary.Add("v", id122);
					dictionary.Add("ca", (int)key26);
					string key13 = key26.ToString();
					GameData2 ValueN2 = default;
					SaltedInt ValueN2 = default;
					ValueN2.LegacyParameterData.ValueN2 = ValueN2;
					GameData ValueN8 = default;
					ValueN2.LegacyParameterData.ValueN8 = ValueN8;
					dictionary["src"] = GetOther_2(ValueN2, key13);
					ValueN2.LegacyParameterData.ValueN2 = default;
					GameData ValueN2 = default;
					ValueN2.LegacyParameterData.ValueN8 = ValueN2;
					if (ValueN2.OfferwallTapjoyType != OfferwallTapjoyType.None)
					{
						ValueN2.LegacyParameterData.ValueN2 = default;
						GameData ValueN3 = default;
						ValueN2.LegacyParameterData.ValueN8 = ValueN3;
						OfferwallTapjoyType OfferwallTapjoyType = ValueN2.OfferwallTapjoyType;
						CurrencyEventArgs obj = (CurrencyEventArgs)(object)OfferwallTapjoyType;
						dictionary["sc"] = (int)OfferwallTapjoyType;
					}
					ValueN2.LegacyParameterData.ValueN2 = default;
					GameData ValueN4 = default;
					ValueN2.LegacyParameterData.ValueN8 = ValueN4;
					if (!ValueN2.Name.IsValid2())
					{
						LegacyParameterData ValueN2 = LegacyParameterData.GetInstance2(OfferItemType.Currency, key60);
						IndexManager.IndexManagerNested IndexManagerNested = default;
						dictionary["i"] = IndexManagerNested.Index;
						ValueN2.LegacyParameterData.ValueN2 = default;
						ValueN2.LegacyParameterData.ValueN8 = default;
						dictionary["oi"] = ValueN2.Name;
					}
					UpdateCommandsID_6(CommandsID.AddCurrency, dictionary, ProgressVersionSlotManager.ProgressErrManager);
					InhouseAnalytics GetColor = InhouseAnalytics.Instance;
					string commandSourceTag = key26.ToString();
					ValueN2.LegacyParameterData.ValueN2 = default;
					ValueN2.LegacyParameterData.ValueN8 = default;
					GetColor.Execute(id122, key60, commandSourceTag, isValid, ValueN2);
					UpdateDictionarystring_8();
					if (flag15 && key60 != "ClanLootBoxPoints")
					{
						CoinsMessage.Execute(key60, 0);
					}
					if (key60.Equals("ClanSilver", StringComparison.OrdinalIgnoreCase))
					{
						CaughtExceptionInNotifyBManager.Execute2(id122);
					}
					if (key60.Equals(Defs.Name2, StringComparison.OrdinalIgnoreCase))
					{
						CaughtExceptionInNotifyBManager.Execute(id122, key26);
					}
				}
				return;
			}
			throw new Exception("Trying to add negative value of currency " + text);
		}

		internal void UpdateCustomSkin(long CommandIndex, string key32, string key24)
		{
			long ValueN210 = CommandIndex;
			string text = ProgressCustomSkinSlotManager.GetString3(key24);
			bool flag = text.Equals(ProgressVersionSlotManager.ProgressCustomSkinSlotManager.GetString2(CommandIndex));
			bool isValid = key32.Equals(ProgressVersionSlotManager.ProgressCustomSkinSlotManager.GetString(CommandIndex));
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("i", ValueN210.ToString());
			long num = 0L;
			if (!flag)
			{
				dictionary.Add("c", key24);
				dictionary.Add("h", text);
				num = 1L;
			}
			if (!isValid && !string.IsNullOrEmpty(key32))
			{
				dictionary.Add("n", key32);
			}
			else if (num == 0L)
			{
				return;
			}
			ProgressVersionSlotManager.ProgressCustomSkinSlotManager.Execute(ValueN210, key32, key24, text);
			UpdateCommandsID_6(CommandsID.UpdateCustomSkin, dictionary, ProgressVersionSlotManager.ProgressCustomSkinSlotManager);
		}

		internal void DeleteCustomSkin(long CommandIndex)
		{
			long num = CommandIndex;
			ProgressVersionSlotManager.ProgressCustomSkinSlotManager.Execute2(CommandIndex);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("i", num.ToString());
			UpdateCommandsID_6(CommandsID.DeleteCustomSkin, dictionary, ProgressVersionSlotManager.ProgressCustomSkinSlotManager);
		}

		internal void AddDetails(int id73, int id44, int? id32, string key56 = "", GameData2 gameData22 = default)
		{
			int? num = id32;
			ProgressVersionSlotManager.ProgressDetSlManager.AddDetails(id73, id44);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("i", id73);
			dictionary.Add("d", id44);
			string text = key56;
			if (!string.IsNullOrEmpty(key56))
			{
				dictionary.Add("c", text);
			}
			GameData2 gameData2 = default;
			SaltedInt ValueN2 = default;
			gameData2.LegacyParameterData.ValueN2 = ValueN2;
			GameData ValueN8 = default;
			gameData2.LegacyParameterData.ValueN8 = ValueN8;
			string GetIEnumerablestring = default;
			if (!GetIEnumerablestring.IsValid2())
			{
				if (num.HasValue)
				{
					dictionary.Add("di", num.Value);
				}
				gameData2.LegacyParameterData.ValueN2 = default;
				GameData ValueN2 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN2;
				dictionary["oi"] = default;
				gameData2.LegacyParameterData.ValueN2 = default;
				GameData ValueN3 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN3;
				if (gameData22.Value != AddCurrencyCause.None)
				{
					gameData2.LegacyParameterData.ValueN2 = default;
					GameData ValueN4 = default;
					gameData2.LegacyParameterData.ValueN8 = ValueN4;
					dictionary["ca"] = (int)gameData22.Value;
				}
			}
			bool flag = string.IsNullOrEmpty(text);
			string key = "src";
			if (flag)
			{
				text = "AddDetails";
			}
			gameData2.LegacyParameterData.ValueN2 = default;
			gameData2.LegacyParameterData.ValueN8 = default;
			string key13 = GetGameData2_2(gameData2, text);
			gameData2.LegacyParameterData.ValueN2 = default;
			gameData2.LegacyParameterData.ValueN8 = default;
			dictionary[key] = GetOther_2(gameData2, key13);
			UpdateCommandsID_6(CommandsID.AddDetails, dictionary, ProgressVersionSlotManager.ProgressDetSlManager);
		}

		internal void RemoveDetails(int id73, int id44, string key56 = "")
		{
			ProgressVersionSlotManager.ProgressDetSlManager.RemoveDetails(id73, id44);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("i", id73);
			dictionary.Add("d", id44);
			if (!string.IsNullOrEmpty(key56))
			{
				dictionary.Add("c", key56);
			}
			UpdateCommandsID_6(CommandsID.RemoveDetails, dictionary, ProgressVersionSlotManager.ProgressDetSlManager);
		}

		internal void HandleMigration()
		{
			SlotStateService detailsMap = ProgressVersionSlotManager.ProgressDetSlManager.SlotStateService;
			long snapshotCauseVal = default;
			for (int i = 0; i < _specialCommandIds.Count; i++)
			{
				if (!detailsMap.TryGetValue(_specialCommandIds[i], out int currentCount))
				{
					continue;
				}
				ItemRecord itemRecord = Key2394Manager.GetItemRecord(_specialCommandIds[i]);
				if (itemRecord == null)
				{
					UnityEngine.Debug.LogErrorFormat("migration details, weapon {0} no item record", _specialCommandIds[i]);
					continue;
				}
				ItemRarity rarity = itemRecord.Rarity;
				if (!_itemRarityUpgradeMap.TryGetValue(rarity, out ItemRarityUpgradeTier tier) || tier == null)
				{
					UnityEngine.Debug.LogErrorFormat("migration details, rarity {0} no coeff", rarity.ToString());
					continue;
				}
				if (currentCount < 0)
				{
					continue;
				}
				int delta = Mathf.CeilToInt(tier.id146 * (float)currentCount) - currentCount;
				int addCount = Math.Max(0, delta);
				AddDetails(itemRecord.Index, addCount, null, "migration", new GameData2
				{
					SnapshotCause = (SnapshotCause)snapshotCauseVal
				});
			}
		}

		internal void SendDoubleOffersGenerateOffers(int id143, PlayerPaymentType playerPaymentType2, int id78, List<int> items36)
		{
			ProgressVersionSlotManager.ProgressDoubleOffersSlotManager.Id = id143;
			ProgressVersionSlotManager.ProgressDoubleOffersSlotManager.PlayerPaymentType = playerPaymentType2;
			ProgressVersionSlotManager.ProgressDoubleOffersSlotManager.Id = id78;
			ProgressVersionSlotManager.ProgressDoubleOffersSlotManager.Execute(items36);
			ProgressVersionSlotManager.ProgressDoubleOffersSlotManager.IsEnabled = false;
			ProgressVersionSlotManager.ProgressDoubleOffersSlotManager.Id = 0;
			ProgressVersionSlotManager.ProgressDoubleOffersSlotManager.Id2 = 0;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["s"] = id143;
			dictionary["c"] = (int)playerPaymentType2;
			dictionary["p"] = id78;
			dictionary["i"] = items36;
			UpdateCommandsID_6(CommandsID.DoubleOffersGenerateOffers, dictionary, ProgressVersionSlotManager.ProgressDoubleOffersSlotManager);
		}

		internal void SendDoubleOffersRegenerateItems(List<int> items36)
		{
			ProgressVersionSlotManager.ProgressDoubleOffersSlotManager.Execute(items36);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = items36;
			UpdateCommandsID_6(CommandsID.DoubleOffersRegenerateItems, dictionary, ProgressVersionSlotManager.ProgressDoubleOffersSlotManager);
		}

		internal void SendDoubleOffersSetIsBought()
		{
			ProgressVersionSlotManager.ProgressDoubleOffersSlotManager.IsEnabled = true;
			Dictionary<string, object> data4 = new Dictionary<string, object>();
			UpdateCommandsID_6(CommandsID.DoubleOffersSetIsBought, data4, ProgressVersionSlotManager.ProgressDoubleOffersSlotManager);
		}

		internal void SendDoubleOffersSetStartTime(int id63)
		{
			ProgressVersionSlotManager.ProgressDoubleOffersSlotManager.Id = id63;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["t"] = id63;
			UpdateCommandsID_6(CommandsID.DoubleOffersSetStartTime, dictionary, ProgressVersionSlotManager.ProgressDoubleOffersSlotManager);
		}

		internal void SendDoubleOffersSetLastShowTime(int id112)
		{
			ProgressVersionSlotManager.ProgressDoubleOffersSlotManager.Id2 = id112;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["t"] = id112;
			UpdateCommandsID_6(CommandsID.DoubleOffersSetLastShowTime, dictionary, ProgressVersionSlotManager.ProgressDoubleOffersSlotManager);
		}

		internal void UpdateProgress_9()
		{
			Dictionary<string, object> data5 = new Dictionary<string, object>();
			List<ProgressLoadService> objectVal27 = new List<ProgressLoadService>();
			string key52 = SuffixCommandIndex;
			AddPurhasedGadget(key52, GetPv_2(106, key52, data5, objectVal27));
		}

		internal void UpdateTemplateEventEnum(TemplateEventEnum templateEventEnum, int id41, string key34, long timestamp12)
		{
			UpdateUtilityKey(UtilityKey.EventSegmentPins);
			string pinKey = GetTemplateEventEnum(templateEventEnum, id41);
			Dictionary<string, object> pinsDict = GetObject_5();
			if (pinsDict == null)
			{
				pinsDict = new Dictionary<string, object>();
				ProgressVersionSlotManager.ProgressUtDiSlManager.Execute2(UtilityKey.EventSegmentPins, pinsDict);
			}
			if (!pinsDict.TryGetValue(pinKey, out object existingObj) || !(existingObj is Dictionary<string, object> entryDict))
			{
				entryDict = new Dictionary<string, object>();
				pinsDict[pinKey] = entryDict;
			}
			entryDict["s"] = key34 ?? string.Empty;
			entryDict["e"] = timestamp12;
			long serverTime = PixelTime.Id;
			if (serverTime > 0L)
			{
				entryDict["t"] = serverTime;
			}
			_isFlag_3 = true;
		}

		internal bool CheckTemplateEventEnum(TemplateEventEnum templateEventEnum, int id41, out string key34, out long timestamp12)
		{
			key34 = null;
			timestamp12 = 0L;
			string pinKey = GetTemplateEventEnum(templateEventEnum, id41);
			if (string.IsNullOrEmpty(pinKey))
			{
				return false;
			}
			Dictionary<string, object> pinsDict = GetObject_5();
			if (pinsDict == null || !pinsDict.TryGetValue(pinKey, out object rawEntry) || !(rawEntry is Dictionary<string, object> entryDict))
			{
				return false;
			}
			if (!entryDict.TryGetValue("s", out object segmentObj) || !entryDict.TryGetValue("e", out object expiryObj))
			{
				return false;
			}
			if (!long.TryParse(expiryObj?.ToString(), out timestamp12))
			{
				return false;
			}
			key34 = segmentObj?.ToString() ?? string.Empty;
			return true;
		}

		internal bool CheckTemplateEventEnum_2(TemplateEventEnum templateEventEnum, int id41)
		{
			Dictionary<string, object> dictionary = GetObject_5();
			bool result = default;
			if (dictionary != null && dictionary.Remove(GetTemplateEventEnum(templateEventEnum, id41)))
			{
				UpdateUtilityDictionaryValue_2();
				result = true;
				_isFlag_3 = false;
			}
			else
			{
				result = false;
			}
			return result;
		}

		internal void UpdateICollectionstring_2(ICollection<string> iCollection3)
		{
			if (iCollection3 == null || iCollection3.Count == 0)
			{
				return;
			}
			Dictionary<string, object> dictionary = GetObject_5();
			if (dictionary == null)
			{
				return;
			}
			long num = 0L;
			foreach (string item in iCollection3)
			{
				if (!string.IsNullOrEmpty(item) && dictionary.Remove(item))
				{
					num = 1L;
				}
			}
			if (num != 0L)
			{
				UpdateUtilityDictionaryValue_2();
				_isFlag_3 = false;
			}
		}

		internal void UpdateProgress_10()
		{
			if (_isFlag_3)
			{
				UpdateUtilityDictionaryValue_2();
				_isFlag_3 = false;
			}
		}

		internal List<string> GetListstring_3(long timestamp7)
		{
			List<string> expiredKeys = new List<string>();
			Dictionary<string, object> pinsDict = GetObject_5();
			if (pinsDict == null)
			{
				return expiredKeys;
			}
			foreach (KeyValuePair<string, object> entry in pinsDict)
			{
				bool isExpired = true;
				if (entry.Value is Dictionary<string, object> entryDict)
				{
					if (entryDict.TryGetValue("e", out object expObj) && long.TryParse(expObj?.ToString(), out long expTime))
					{
						isExpired = expTime <= timestamp7;
					}
					else if (entryDict.TryGetValue("t", out object createdObj) && long.TryParse(createdObj?.ToString(), out long createdTime))
					{
						isExpired = createdTime + 2592000L < timestamp7;
					}
				}
				if (isExpired)
				{
					expiredKeys.Add(entry.Key);
				}
			}
			return expiredKeys;
		}

		internal static string GetTemplateEventEnum(TemplateEventEnum templateEventEnum, int id41)
		{
			return $"{(int)templateEventEnum}.{id41}";
		}

		private static bool CheckBool_2(object data8, long timestamp7)
		{
			string s = null;
			object value = null;
			long result = 0L;
			object value2 = null;
			long result2 = 0L;
			if (data8 is Dictionary<string, object>)
			{
				if (((Dictionary<string, object>)data8).TryGetValue("e", out value))
				{
					string s2 = value?.ToString();
					if (long.TryParse(s2, out result))
					{
						return result <= timestamp7;
					}
				}
				if (((Dictionary<string, object>)data8).TryGetValue("t", out value2))
				{
					object obj = value2;
					if (obj != null)
					{
						s = obj.ToString();
					}
					if (long.TryParse(s, out result2))
					{
						return result2 + 2592000L < timestamp7;
					}
				}
			}
			return true;
		}

		private void UpdateUtilityDictionaryValue_2()
		{
			ProgressVersionSlotManager.ProgressUtDiSlManager.Execute2(UtilityKey.EventSegmentPins);
			Dictionary<string, object> dictionary = GetObject_5();
			if (dictionary != null)
			{
				Dictionary<string, object> value = GetDictionarystring_3(dictionary);
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				string key = 1.ToString();
				Dictionary<int, object> dictionary3 = new Dictionary<int, object>();
				dictionary3.Add(277, value);
				dictionary2.Add(key, dictionary3);
				UpdateCommandsID_6(CommandsID.UpdateUtilityDictionaryValue, dictionary2, ProgressVersionSlotManager.ProgressUtDiSlManager);
			}
		}

		private Dictionary<string, object> GetObject_5()
		{
			object obj = ProgressVersionSlotManager.ProgressUtDiSlManager.GetInt(UtilityKey.EventSegmentPins);
			Dictionary<string, object> result = null;
			if (obj != null)
			{
				bool flag = true;
				if (!(obj is Dictionary<string, object>))
				{
					flag = false;
				}
				result = (flag ? ((Dictionary<string, object>)obj) : null);
			}
			return result;
		}

		private Dictionary<string, object> GetObject_6()
		{
			Dictionary<string, object> dictionary = GetObject_5();
			if (dictionary == null)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				ProgressVersionSlotManager.ProgressUtDiSlManager.Execute2(UtilityKey.EventSegmentPins, dictionary2);
				dictionary = dictionary2;
			}
			return dictionary;
		}

		private Dictionary<string, object> GetObject_7(string key36)
		{
			Dictionary<string, object> result = null;
			object value = null;
			if (!string.IsNullOrEmpty(key36))
			{
				Dictionary<string, object> dictionary = GetObject_5();
				if (dictionary != null && dictionary.TryGetValue(key36, out value))
				{
					object obj = value;
					if (obj != null)
					{
						bool flag = true;
						if (!(obj is Dictionary<string, object>))
						{
							flag = false;
						}
						result = (flag ? ((Dictionary<string, object>)obj) : null);
					}
					return result;
				}
			}
			return null;
		}

		private Dictionary<string, object> GetObject_8(string key36)
		{
			object value = null;
			Dictionary<string, object> dictionary = GetObject_5();
			Dictionary<string, object> dictionary2 = dictionary;
			if (dictionary == null)
			{
				dictionary2 = new Dictionary<string, object>();
				ProgressVersionSlotManager.ProgressUtDiSlManager.Execute2(UtilityKey.EventSegmentPins, dictionary2);
			}
			if (dictionary2.TryGetValue(key36, out value))
			{
				object obj = value;
				if (obj is Dictionary<string, object> && obj != null)
				{
					return (Dictionary<string, object>)obj;
				}
			}
			return (Dictionary<string, object>)(dictionary2[key36] = new Dictionary<string, object>());
		}

		private static void UpdateUtilityKey(UtilityKey utilityKey2)
		{
			ProgressUtDiSlManager ValueN2 = ProgressVersionSlotManager.ProgressUtDiSlManager;
			if (!ValueN2.IsValid(utilityKey2))
			{
				bool flag = ValueN2.IsValid3(utilityKey2);
				object GetInt = GetObject_9(ValueN2.GetInt(utilityKey2));
				ValueN2.Execute(utilityKey2, flag, GetInt);
			}
		}

		private static Dictionary<string, object> GetDictionarystring_3(Dictionary<string, object> commandSourceTag)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>(commandSourceTag.Count);
			using (Dictionary<string, object>.Enumerator enumerator = commandSourceTag.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					dictionary[enumerator.Current.Key] = GetObject_9(enumerator.Current.Value);
				}
				return dictionary;
			}
		}

		private static object GetObject_9(object id146)
		{
			if (id146 == null)
			{
				return id146;
			}
			if (id146 is Dictionary<string, object>)
			{
				return GetDictionarystring_3((Dictionary<string, object>)id146);
			}
			if (id146 is List<object> list)
			{
				List<object> list2 = new List<object>(list.Count);
				{
					foreach (object item in (List<object>)id146)
					{
						list2.Add(GetObject_9(item));
					}
					return list2;
				}
			}
			return id146;
		}

		private static void UpdateDictionarystring_4(Dictionary<string, object> objectVal7)
		{
			long num = PixelTime.Id;
			if (num > 0L)
			{
				objectVal7["t"] = num;
			}
		}

		internal void UpdateFirstUpsV17()
		{
			Dictionary<int, int> dictionary = ProgressVersionSlotManager.ProgressFiuSlV17Manage.UpdateFirstUpsV17();
			if (dictionary != null)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.Add("d", dictionary);
				UpdateCommandsID_6(CommandsID.UpdateFirstUpsV17, dictionary2, ProgressVersionSlotManager.ProgressFiuSlV17Manage);
			}
		}

		internal void UpdateConfig(List<string> items14, List<GameModeEventsTrophiesManager.GMERewardSavedConditions> items26, List<int> items9)
		{
			List<string> list = ProgressVersionSlotManager.ProgressGMESlotManager.GetListstring(items14, IsValid2: false);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Dictionary<string, object> objectVal13 = dictionary;
			if (list.Count != 0)
			{
				dictionary.Add(ClanInventoryKeys.D, list);
			}
			UpdateListGMERewardSavedCondit(items26, ref objectVal13);
			UpdateListint(items9, ref objectVal13);
			Dictionary<string, object> dictionary2 = objectVal13;
			if (dictionary2.Count != 0)
			{
				UpdateCommandsID_6(CommandsID.UpdateConfig, dictionary2, ProgressVersionSlotManager.ProgressGMESlotManager);
			}
		}

		internal void UpdateConfig_2(List<int> items28)
		{
			Dictionary<string, object> objectVal13 = new Dictionary<string, object>();
			UpdateListint(items28, ref objectVal13);
			Dictionary<string, object> dictionary = objectVal13;
			if (dictionary.Count != 0)
			{
				UpdateCommandsID_6(CommandsID.UpdateConfig, dictionary, ProgressVersionSlotManager.ProgressGMESlotManager);
			}
		}

		internal void UpdateProgress_11(List<GameModeEventsTrophiesManager.GMERewardSavedConditions> items26)
		{
			Dictionary<string, object> objectVal13 = new Dictionary<string, object>();
			UpdateListGMERewardSavedCondit(items26, ref objectVal13);
			Dictionary<string, object> dictionary = objectVal13;
			if (dictionary.Count != 0)
			{
				UpdateCommandsID_6(CommandsID.UpdateProgress, dictionary, ProgressVersionSlotManager.ProgressGMESlotManager);
			}
		}

		private void UpdateListGMERewardSavedCondit(List<GameModeEventsTrophiesManager.GMERewardSavedConditions> items26, ref Dictionary<string, object> objectVal13)
		{
			List<GameModeEventsTrophiesManager.GMERewardSavedConditions> list = new List<GameModeEventsTrophiesManager.GMERewardSavedConditions>();
			foreach (var entry in items26)
			{
				GameModeEventsTrophiesManager.GMERewardSavedConditions current = entry;
				if (ProgressVersionSlotManager.ProgressGMESlotManager.UpdateProgress_11(current, IsValid2: false))
				{
					list.Add(current);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			List<object> list2 = new List<object>();
			foreach (var entry in list)
			{
				list2.Add(ProgressVersionSlotManager.ProgressGMESlotManager.ClanInventoryKeys.GetObject(entry));
			}
			objectVal13.Add(ClanInventoryKeys.U, list2);
		}

		private void UpdateListint(List<int> items28, ref Dictionary<string, object> objectVal13)
		{
			List<int> list = new List<int>();
			foreach (int item in items28)
			{
				if (ProgressVersionSlotManager.ProgressGMESlotManager.IsValid(item, IsValid2: false))
				{
					list.Add(item);
				}
			}
			if (list.Count != 0)
			{
				Dictionary<string, object> dictionary = objectVal13;
				object value = ProgressVersionSlotManager.ProgressGMESlotManager.ClanInventoryKeys.GetObject(list);
				dictionary.Add(ClanInventoryKeys.C, value);
			}
		}

		internal void UpdateRewards(List<int> items28)
		{
			List<int> list = new List<int>();
			foreach (int item in items28)
			{
				if (ProgressVersionSlotManager.ProgressGMESlotManager.UpdateRewards(item, IsValid2: false))
				{
					list.Add(item);
				}
			}
			if (list.Count != 0)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				object value = ProgressVersionSlotManager.ProgressGMESlotManager.ClanInventoryKeys.GetObject(list);
				dictionary.Add(ClanInventoryKeys.R, value);
				UpdateCommandsID_6(CommandsID.UpdateRewards, dictionary, ProgressVersionSlotManager.ProgressGMESlotManager);
			}
		}

		internal void SendGMHRecommendationSaveSelectedRule(int id91, int id69, int id54)
		{
			ProgressVersionSlotManager.GMHRecommendationSlotManager.Execute(id91, id69, id54);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["g"] = id91;
			dictionary["p"] = id69;
			dictionary["r"] = id54;
			UpdateCommandsID_6(CommandsID.GMHRecommendationSaveSelectedRule, dictionary, ProgressVersionSlotManager.GMHRecommendationSlotManager);
		}

		internal void SendGMHRecommendationSaveSelectedItemIndex(int id54, int id28)
		{
			ProgressVersionSlotManager.GMHRecommendationSlotManager.Execute2(id54, id28);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["r"] = id54;
			dictionary["i"] = id28;
			UpdateCommandsID_6(CommandsID.GMHRecommendationSaveSelectedItemIndex, dictionary, ProgressVersionSlotManager.GMHRecommendationSlotManager);
		}

		internal void SendGMHRecommendationSaveLastLevel(int id95)
		{
			ProgressVersionSlotManager.GMHRecommendationSlotManager.Execute3(id95);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["l"] = id95;
			UpdateCommandsID_6(CommandsID.GMHRecommendationSaveLastLevel, dictionary, ProgressVersionSlotManager.GMHRecommendationSlotManager);
		}

		internal void SendGMHRecommendationResetLevelData()
		{
			ProgressVersionSlotManager.GMHRecommendationSlotManager.Execute4();
			Dictionary<string, object> data4 = new Dictionary<string, object>();
			UpdateCommandsID_6(CommandsID.GMHRecommendationResetLevelData, data4, ProgressVersionSlotManager.GMHRecommendationSlotManager);
		}

		internal void SendGMHRecommendationResetDataByItem(int id28)
		{
			LogsSystemHelper ValueN22 = LogsSystemRuntimeManager.LogsSystemHelper3;
			if (ValueN22 != null)
			{
				object arg = LegacyParameterData.GetInstance2(id28);
				ValueN22.LootBoxManager(LogsSystemNoLoggingType.Display, $"TryGMHRecommendationResetDataByItem {arg}");
			}
			if (ProgressVersionSlotManager.GMHRecommendationSlotManager.IsValid(id28))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = id28;
				UpdateCommandsID_6(CommandsID.GMHRecommendationResetDataByItem, dictionary, ProgressVersionSlotManager.GMHRecommendationSlotManager);
			}
		}

		private void UpdateProgress_12()
		{
			GameModeHubBattlesManager.Funclong = () => PixelTime.Id;
			GameModeHubBattlesManager.Funcint = Key19652Manager.GetInt;
			GameModeHubBattlesManager.Execute();
		}

		internal void SendGMHTournamentSaveTournamentId(int CommandIndex)
		{
			ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager.Execute(CommandIndex);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = CommandIndex;
			UpdateCommandsID_6(CommandsID.GMHTournamentSaveTournamentId, dictionary, ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager);
		}

		internal PurchaseValidationService.ValidationResult GetSnapshotCause(SnapshotCause key26)
		{
			Action Execute = () =>
			{
				UpdateSnapshotCause(key26);
			};
			Action<Action> GetInternal = (Action show) =>
			{
				GetAction(show);
			};
			Action ValueItem = () =>
			{
				UpdateDictionarystring_8();
			};
			Action<Action<string>> GetInternal2 = (Action<string> refused) =>
			{
				GetAction_2((CommandRequest callback) =>
				{
					refused(GetReasonKey(callback));
				}, CommandRequest.CommandRequestStatus.Fail);
			};
			return new PurchaseValidationService.ValidationResult(Execute, GetInternal, ValueItem, GetInternal2);
		}

		internal void SendGMHTournamentSaveTrophyRoadGivenLevels()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["r"] = new Dictionary<string, object>();
			UpdateCommandsID_6(CommandsID.GMHTournamentSaveTrophyRoadGivenLevels, dictionary, ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager);
		}

		internal void SendGMHTournamentSaveTrophyRoadGivenLevels_2(List<(int level, LegacyParameterData itemParams)> items16)
		{
			if (items16.Count == 0)
			{
				return;
			}
			ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager.Execute4(items16);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			using (List<(int, LegacyParameterData)>.Enumerator enumerator = items16.GetEnumerator())
			{
				int? ValueItem = default;
				SaltedInt ValueItem2 = default;
				while (enumerator.MoveNext())
				{
					int item = enumerator.Current.Item1;
					LegacyParameterData item2 = enumerator.Current.Item2;
					item2.ValueItem = ValueItem;
					item2.ValueItem2 = ValueItem2;
					dictionary2[item.ToString()] = item2.GetString();
				}
			}
			dictionary["r"] = dictionary2;
			UpdateCommandsID_6(CommandsID.GMHTournamentSaveTrophyRoadGivenLevels, dictionary, ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager);
		}

		internal void SendGMHTournamentResetTournament(int id110)
		{
			GMHTournamentTrophyRoadSManager slot = ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager;
			slot.Execute8(id110);
			slot.Execute9(IsValid: true);
			UpdateSnapshotCause(SnapshotCause.GMHTournamentTrophyRoad);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id110;
			UpdateCommandsID_6(CommandsID.GMHTournamentResetTournament, dictionary, slot);
			GetAction(() =>
			{
				slot.Execute9(IsValid: false);
			});
			GetAction(() =>
			{
				slot.Execute9(IsValid: false);
			}, CommandRequest.CommandRequestStatus.Fail);
			UpdateDictionarystring_8();
		}

		internal void SendGMHTournamentSaveSelectedMode(GameMode gameMode)
		{
			ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager.Execute3(gameMode);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["m"] = (int)gameMode;
			UpdateCommandsID_6(CommandsID.GMHTournamentSaveSelectedMode, dictionary, ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager);
		}

		internal void SendGMHTournamentSaveLastSeenProgress(int id37)
		{
			ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager.Execute2(id37);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["p"] = id37;
			UpdateCommandsID_6(CommandsID.GMHTournamentSaveLastSeenProgress, dictionary, ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager);
		}

		internal void SendGMHTournamentSaveSeenTutorialBanner()
		{
			ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager.Execute5();
			Dictionary<string, object> data4 = new Dictionary<string, object>();
			UpdateCommandsID_6(CommandsID.GMHTournamentSaveSeenTutorialBanner, data4, ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager);
		}

		internal void SendGMHTournamentSaveShownBanner(int id130, StartBannerEnum confrontationEvent)
		{
			ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager?.Execute7(id130, confrontationEvent);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id130;
			dictionary["b"] = (int)confrontationEvent;
			UpdateCommandsID_6(CommandsID.GMHTournamentSaveShownBanner, dictionary, ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager);
		}

		internal void SendGMHTournamentSaveLastGivenBonusRewardExp(int id88)
		{
			ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager.Execute6(id88);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["e"] = id88;
			UpdateCommandsID_6(CommandsID.GMHTournamentSaveLastGivenBonusRewardExp, dictionary, ProgressVersionSlotManager.GMHTournamentTrophyRoadSManager);
		}

		internal void SendGachaNoviceGiftSetItemIndex(int id28)
		{
			ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager.CustomCapeEnum = id28;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id28;
			UpdateCommandsID_5(dictionary, CommandsID.GachaNoviceGiftSetItemIndex, ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager);
			ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager.Execute();
		}

		internal void SendGachaNoviceGiftCollectItem(int id101, bool flag8, int id28, Action<ProgressKey1528Manager> callback2)
		{
			ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager.IsEnabled = true;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			short num = Convert.ToInt16(ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager.IsEnabled);
			dictionary["c"] = (int)num;
			dictionary["i"] = id101;
			dictionary["ni"] = id28;
			if (flag8)
			{
				dictionary["tg"] = 1;
			}
			HandleSlots(CommandsID.GachaNoviceGiftCollectItem, dictionary, ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager, SnapshotCause.GatchaSpin, GiveItemCause.GiftNovice, callback2);
		}

		internal void SendGachaNoviceGiftSetWasShow()
		{
			ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager.IsEnabled2 = true;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			short num = Convert.ToInt16(ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager.IsEnabled2);
			dictionary["s"] = (int)num;
			UpdateCommandsID_5(dictionary, CommandsID.GachaNoviceGiftSetWasShow, ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager);
			ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager.Execute();
		}

		internal void SendGachaNoviceGiftIncrementCountBattle()
		{
			ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager.Id++;
			Dictionary<string, object> data4 = new Dictionary<string, object>();
			UpdateCommandsID_5(data4, CommandsID.GachaNoviceGiftIncrementCountBattle, ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager);
			ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager.Execute();
		}

		internal void SendGachaNoviceGiftCompleteTutorial()
		{
			ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager.IsEnabled3 = true;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			short num = Convert.ToInt16(ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager.IsEnabled3);
			dictionary["t"] = (int)num;
			UpdateCommandsID_5(dictionary, CommandsID.GachaNoviceGiftCompleteTutorial, ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager);
			ProgressVersionSlotManager.ProgressGachaNoviceGiftSlotSlotManager.Execute();
		}

		internal void UpdateGameData2(int id73, int id95, string key26 = "", GameData2 gameData22 = default)
		{
			ProgressVersionSlotManager.ProgressGadgetsSlotManager.Execute(id73, id95);
			AddPurhasedGadget(id73, id95, key26, gameData22);
		}

		private void AddPurhasedGadget(int id73, int id12, string key26 = "", GameData2 gameData22 = default)
		{
			string text = key26;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("g", id73);
			dictionary.Add("u", id12);
			if (!string.IsNullOrEmpty(text))
			{
				dictionary.Add("c", text);
			}
			GameData2 gameData2 = default;
			SaltedInt ValueN2 = default;
			gameData2.LegacyParameterData.ValueN2 = ValueN2;
			GameData ValueN8 = default;
			gameData2.LegacyParameterData.ValueN8 = ValueN8;
			string GetIEnumerablestring = default;
			if (!GetIEnumerablestring.IsValid2())
			{
				gameData2.LegacyParameterData.ValueN2 = default;
				GameData ValueN2 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN2;
				dictionary["oi"] = default;
				gameData2.LegacyParameterData.ValueN2 = default;
				GameData ValueN3 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN3;
				if (gameData22.Value != AddCurrencyCause.None)
				{
					gameData2.LegacyParameterData.ValueN2 = default;
					GameData ValueN4 = default;
					gameData2.LegacyParameterData.ValueN8 = ValueN4;
					dictionary["ca"] = (int)gameData22.Value;
				}
			}
			bool flag = string.IsNullOrEmpty(text);
			string key = "src";
			if (flag)
			{
				text = "AddPurhasedGadget";
			}
			gameData2.LegacyParameterData.ValueN2 = default;
			gameData2.LegacyParameterData.ValueN8 = default;
			string key13 = GetGameData2_2(gameData2, text);
			gameData2.LegacyParameterData.ValueN2 = default;
			gameData2.LegacyParameterData.ValueN8 = default;
			dictionary[key] = GetOther_2(gameData2, key13);
			UpdateCommandsID_6(CommandsID.AddPurhasedGadget, dictionary, ProgressVersionSlotManager.ProgressGadgetsSlotManager);
		}

		internal void RemoveGadget(int id73, string key26 = "")
		{
			if (ProgressVersionSlotManager.ProgressGadgetsSlotManager.IsValid(id73))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("g", id73);
				if (!string.IsNullOrEmpty(key26))
				{
					dictionary.Add("c", key26);
				}
				UpdateCommandsID_6(CommandsID.RemoveGadget, dictionary, ProgressVersionSlotManager.ProgressGadgetsSlotManager);
			}
		}

		internal void HandleMigrFeb20()
		{
			try
			{
				SlotStateService source = ProgressVersionSlotManager.ProgressGadgetsSlotManager.SlotStateService;
				Dictionary<int, int> gadgetsSnapshot = source.ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
				foreach (KeyValuePair<int, int> kvp in gadgetsSnapshot)
				{
					if ((kvp.Key != 12007 || kvp.Value > 0) && !ProgressVersionSlotManager.ProgressUtIdSlManager.IsValid3(UtilityFlag.ShouldShowMigrationGadgetsBannerFeb2020))
					{
						Instance.UpdateUtilityIds(UpdateAction.Add, UtilityFlag.ShouldShowMigrationGadgetsBannerFeb2020);
					}
					try
					{
						int tierIndex = _field[kvp.Key][kvp.Value];
						int level = ExpController.LevelsForTiers[tierIndex];
						UpdateGameData2(kvp.Key, level, "migr_feb20", default);
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.LogErrorFormat("Exception in migrating gadget: {0}  {1}", ex, kvp.Key);
					}
				}
			}
			catch (Exception ex2)
			{
				UnityEngine.Debug.LogErrorFormat("Exception in Migra_teGadgetsF_ebruary2020: {0}", ex2);
			}
		}

		internal void SendGameEventDropChanceSetEventUniqueId(PgBirthdayManager pgBirthdayManager)
		{
			switch (pgBirthdayManager.CommandRequestStatus)
			{
			case GameEventType.Currency:
				if (pgBirthdayManager.Name != ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager.Id2)
				{
					ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager.Execute2(pgBirthdayManager.Name);
				}
				break;
			case GameEventType.Sets:
			case GameEventType.MiniGame:
				if (pgBirthdayManager.Name != ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager.Id)
				{
					ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager.Execute(pgBirthdayManager.Name);
				}
				break;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["t"] = (int)pgBirthdayManager.CommandRequestStatus;
			dictionary["i"] = pgBirthdayManager.Name;
			UpdateCommandsID_6(CommandsID.GameEventDropChanceSetEventUniqueId, dictionary, ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager);
		}

		internal void SendGameEventDropChanceSetEventFirstInit(GameEventType templateEventEnum)
		{
			switch (templateEventEnum)
			{
			case GameEventType.Currency:
				ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager.Execute4();
				break;
			case GameEventType.Sets:
			case GameEventType.MiniGame:
				ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager.Execute3();
				break;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["t"] = (int)templateEventEnum;
			UpdateCommandsID_6(CommandsID.GameEventDropChanceSetEventFirstInit, dictionary, ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager);
		}

		internal void SendGameEventDropChanceAddInappPrice(GameEventType gameEventType, int id84)
		{
			switch (gameEventType)
			{
			case GameEventType.Currency:
				ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager.Execute6(id84);
				break;
			case GameEventType.Sets:
			case GameEventType.MiniGame:
				ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager.Execute5(id84);
				break;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["p"] = id84;
			dictionary["t"] = (int)gameEventType;
			UpdateCommandsID_6(CommandsID.GameEventDropChanceAddInappPrice, dictionary, ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager);
		}

		internal void SendGameEventDropChanceClearInappPrice(GameEventType gameEventType)
		{
			switch (gameEventType)
			{
			case GameEventType.Currency:
				ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager.Execute8();
				break;
			case GameEventType.Sets:
			case GameEventType.MiniGame:
				ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager.Execute7();
				break;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["t"] = (int)gameEventType;
			UpdateCommandsID_6(CommandsID.GameEventDropChanceClearInappPrice, dictionary, ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager);
		}

		internal void SendGameEventDropChanceSetChances(int id102, GameEventType gameEventType, Dictionary<CurrencySmallEnum, int> intVal3)
		{
			if (intVal3.Count == 0)
			{
				return;
			}
			Dictionary<int, int> chancesByInt = intVal3.ToDictionary(pair => (int)pair.Key, pair => pair.Value);
			Dictionary<int, int> updatedChances = new Dictionary<int, int>();
			switch (gameEventType)
			{
			case GameEventType.Currency:
				updatedChances = ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager.GetInt2(id102, chancesByInt);
				break;
			case GameEventType.Sets:
			case GameEventType.MiniGame:
				updatedChances = ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager.GetInt(id102, chancesByInt);
				break;
			}
			if (updatedChances.Count > 0)
			{
				Dictionary<string, object> payload = new Dictionary<string, object>
				{
					["t"] = (int)gameEventType,
					["i"] = id102,
					["c"] = updatedChances
				};
				UpdateCommandsID_6(CommandsID.GameEventDropChanceSetChances, payload, ProgressVersionSlotManager.ProgressGameEventDropChanceSlotSlotManager);
			}
		}

		internal void HandleUnavailable(int id40, FREEManager fREEManager, PgBirthdayManager pgBirthdayManager, SmallChestManager smallChestManager, Action<ProgressKey1528Manager> callback2)
		{
			if (pgBirthdayManager != null && smallChestManager != null && (AbstractGameEventGui.InterfaceEnabled || pgBirthdayManager.IsValid))
			{
				bool flag = pgBirthdayManager.CommandRequestStatus == GameEventType.Currency;
				int commandId = (((fREEManager == null) & flag) ? 1 : 0) + 38;
				string[] array = new string[3]
				{
					pgBirthdayManager.Name.ToString(),
					smallChestManager.Detail.ToString(),
					null
				};
				GameEventType gameEventType = pgBirthdayManager.CommandRequestStatus;
				string separator = "|";
				string text = "c";
				if (gameEventType != GameEventType.Currency)
				{
					text = "r";
				}
				array[2] = text;
				string eventKey = string.Join(separator, array);
				Func<Dictionary<string, object>> data4 = () => new Dictionary<string, object> { ["i"] = eventKey };
				ProgressGameEventsSlotManager progressStrSlotVal = ProgressVersionSlotManager.ProgressGameEventsSlotManager;
				GiveItemCause giveCause2 = pgBirthdayManager.Call(fREEManager == null, smallChestManager.Detail);
				UpdateCommandsID_4((CommandsID)commandId, data4, progressStrSlotVal, SnapshotCause.GameEventSpin, giveCause2, id40, callback2);
			}
			else
			{
				callback2?.Invoke(ProgressKey1528Manager.GetInstance3(null, "unavailable"));
			}
		}

		internal static CommandsID GetGameEventType(GameEventType templateEventEnum, bool flag9)
		{
			long num = ((templateEventEnum == GameEventType.Currency) ? (flag9 ? 1L : 0L) : 0L);
			return (CommandsID)(((num != 0L) ? 1 : 0) + 38);
		}

		internal void SendGameEvents_SetDurtyChest(PgBirthdayManager pgBirthdayManager, SmallChestManager smallChestManager)
		{
			if (AbstractGameEventGui.InterfaceEnabled || pgBirthdayManager.IsValid)
			{
				Dictionary<string, object> dictionary = ProgressVersionSlotManager.ProgressGameEventsSlotManager.GetObject(pgBirthdayManager, smallChestManager);
				if (dictionary.Count > 1)
				{
					UpdateCommandsID_6(CommandsID.GameEvents_SetDurtyChest, dictionary, ProgressVersionSlotManager.ProgressGameEventsSlotManager);
				}
			}
		}

		internal void SendGameEvents_UpdateFreeSpin(int id, PgBirthdayManager.FreeSpin.SpinRule Status, int id98, ProgressType key26, GameData2 gameData22 = default)
		{
			PgBirthdayManager.FreeSpin freeSpin = ProgressVersionSlotManager.ProgressGameEventsSlotManager.ListFreeSpin.Find((PgBirthdayManager.FreeSpin x) => x.ChestId == id && x.Type == Status);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("i", id);
			dictionary.Add("c", id98);
			dictionary.Add("t", (int)Status);
			string text = default;
			object value = text;
			if (!text.IsValid2())
			{
				dictionary["oi"] = value;
				if (gameData22.Value != AddCurrencyCause.None)
				{
					dictionary["ca"] = (int)gameData22.Value;
				}
				if (gameData22.LegacyParameterData.IsValid)
				{
					dictionary["in"] = gameData22.LegacyParameterData.ValueItem;
				}
			}
			if (freeSpin == null)
			{
				PgBirthdayManager.FreeSpin item = new PgBirthdayManager.FreeSpin
				{
					ChestId = id,
					Type = Status,
					SpinsCount = id98
				};
				ProgressVersionSlotManager.ProgressGameEventsSlotManager.ListFreeSpin.Add(item);
			}
			else
			{
				freeSpin.SpinsCount = id98;
				if (freeSpin.SpinsCount == 0)
				{
					ProgressVersionSlotManager.ProgressGameEventsSlotManager.ListFreeSpin.Remove(freeSpin);
				}
			}
			UpdateCommandsID_6(CommandsID.GameEvents_UpdateFreeSpin, dictionary, ProgressVersionSlotManager.ProgressGameEventsSlotManager);
		}

		internal bool TryGameEvents_UpdateCurreny(int id74, string id41, bool items7, ProgressLotteryInappType key26 = ProgressLotteryInappType.None, GameData2 gameData2 = default, GameData3 gameData3 = default)
		{
			if (id74 != 0)
			{
				if (ProgressVersionSlotManager.ProgressGameEventsSlotManager.GetInt(id41) >= 0)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("i", ProgressVersionSlotManager.ProgressGameEventsSlotManager.GetInt(id41).ToString());
					dictionary.Add("ca", (int)key26);
					int num = 0;
					if (id74 <= 0)
					{
						int count = Math.Abs(id74);
						int index = ProgressVersionSlotManager.ProgressGameEventsSlotManager.GetInt2(id41);
						int val = ((index >= count) ? count : index);
						if (ProgressVersionSlotManager.ProgressGameEventsSlotManager.TryGameEvents_UpdateCurreny_3(index - val, id41))
						{
							dictionary.Add("dp", -val);
							num = 1;
						}
						int total = count - val;
						if (total > 0)
						{
							int id146 = ProgressVersionSlotManager.ProgressGameEventsSlotManager.GetInt3(id41) - total;
							if (ProgressVersionSlotManager.ProgressGameEventsSlotManager.IsValid(id146, id41))
							{
								dictionary.Add("d", -total);
								num = 1;
							}
						}
						if (num != 0 && ProgressUpdater.OnCurrencySpent != null)
						{
							new CurrencyEventArgs("EventCurrency", count, items7);
						}
						UpdateCommandsID_6(CommandsID.GameEvents_UpdateCurreny, dictionary, ProgressVersionSlotManager.ProgressGameEventsSlotManager);
						InhouseAnalytics GetColor = InhouseAnalytics.Instance;
						string key60 = "keys_" + id41;
						string commandSourceTag = key26.ToString();
						GetColor.Execute2(count, total, val, key60, commandSourceTag);
					}
					else
					{
						if (!items7)
						{
							int ValueN2 = id74 + ProgressVersionSlotManager.ProgressGameEventsSlotManager.GetInt3(id41);
							if (ProgressVersionSlotManager.ProgressGameEventsSlotManager.IsValid(ValueN2, id41))
							{
								dictionary.Add("d", id74);
								num = 1;
							}
						}
						else
						{
							int offset = ProgressVersionSlotManager.ProgressGameEventsSlotManager.GetInt2(id41);
							if (ProgressVersionSlotManager.ProgressGameEventsSlotManager.TryGameEvents_UpdateCurreny_3(offset + id74, id41))
							{
								dictionary.Add("dp", id74);
								num = 1;
							}
						}
						GameData2 ValueN2 = default;
						SaltedInt ValueN2 = default;
						ValueN2.LegacyParameterData.ValueN2 = ValueN2;
						GameData ValueN8 = default;
						ValueN2.LegacyParameterData.ValueN8 = ValueN8;
						string key13 = GetGameEventsUpdateCurrenyKey(key26, ValueN2);
						ValueN2.LegacyParameterData.ValueN2 = default;
						GameData ValueN2 = default;
						ValueN2.LegacyParameterData.ValueN8 = ValueN2;
						dictionary["src"] = GetOther_2(ValueN2, key13);
						ValueN2.LegacyParameterData.ValueN2 = default;
						GameData ValueN3 = default;
						ValueN2.LegacyParameterData.ValueN8 = ValueN3;
						ValueN2.LegacyParameterData.ValueN2 = default;
						GameData ValueN4 = default;
						ValueN2.LegacyParameterData.ValueN8 = ValueN4;
						dictionary["sc"] = (int)default;
						ValueN2.LegacyParameterData.ValueN2 = default;
						ValueN2.LegacyParameterData.ValueN8 = default;
						string GetIEnumerablestring = default;
						if (!GetIEnumerablestring.IsValid2())
						{
							dictionary["in"] = 6015;
							ValueN2.LegacyParameterData.ValueN2 = default;
							ValueN2.LegacyParameterData.ValueN8 = default;
							dictionary["oi"] = default;
						}
						if (num != 0)
						{
							Action<CurrencyEventArgs> action = ProgressUpdater.OnCurrencyAdded;
							if (action != null)
							{
								ProgressLotteryInappType addCause = default;
								if (key26 == ProgressLotteryInappType.Battle)
								{
									addCause = (ProgressLotteryInappType)38;
								}
								else
								{
									ValueN2.LegacyParameterData.ValueN2 = default;
									ValueN2.LegacyParameterData.ValueN8 = default;
									addCause = (ProgressLotteryInappType)gameData2.Value;
								}
								action(new CurrencyEventArgs("EventCurrency", id74, items7, (AddCurrencyCause)addCause));
							}
						}
						UpdateCommandsID_6(CommandsID.GameEvents_UpdateCurreny, dictionary, ProgressVersionSlotManager.ProgressGameEventsSlotManager);
						InhouseAnalytics getColor2 = InhouseAnalytics.Instance;
						string ValueN2 = "keys_" + id41;
						ValueN2.LegacyParameterData.ValueN2 = default;
						ValueN2.LegacyParameterData.ValueN8 = default;
						string commandSourceTag2 = GetGameEventsUpdateCurrenyKey(key26, ValueN2);
						ValueN2.LegacyParameterData.ValueN2 = default;
						ValueN2.LegacyParameterData.ValueN8 = default;
						getColor2.Execute(id74, ValueN2, commandSourceTag2, items7, ValueN2);
					}
					return (byte)num != 0;
				}
				UnityEngine.Debug.LogError($"UpdateEventCurrency fail: unknown eventId '{id41}', delta {id74}, paid {items7}, cause {key26}");
				return false;
			}
			return false;
		}

		internal static string GetGameEventsUpdateCurrenyKey(ProgressLotteryInappType key26, GameData2 gameData2)
		{
			if (key26 != ProgressLotteryInappType.None)
			{
				return key26.ToString();
			}
			GameData2 ValueN2 = gameData2;
			SaltedInt ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN2 = ValueN2;
			GameData ValueN8 = default;
			ValueN2.LegacyParameterData.ValueN8 = ValueN8;
			return GetGameData2_2(ValueN2, "GameEvents_UpdateCurreny");
		}

		internal static AddCurrencyCause GetProgressLotteryInappType(ProgressLotteryInappType key26, GameData2 gameData2)
		{
			if (key26 == ProgressLotteryInappType.Battle)
			{
				return AddCurrencyCause.Battle;
			}
			return gameData2.Value;
		}

		internal bool TryGameEvents_UpdateCurreny_2(int id146, string id41)
		{
			int num = id146 - ProgressVersionSlotManager.ProgressGameEventsSlotManager.GetInt3(id41);
			if (ProgressVersionSlotManager.ProgressGameEventsSlotManager.IsValid(id146, id41))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("i", ProgressVersionSlotManager.ProgressGameEventsSlotManager.GetInt(id41).ToString());
				dictionary.Add("d", num);
				GameData2 gameData2 = default;
				SaltedInt ValueN2 = default;
				gameData2.LegacyParameterData.ValueN2 = ValueN2;
				GameData ValueN8 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN8;
				dictionary["src"] = GetOther_2(gameData2, "SetFreeEventCurrency");
				UpdateCommandsID_6(CommandsID.GameEvents_UpdateCurreny, dictionary, ProgressVersionSlotManager.ProgressGameEventsSlotManager);
				return true;
			}
			return false;
		}

		internal bool TryGameEvents_UpdateCurreny_3(int id146, string id41)
		{
			int num = id146 - ProgressVersionSlotManager.ProgressGameEventsSlotManager.GetInt2(id41);
			if (ProgressVersionSlotManager.ProgressGameEventsSlotManager.TryGameEvents_UpdateCurreny_3(id146, id41))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("i", ProgressVersionSlotManager.ProgressGameEventsSlotManager.GetInt(id41).ToString());
				dictionary.Add("dp", num);
				GameData2 gameData2 = default;
				SaltedInt ValueN2 = default;
				gameData2.LegacyParameterData.ValueN2 = ValueN2;
				GameData ValueN8 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN8;
				dictionary["src"] = GetOther_2(gameData2, "SetPaidEventCurrency");
				UpdateCommandsID_6(CommandsID.GameEvents_UpdateCurreny, dictionary, ProgressVersionSlotManager.ProgressGameEventsSlotManager);
				return true;
			}
			return false;
		}

		internal void SendGameEvents_RemoveCurreny(string id41)
		{
			if (ProgressVersionSlotManager.ProgressGameEventsSlotManager.SendGameEvents_RemoveCurreny(id41))
			{
				string data4 = ProgressVersionSlotManager.ProgressGameEventsSlotManager.GetInt(id41).ToString();
				UpdateCommandsID_6(CommandsID.GameEvents_RemoveCurreny, data4, ProgressVersionSlotManager.ProgressGameEventsSlotManager);
			}
		}

		internal void SendGameEvents_RemoveGameEvent(int id53)
		{
			GameEventType gameEventType = ProgressVersionSlotManager.ProgressGameEventsSlotManager.GetGameEventType(id53);
			if (ProgressVersionSlotManager.ProgressGameEventsSlotManager.Execute(gameEventType, id53))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["t"] = gameEventType;
				dictionary["i"] = id53;
				UpdateCommandsID_6(CommandsID.GameEvents_RemoveGameEvent, dictionary, ProgressVersionSlotManager.ProgressGameEventsSlotManager);
			}
		}

		internal void SendGameModeHubTapRewardsSet(int id82)
		{
			List<string> list = new List<string>();
			Instance.UpdateSnapshotCause(SnapshotCause.GameModeHubTapReward);
			ProgressVersionSlotManager.GameModeHubGmhRewardsM.Execute(list, id82);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("c", list);
			dictionary.Add("d", id82);
			UpdateCommandsID_6(CommandsID.GameModeHubTapRewardsSet, dictionary, ProgressVersionSlotManager.GameModeHubGmhRewardsM);
			Instance.UpdateDictionarystring_8();
		}

		internal void SendGameModeHubTapRewardsSet_2(string categoryNames3, int id127)
		{
			Instance.UpdateSnapshotCause(SnapshotCause.GameModeHubTapReward);
			List<string> list = ProgressVersionSlotManager.GameModeHubGmhRewardsM.GetListstring();
			if (!list.Contains(categoryNames3))
			{
				list.Add(categoryNames3);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("c", list);
				if (ProgressVersionSlotManager.GameModeHubGmhRewardsM.GetInt() <= 0)
				{
					ProgressVersionSlotManager.GameModeHubGmhRewardsM.Execute(list, id127);
					dictionary["d"] = id127;
				}
				else
				{
					ProgressVersionSlotManager.GameModeHubGmhRewardsM.Execute2(list);
				}
				UpdateCommandsID_6(CommandsID.GameModeHubTapRewardsSet, dictionary, ProgressVersionSlotManager.GameModeHubGmhRewardsM);
			}
			Instance.UpdateDictionarystring_8();
		}

		internal void SendGameModeHubTapRewardsSet_3(List<string> items21, int id82)
		{
			Instance.UpdateSnapshotCause(SnapshotCause.GameModeHubTapReward);
			ProgressVersionSlotManager.GameModeHubGmhRewardsM.Execute(items21, id82);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("c", items21);
			dictionary.Add("d", id82);
			UpdateCommandsID_6(CommandsID.GameModeHubTapRewardsSet, dictionary, ProgressVersionSlotManager.GameModeHubGmhRewardsM);
			Instance.UpdateDictionarystring_8();
		}

		internal void SendGameModeShopInit(GameMode gameMode, int id116)
		{
			ProgressVersionSlotManager.GameModeShopSlotManager.GetGameHelper142((int)gameMode).Id = id116;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["g"] = (int)gameMode;
			dictionary["v"] = id116;
			UpdateCommandsID_6(CommandsID.GameModeShopInit, dictionary, ProgressVersionSlotManager.GameModeShopSlotManager);
		}

		internal void SendGameModeShopEquipItem(GameMode gameMode, PrimaryEnum categoryNames3, LegacyParameterData legacyParameterDat5)
		{
			ProgressVersionSlotManager.GameModeShopSlotManager.GetGameHelper14((int)gameMode)?.Execute3((int)categoryNames3, legacyParameterDat5.ValueItem);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["g"] = (int)gameMode;
			dictionary["c"] = (int)categoryNames3;
			dictionary["i"] = legacyParameterDat5.ValueItem;
			UpdateCommandsID_6(CommandsID.GameModeShopEquipItem, dictionary, ProgressVersionSlotManager.GameModeShopSlotManager);
		}

		internal void SendGameModeShopAddToBoughtItem(GameMode gameMode, LegacyParameterData legacyParameterDat5)
		{
			ProgressVersionSlotManager.GameModeShopSlotManager.GetGameHelper14((int)gameMode)?.Execute2(legacyParameterDat5.ValueItem);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["g"] = (int)gameMode;
			dictionary["i"] = legacyParameterDat5.ValueItem;
			UpdateCommandsID_6(CommandsID.GameModeShopAddToBoughtItem, dictionary, ProgressVersionSlotManager.GameModeShopSlotManager);
		}

		internal void SendGameModeShopUnEquipItems(GameMode gameMode, List<PrimaryEnum> items4)
		{
			WearItemDescriptor gameHelper142 = ProgressVersionSlotManager.GameModeShopSlotManager.GetGameHelper14((int)gameMode);
			List<int> list = new List<int>();
			foreach (PrimaryEnum item in items4)
			{
				gameHelper142?.Execute4((int)item);
				list.Add((int)item);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["g"] = (int)gameMode;
			dictionary["c"] = list;
			UpdateCommandsID_6(CommandsID.GameModeShopUnEquipItems, dictionary, ProgressVersionSlotManager.GameModeShopSlotManager);
		}

		internal void SendGameModeShopRemoveFromBuyItems(GameMode gameMode, List<LegacyParameterData> items38)
		{
			WearItemDescriptor gameHelper142 = ProgressVersionSlotManager.GameModeShopSlotManager.GetGameHelper14((int)gameMode);
			List<int> list = new List<int>();
			foreach (LegacyParameterData item in items38)
			{
				LegacyParameterData ValueN2 = item;
				gameHelper142?.Execute(ValueN2.ValueItem);
				list.Add(ValueN2.ValueItem);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["g"] = (int)gameMode;
			dictionary["i"] = list;
			UpdateCommandsID_6(CommandsID.GameModeShopRemoveFromBuyItems, dictionary, ProgressVersionSlotManager.GameModeShopSlotManager);
		}

		internal void SendGameModeShopAddFlag(GameMode gameMode, NoneEnum noneEnum)
		{
			ProgressVersionSlotManager.GameModeShopSlotManager.GetGameHelper14((int)gameMode)?.Execute5(noneEnum);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["g"] = (int)gameMode;
			dictionary["f"] = (int)noneEnum;
			UpdateCommandsID_6(CommandsID.GameModeShopAddFlag, dictionary, ProgressVersionSlotManager.GameModeShopSlotManager);
		}

		internal void SendGameModeShopRemoveFlag(GameMode gameMode, NoneEnum noneEnum)
		{
			ProgressVersionSlotManager.GameModeShopSlotManager.GetGameHelper14((int)gameMode)?.Execute6(noneEnum);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["g"] = (int)gameMode;
			dictionary["f"] = (int)noneEnum;
			UpdateCommandsID_6(CommandsID.GameModeShopRemoveFlag, dictionary, ProgressVersionSlotManager.GameModeShopSlotManager);
		}

		internal void UpdateCommandsID(CommandsID commandId2)
		{
			UpdateCommandsID_3(commandId2);
		}

		internal void UpdateCommandsID_2(CommandsID commandId2)
		{
			if (!(Initializer.Instance != null))
			{
				UpdateCommandsID_3(commandId2);
			}
		}

		internal void SendGameTaskChangeProgressBatch(string key35)
		{
			UpdateSnapshotCause(SnapshotCause.GameTaskReset);
			UpdateCommandsID_3(CommandsID.GameTaskChangeProgress);
			if (ProgressVersionSlotManager.GameTaskSlotManager.IsValid(key35))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = key35;
				UpdateCommandsID_6(CommandsID.GameTaskReset, dictionary, ProgressVersionSlotManager.GameTaskSlotManager);
			}
			UpdateDictionarystring_8();
		}

		private void SendGameTaskReset(string key35)
		{
			if (ProgressVersionSlotManager.GameTaskSlotManager.IsValid(key35))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = key35;
				UpdateCommandsID_6(CommandsID.GameTaskReset, dictionary, ProgressVersionSlotManager.GameTaskSlotManager);
			}
		}

		internal void SendGameTaskChangeProgressBatch_2(TaskBookEnum taskBookEnum)
		{
			UpdateSnapshotCause(SnapshotCause.GameTaskReset);
			UpdateCommandsID_3(CommandsID.GameTaskChangeProgress);
			ProgressVersionSlotManager.GameTaskSlotManager.Execute2(taskBookEnum);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["t"] = (int)taskBookEnum;
			UpdateCommandsID_6(CommandsID.GameTaskResetAllTasks, dictionary, ProgressVersionSlotManager.GameTaskSlotManager);
			UpdateDictionarystring_8();
		}

		internal void SendGameTaskResetAllTasks(TaskBookEnum taskBookEnum)
		{
			ProgressVersionSlotManager.GameTaskSlotManager.Execute2(taskBookEnum);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["t"] = (int)taskBookEnum;
			UpdateCommandsID_6(CommandsID.GameTaskResetAllTasks, dictionary, ProgressVersionSlotManager.GameTaskSlotManager);
		}

		private void UpdateCommandsID_3(CommandsID commandId2)
		{
			Dictionary<string, object> dictionary = ProgressVersionSlotManager.GameTaskSlotManager.GetObject();
			if (dictionary.Count != 0)
			{
				UpdateCommandsID_6(commandId2, dictionary, ProgressVersionSlotManager.GameTaskSlotManager);
				ProgressVersionSlotManager.GameTaskSlotManager.Execute();
			}
		}

		internal void SendGatchaGifts_UpdateConfigVersion(int id116)
		{
			if (ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.ValueItem2.Id2 != id116)
			{
				ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.ValueItem2.Id2 = id116;
				UpdateCommandsID_6(CommandsID.GatchaGifts_UpdateConfigVersion, id116, ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager);
			}
		}

		internal void SendGatchaGifts_UpdateGiftTime(long id67)
		{
			ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.Id = id67;
			UpdateCommandsID_6(CommandsID.GatchaGifts_UpdateGiftTime, id67, ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager);
		}

		internal void SendGatchaGifts_UpdateGiftList(int[] id33)
		{
			ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.Listint = id33.ToList();
			UpdateCommandsID_6(CommandsID.GatchaGifts_UpdateGiftList, id33, ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager);
		}

		internal void SendGatchaGifts_UpdateCachedState(Dictionary<string, string> stringVal3)
		{
			Dictionary<string, string> GetString = ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.GetString2(ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.stringVal3);
			Dictionary<string, string> GetString = ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.GetString2(stringVal3);
			Dictionary<string, string> dictionary = ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.GetObject(GetString, GetString);
			if (dictionary.Count == 0)
			{
				return;
			}
			if (stringVal3 != null)
			{
				ProgressGatchaGiftsSlotManager progressGatchaGiftsSlotManager2 = ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager;
				Func<KeyValuePair<string, string>, string> keySelector = (KeyValuePair<string, string> x) => x.Key;
				Func<KeyValuePair<string, string>, string> elementSelector = (KeyValuePair<string, string> x) => x.Value;
				progressGatchaGiftsSlotManager2.stringVal3 = stringVal3.ToDictionary(keySelector, elementSelector);
			}
			else
			{
				ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.stringVal3.Clear();
			}
			UpdateCommandsID_6(CommandsID.GatchaGifts_UpdateCachedState, dictionary, ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager);
		}

		internal void SendGatchaGifts_UpdateFreeSpin(int id64)
		{
			if (id64 != ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.CompareToStruct.Id2)
			{
				ProgressGatchaGiftsSlotManager progressGatchaGiftsSlotManager2 = ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager;
				int GetInternal = SaltedInt.GetInt();
				SaltedInt CompareToStruct = new SaltedInt(GetInternal, id64);
				progressGatchaGiftsSlotManager2.CompareToStruct = CompareToStruct;
				UpdateCommandsID_6(CommandsID.GatchaGifts_UpdateFreeSpin, id64, ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager);
			}
		}

		internal void SendGatchaGifts_UpdateGiftIndex(int id11)
		{
			if (id11 != ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.CompareToStruct3.Id2)
			{
				ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.CompareToStruct3.Id2 = id11;
				UpdateCommandsID_6(CommandsID.GatchaGifts_UpdateGiftIndex, id11, ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager);
			}
		}

		internal void UpdateProgress_13(int id99)
		{
			if (id99 != ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.CompareToStruct2.Id2)
			{
				ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.CompareToStruct2.Id2 = id99;
				ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager.Execute();
			}
		}

		internal void SendGatchaGifts_UpdateSpinStep(int id101, bool flag8, Action<ProgressKey1528Manager> callback2)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id101;
			if (flag8)
			{
				dictionary["tg"] = 1;
			}
			HandleSlots(CommandsID.GatchaGifts_UpdateSpinStep, dictionary, ProgressVersionSlotManager.ProgressGatchaGiftsSlotManager, SnapshotCause.GatchaSpin, GiveItemCause.Gift, callback2);
		}

		internal void AddGiftInSlot(IEnumerable<GiftSystemFromManager> items15, string categoryNames3)
		{
			List<GiftSystemFromManager> gifts = items15.ToList();
			if (categoryNames3 == "1")
			{
				ProgressVersionSlotManager.ProgressGiftsSlotManager.List.AddRange(gifts);
			}
			else if (categoryNames3 == "2")
			{
				ProgressVersionSlotManager.ProgressGiftsSlotManager.List2.AddRange(gifts);
			}
			Dictionary<object, object> payload = new Dictionary<object, object>
			{
				["category"] = categoryNames3,
				["gifts"] = new List<Dictionary<string, object>>(gifts.Select((GiftSystemFromManager x) => x.GetObject()))
			};
			UpdateCommandsID_6(CommandsID.AddGiftInSlot, payload, ProgressVersionSlotManager.ProgressGiftsSlotManager);
		}

		internal void SendReplaceGiftsInSlot(IEnumerable<GiftSystemFromManager> items15, string categoryNames3)
		{
			List<GiftSystemFromManager> list = items15.ToList();
			if (categoryNames3 == "2")
			{
				int count = ProgressVersionSlotManager.ProgressGiftsSlotManager.List2.Count;
				ProgressVersionSlotManager.ProgressGiftsSlotManager.List2.Clear();
				ProgressVersionSlotManager.ProgressGiftsSlotManager.List2.AddRange(list);
				bool flag = ProgressVersionSlotManager.ProgressGiftsSlotManager.List2.Count == 0;
				if (count == 0 && flag)
				{
					return;
				}
			}
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			dictionary["category"] = categoryNames3;
			string key = "gifts";
			Func<GiftSystemFromManager, Dictionary<string, object>> selector = (GiftSystemFromManager x) => x.GetObject();
			dictionary[key] = new List<Dictionary<string, object>>(list.Select(selector));
			UpdateCommandsID_6(CommandsID.ReplaceGiftsInSlot, dictionary, ProgressVersionSlotManager.ProgressGiftsSlotManager);
		}

		internal List<LegacyParameterData> ProcessUnpackGift(GiftSystemFromManager giftSystemFromMana2, Action<WargiftManager, List<LegacyParameterData>> items24 = null)
		{
			if (ProgressVersionSlotManager.ProgressGiftsSlotManager.List2.Remove(giftSystemFromMana2))
			{
				List<LegacyParameterData> result = GetKey1528List(giftSystemFromMana2, items24);
				ProgressVersionSlotManager.ProgressGiftsSlotManager.List3.Add(giftSystemFromMana2);
				Dictionary<object, object> dictionary = new Dictionary<object, object>();
				string key = "gifts";
				List<object> list = new List<object>();
				list.Add(giftSystemFromMana2.UniqueClientId);
				dictionary[key] = list;
				UpdateCommandsID_6(CommandsID.UnpackGift, dictionary, ProgressVersionSlotManager.ProgressGiftsSlotManager);
				return result;
			}
			return null;
		}

		private static List<LegacyParameterData> GetKey1528List(GiftSystemFromManager giftSystemFromMana2, Action<WargiftManager, List<LegacyParameterData>> items24)
		{
			List<LegacyParameterData> result = new List<LegacyParameterData>();
			string CommandIndex = giftSystemFromMana2.UniqueClientId.ToString();
			CommandSourceTag commandSourceTag2 = new CommandSourceTag("gift", CommandIndex);
			SaltedInt saltedInt2 = default;
			GameData ValueN32 = default;
			GameData ValueN23 = ValueN32;
			GameData2 ValueN2 = default;
			GameData2 itemObtainParams = ValueN2;
			itemObtainParams.Value = default;
			List<LegacyParameterData> list = InventoryItemFactory.GetList(giftSystemFromMana2.GetList());
			if (list.Count > 0)
			{
				LegacyParameterData ValueN2 = list.First();
				if (ValueN2.CommandRequestStatus != OfferItemType.ClanLootBox)
				{
					itemObtainParams.TestEnum = TestEnum.UnpackGift;
					result = list;
					list.ForEach((LegacyParameterData x) =>
					{
						ResultItemsService ValueN2 = ResultItemsService.Instance;
						GameData2? ValueN49 = default;
						GameData2? ValueN32 = ValueN49;
						GameData2? gameData25 = ValueN32.GetValueOrDefault();
						ValueN2.Execute(x, ValueN49);
					});
				}
				else
				{
					Closure_Helper6 closureHelper62 = default;
					WargiftManager clanLootBox = ResultItemsService.Instance.GetOfferIconsManager<WargiftManager>(ValueN2.ValueItem);
					if (clanLootBox != null)
					{
						closureHelper62.itemObtainParams.TestEnum = TestEnum.None;
						ClanLootBoxController instance = Singleton<ClanLootBoxController>.Instance;
						WargiftManager Execute4 = clanLootBox;
						string key15 = giftSystemFromMana2.UniqueClientId;
						saltedInt2 = default;
						ValueN23 = default;
						Action<List<LegacyParameterData>> Execute = (List<LegacyParameterData> rewards) =>
						{
							HandleLeader(clanLootBox, rewards);
							closureHelper62.onClanLootBoxOpened?.Invoke(clanLootBox, rewards);
						};
						string commandSourceTag = "gift";
						Action<string> callback = (string _) =>
						{
							InfoWindowController.Execute(EnglishManager.GetString("Key_1528"));
						};
						GameData2 gameData2 = default;
						gameData2.LegacyParameterData.ValueN2 = saltedInt2;
						gameData2.LegacyParameterData.ValueN8 = ValueN23;
						instance.Execute(Execute4, gameData2, commandSourceTag, key15, Execute, callback);
					}
				}
			}
			return result;
		}

		private static void HandleLeader(WargiftManager wargiftManager, List<LegacyParameterData> items16)
		{
			try
			{
				CaughtExceptionInNotifyBManager.Execute3(wargiftManager.ModuleData.Id, wargiftManager.ModuleData.Type);
				InhouseAnalytics.Instance.Execute3(wargiftManager, 0, "leader", null, items16);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogErrorFormat("Exception in sending enqueue clan leader chest: {0}", ex);
			}
		}

		internal void RemoveGiftFromSlot(IEnumerable<string> items41, string categoryNames3)
		{
			List<string> giftIdsList = items41.ToList();
			List<GiftSystemFromManager> list = default;
			Predicate<GiftSystemFromManager> match = default;
			switch (categoryNames3)
			{
			default:
				return;
			case "1":
				list = ProgressVersionSlotManager.ProgressGiftsSlotManager.List;
				match = (Predicate<GiftSystemFromManager>)RuntimeHelpers.GetUninitializedObject(typeof(Predicate<GiftSystemFromManager>));
				break;
			case "3":
				list = ProgressVersionSlotManager.ProgressGiftsSlotManager.List3;
				match = (Predicate<GiftSystemFromManager>)RuntimeHelpers.GetUninitializedObject(typeof(Predicate<GiftSystemFromManager>));
				break;
			case "2":
				list = ProgressVersionSlotManager.ProgressGiftsSlotManager.List2;
				match = (Predicate<GiftSystemFromManager>)RuntimeHelpers.GetUninitializedObject(typeof(Predicate<GiftSystemFromManager>));
				break;
			case "4":
				list = ProgressVersionSlotManager.ProgressGiftsSlotManager.List4;
				match = (Predicate<GiftSystemFromManager>)RuntimeHelpers.GetUninitializedObject(typeof(Predicate<GiftSystemFromManager>));
				break;
			}
			if (list.RemoveAll(match) != 0)
			{
				Dictionary<object, object> dictionary = new Dictionary<object, object>();
				dictionary["category"] = categoryNames3;
				dictionary["gifts"] = giftIdsList;
				UpdateCommandsID_6(CommandsID.RemoveGiftFromSlot, dictionary, ProgressVersionSlotManager.ProgressGiftsSlotManager);
			}
		}

		internal void SendReturnGift(GiftSystemFromManager giftSystemFromMana3, GiftSystemFromManager giftSystemFromMana)
		{
			if (giftSystemFromMana3 == null || giftSystemFromMana == null || !GiftSystemErrCodeManager.Instance.IsValid(giftSystemFromMana3) || !GiftSystemErrCodeManager.IsValid2(giftSystemFromMana3))
			{
				return;
			}
			if (giftSystemFromMana3.FromUser != giftSystemFromMana.ForUser)
			{
				return;
			}
			if (giftSystemFromMana3.ForUser != giftSystemFromMana.FromUser)
			{
				return;
			}
			if (giftSystemFromMana3.UniqueClientId != giftSystemFromMana.ReturnParentId)
			{
				return;
			}
			if (!(giftSystemFromMana.UniqueClientId != giftSystemFromMana3.ReturnChildId))
			{
				ProgressVersionSlotManager.ProgressGiftsSlotManager.List2.RemoveAll((GiftSystemFromManager x) => x.UniqueClientId == giftSystemFromMana3.UniqueClientId);
				ProgressVersionSlotManager.ProgressGiftsSlotManager.List.Add(giftSystemFromMana);
				ProgressVersionSlotManager.ProgressGiftsSlotManager.List4.Add(giftSystemFromMana3);
				Dictionary<object, object> dictionary = new Dictionary<object, object>();
				dictionary["parent_gift"] = giftSystemFromMana3.GetObject();
				dictionary["child_gift"] = giftSystemFromMana.GetObject();
				UpdateCommandsID_6(CommandsID.ReturnGift, dictionary, ProgressVersionSlotManager.ProgressGiftsSlotManager);
			}
		}

		internal void HandlePrId(string key53)
		{
			string key52 = SuffixCommandIndex;
			List<ProgressLoadService> objectVal27 = new List<ProgressLoadService>();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("pr_id", key53);
			AddPurhasedGadget(key52, GetPv_2(179, key52, dictionary, objectVal27));
		}

		internal static string GetX3Key(string key48)
		{
			string suffix = string.Empty;
			string prefix = string.Empty;
			string bonusPrefix = string.Empty;
			ClanChestManager.ClanChestManagerNested offerType = (ClanChestManager.ClanChestManagerNested)(-1);
			InappRememberedBonus rememberedBonus = ClanChestManager.GetInappRememberedBonus(key48);
			if (rememberedBonus == null)
			{
				InappsOffersType inappType = InappsPeriodicRewardManager.Instance.GetInappsOffersType(key48);
				if (inappType == InappsOffersType.Gems && suffix.IsValid2())
				{
					int gemsId = MainStoreAdaptiveManager.GetInt(CustomCapeEnum.RealGems, key48);
					int mult = MultiplierManager.Instance.GetInt(2015, gemsId);
					if (mult > 0)
					{
						prefix = $"x{mult}";
					}
				}
				else if (inappType == InappsOffersType.Coins && suffix.IsValid2())
				{
					int coinsId = MainStoreAdaptiveManager.GetInt(CustomCapeEnum.RealCoins, key48);
					int mult = MultiplierManager.Instance.GetInt(1015, coinsId);
					if (mult > 0)
					{
						prefix = $"x{mult}";
					}
				}
			}
			else
			{
				offerType = ClanChestManager.GetClanChestManagerNest(rememberedBonus).ProgressOfferType;
				suffix = StoreKitEventListener.GetString(offerType, rememberedBonus);
				prefix = StoreKitEventListener.GetString2(rememberedBonus);
				if (offerType != (ClanChestManager.ClanChestManagerNested)(-1))
				{
					bonusPrefix = prefix + ClanChestManager.GetString(default);
				}
			}
			if (rememberedBonus != null && rememberedBonus.Multiplier > 0)
			{
				bonusPrefix = $"x{rememberedBonus.Multiplier}_";
			}
			string result = bonusPrefix + key48 + suffix;
			if (prefix == "x3_" && result.IndexOf("x3_", StringComparison.Ordinal) != 0)
			{
				result = prefix + result;
			}
			if (result.Length > 49)
			{
				result = result.Substring(0, 49);
			}
			return result;
		}

		internal void SendValidateInApp(string key28, string key12, string objectVal21 = "", Dictionary<string, object> objectVal2 = null, bool flag16 = false, IEnumerable<uint> items40 = null)
		{
			ProgressVersionSlotManager.ProgressInApSlManager.SendValidateInApp(key28);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("tid", key28);
			dictionary.Add("it", GetX3Key(key12));
			if (!string.IsNullOrEmpty(objectVal21))
			{
				dictionary.Add("data", objectVal21);
			}
			long num = (Device.IsEnabled ? (-1L) : 0L);
			dictionary["td"] = (int)num + 2;
			ProgressOidManager.Execute(dictionary, ClanChestManager.GetString2(key12));
			ProgressOidManager.Execute2(dictionary, ClanChestManager.GetInt(key12));
			if (objectVal2 != null)
			{
				foreach (var entry in objectVal2)
				{
					dictionary[entry.Key] = entry.Value;
				}
			}
			UpdateCommandsID_6(CommandsID.ValidateInApp, dictionary, ProgressVersionSlotManager.ProgressInApSlManager);
			if (items40 != null && _countStartedSnapshots > 0)
			{
				List<string> list = _listString;
				if (list.Count > 0)
				{
					UpdateIEnumerableuint(list[list.Count - 1], items40);
				}
			}
		}

		internal void HandleReceipt(ProgressHelper progressHelper)
		{
			if (!Defs.IsEnabled2)
			{
				string Execute = ((!progressHelper.IsEnabled) ? ServerEventNames.PurchasePrevalidate : ServerEventNames.SubscribePrevalidate);
				WebSocketHelper.Execute(Execute, HandleReqId);
				Dictionary<object, object> dictionary = new Dictionary<object, object>();
				dictionary.Add("tid", progressHelper.key4);
				if (!string.IsNullOrEmpty(progressHelper.Name))
				{
					string key = (progressHelper.IsEnabled ? "receipt" : "data");
					dictionary.Add(key, progressHelper.Name);
				}
				if (progressHelper.IsEnabled)
				{
					string key48 = progressHelper.key48;
					TargetAdManager.GetString2(Array.IndexOf(InappsPeriodicRewardManager.String, key48));
					TargetAdManager ValueN2 = SocialIdManager.TargetAdManager;
					string key2 = "main_player_id";
					string value = ValueN2?.GetString();
					dictionary[key2] = value;
					dictionary["product_id"] = progressHelper.key48;
					dictionary["platform"] = ProtocolListGetter.Value.ToString();
				}
				if (progressHelper.CurrentInstance != null)
				{
					foreach (var entry in progressHelper.CurrentInstance)
					{
						dictionary[entry.Key] = entry.Value;
					}
				}
				UnityEngine.Debug.Log("[InAppSocket] PrevalidateInapp: " + progressHelper.key4);
				WebSocketManager instance = Singleton<WebSocketManager>.Instance;
				string ValueItem = ((!progressHelper.IsEnabled) ? ServerEventNames.PurchasePrevalidate : ServerEventNames.SubscribePrevalidate);
				int key3 = instance.Send(ValueItem, dictionary, 20f);
				progressHelper.Id++;
				_mapIntItem.Add(key3, progressHelper);
			}
			else
			{
				Singleton<CoroutineRunner>.Instance.StartCoroutine(EmptyCoroutine());
			}
		}

		private void HandleReqId(Dictionary<string, object> objectVal24, Dictionary<object, object> objectVal3, List<byte[]> items29)
		{
			Dictionary<string, object> dictionary = null;
			int num = 0;
			int key = Convert.ToInt32(objectVal24["req_id"]);
			if (!_mapIntItem.ContainsKey(key))
			{
				return;
			}
			ProgressHelper request = _mapIntItem[key];
			_mapIntItem.Remove(key);
			if (!objectVal24["status"].Equals("ok"))
			{
				num = Convert.ToInt32(objectVal24["err_code"]);
				UnityEngine.Debug.Log("[InAppSocket] PrevalidateHandler code: " + num);
				int count = num;
				if (count == 1901)
				{
					request.Action();
					return;
				}
				ProgressHelper progressHelper2 = request;
				float GetCoroutine2 = default;
				Action GetCoroutine = default;
				if (count != 1903)
				{
					ProgressHelper progressHelper3 = progressHelper2;
					if (!progressHelper2.IsEnabled)
					{
						progressHelper2.InvokeCallback(null);
						return;
					}
					GetCoroutine2 = progressHelper3.GetFloat();
					Action action = (Action)RuntimeHelpers.GetUninitializedObject(typeof(Action));
					GetCoroutine = action;
				}
				else
				{
					GetCoroutine2 = progressHelper2.GetFloat();
					Action action = (Action)RuntimeHelpers.GetUninitializedObject(typeof(Action));
					GetCoroutine = action;
				}
				CoroutineRunner.GetCoroutine3(GetCoroutine2, GetCoroutine);
				return;
			}
			try
			{
				if (request.IsEnabled)
				{
					dictionary = new Dictionary<string, object>();
					dictionary.Add("active", objectVal24["active"]);
					dictionary.Add("expires_date", objectVal24["expires_date"]);
				}
				request.InvokeCallback(dictionary);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogErrorFormat("Exception in get response on subscription transaction: {0}", ex);
			}
		}

		private void UpdateProgress_14(WebSocketMService.WebSocketMServiceNested arg6)
		{
			if ((arg6.ValueN4.Equals(ServerEventNames.PurchasePrevalidate) || arg6.ValueN4.Equals(ServerEventNames.SubscribePrevalidate)) && _mapIntItem.ContainsKey(arg6.Detail))
			{
				ProgressHelper progressHelper = _mapIntItem[arg6.Detail];
				_mapIntItem.Remove(arg6.Detail);
				HandleReceipt(progressHelper);
			}
		}

		internal static IEnumerator RunProgressHelperCoroutine(ProgressHelper progressHelper)
		{
			yield break;
		}

		internal void SendInappTransactionAddTransaction(RewardsService rewardsService)
		{
			ProgressVersionSlotManager.ProgressInappTransactionSlotManager.SendValidateInApp(rewardsService);
			Dictionary<string, object> data4 = rewardsService.GetObject();
			UpdateCommandsID_6(CommandsID.InappTransactionAddTransaction, data4, ProgressVersionSlotManager.ProgressInappTransactionSlotManager);
		}

		internal void SendInappTransactionsMarkTransactionAsRefunded(List<RewardsService> items23)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (RewardsService item in ProgressVersionSlotManager.ProgressInappTransactionSlotManager.List)
			{
				RewardsService tmpSave = item;
				if (items23.Exists((RewardsService tr) => tr.GetString() == tmpSave.GetString()))
				{
					tmpSave.Execute();
					Dictionary<string, object> value = new Dictionary<string, object>();
					dictionary[tmpSave.GetString()] = value;
				}
			}
			UpdateCommandsID_6(CommandsID.InappTransactionsMarkTransactionAsRefunded, dictionary, ProgressVersionSlotManager.ProgressInappTransactionSlotManager);
		}

		internal void SendWebShopTransactionAddTransaction(RewardsService2 rewardsService)
		{
			ProgressVersionSlotManager.ProgressInappTransactionSlotManager.SendValidateInApp(rewardsService);
			Dictionary<string, object> data4 = rewardsService.GetObject();
			UpdateCommandsID_6(CommandsID.WebShopTransactionAddTransaction, data4, ProgressVersionSlotManager.ProgressInappTransactionSlotManager);
		}

		internal void SendWebShopTransactionsMarkTransactionAsRefunded(List<RewardsService2> items23)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (RewardsService2 item in ProgressVersionSlotManager.ProgressInappTransactionSlotManager.List2)
			{
				RewardsService2 tmpSave = item;
				if (items23.Exists((RewardsService2 tr) => tr.GetString() == tmpSave.GetString()))
				{
					tmpSave.Execute();
					Dictionary<string, object> value = new Dictionary<string, object>();
					dictionary[tmpSave.GetString()] = value;
				}
			}
			UpdateCommandsID_6(CommandsID.WebShopTransactionsMarkTransactionAsRefunded, dictionary, ProgressVersionSlotManager.ProgressInappTransactionSlotManager);
		}

		internal void SendInventoryAddItemConsumable(LegacyParameterData legacyParameterDat5, GameData2 gameData22)
		{
			if (legacyParameterDat5.ValueItem != ClanLootboxPointBuffManager.Id)
			{
				LegacyParameterData ValueN2 = default;
				ProgressVersionSlotManager.ProgressInventorySlotManager.Execute(ValueN2);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(PARAMS_OFFER_ITEM_TYPE, legacyParameterDat5.Id);
				dictionary.Add(PARAMS_ITEM_INDEX, legacyParameterDat5.ValueItem);
				dictionary.Add(PARAMS_ITEM_COUNT, legacyParameterDat5.Value);
				GameData2 ValueN2 = gameData22;
				SaltedInt ValueN2 = default;
				ValueN2.LegacyParameterData.ValueN2 = ValueN2;
				GameData ValueN8 = default;
				ValueN2.LegacyParameterData.ValueN8 = ValueN8;
				if (ValueN2.OfferwallTapjoyType != OfferwallTapjoyType.None)
				{
					ValueN2 = gameData22;
					ValueN2.LegacyParameterData.ValueN2 = default;
					GameData ValueN2 = default;
					ValueN2.LegacyParameterData.ValueN8 = ValueN2;
					object value4 = (int)ValueN2.OfferwallTapjoyType;
					dictionary.Add(PARAMS_SOURCE, value4);
					ValueN2 = gameData22;
					ValueN2.LegacyParameterData.ValueN2 = default;
					GameData ValueN3 = default;
					ValueN2.LegacyParameterData.ValueN8 = ValueN3;
					if ((ulong)ValueN2.SnapshotCause >> 32 != 0L)
					{
						ValueN2 = gameData22;
						ValueN2.LegacyParameterData.ValueN2 = default;
						GameData ValueN4 = default;
						ValueN2.LegacyParameterData.ValueN8 = ValueN4;
						object value5 = (int)((ulong)ValueN2.SnapshotCause >> 32);
						dictionary[PARAMS_CAUSE] = value5;
					}
				}
				ValueN2 = gameData22;
				ValueN2.LegacyParameterData.ValueN2 = default;
				ValueN2.LegacyParameterData.ValueN8 = default;
				if (!ValueN2.Name.IsValid2())
				{
					ValueN2 = gameData22;
					ValueN2.LegacyParameterData.ValueN2 = default;
					ValueN2.LegacyParameterData.ValueN8 = default;
					dictionary.Add(PARAMS_OFFER_ID, ValueN2.Name);
					ValueN2 = gameData22;
					ValueN2.LegacyParameterData.ValueN2 = default;
					ValueN2.LegacyParameterData.ValueN8 = default;
					if ((ulong)ValueN2.SnapshotCause >> 32 != 0L)
					{
						ValueN2 = gameData22;
						ValueN2.LegacyParameterData.ValueN2 = default;
						ValueN2.LegacyParameterData.ValueN8 = default;
						object value6 = (int)((ulong)ValueN2.SnapshotCause >> 32);
						dictionary[PARAMS_CAUSE] = value6;
					}
				}
				ValueN2 = gameData22;
				ValueN2.LegacyParameterData.ValueN2 = default;
				ValueN2.LegacyParameterData.ValueN8 = default;
				string key13 = GetGameData2_2(ValueN2, "InventoryAddItemConsumable");
				ValueN2 = gameData22;
				ValueN2.LegacyParameterData.ValueN2 = default;
				ValueN2.LegacyParameterData.ValueN8 = default;
				dictionary["src"] = GetOther_2(ValueN2, key13);
				UpdateCommandsID_6(CommandsID.InventoryAddItemConsumable, dictionary, ProgressVersionSlotManager.ProgressInventorySlotManager);
			}
			else
			{
				UnityEngine.Debug.LogErrorFormat("InventoryAddConsumableItem ERROR_INDEX {0}_{1}: ", legacyParameterDat5.CommandRequestStatus, legacyParameterDat5.Detail);
			}
		}

		internal void SendInventoryRemoveItemConsumable(LegacyParameterData legacyParameterDat5)
		{
			if (legacyParameterDat5.ValueItem != ClanLootboxPointBuffManager.Id && ProgressVersionSlotManager.ProgressInventorySlotManager.IsValid4(legacyParameterDat5))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(PARAMS_OFFER_ITEM_TYPE, legacyParameterDat5.Id);
				dictionary.Add(PARAMS_ITEM_INDEX, legacyParameterDat5.ValueItem);
				dictionary.Add(PARAMS_ITEM_COUNT, legacyParameterDat5.Value);
				UpdateCommandsID_6(CommandsID.InventoryRemoveItemConsumable, dictionary, ProgressVersionSlotManager.ProgressInventorySlotManager);
			}
		}

		internal bool TryInventoryAddItemExpiry(LegacyParameterData legacyParameterDat5, long timestamp13, GameData2 gameData22)
		{
			if (legacyParameterDat5.ValueItem != ClanLootboxPointBuffManager.Id)
			{
				if (timestamp13 > 0L)
				{
					ProgressVersionSlotManager.ProgressInventoryExpirySlotManager.Execute(legacyParameterDat5, timestamp13);
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add(PARAMS_OFFER_ITEM_TYPE, legacyParameterDat5.Id);
					dictionary.Add(PARAMS_ITEM_INDEX, legacyParameterDat5.ValueItem);
					dictionary.Add(PARAMS_STORAGE_ID, legacyParameterDat5.Id2);
					dictionary.Add(PARAMS_SLOT_TYPE, timestamp13);
					GameData2 ValueN2 = gameData22;
					SaltedInt ValueN2 = default;
					ValueN2.LegacyParameterData.ValueN2 = ValueN2;
					GameData ValueN8 = default;
					ValueN2.LegacyParameterData.ValueN8 = ValueN8;
					string GetIEnumerablestring = default;
					if (!GetIEnumerablestring.IsValid2())
					{
						ValueN2 = gameData22;
						ValueN2.LegacyParameterData.ValueN2 = default;
						GameData ValueN2 = default;
						ValueN2.LegacyParameterData.ValueN8 = ValueN2;
						dictionary.Add(PARAMS_OFFER_ID, default);
						ValueN2.LegacyParameterData.ValueN2 = default;
						GameData ValueN3 = default;
						ValueN2.LegacyParameterData.ValueN8 = ValueN3;
						if (gameData22.Value != AddCurrencyCause.None)
						{
							ValueN2.LegacyParameterData.ValueN2 = default;
							GameData ValueN4 = default;
							ValueN2.LegacyParameterData.ValueN8 = ValueN4;
							object value6 = (int)gameData22.Value;
							dictionary[PARAMS_CAUSE] = value6;
						}
					}
					ValueN2 = gameData22;
					ValueN2.LegacyParameterData.ValueN2 = default;
					ValueN2.LegacyParameterData.ValueN8 = default;
					string key13 = GetGameData2_2(ValueN2, "InventoryAddItemExpiry");
					ValueN2 = gameData22;
					ValueN2.LegacyParameterData.ValueN2 = default;
					ValueN2.LegacyParameterData.ValueN8 = default;
					dictionary["src"] = GetOther_2(ValueN2, key13);
					UpdateCommandsID_6(CommandsID.InventoryAddItemExpiry, dictionary, ProgressVersionSlotManager.ProgressInventoryExpirySlotManager);
					return true;
				}
				UnityEngine.Debug.LogError("invalid server time in InventoryAddExpiryItem");
				return false;
			}
			UnityEngine.Debug.LogErrorFormat("InventoryAddExpiryItem ERROR_INDEX {0}_{1}: ", legacyParameterDat5.CommandRequestStatus, legacyParameterDat5.Detail);
			return false;
		}

		internal void SendInventoryRemoveItemExpiry(LegacyParameterData legacyParameterDat5)
		{
			if (legacyParameterDat5.ValueItem != ClanLootboxPointBuffManager.Id)
			{
				ProgressVersionSlotManager.ProgressInventoryExpirySlotManager.IsValid(legacyParameterDat5);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(PARAMS_OFFER_ITEM_TYPE, legacyParameterDat5.Id);
				dictionary.Add(PARAMS_ITEM_INDEX, legacyParameterDat5.ValueItem);
				UpdateCommandsID_6(CommandsID.InventoryRemoveItemExpiry, dictionary, ProgressVersionSlotManager.ProgressInventoryExpirySlotManager);
			}
			else
			{
				UnityEngine.Debug.LogErrorFormat("InventoryRemoveExpiryItem ERROR_INDEX {0}_{1}: ", legacyParameterDat5.CommandRequestStatus, legacyParameterDat5.Detail);
			}
		}

		internal int ProcessInventoryAddItemUnique(LegacyParameterData legacyParameterDat5, GameData2 gameData22 = default)
		{
			if (legacyParameterDat5.ValueItem != ClanLootboxPointBuffManager.Id)
			{
				int num = ProgressVersionSlotManager.ProgressInventorySlotManager.GetInt(legacyParameterDat5);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(PARAMS_OFFER_ITEM_TYPE, legacyParameterDat5.Id);
				dictionary.Add(PARAMS_ITEM_UNIQUE_ID, num);
				dictionary.Add(PARAMS_ITEM_INDEX, legacyParameterDat5.ValueItem);
				dictionary.Add(PARAMS_UNIQUE_GENERATE_ID, ProgressVersionSlotManager.ProgressInventorySlotManager.Id);
				GameData2 gameData2 = gameData22;
				SaltedInt ValueN2 = default;
				gameData2.LegacyParameterData.ValueN2 = ValueN2;
				GameData ValueN8 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN8;
				string key13 = GetGameData2_2(gameData2, "InventoryAddItemUnique");
				gameData2 = gameData22;
				gameData2.LegacyParameterData.ValueN2 = default;
				GameData ValueN2 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN2;
				dictionary["src"] = GetOther_2(gameData2, key13);
				UpdateCommandsID_6(CommandsID.InventoryAddItemUnique, dictionary, ProgressVersionSlotManager.ProgressInventorySlotManager);
				return num;
			}
			return -1;
		}

		internal void SendInventoryRemoveItemUnique(LegacyParameterData legacyParameterDat5)
		{
			if (ProgressVersionSlotManager.ProgressInventorySlotManager.IsValid(legacyParameterDat5))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(PARAMS_OFFER_ITEM_TYPE, legacyParameterDat5.Id);
				dictionary.Add(PARAMS_ITEM_UNIQUE_ID, legacyParameterDat5.Name);
				UpdateCommandsID_6(CommandsID.InventoryRemoveItemUnique, dictionary, ProgressVersionSlotManager.ProgressInventorySlotManager);
			}
		}

		internal bool TryInventoryAddItemSingle(LegacyParameterData legacyParameterDat5, GameData2 gameData22)
		{
			if (legacyParameterDat5.ValueItem != ClanLootboxPointBuffManager.Id && ProgressVersionSlotManager.ProgressInventorySlotManager.IsValid2(legacyParameterDat5))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(PARAMS_ITEM_INDEX, legacyParameterDat5.ValueItem);
				GameData2 ValueN2 = gameData22;
				SaltedInt ValueN2 = default;
				ValueN2.LegacyParameterData.ValueN2 = ValueN2;
				GameData ValueN8 = default;
				ValueN2.LegacyParameterData.ValueN8 = ValueN8;
				string GetIEnumerablestring = default;
				if (!GetIEnumerablestring.IsValid2())
				{
					ValueN2 = gameData22;
					ValueN2.LegacyParameterData.ValueN2 = default;
					GameData ValueN2 = default;
					ValueN2.LegacyParameterData.ValueN8 = ValueN2;
					dictionary.Add(PARAMS_OFFER_ID, default);
				}
				ValueN2.LegacyParameterData.ValueN2 = default;
				GameData ValueN3 = default;
				ValueN2.LegacyParameterData.ValueN8 = ValueN3;
				if (gameData22.Value != AddCurrencyCause.None)
				{
					ValueN2.LegacyParameterData.ValueN2 = default;
					GameData ValueN4 = default;
					ValueN2.LegacyParameterData.ValueN8 = ValueN4;
					object value3 = (int)gameData22.Value;
					dictionary[PARAMS_CAUSE] = value3;
				}
				ValueN2 = gameData22;
				ValueN2.LegacyParameterData.ValueN2 = default;
				ValueN2.LegacyParameterData.ValueN8 = default;
				string key13 = GetGameData2_2(ValueN2, "InventoryAddItemSingle");
				ValueN2 = gameData22;
				ValueN2.LegacyParameterData.ValueN2 = default;
				ValueN2.LegacyParameterData.ValueN8 = default;
				dictionary["src"] = GetOther_2(ValueN2, key13);
				UpdateCommandsID_6(CommandsID.InventoryAddItemSingle, dictionary, ProgressVersionSlotManager.ProgressInventorySlotManager);
				return true;
			}
			return false;
		}

		internal void SendInventoryRemoveItemSingle(LegacyParameterData legacyParameterDat5)
		{
			if (ProgressVersionSlotManager.ProgressInventorySlotManager.IsValid3(legacyParameterDat5))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(PARAMS_ITEM_INDEX, legacyParameterDat5.ValueItem);
				UpdateCommandsID_6(CommandsID.InventoryRemoveItemSingle, dictionary, ProgressVersionSlotManager.ProgressInventorySlotManager);
			}
		}

		internal void SendCompleteCommonMatchBatch(KillRateObject killRateObject)
		{
			ProgressKillRateSlotManager progressKillRateSlotManager2 = ProgressVersionSlotManager.ProgressKillRateSlotManager;
			GameData5 kills = killRateObject._kills;
			decimal num = kills.Id2;
			decimal count = num;
			num = killRateObject.death.Id2;
			bool isWin = killRateObject.isWin;
			decimal Execute = num;
			num = count;
			if (progressKillRateSlotManager2.Execute2(num, Execute, killRateObject.mode, isWin))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				kills = killRateObject._kills;
				decimal index = kills.Id2;
				num = index;
				dictionary.Add(LMManager.K, index);
				index = killRateObject.death.Id2;
				Execute = index;
				dictionary.Add(LMManager.D, index);
				dictionary.Add(LMManager.W, killRateObject.isWin);
				ProgressKillRateSlotManager progressStrSlotVal = default;
				Dictionary<string, object> data4 = default;
				CommandsID commandId = default;
				if (killRateObject.mode != GameMode.BattleRoyale && killRateObject.mode != GameMode.DeadlyGames)
				{
					progressStrSlotVal = ProgressVersionSlotManager.ProgressKillRateSlotManager;
					data4 = dictionary;
					commandId = CommandsID.CompleteCommonMatch;
				}
				else
				{
					progressStrSlotVal = ProgressVersionSlotManager.ProgressKillRateSlotManager;
					data4 = dictionary;
					commandId = CommandsID.CompleteBRDGMatch;
				}
				UpdateCommandsID_6(commandId, data4, progressStrSlotVal);
			}
		}

		public void UpdateLeaderboardNewYear2023Ne(LeaderboardNewYear2023NewYear2023EventType leaderboardNewYear2, LeaderboardNewYear2023SmppManager leaderboardNewYear)
		{
			string rewardType = leaderboardNewYear?.metaData?.uniqueLeaderboardTypeForReward;
			if (string.IsNullOrEmpty(rewardType))
			{
				return;
			}
			UtilityKey utilityKey = LeaderboardNewYear2023Helper.GetUtilityKey(leaderboardNewYear2);
			if (utilityKey == UtilityKey.None)
			{
				return;
			}
			string raw = ProgressVersionSlotManager.ProgressUtDiSlManager.GetString(utilityKey) ?? string.Empty;
			List<string> parsed = DataSystemHelper.GetDataSystemService().Call<List<string>>(raw);
			List<string> rewardList = parsed?.Select((string x) => x.ToString()).ToList() ?? new List<string>();
			if (!rewardList.Contains(rewardType))
			{
				rewardList.Add(rewardType);
				string serialized = DataSystemHelper.GetDataSystemService().GetString(rewardList);
				Instance.UpdateUtilityDictionaryValue_4(UpdateAction.Add, utilityKey, serialized);
			}
		}

		internal void HandleLeaderboardName(LeaderboardNewYear2023NewYear2023EventType leaderboardNewYear2)
		{
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			dictionary["leaderboard_name"] = leaderboardNewYear2.ToString();
			List<ProgressLoadService> objectVal27 = new List<ProgressLoadService>();
			string key52 = SuffixCommandIndex;
			AddPurhasedGadget(key52, GetPv_2(462, key52, dictionary, objectVal27));
		}

		internal void UpdateLevel(int id131)
		{
			if (id131 != ProgressVersionSlotManager.ProgressLevelingSlotManager.ValueN1)
			{
				ProgressVersionSlotManager.ProgressLevelingSlotManager.ValueN1 = id131;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(ProgressLevelingSlotManager.L, id131);
				UpdateCommandsID_6(CommandsID.UpdateLevel, dictionary, ProgressVersionSlotManager.ProgressLevelingSlotManager);
			}
		}

		internal void UpdateExperience(int id131, AddLevelIfNeededOnInitEnum key26, Dictionary<string, object> objectVal12 = null)
		{
			ProgressVersionSlotManager.ProgressLevelingSlotManager.ValueItem = id131;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add(ProgressLevelingSlotManager.E, id131);
			object value2 = (int)key26;
			dictionary.Add(ProgressLevelingSlotManager.Ec, value2);
			if (objectVal12 != null && objectVal12.Count > 0)
			{
				dictionary.Add(ProgressLevelingSlotManager.Ad, objectVal12);
			}
			if (key26 == AddLevelIfNeededOnInitEnum.None)
			{
				_ = $" >>>>>>>>>>>>>>> ADD EXP WITH CAUSE {AddLevelIfNeededOnInitEnum.None} <<<<<<<<<<<<<<< ";
				_ = (string)new object();
			}
			UpdateCommandsID_6(CommandsID.UpdateExperience, dictionary, ProgressVersionSlotManager.ProgressLevelingSlotManager);
		}

		internal void UpdateClanLevel(int id131)
		{
			ProgressVersionSlotManager.ProgressLevelingSlotManager.Id = id131;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add(ProgressLevelingSlotManager.Cr, id131);
			UpdateCommandsID_6(CommandsID.UpdateClanLevel, dictionary, ProgressVersionSlotManager.ProgressLevelingSlotManager);
		}

		internal void UpdateClanExperience(int id131)
		{
			ProgressVersionSlotManager.ProgressLevelingSlotManager.Id2 = id131;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add(ProgressLevelingSlotManager.Cre, id131);
			UpdateCommandsID_6(CommandsID.UpdateClanExperience, dictionary, ProgressVersionSlotManager.ProgressLevelingSlotManager);
		}

		internal void UpdateClanLevelAndExperience(int id51, int id77)
		{
			ProgressVersionSlotManager.ProgressLevelingSlotManager.Id = id51;
			ProgressVersionSlotManager.ProgressLevelingSlotManager.Id2 = id77;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add(ProgressLevelingSlotManager.Cr, id51);
			dictionary.Add(ProgressLevelingSlotManager.Cre, id77);
			UpdateCommandsID_6(CommandsID.UpdateClanLevelAndExperience, dictionary, ProgressVersionSlotManager.ProgressLevelingSlotManager);
		}

		private void HandleOi(CommandsID parameters3, UpdateAction action, ProgressStrSlotValuesService progressStrSlotVal, int id146, int? id49 = null, GameData2 gameData22 = default)
		{
			int key41 = id146;
			int? num = id49;
			string value = key41.ToString();
			if (action == UpdateAction.Add)
			{
				progressStrSlotVal.Execute(key41);
			}
			if (action == UpdateAction.Remove)
			{
				progressStrSlotVal.Execute2(key41);
			}
			if (action == UpdateAction.Replace)
			{
				progressStrSlotVal.Execute2(num.Value);
				progressStrSlotVal.Execute(key41);
				value = num + progressStrSlotVal.Name + key41;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			int count = (int)action;
			dictionary.Add(count.ToString(), value);
			GameData2 gameData2 = default;
			SaltedInt ValueN2 = default;
			gameData2.LegacyParameterData.ValueN2 = ValueN2;
			GameData ValueN8 = default;
			gameData2.LegacyParameterData.ValueN8 = ValueN8;
			string GetIEnumerablestring = default;
			if (!GetIEnumerablestring.IsValid2())
			{
				gameData2.LegacyParameterData.ValueN2 = default;
				GameData ValueN2 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN2;
				dictionary["oi"] = default;
			}
			gameData2.LegacyParameterData.ValueN2 = default;
			GameData ValueN3 = default;
			gameData2.LegacyParameterData.ValueN8 = ValueN3;
			if (gameData22.Value != AddCurrencyCause.None)
			{
				gameData2.LegacyParameterData.ValueN2 = default;
				GameData ValueN4 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN4;
				dictionary["ca"] = (int)gameData22.Value;
			}
			if (action != UpdateAction.Remove)
			{
				string key16 = parameters3.ToString();
				gameData2.LegacyParameterData.ValueN2 = default;
				gameData2.LegacyParameterData.ValueN8 = default;
				string key13 = GetGameData2_2(gameData2, key16);
				gameData2.LegacyParameterData.ValueN2 = default;
				gameData2.LegacyParameterData.ValueN8 = default;
				dictionary["src"] = GetOther_2(gameData2, key13);
			}
			UpdateCommandsID_6(parameters3, dictionary, progressStrSlotVal);
		}

		internal void SetCurrentLoadoutNumber(int id89)
		{
			if (ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetInt() != id89)
			{
				ProgressVersionSlotManager.ProgressLoadoutsSlotManager.SetCurrentLoadoutNumber(id89);
				ProgressVersionSlotManager.ProgressLoadoutsSlotManager.Execute();
				int num = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetInt();
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["n"] = num;
				UpdateCommandsID_5(dictionary, CommandsID.SetCurrentLoadoutNumber, ProgressVersionSlotManager.ProgressLoadoutsSlotManager);
			}
		}

		internal void SendWriteUpdateLoadout()
		{
			ProgressKey10550Manager progressKey10550Ma = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetProgressKey10550Mana2(0);
			ProgressVersionSlotManager.ProgressLoadoutsSlotManager.SendWriteUpdateLoadout();
			ProgressVersionSlotManager.ProgressLoadoutsSlotManager.Execute();
			Dictionary<string, object> dictionary = GetProgressKey10550Manager(progressKey10550Ma, ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetProgressKey10550Mana2(0));
			if (dictionary != null && dictionary.Count != 0)
			{
				UpdateCommandsID_5(dictionary, CommandsID.WriteUpdateLoadout, ProgressVersionSlotManager.ProgressLoadoutsSlotManager);
			}
		}

		internal void SendWriteUpdateLoadout_2(int id89)
		{
			ProgressKey10550Manager progressKey10550Ma = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetProgressKey10550Mana2(id89);
			ProgressVersionSlotManager.ProgressLoadoutsSlotManager.SendWriteUpdateLoadout_2(id89);
			ProgressVersionSlotManager.ProgressLoadoutsSlotManager.Execute();
			Dictionary<string, object> dictionary = GetProgressKey10550Manager(progressKey10550Ma, ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetProgressKey10550Mana2(id89));
			if (dictionary != null && dictionary.Count != 0)
			{
				UpdateCommandsID_5(dictionary, CommandsID.WriteUpdateLoadout, ProgressVersionSlotManager.ProgressLoadoutsSlotManager);
			}
		}

		internal void SendWriteUpdateLoadout_3(string key32, int id89)
		{
			ProgressKey10550Manager progressKey10550Manager2 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetProgressKey10550Mana2(id89);
			if (progressKey10550Manager2 != null)
			{
				Dictionary<string, object> objectVal4 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2);
				progressKey10550Manager2.ValueN4 = key32;
				ProgressVersionSlotManager.ProgressLoadoutsSlotManager.Execute();
				Dictionary<string, object> dictionary = GetProgressKey10550Manager(objectVal4, ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2));
				if (dictionary != null && dictionary.Count != 0)
				{
					dictionary["n"] = progressKey10550Manager2.Int;
					UpdateCommandsID_5(dictionary, CommandsID.WriteUpdateLoadout, ProgressVersionSlotManager.ProgressLoadoutsSlotManager);
				}
			}
		}

		internal void UpdateProgress_15(string key42)
		{
			SendWriteUpdateLoadout_4(key42, ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetInt());
		}

		internal void SendWriteUpdateLoadout_4(string key42, int id89)
		{
			ProgressKey10550Manager progressKey10550Manager2 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetProgressKey10550Mana2(id89);
			if (progressKey10550Manager2 != null)
			{
				Dictionary<string, object> objectVal4 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2);
				progressKey10550Manager2.Execute(key42);
				ProgressVersionSlotManager.ProgressLoadoutsSlotManager.Execute();
				Dictionary<string, object> dictionary = GetProgressKey10550Manager(objectVal4, ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2));
				if (dictionary != null && dictionary.Count != 0)
				{
					dictionary["n"] = progressKey10550Manager2.Int;
					UpdateCommandsID_5(dictionary, CommandsID.WriteUpdateLoadout, ProgressVersionSlotManager.ProgressLoadoutsSlotManager);
				}
			}
		}

		internal void SendWriteUpdateLoadout_5(string key55)
		{
			ProgressKey10550Manager progressKey10550Manager2 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetProgressKey10550Mana();
			if (progressKey10550Manager2 != null)
			{
				Dictionary<string, object> objectVal4 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2);
				progressKey10550Manager2.Execute2(key55);
				ProgressVersionSlotManager.ProgressLoadoutsSlotManager.Execute();
				Dictionary<string, object> dictionary = GetProgressKey10550Manager(objectVal4, ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2));
				if (dictionary != null && dictionary.Count != 0)
				{
					dictionary["n"] = progressKey10550Manager2.Int;
					UpdateCommandsID_5(dictionary, CommandsID.WriteUpdateLoadout, ProgressVersionSlotManager.ProgressLoadoutsSlotManager);
				}
			}
		}

		internal void UpdateCategoryNames(string key5, CategoryNames categoryNames2)
		{
			ProgressKey10550Manager progressKey10550Manager2 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetProgressKey10550Mana();
			if (progressKey10550Manager2 != null)
			{
				SendWriteUpdateLoadout_6(key5, categoryNames2, progressKey10550Manager2.Int);
			}
		}

		internal void SendWriteUpdateLoadout_6(string key5, CategoryNames categoryNames2, int id89)
		{
			ProgressKey10550Manager progressKey10550Manager2 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetProgressKey10550Mana2(id89);
			if (progressKey10550Manager2 != null)
			{
				Dictionary<string, object> objectVal4 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2);
				progressKey10550Manager2.Execute3(key5, categoryNames2);
				ProgressVersionSlotManager.ProgressLoadoutsSlotManager.Execute();
				Dictionary<string, object> dictionary = GetProgressKey10550Manager(objectVal4, ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2));
				if (dictionary != null && dictionary.Count != 0)
				{
					dictionary["n"] = progressKey10550Manager2.Int;
					UpdateCommandsID_5(dictionary, CommandsID.WriteUpdateLoadout, ProgressVersionSlotManager.ProgressLoadoutsSlotManager);
				}
			}
		}

		internal void SendWriteUpdateLoadout_7(string key45)
		{
			ProgressKey10550Manager progressKey10550Manager2 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetProgressKey10550Mana();
			if (progressKey10550Manager2 != null)
			{
				Dictionary<string, object> objectVal4 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2);
				progressKey10550Manager2.Execute4(key45);
				ProgressVersionSlotManager.ProgressLoadoutsSlotManager.Execute();
				Dictionary<string, object> dictionary = GetProgressKey10550Manager(objectVal4, ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2));
				if (dictionary != null && dictionary.Count != 0)
				{
					dictionary["n"] = progressKey10550Manager2.Int;
					UpdateCommandsID_5(dictionary, CommandsID.WriteUpdateLoadout, ProgressVersionSlotManager.ProgressLoadoutsSlotManager);
				}
			}
		}

		internal void SendWriteUpdateLoadout_8(string key46)
		{
			ProgressKey10550Manager progressKey10550Manager2 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetProgressKey10550Mana();
			if (progressKey10550Manager2 != null)
			{
				Dictionary<string, object> objectVal4 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2);
				progressKey10550Manager2.Execute5(key46);
				ProgressVersionSlotManager.ProgressLoadoutsSlotManager.Execute();
				Dictionary<string, object> dictionary = GetProgressKey10550Manager(objectVal4, ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2));
				if (dictionary != null && dictionary.Count != 0)
				{
					dictionary["n"] = progressKey10550Manager2.Int;
					UpdateCommandsID_5(dictionary, CommandsID.WriteUpdateLoadout, ProgressVersionSlotManager.ProgressLoadoutsSlotManager);
				}
			}
		}

		internal void UpdateProgress_16(string key18)
		{
			SendWriteUpdateLoadout_9(key18, ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetInt());
		}

		internal void SendWriteUpdateLoadout_9(string key18, int id89)
		{
			ProgressKey10550Manager progressKey10550Manager2 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetProgressKey10550Mana2(id89);
			if (progressKey10550Manager2 != null)
			{
				Dictionary<string, object> objectVal4 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2);
				progressKey10550Manager2.Execute6(key18);
				ProgressVersionSlotManager.ProgressLoadoutsSlotManager.Execute();
				Dictionary<string, object> dictionary = GetProgressKey10550Manager(objectVal4, ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2));
				if (dictionary != null && dictionary.Count != 0)
				{
					dictionary["n"] = progressKey10550Manager2.Int;
					UpdateCommandsID_5(dictionary, CommandsID.WriteUpdateLoadout, ProgressVersionSlotManager.ProgressLoadoutsSlotManager);
				}
			}
		}

		internal void SendWriteUpdateLoadout_10(ModuleService moduleService, string key38)
		{
			ProgressKey10550Manager progressKey10550Manager2 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetProgressKey10550Mana();
			if (progressKey10550Manager2 == null)
			{
				return;
			}
			Dictionary<string, object> objectVal4 = ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2);
			ItemRecord itemRecord = Key2394Manager.GetItemRecord2(key38);
			bool flag = HatAdamant3Manager.GetListstring(CategoryNames.ArmorCategory).Contains(key38);
			if (itemRecord == null)
			{
				if (!flag)
				{
					UnityEngine.Debug.LogError("[LoadoutsSlot] Handle module inserted/extracted in unknown item type! Fix the code.");
				}
				else
				{
					progressKey10550Manager2.Execute8(moduleService.GetList());
				}
			}
			else
			{
				progressKey10550Manager2.Execute7(key38, moduleService.GetList());
			}
			ProgressVersionSlotManager.ProgressLoadoutsSlotManager.Execute();
			Dictionary<string, object> dictionary = GetProgressKey10550Manager(objectVal4, ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Manager2));
			if (dictionary != null && dictionary.Count != 0)
			{
				dictionary["n"] = progressKey10550Manager2.Int;
				UpdateCommandsID_5(dictionary, CommandsID.WriteUpdateLoadout, ProgressVersionSlotManager.ProgressLoadoutsSlotManager);
			}
		}

		private Dictionary<string, object> GetProgressKey10550Manager(ProgressKey10550Manager progressKey10550Ma, ProgressKey10550Manager progressKey10550Ma2)
		{
			if (progressKey10550Ma2 != null)
			{
				if (progressKey10550Ma != null)
				{
					return GetProgressKey10550Manager(ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Ma), ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Ma2));
				}
				return ProgressVersionSlotManager.ProgressLoadoutsSlotManager.GetObject(progressKey10550Ma2);
			}
			return null;
		}

		private Dictionary<string, object> GetProgressKey10550Manager(Dictionary<string, object> objectVal4, Dictionary<string, object> objectVal22)
		{
			object value = null;
			List<int> id146 = null;
			if (objectVal4 == null)
			{
				if (objectVal22 != null)
				{
					return objectVal22;
				}
				return null;
			}
			if (objectVal22 != null)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				foreach (string key3 in objectVal22.Keys)
				{
					if (!objectVal4.ContainsKey(key3))
					{
						dictionary[key3] = objectVal22[key3];
					}
				}
				foreach (string key4 in objectVal4.Keys)
				{
					if (!objectVal22.ContainsKey(key4))
					{
						dictionary[key4] = -1;
					}
				}
				foreach (var entry in objectVal22)
				{
					KeyValuePair<string, object> current3 = entry;
					KeyValuePair<string, object> current4 = entry;
					string key = entry.Key;
					object value2 = entry.Value;
					KeyValuePair<string, object> keyValuePair = current3;
					if (value2 == null)
					{
						continue;
					}
					if (!(value2 is string))
					{
						if (value2 == null)
						{
							continue;
						}
						if (!(value2 is int))
						{
							if (value2 is List<int>)
							{
								List<int> list = ((0 == 0) ? ((List<int>)value2) : null);
								if (list != null && objectVal4.IsValid<List<int>>(key, out id146) && !id146.SequenceEqual(list))
								{
									dictionary[keyValuePair.Key] = keyValuePair.Value;
								}
							}
							continue;
						}
					}
					string key2 = (string)(object)current4;
					if (objectVal4.TryGetValue(key2, out value))
					{
						object obj = value;
						object value3 = keyValuePair.Value;
						if (!obj.Equals(value3))
						{
							dictionary[key2] = value3;
						}
					}
				}
				return dictionary;
			}
			return null;
		}

		internal void UpdateLobbyItems(List<LobbyItemPlayerInfo> items2, FREEManager fREEManager2)
		{
			foreach (var entry in items2)
			{
				ProgressVersionSlotManager.ProgressLobbyCraftSlotManager.Execute(entry, IsValid2: false);
			}
			List<ProgressLoadService> list = new List<ProgressLoadService>();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			List<object> list2 = new List<object>();
			foreach (var entry in items2)
			{
				list2.Add(InventorySerializer.GetObject(entry, ProgressVersionSlotManager.ProgressLobbyCraftSlotManager));
			}
			dictionary.Add("D", list2);
			GameData2 gameData2 = default;
			SaltedInt ValueN2 = default;
			gameData2.LegacyParameterData.ValueN2 = ValueN2;
			GameData ValueN8 = default;
			gameData2.LegacyParameterData.ValueN8 = ValueN8;
			dictionary["src"] = GetOther_2(gameData2, "UpdateLobbyItems");
			list.Add(ProgressVersionSlotManager.ProgressLobbyCraftSlotManager);
			UpdateCommandsID_6(CommandsID.UpdateLobbyItems, dictionary, list);
		}

		internal void UpdateLobbyItemAndRewardExperience(LobbyItemPlayerInfo lobbyItemPlayerInf, int id3)
		{
			if (lobbyItemPlayerInf != null)
			{
				ProgressVersionSlotManager.ProgressLobbyCraftSlotManager.Execute(lobbyItemPlayerInf, IsValid2: false);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				object value = Background1Castle1Manager.GetInt(lobbyItemPlayerInf.InfoId);
				dictionary.Add(InventorySerializer.I, value);
				UpdateCommandsID_6(CommandsID.UpdateLobbyItemAndRewardExperience, dictionary, ProgressVersionSlotManager.ProgressLobbyCraftSlotManager);
			}
		}

		internal void UpdateLobbyItemTimer(string key30, int id67)
		{
			int num = Background1Castle1Manager.GetInt(key30);
			if (!num.Equals(Background1Castle1Manager.Id))
			{
				if (ProgressVersionSlotManager.ProgressLobbyCraftSlotManager.IsValid(num, id67, IsValid2: false))
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					string key = num.ToString();
					dictionary.Add(key, ProgressVersionSlotManager.ProgressLobbyCraftSlotManager.GetInt(num));
					UpdateCommandsID_6(CommandsID.UpdateLobbyItemTimer, dictionary, ProgressVersionSlotManager.ProgressLobbyCraftSlotManager);
				}
			}
			else
			{
				UnityEngine.Debug.LogErrorFormat("[LobbyCraftSlot] ===== Нет серверной айди для лобби итема {0}!", num);
			}
		}

		internal string ProcessLootBoxOpen(int id103, string key6, string commandSourceTag = null, string key15 = null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["box"] = id103;
			dictionary["kind"] = key6;
			if (!string.IsNullOrEmpty(commandSourceTag))
			{
				dictionary["src"] = commandSourceTag;
			}
			if (!string.IsNullOrEmpty(key15))
			{
				dictionary["rid"] = key15;
			}
			List<ProgressLoadService> list = new List<ProgressLoadService>();
			list.Add(ProgressVersionSlotManager.ProgressErrManager);
			list.Add(ProgressVersionSlotManager.ProgressInventorySlotManager);
			list.Add(ProgressVersionSlotManager.ProgressWeaponsSlotV17);
			list.Add(ProgressVersionSlotManager.AttributeSystemAttributesSlotManager);
			return GetCommandsID(CommandsID.LootBoxOpen, dictionary, list);
		}

		internal static Dictionary<string, object> GetBox(int id103, string key6, string commandSourceTag, string key15)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["box"] = id103;
			dictionary["kind"] = key6;
			if (!string.IsNullOrEmpty(commandSourceTag))
			{
				dictionary["src"] = commandSourceTag;
			}
			if (!string.IsNullOrEmpty(key15))
			{
				dictionary["rid"] = key15;
			}
			return dictionary;
		}

		private string GetCommandsID(CommandsID commandId, object data4, List<ProgressLoadService> items25)
		{
			string text = SuffixCommandIndex;
			AddPurhasedGadget(text, GetPv_2((int)commandId, text, data4, items25));
			items25.ForEach((ProgressLoadService slot) =>
			{
				slot.Execute();
			});
			return text;
		}

		internal static string GetReasonKey(CommandRequest OnSuccess)
		{
			object value = null;
			if (OnSuccess != null && OnSuccess.ResponseData != null && OnSuccess.ResponseData.TryGetValue("reason", out value))
			{
				return Convert.ToString(value);
			}
			return null;
		}

		internal static List<LegacyParameterData> GetIdList(List<Dictionary<string, object>> objectVal17)
		{
			object value = null;
			object value2 = null;
			OfferItemType result = OfferItemType.None;
			object value3 = null;
			List<LegacyParameterData> list = new List<LegacyParameterData>();
			if (objectVal17 == null)
			{
				return list;
			}
			foreach (Dictionary<string, object> item in objectVal17)
			{
				if (!item.TryGetValue("t", out value) || !item.TryGetValue("id", out value2))
				{
					continue;
				}
				object obj = value;
				bool flag = default;
				if (obj is string value4)
				{
					if (!Enum.TryParse<OfferItemType>(value4, ignoreCase: true, out result))
					{
						continue;
					}
					flag = result != OfferItemType.None;
				}
				else
				{
					int num = Convert.ToInt32(obj);
					result = (OfferItemType)num;
					flag = num != 0;
				}
				if (flag)
				{
					LegacyParameterData ValueN2 = LegacyParameterData.GetInstance2(ValueN2: (!item.TryGetValue("c", out value3)) ? 1 : Convert.ToInt32(value3), Status: result, CommandIndex: Convert.ToString(value2));
					LegacyParameterData ValueN3 = ValueN2;
					if (ValueN3.IsValid)
					{
						ValueN2 = ValueN3;
						list.Add(ValueN2);
					}
				}
			}
			return list;
		}

		private static bool Checkout_6(object data7, out OfferItemType Status)
		{
			Status = default;
			if (data7 is string value)
			{
				if (!Enum.TryParse<OfferItemType>(value, ignoreCase: true, out Status))
				{
					return false;
				}
				return Status != OfferItemType.None;
			}
			return (Status = (OfferItemType)Convert.ToInt32(data7)) != OfferItemType.None;
		}

		internal void AddMailBoxRewardRecord(int id57)
		{
			ProgressVersionSlotManager.ProgressMailBoxRewardManager.Execute(id57);
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			string key = "records";
			List<int> list = new List<int>();
			list.Add(id57);
			dictionary[key] = list;
			UpdateCommandsID_6(CommandsID.AddMailBoxRewardRecord, dictionary, ProgressVersionSlotManager.ProgressMailBoxRewardManager);
		}

		internal void RemoveMailBoxRewardRecord(int id57)
		{
			ProgressVersionSlotManager.ProgressMailBoxRewardManager.Execute2(id57);
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			string key = "records";
			List<int> list = new List<int>();
			list.Add(id57);
			dictionary[key] = list;
			UpdateCommandsID_6(CommandsID.RemoveMailBoxRewardRecord, dictionary, ProgressVersionSlotManager.ProgressMailBoxRewardManager);
		}

		internal bool CheckBool_3(int id57)
		{
			return ProgressVersionSlotManager.ProgressMailBoxRewardManager.IsValid(id57);
		}

		private void AddMailBoxRewardRecord_2(int id57)
		{
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			string key = "records";
			List<int> list = new List<int>();
			list.Add(id57);
			dictionary[key] = list;
			UpdateCommandsID_6(CommandsID.AddMailBoxRewardRecord, dictionary, ProgressVersionSlotManager.ProgressMailBoxRewardManager);
		}

		private void RemoveMailBoxRewardRecord_2(int id57)
		{
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			string key = "records";
			List<int> list = new List<int>();
			list.Add(id57);
			dictionary[key] = list;
			UpdateCommandsID_6(CommandsID.RemoveMailBoxRewardRecord, dictionary, ProgressVersionSlotManager.ProgressMailBoxRewardManager);
		}

		internal void SendManualOffersUpdateSlot(int id141, int id65)
		{
			int num = id141;
			if (ProgressVersionSlotManager.ProgressSltvManager.IsValid(id141, id65))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				string value = num.ToString();
				dictionary.Add(ProgressSltvManager2.O, value);
				dictionary.Add(ProgressSltvManager2.I, id65);
				UpdateCommandsID_6(CommandsID.ManualOffersUpdateSlot, dictionary, ProgressVersionSlotManager.ProgressSltvManager);
			}
		}

		internal void SendManualOffersBuyPromotion(int id141, long id67)
		{
			int num = id141;
			if (ProgressVersionSlotManager.ProgressSltvManager.IsValid2(id141, (int)id67))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				string value = num.ToString();
				dictionary.Add(ProgressSltvManager2.O, value);
				object value2 = (int)id67;
				dictionary.Add(ProgressSltvManager2.T, value2);
				UpdateCommandsID_6(CommandsID.ManualOffersBuyPromotion, dictionary, ProgressVersionSlotManager.ProgressSltvManager);
			}
		}

		internal void SendManualOffersViewBanner(int id141, long id67)
		{
			int num = id141;
			if (ProgressVersionSlotManager.ProgressSltvManager.IsValid5(id141, (int)id67))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				string value = num.ToString();
				dictionary.Add(ProgressSltvManager2.O, value);
				object value2 = (int)id67;
				dictionary.Add(ProgressSltvManager2.T, value2);
				UpdateCommandsID_6(CommandsID.ManualOffersViewBanner, dictionary, ProgressVersionSlotManager.ProgressSltvManager);
			}
		}

		internal void SendManualOffersPresentationViewBanner(int id141, long id67)
		{
			int num = id141;
			if (ProgressVersionSlotManager.ProgressSltvManager.IsValid2(id141, (int)id67))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				string value = num.ToString();
				dictionary.Add(ProgressSltvManager2.O, value);
				object value2 = (int)id67;
				dictionary.Add(ProgressSltvManager2.T, value2);
				UpdateCommandsID_6(CommandsID.ManualOffersPresentationViewBanner, dictionary, ProgressVersionSlotManager.ProgressSltvManager);
			}
		}

		internal void SetSecretPickedUp(int id50, string key51)
		{
			string text = key51;
			if (!GameConnect.IsEnabled)
			{
				if (GameConnect.GetInt)
				{
					text = "battle_royale";
				}
			}
			else
			{
				text = "freeplay_city";
			}
			if (text == null)
			{
				return;
			}
			if ((uint)id50 <= 127u)
			{
				ProgressMapSecretsSlotManager progressMapSecretsSlotManager2 = ProgressVersionSlotManager.ProgressMapSecretsSlotManager;
				GameMode gameMode = GameConnect.gameMode;
				if (!progressMapSecretsSlotManager2.IsValid(id50, text, gameMode))
				{
					ProgressMapSecretsSlotManager progressMapSecretsSlotManager3 = ProgressVersionSlotManager.ProgressMapSecretsSlotManager;
					GameMode ValueN22 = GameConnect.gameMode;
					progressMapSecretsSlotManager3.SetSecretPickedUp(id50, text, ValueN22);
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary["m"] = text;
					dictionary["s"] = id50;
					UpdateCommandsID_6(CommandsID.SetSecretPickedUp, dictionary, ProgressVersionSlotManager.ProgressMapSecretsSlotManager);
				}
			}
			else
			{
				UnityEngine.Debug.LogError("[SetSecretPickedUp] Secret index must be in range [0, 127]");
			}
		}

		internal void SendSaveMatchInHistory(List<ProgressHelper5.ProgressHelper5Nested> items20, GameMode gameMode2, WinEnum winEnum, bool flag13, int id60, long timestamp)
		{
			ProgressHelper5 ValueN2 = new ProgressHelper5();
			ValueN2.IsEnabled = flag13;
			ValueN2.Id5 = timestamp;
			ValueN2.GameMode = gameMode2;
			ValueN2.WinEnum = winEnum;
			ValueN2.Id4 = id60;
			ValueN2.List.AddRange(items20);
			ProgressVersionSlotManager.ProgressSlotMatchHistoryManager.Execute(ValueN2);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("m", (int)gameMode2);
			dictionary.Add("r", (int)winEnum);
			dictionary.Add("c", id60);
			dictionary.Add("t", timestamp);
			if (flag13)
			{
				dictionary.Add("x2", flag13);
			}
			List<object> list = new List<object>();
			int num = 0;
			for (long count = 0L; count < items20.Count; count = num)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.Add("i", items20[num].Detail);
				dictionary2.Add("t", items20[num].Id);
				dictionary2.Add("n", items20[num].Name);
				dictionary2.Add("p", items20[num].Id2);
				dictionary2.Add("s", items20[num].Id3);
				dictionary2.Add("k", items20[num].Id2);
				dictionary2.Add("c", items20[num].Cups);
				list.Add(dictionary2);
				num++;
			}
			dictionary.Add("p", list);
			Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
			dictionary3["m"] = dictionary;
			UpdateCommandsID_6(CommandsID.SaveMatchInHistory, dictionary3, ProgressVersionSlotManager.ProgressSlotMatchHistoryManager);
		}

		internal void SendModuleInfoIncreaseUp(Key0352Manager key0352Manager)
		{
			ProgressVersionSlotManager.ProgressModuleInfoSlotManager.Execute(key0352Manager);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add(PARAMS_ITEM_INDEX, key0352Manager.ValueItem);
			UpdateCommandsID_6(CommandsID.ModuleInfoIncreaseUp, dictionary, ProgressVersionSlotManager.ProgressModuleInfoSlotManager);
		}

		internal void SendModuleStorageAddModule(int id79, string key25)
		{
			int num = BattlePassLevelManager.Instance.GetInt(OfferItemType.Module, key25);
			if (num != ClanLootboxPointBuffManager.Id && ProgressVersionSlotManager.ProgressModuleStorageSlotManager.IsValid(id79, num))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(KEY_S_4, id79);
				dictionary.Add(PARAMS_ITEM_INDEX, num);
				UpdateCommandsID_6(CommandsID.ModuleStorageAddModule, dictionary, ProgressVersionSlotManager.ProgressModuleStorageSlotManager);
			}
		}

		internal void SendModuleStorageRemoveModule(int id79, string key25)
		{
			int num = BattlePassLevelManager.Instance.GetInt(OfferItemType.Module, key25);
			if (num != ClanLootboxPointBuffManager.Id)
			{
				ProgressVersionSlotManager.ProgressModuleStorageSlotManager.Execute(id79, num);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(KEY_S_4, id79);
				dictionary.Add(PARAMS_ITEM_INDEX, num);
				UpdateCommandsID_6(CommandsID.ModuleStorageRemoveModule, dictionary, ProgressVersionSlotManager.ProgressModuleStorageSlotManager);
			}
		}

		internal void SendModuleStorageRemoveModule(int id79, int id31)
		{
			if (id31 != ClanLootboxPointBuffManager.Id)
			{
				ProgressVersionSlotManager.ProgressModuleStorageSlotManager.Execute(id79, id31);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(KEY_S_4, id79);
				dictionary.Add(PARAMS_ITEM_INDEX, id31);
				UpdateCommandsID_6(CommandsID.ModuleStorageRemoveModule, dictionary, ProgressVersionSlotManager.ProgressModuleStorageSlotManager);
			}
		}

		internal void SendNoviceDoubleOffersOpen(int id8)
		{
			ProgressVersionSlotManager.ProgressNoviceDoubleOffersSlotManager.Execute(id8);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id8;
			UpdateCommandsID_6(CommandsID.NoviceDoubleOffersOpen, dictionary, ProgressVersionSlotManager.ProgressNoviceDoubleOffersSlotManager);
		}

		internal void SendNoviceDoubleOffersStart(int id8, int id63)
		{
			ProgressVersionSlotManager.ProgressNoviceDoubleOffersSlotManager.Execute2(id8, id63);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id8;
			dictionary["s"] = id63;
			UpdateCommandsID_6(CommandsID.NoviceDoubleOffersStart, dictionary, ProgressVersionSlotManager.ProgressNoviceDoubleOffersSlotManager);
		}

		internal void SendNoviceDoubleOffersShow(int id8, int id112)
		{
			ProgressVersionSlotManager.ProgressNoviceDoubleOffersSlotManager.Execute3(id8, id112);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id8;
			dictionary["s"] = id112;
			UpdateCommandsID_6(CommandsID.NoviceDoubleOffersShow, dictionary, ProgressVersionSlotManager.ProgressNoviceDoubleOffersSlotManager);
		}

		internal void SendNoviceDoubleOffersPurchase(int id8)
		{
			ProgressVersionSlotManager.ProgressNoviceDoubleOffersSlotManager.Execute4(id8);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id8;
			UpdateCommandsID_6(CommandsID.NoviceDoubleOffersPurchase, dictionary, ProgressVersionSlotManager.ProgressNoviceDoubleOffersSlotManager);
		}

		internal void SendOffers_AddOrUpdateOffer(Dictionary<string, Dictionary<string, object>> objectVal16)
		{
			if (objectVal16 == null || !objectVal16.Any())
			{
				return;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["o"] = objectVal16;
			List<string> list = new List<string>();
			using (Dictionary<string, Dictionary<string, object>>.Enumerator enumerator = objectVal16.GetEnumerator())
			{
				float num = default;
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, Dictionary<string, object>> current = enumerator.Current;
					KeyValuePair<string, Dictionary<string, object>> current2 = enumerator.Current;
					Dictionary<string, object> value = enumerator.Current.Value;
					KeyValuePair<string, Dictionary<string, object>> keyValuePair = current;
					if ((long)num != 0L)
					{
						if (value.Any())
						{
							continue;
						}
						current = keyValuePair;
					}
					list.Add((string)(object)current2);
				}
			}
			if (list.Any())
			{
				foreach (string item in list)
				{
					objectVal16.Remove(item);
				}
				dictionary.Add("or", list);
			}
			ProgressVersionSlotManager.ProgressOffersSlotManager.GetIEnumerator(objectVal16);
			ProgressVersionSlotManager.ProgressOffersSlotManager.Execute6(list);
			UpdateCommandsID_6(CommandsID.Offers_AddOrUpdateOffer, dictionary, ProgressVersionSlotManager.ProgressOffersSlotManager);
		}

		internal void SendOffers_RemoveOffer(string CommandIndex)
		{
			UnityEngine.Debug.LogFormat("Remove offer: '{0}'", CommandIndex);
			if (!CommandIndex.IsValid2())
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["id"] = CommandIndex;
				ProgressVersionSlotManager.ProgressOffersSlotManager.SendOffers_RemoveOffer(CommandIndex);
				UpdateCommandsID_6(CommandsID.Offers_RemoveOffer, dictionary, ProgressVersionSlotManager.ProgressOffersSlotManager);
			}
		}

		internal void SendOffers_UpdateOffersModule(AdaptiveProgress id37)
		{
			Dictionary<string, object> dictionary = AdaptiveProgress.GetObject(ProgressVersionSlotManager.ProgressOffersSlotManager.GetAdaptiveProgress(), id37);
			if (dictionary != null && dictionary.Any())
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2["ad"] = dictionary;
				ProgressVersionSlotManager.ProgressOffersSlotManager.Execute(id37);
				UpdateCommandsID_6(CommandsID.Offers_UpdateOffersModule, dictionary2, ProgressVersionSlotManager.ProgressOffersSlotManager);
			}
		}

		internal void SendOffers_ResetSeason(int id143, int id67)
		{
			AdaptiveProgress adaptiveProgress = new AdaptiveProgress
			{
				SeasonId = id143,
				SeasonStartAt = id67
			};
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["ad"] = AdaptiveProgress.GetObject(adaptiveProgress);
			ProgressVersionSlotManager.ProgressOffersSlotManager.Execute(adaptiveProgress);
			UpdateCommandsID_6(CommandsID.Offers_ResetSeason, dictionary, ProgressVersionSlotManager.ProgressOffersSlotManager);
		}

		internal void SendOffers_UpdateOffersModule_2(DailyTierProgress id37)
		{
			Dictionary<string, object> dictionary = DailyTierProgress.GetObject(ProgressVersionSlotManager.ProgressOffersSlotManager.GetDailyTierProgress(), id37);
			if (dictionary != null && dictionary.Any())
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2["dt"] = dictionary;
				ProgressVersionSlotManager.ProgressOffersSlotManager.Execute2(id37);
				UpdateCommandsID_6(CommandsID.Offers_UpdateOffersModule, dictionary2, ProgressVersionSlotManager.ProgressOffersSlotManager);
			}
		}

		internal void SendOffers_UpdateOffersModule_3(StarterPackProgress id37)
		{
			Dictionary<string, object> dictionary = StarterPackProgress.GetObject(ProgressVersionSlotManager.ProgressOffersSlotManager.GetStarterPackProgress(), id37);
			if (dictionary != null && dictionary.Any())
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2["sp"] = dictionary;
				ProgressVersionSlotManager.ProgressOffersSlotManager.Execute3(id37);
				UpdateCommandsID_6(CommandsID.Offers_UpdateOffersModule, dictionary2, ProgressVersionSlotManager.ProgressOffersSlotManager);
			}
		}

		internal void SendOffers_UpdateOffersModule_4(CommonProgress id37)
		{
			Dictionary<string, object> dictionary = CommonProgress.GetObject(ProgressVersionSlotManager.ProgressOffersSlotManager.GetCommonProgress(), id37);
			if (dictionary != null && dictionary.Any())
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2["c"] = dictionary;
				ProgressVersionSlotManager.ProgressOffersSlotManager.Execute5(id37);
				UpdateCommandsID_6(CommandsID.Offers_UpdateOffersModule, dictionary2, ProgressVersionSlotManager.ProgressOffersSlotManager);
			}
		}

		internal void SendOffers_UpdateOffersModule_5(LobbyProgress id37)
		{
			Dictionary<string, object> dictionary = LobbyProgress.GetObject(ProgressVersionSlotManager.ProgressOffersSlotManager.GetLobbyProgress(), id37);
			if (dictionary != null && dictionary.Any())
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2["lb"] = dictionary;
				ProgressVersionSlotManager.ProgressOffersSlotManager.Execute4(id37);
				UpdateCommandsID_6(CommandsID.Offers_UpdateOffersModule, dictionary2, ProgressVersionSlotManager.ProgressOffersSlotManager);
			}
		}

		internal void HandleTb(OffersLastSelectedBundleIdService id37)
		{
			Dictionary<string, object> dictionary = OffersLastSelectedBundleIdService.GetObject(ProgressVersionSlotManager.ProgressOffersSlotManager.GetOffersLastSelectedBu(), id37);
			if (dictionary != null && dictionary.Any())
			{
				_ = SuffixCommandIndex;
				new Dictionary<string, object>()["tb"] = dictionary;
			}
		}

		internal void SendOffers_UpdateOffersModule_6(Offer.OfferModule offerModule)
		{
			ProgressPrefixService.Instance.IsValid(offerModule, new List<Offer>());
			Dictionary<string, object> dictionary2 = default;
			if (offerModule != Offer.OfferModule.Adaptive)
			{
				if (offerModule != Offer.OfferModule.DailyTier)
				{
					if (offerModule != Offer.OfferModule.StarterPack)
					{
						if (offerModule != Offer.OfferModule.Lobby)
						{
							return;
						}
						LobbyProgress lobbyProgress = new LobbyProgress();
						Dictionary<string, object> dictionary = LobbyProgress.GetObject(ProgressVersionSlotManager.ProgressOffersSlotManager.GetLobbyProgress(), lobbyProgress);
						if (dictionary == null || !dictionary.Any())
						{
							return;
						}
						dictionary2 = new Dictionary<string, object>();
						dictionary2["lb"] = dictionary;
						ProgressVersionSlotManager.ProgressOffersSlotManager.Execute4(lobbyProgress);
					}
					else
					{
						StarterPackProgress starterPackProgress = new StarterPackProgress();
						Dictionary<string, object> dictionary3 = StarterPackProgress.GetObject(ProgressVersionSlotManager.ProgressOffersSlotManager.GetStarterPackProgress(), starterPackProgress);
						if (dictionary3 == null || !dictionary3.Any())
						{
							return;
						}
						dictionary2 = new Dictionary<string, object>();
						dictionary2["sp"] = dictionary3;
						ProgressVersionSlotManager.ProgressOffersSlotManager.Execute3(starterPackProgress);
					}
				}
				else
				{
					DailyTierProgress dailyTierProgress = new DailyTierProgress();
					Dictionary<string, object> dictionary4 = DailyTierProgress.GetObject(ProgressVersionSlotManager.ProgressOffersSlotManager.GetDailyTierProgress(), dailyTierProgress);
					if (dictionary4 == null || !dictionary4.Any())
					{
						return;
					}
					dictionary2 = new Dictionary<string, object>();
					dictionary2["dt"] = dictionary4;
					ProgressVersionSlotManager.ProgressOffersSlotManager.Execute2(dailyTierProgress);
				}
			}
			else
			{
				AdaptiveProgress adaptiveProgress = new AdaptiveProgress();
				Dictionary<string, object> dictionary5 = AdaptiveProgress.GetObject(ProgressVersionSlotManager.ProgressOffersSlotManager.GetAdaptiveProgress(), adaptiveProgress);
				if (dictionary5 == null || !dictionary5.Any())
				{
					return;
				}
				dictionary2 = new Dictionary<string, object>();
				dictionary2["ad"] = dictionary5;
				ProgressVersionSlotManager.ProgressOffersSlotManager.Execute(adaptiveProgress);
			}
			UpdateCommandsID_6(CommandsID.Offers_UpdateOffersModule, dictionary2, ProgressVersionSlotManager.ProgressOffersSlotManager);
		}

		internal void UpdateProgress_17()
		{
			Dictionary<string, object> data5 = new Dictionary<string, object>();
			List<ProgressLoadService> objectVal27 = new List<ProgressLoadService>();
			string key52 = SuffixCommandIndex;
			AddPurhasedGadget(key52, GetPv_2(540, key52, data5, objectVal27));
		}

		internal static List<ProgressLoadService> GetList()
		{
			return new List<ProgressLoadService>();
		}

		internal void UpdateDictionarystring_5(Dictionary<string, object> objectVal27)
		{
			Dictionary<string, object> objectVal28 = _mapStringObject;
			Func<int, bool> boolVal3 = (int id83) => CheckBool_5(null, id83);
			Func<int, bool> boolVal = (int _) => false;
			ProgressVersionSlotManager.Execute(GetIDictionarystring_2(objectVal27, objectVal28, boolVal3, boolVal));
		}

		internal void SendPersonalizedEventsStartEvent(GameData4 CommandIndex, long id63)
		{
			if (!ProgressVersionSlotManager.ProgressPersonalizedEventsManager.IsValid(CommandIndex.Id2))
			{
				int num = ProvidersHelper.GetInt();
				ProgressVersionSlotManager.ProgressPersonalizedEventsManager.Execute(CommandIndex.Id2, id63, num);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = CommandIndex.Id2;
				dictionary["t"] = id63;
				dictionary["sv"] = num;
				UpdateCommandsID_6(CommandsID.PersonalizedEventsStartEvent, dictionary, ProgressVersionSlotManager.ProgressPersonalizedEventsManager);
			}
		}

		internal void SendPersonalizedEventsStopEventBatch(GameData4 CommandIndex)
		{
			if (ProgressVersionSlotManager.ProgressPersonalizedEventsManager.GetGameHelper14(CommandIndex.Id2) != null)
			{
				ProgressVersionSlotManager.ProgressPersonalizedEventsManager.Execute2(CommandIndex.Id2);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = CommandIndex.Id2;
				UpdateCommandsID_6(CommandsID.PersonalizedEventsStopEvent, dictionary, ProgressVersionSlotManager.ProgressPersonalizedEventsManager);
				UpdateCommandsID_6(CommandsID.TemplateEventStop, dictionary, ProgressVersionSlotManager.ProgressPersonalizedEventsManager);
			}
		}

		internal void AddPetV3(int id13, PetUpdateCause addCause, GameData2 gameData22 = default)
		{
			if (ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetGameHelper11(id13) != null)
			{
				return;
			}
			ProgressVersionSlotManager.ProgressPetSlotV3Manag.Execute(id13, string.Empty);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id13;
			dictionary["n"] = string.Empty;
			GameData2 ValueN2 = gameData22;
			SaltedInt ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN2 = ValueN2;
			GameData ValueN8 = default;
			ValueN2.LegacyParameterData.ValueN8 = ValueN8;
			string GetIEnumerablestring = default;
			if (!GetIEnumerablestring.IsValid2())
			{
				ValueN2 = gameData22;
				ValueN2.LegacyParameterData.ValueN2 = default;
				GameData ValueN2 = default;
				ValueN2.LegacyParameterData.ValueN8 = ValueN2;
				dictionary.Add("oi", default);
				ValueN2.LegacyParameterData.ValueN2 = default;
				GameData ValueN3 = default;
				ValueN2.LegacyParameterData.ValueN8 = ValueN3;
				if (gameData22.Value != AddCurrencyCause.None)
				{
					ValueN2.LegacyParameterData.ValueN2 = default;
					GameData ValueN4 = default;
					ValueN2.LegacyParameterData.ValueN8 = ValueN4;
					dictionary["ca"] = (int)gameData22.Value;
				}
			}
			string key16 = addCause.ToString();
			ValueN2 = gameData22;
			ValueN2.LegacyParameterData.ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN8 = default;
			string key13 = GetGameData2_2(ValueN2, key16);
			ValueN2 = gameData22;
			ValueN2.LegacyParameterData.ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN8 = default;
			dictionary["src"] = GetOther_2(ValueN2, key13);
			UpdateCommandsID_6(CommandsID.AddPetV3, dictionary, ProgressVersionSlotManager.ProgressPetSlotV3Manag);
		}

		internal void UpgradePetV3(int id13, int id124, PetUpdateCause petCause)
		{
			if (ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetGameHelper11(id13) != null && id124 >= 1)
			{
				ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetGameHelper11(id13).ValueN1 = id124;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = id13;
				dictionary["l"] = id124;
				UpdateCommandsID_6(CommandsID.UpgradePetV3, dictionary, ProgressVersionSlotManager.ProgressPetSlotV3Manag);
			}
		}

		internal void SendRenamePetV3(int id13, string key, PetUpdateCause petCause)
		{
			if (ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetGameHelper11(id13) != null && key != null)
			{
				ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetGameHelper11(id13).ValueN4 = key;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = id13;
				dictionary["n"] = key;
				UpdateCommandsID_6(CommandsID.RenamePetV3, dictionary, ProgressVersionSlotManager.ProgressPetSlotV3Manag);
			}
		}

		internal void AddPetCardsV3(int id13, int id97, PetUpdateCause petCause, GameData2 gameData22 = default)
		{
			if (ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetGameHelper11(id13) == null || id97 < 0)
			{
				return;
			}
			ShopItemDescriptor gameHelper112 = ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetGameHelper11(id13);
			gameHelper112.ValueN0 += id97;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id13;
			dictionary["a"] = id97;
			GameData2 gameData2 = default;
			SaltedInt ValueN2 = default;
			gameData2.LegacyParameterData.ValueN2 = ValueN2;
			GameData ValueN8 = default;
			gameData2.LegacyParameterData.ValueN8 = ValueN8;
			string GetIEnumerablestring = default;
			if (!GetIEnumerablestring.IsValid2())
			{
				gameData2.LegacyParameterData.ValueN2 = default;
				GameData ValueN2 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN2;
				dictionary.Add("oi", default);
				gameData2.LegacyParameterData.ValueN2 = default;
				GameData ValueN3 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN3;
				if (gameData22.Value != AddCurrencyCause.None)
				{
					gameData2.LegacyParameterData.ValueN2 = default;
					GameData ValueN4 = default;
					gameData2.LegacyParameterData.ValueN8 = ValueN4;
					dictionary["ca"] = (int)gameData22.Value;
				}
			}
			string key16 = petCause.ToString();
			gameData2.LegacyParameterData.ValueN2 = default;
			gameData2.LegacyParameterData.ValueN8 = default;
			string key13 = GetGameData2_2(gameData2, key16);
			gameData2.LegacyParameterData.ValueN2 = default;
			gameData2.LegacyParameterData.ValueN8 = default;
			dictionary["src"] = GetOther_2(gameData2, key13);
			UpdateCommandsID_6(CommandsID.AddPetCardsV3, dictionary, ProgressVersionSlotManager.ProgressPetSlotV3Manag);
		}

		internal void RemovePetCardsV3(int id13, int id16, PetUpdateCause petCause)
		{
			if (ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetGameHelper11(id13) != null && id16 > 0)
			{
				ShopItemDescriptor gameHelper112 = ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetGameHelper11(id13);
				int ValueN0 = gameHelper112.ValueN0;
				gameHelper112.ValueN0 = ValueN0 - Math.Min(ValueN0, id16);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = id13;
				dictionary["r"] = id16;
				UpdateCommandsID_6(CommandsID.RemovePetCardsV3, dictionary, ProgressVersionSlotManager.ProgressPetSlotV3Manag);
			}
		}

		internal void AddEggV3(EggIncubatorProgress eggIncubatorProgre)
		{
			if (ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetEggIncubatorProgress(eggIncubatorProgre.Id) == null)
			{
				ProgressVersionSlotManager.ProgressPetSlotV3Manag.Execute2(eggIncubatorProgre);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = eggIncubatorProgre.Id;
				dictionary["d"] = eggIncubatorProgre.DataServerId;
				dictionary["s"] = eggIncubatorProgre.IncubationStart;
				dictionary["t"] = eggIncubatorProgre.IncubationTime;
				GameData2 gameData2 = default;
				SaltedInt ValueN2 = default;
				gameData2.LegacyParameterData.ValueN2 = ValueN2;
				GameData ValueN8 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN8;
				dictionary["src"] = GetOther_2(gameData2, "AddEggV3");
				UpdateCommandsID_6(CommandsID.AddEggV3, dictionary, ProgressVersionSlotManager.ProgressPetSlotV3Manag);
			}
		}

		internal void RemoveEggV3(EggIncubatorProgress eggIncubatorProgre)
		{
			if (ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetEggIncubatorProgress(eggIncubatorProgre.Id) != null)
			{
				ProgressVersionSlotManager.ProgressPetSlotV3Manag.RemoveEggV3(eggIncubatorProgre);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = eggIncubatorProgre.Id;
				UpdateCommandsID_6(CommandsID.RemoveEggV3, dictionary, ProgressVersionSlotManager.ProgressPetSlotV3Manag);
			}
		}

		internal void RemoveEggV3_2(EggIncubatorProgress eggIncubatorProgre, Action<ProgressKey1528Manager> callback2)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = eggIncubatorProgre.Id;
			dictionary["h"] = 1;
			HandleSlots(CommandsID.RemoveEggV3, dictionary, ProgressVersionSlotManager.ProgressPetSlotV3Manag, SnapshotCause.HatchEgg, GiveItemCause.None, callback2);
		}

		internal bool CheckEggIncubatorProgress(EggIncubatorProgress eggIncubatorProgre, Dictionary<int, int> intVal2, int id107)
		{
			if (ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetEggIncubatorProgress(eggIncubatorProgre.Id) != null)
			{
				foreach (KeyValuePair<int, int> item in intVal2)
				{
					KeyValuePair<int, int> keyValuePair = item;
					ProgressVersionSlotManager.ProgressPetSlotV3Manag.Execute(item.Key, string.Empty);
					ShopItemDescriptor gameHelper112 = ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetGameHelper11(item.Key);
					gameHelper112.ValueN0 += keyValuePair.Value;
				}
				ProgressVersionSlotManager.ProgressPetSlotV3Manag.RemoveEggV3(eggIncubatorProgre);
				ProgressVersionSlotManager.ProgressPetSlotV3Manag.Execute();
				if (id107 <= 0)
				{
					return true;
				}
				ProgressErrManager progressErrManager2 = ProgressVersionSlotManager.ProgressErrManager;
				string Name = Defs.Name;
				ProgressErrManager ValueN32 = ProgressVersionSlotManager.ProgressErrManager;
				progressErrManager2.Execute2(Name, ValueN32.GetInt(Defs.Name) + id107);
				ProgressVersionSlotManager.ProgressErrManager.Execute();
				return true;
			}
			return false;
		}

		internal void StartEggV3(EggIncubatorProgress eggIncubatorProgre, long id63, int id24)
		{
			if (ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetEggIncubatorProgress(eggIncubatorProgre.Id) != null)
			{
				EggIncubatorProgress eggIncubatorProgress = ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetEggIncubatorProgress(eggIncubatorProgre.Id);
				eggIncubatorProgress.IncubationStart = id63;
				eggIncubatorProgress.IncubationTime = id24;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = eggIncubatorProgre.Id;
				dictionary["s"] = eggIncubatorProgre.IncubationStart;
				dictionary["t"] = eggIncubatorProgre.IncubationTime;
				UpdateCommandsID_6(CommandsID.StartEggV3, dictionary, ProgressVersionSlotManager.ProgressPetSlotV3Manag);
			}
		}

		internal void SendSpeedUpEggV3(EggIncubatorProgress eggIncubatorProgre, int id104)
		{
			if (ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetEggIncubatorProgress(eggIncubatorProgre.Id) != null)
			{
				EggIncubatorProgress eggIncubatorProgress = ProgressVersionSlotManager.ProgressPetSlotV3Manag.GetEggIncubatorProgress(eggIncubatorProgre.Id);
				eggIncubatorProgress.IncubationTime = Math.Max(eggIncubatorProgress.IncubationTime - id104, 0);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = eggIncubatorProgre.Id;
				dictionary["s"] = id104;
				UpdateCommandsID_6(CommandsID.SpeedUpEggV3, dictionary, ProgressVersionSlotManager.ProgressPetSlotV3Manag);
			}
		}

		internal void UpdateProgress_18()
		{
		}

		internal void SendPiggyStartSeason(int id72, int id134, int id67)
		{
			if (ProgressVersionSlotManager.ProgressIfcsManager.Execute(id72, id134, id67))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(ProgressIfcsManager2.I, id72);
				dictionary.Add(ProgressIfcsManager2.Pt, id134);
				dictionary.Add(ProgressIfcsManager2.Lt, id67);
				UpdateCommandsID_6(CommandsID.PiggyStartSeason, dictionary, ProgressVersionSlotManager.ProgressIfcsManager);
			}
		}

		internal void SendPiggyCompleteSeasonV3()
		{
			if (ProgressVersionSlotManager.ProgressIfcsManager.IsValid())
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				object value = 0;
				dictionary.Add(ProgressIfcsManager2.I, value);
				object value2 = 0;
				dictionary.Add(ProgressIfcsManager2.Pt, value2);
				object value3 = 0;
				dictionary.Add(ProgressIfcsManager2.Lt, value3);
				UpdateCommandsID_6(CommandsID.PiggyCompleteSeasonV3, dictionary, ProgressVersionSlotManager.ProgressIfcsManager);
			}
		}

		internal void SendPiggyFakeCompleteSeason(int id21 = 0)
		{
			if (ProgressVersionSlotManager.ProgressIfcsManager.IsValid2(id21))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				object value = 1;
				dictionary.Add(ProgressIfcsManager2.Ifcs, value);
				if (id21 > 0)
				{
					dictionary[ProgressIfcsManager2.Lcs] = id21;
				}
				UpdateCommandsID_6(CommandsID.PiggyFakeCompleteSeason, dictionary, ProgressVersionSlotManager.ProgressIfcsManager);
			}
		}

		internal void SendPiggyBuyPromotion()
		{
			if (ProgressVersionSlotManager.ProgressIfcsManager.IsValid3((int)PixelTime.Id))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				object value = 1;
				dictionary.Add(ProgressIfcsManager2.Bp, value);
				dictionary.Add(ProgressIfcsManager2.I, ProgressVersionSlotManager.ProgressIfcsManager.Id);
				UpdateCommandsID_6(CommandsID.PiggyBuyPromotion, dictionary, ProgressVersionSlotManager.ProgressIfcsManager);
			}
		}

		internal void SendPiggyUpdateLevel(int id95)
		{
			if (ProgressVersionSlotManager.ProgressIfcsManager.UpdateLevel(id95))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(ProgressIfcsManager2.L, id95);
				UpdateCommandsID_6(CommandsID.PiggyUpdateLevel, dictionary, ProgressVersionSlotManager.ProgressIfcsManager);
			}
		}

		internal void SendPiggyViewBanner(int id67)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (ProgressVersionSlotManager.ProgressIfcsManager.IsValid4())
			{
				object value = 1;
				dictionary[ProgressIfcsManager2.Fv] = value;
			}
			if (ProgressVersionSlotManager.ProgressIfcsManager.IsValid5(id67))
			{
				dictionary[ProgressIfcsManager2.Ltv] = id67;
			}
			if (ProgressVersionSlotManager.ProgressIfcsManager.IsValid6(PiggyOffersConfigRowManager.Instance.ValueN1))
			{
				dictionary[ProgressIfcsManager2.Lv] = PiggyOffersConfigRowManager.Instance.ValueN1;
			}
			if (dictionary.Count != 0)
			{
				UpdateCommandsID_6(CommandsID.PiggyViewBanner, dictionary, ProgressVersionSlotManager.ProgressIfcsManager);
			}
		}

		internal void SendPiggyViewBanner_2()
		{
			if (ProgressVersionSlotManager.ProgressIfcsManager.IsValid5())
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				object value = 1;
				dictionary.Add(ProgressIfcsManager2.Hiw, value);
				UpdateCommandsID_6(CommandsID.PiggyViewBanner, dictionary, ProgressVersionSlotManager.ProgressIfcsManager);
			}
		}

		internal void SendPiggyUpdateLevelView(int id95)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (ProgressVersionSlotManager.ProgressIfcsManager.IsValid6(id95))
			{
				dictionary[ProgressIfcsManager2.Lv] = id95;
			}
			if (dictionary.Count != 0)
			{
				UpdateCommandsID_6(CommandsID.PiggyUpdateLevelView, dictionary, ProgressVersionSlotManager.ProgressIfcsManager);
			}
		}

		internal void SendPiggyGiveRewards(int id95)
		{
			if (ProgressVersionSlotManager.ProgressIfcsManager.SendPiggyGiveRewards(id95))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(ProgressIfcsManager2.L, id95);
				UpdateCommandsID_6(CommandsID.PiggyGiveRewards, dictionary, ProgressVersionSlotManager.ProgressIfcsManager);
			}
		}

		internal void SendPixelPassSaveConfig(PixelPassPrtManager pixelPassPrtManage, string key58)
		{
			int? num = default;
			int? count = default;
			if (pixelPassPrtManage != null)
			{
				PixelPassSbpcManager common = pixelPassPrtManage.Common;
				if (common == null)
				{
					num = null;
				}
				else
				{
					count = common.SeasonId.Id2;
					num = count;
				}
			}
			else
			{
				num = null;
			}
			int valueOrDefault = num.GetValueOrDefault();
			ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.Id = valueOrDefault;
			ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.AccountTransferHelper = pixelPassPrtManage;
			ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.Name = key58;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (valueOrDefault == 0)
			{
				count = null;
			}
			else
			{
				count = count.GetValueOrDefault();
			}
			dictionary["i"] = valueOrDefault;
			dictionary["c"] = key58;
			UpdateCommandsID_6(CommandsID.PixelPassSaveConfig, dictionary, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
		}

		internal void SendPixelPassGiveLevelCellReward(int id95, List<LegacyParameterData> items16)
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				LegacyParameterData ValueN2 = items16.First();
				ProgressPixelPassSlotManager ValueN2 = ProgressVersionSlotManager.ProgressPixelPassSlotManager;
				LegacyParameterData legacyParameterDat5 = ValueN2;
				ValueN2.Execute(id95, legacyParameterDat5);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["l"] = id95;
				dictionary["r"] = items16.GetListstring();
				legacyParameterDat5 = ValueN2;
				dictionary["or"] = legacyParameterDat5.GetString();
				UpdateCommandsID_6(CommandsID.PixelPassGiveLevelCellReward, dictionary, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassBuyPremium(int id113)
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				PixelPassCtrManager ValueN22 = ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager;
				ValueN22.IsEnabled = true;
				ValueN22.Id = Math.Max(ValueN22.Id, id113);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["t"] = id113;
				UpdateCommandsID_6(CommandsID.PixelPassBuyPremium, dictionary, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassGiveEliteReward()
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.IsEnabled2 = true;
				Dictionary<string, object> data4 = new Dictionary<string, object>();
				UpdateCommandsID_6(CommandsID.PixelPassGiveEliteReward, data4, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassObtainExp(int id88, GameData2 gameData2 = default)
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager == null)
			{
				return;
			}
			ProgressVersionSlotManager.ProgressPixelPassSlotManager.Execute2(id88);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["e"] = id88;
			GameData2 ValueN2 = gameData2;
			SaltedInt ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN2 = ValueN2;
			GameData ValueN8 = default;
			ValueN2.LegacyParameterData.ValueN8 = ValueN8;
			dictionary["src"] = GetOther_2(ValueN2, "PixelPassObtainExp");
			ValueN2 = gameData2;
			ValueN2.LegacyParameterData.ValueN2 = default;
			GameData ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN8 = ValueN2;
			string GetIEnumerablestring = default;
			if (!GetIEnumerablestring.IsValid2())
			{
				dictionary["i"] = 25015;
				ValueN2 = gameData2;
				ValueN2.LegacyParameterData.ValueN2 = default;
				GameData ValueN3 = default;
				ValueN2.LegacyParameterData.ValueN8 = ValueN3;
				dictionary["oi"] = default;
				ValueN2.LegacyParameterData.ValueN2 = default;
				GameData ValueN4 = default;
				ValueN2.LegacyParameterData.ValueN8 = ValueN4;
				if (gameData2.Value != AddCurrencyCause.None)
				{
					ValueN2.LegacyParameterData.ValueN2 = default;
					ValueN2.LegacyParameterData.ValueN8 = default;
					dictionary["ca"] = (int)gameData2.Value;
				}
			}
			UpdateCommandsID_6(CommandsID.PixelPassObtainExp, dictionary, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
		}

		internal void SendPixelPassSpendExp(int id88)
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				int num = Math.Min(id88, ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.Exp);
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.Execute3(num);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["e"] = num;
				UpdateCommandsID_6(CommandsID.PixelPassSpendExp, dictionary, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassSetIsCompleteEliteTasks()
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.IsEnabled3 = true;
				Dictionary<string, object> data4 = new Dictionary<string, object>();
				UpdateCommandsID_6(CommandsID.PixelPassSetIsCompleteEliteTasks, data4, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassSetChangedTaskIndex(int id126, int id81)
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.Execute(id126, id81);
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.Id2 = id81;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["o"] = id126;
				dictionary["n"] = id81;
				UpdateCommandsID_6(CommandsID.PixelPassSetChangedTaskIndex, dictionary, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassSetWatchedVideo(int id127, int id98)
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.Id4 = id98;
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.Id2 = id127;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["c"] = id98;
				dictionary["d"] = id127;
				UpdateCommandsID_6(CommandsID.PixelPassSetWatchedVideo, dictionary, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassIncrementOfferBuyCount(string key11)
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.Execute2(key11);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["k"] = key11;
				dictionary["c"] = ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.GetInt(key11);
				UpdateCommandsID_6(CommandsID.PixelPassIncrementOfferBuyCount, dictionary, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassSaveOffersStartDay(int id52, int id19)
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.Execute2(id52, id19);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = id52;
				dictionary["d"] = id19;
				UpdateCommandsID_6(CommandsID.PixelPassSaveOffersStartDay, dictionary, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassPresentationView()
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.IsEnabled4 = true;
				Dictionary<string, object> data4 = new Dictionary<string, object>();
				UpdateCommandsID_6(CommandsID.PixelPassPresentationView, data4, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassAddCompleteTaskReward(int id56, List<LegacyParameterData> items16)
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.PGCompanyList[id56] = items16;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["t"] = id56;
				Dictionary<int, int> dictionaryRewards = new Dictionary<int, int>();
				items16.ForEach((LegacyParameterData reward) =>
				{
					Dictionary<int, int> dictionary2 = dictionaryRewards;
					int key = reward.ValueItem;
					SaltedInt ValueItem2 = reward.ValueItem2;
					LegacyParameterData legacyParameterDat5 = reward;
					legacyParameterDat5.ValueItem = reward.ValueItem;
					legacyParameterDat5.ValueItem2 = ValueItem2;
					dictionary2[key] = legacyParameterDat5.GetInt();
				});
				dictionary["r"] = dictionaryRewards;
				UpdateCommandsID_6(CommandsID.PixelPassAddCompleteTaskReward, dictionary, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassRemoveCompleteTaskReward(int id56)
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null && ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.PGCompanyList.ContainsKey(id56))
			{
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.PGCompanyList.Remove(id56);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["t"] = id56;
				UpdateCommandsID_6(CommandsID.PixelPassRemoveCompleteTaskReward, dictionary, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassSaveLastViewedBuyPremiumWindow(int id5)
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.Id3 = id5;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["t"] = id5;
				UpdateCommandsID_6(CommandsID.PixelPassSaveLastViewedBuyPremiumWindow, dictionary, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassSaveLastViewedOfferPremiumWindow(int id5)
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.Id4 = id5;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["t"] = id5;
				UpdateCommandsID_6(CommandsID.PixelPassSaveLastViewedOfferPremiumWindow, dictionary, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassIncrementBonusChestOpens()
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager.Id5++;
				Dictionary<string, object> data4 = new Dictionary<string, object>();
				UpdateCommandsID_6(CommandsID.PixelPassIncrementBonusChestOpens, data4, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void SendPixelPassCloseSeason()
		{
			if (ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager != null)
			{
				ProgressVersionSlotManager.ProgressPixelPassSlotManager.PixelPassCtrManager = new PixelPassCtrManager(null);
				Dictionary<string, object> data4 = new Dictionary<string, object>();
				UpdateCommandsID_6(CommandsID.PixelPassCloseSeason, data4, ProgressVersionSlotManager.ProgressPixelPassSlotManager);
			}
		}

		internal void UpdatePlayerEquipmentType(PlayerEquipmentType playerEquipmentTyp, string utilityKey2, string key41)
		{
			if (!ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.GetString(playerEquipmentTyp, utilityKey2).Equals(key41))
			{
				UpdatePlayerEquipment(playerEquipmentTyp, utilityKey2, key41);
			}
		}

		private void UpdatePlayerEquipment(PlayerEquipmentType playerEquipmentTyp, string utilityKey2, string key41)
		{
			ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.Execute(playerEquipmentTyp, utilityKey2, key41);
			Dictionary<string, int> dictionary = default;
			if (playerEquipmentTyp != PlayerEquipmentType.Weapons)
			{
				int num = default;
				if (!utilityKey2.Equals("WeaponManager.BATTLE_ROYALE_SHOVEL_KEY"))
				{
					num = ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.WeaponManager.GetFuncstring[playerEquipmentTyp](key41);
				}
				else
				{
					int id146 = -1;
					PathsManager.IsValid(ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.WeaponManager.GetString2(key41), out id146);
					num = id146;
				}
				if ((uint)(playerEquipmentTyp - 5) > 1u && playerEquipmentTyp != PlayerEquipmentType.Graffiti)
				{
					dictionary = new Dictionary<string, int>();
					WeaponManager weaponManager2 = SlotsController;
					Func<string, string> GetT = SlotsController.GetString;
					dictionary.Add(weaponManager2.GetString4(playerEquipmentTyp, utilityKey2, GetT), num);
				}
				else
				{
					dictionary = (Dictionary<string, int>)(object)num;
				}
			}
			else
			{
				string text = ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.WeaponManager.GetString2(key41);
				dictionary = (Dictionary<string, int>)(object)new Dictionary<string, string>();
				dictionary.Add(SlotsController.GetString4(PlayerEquipmentType.Weapons, utilityKey2, SlotsController.GetString), (int)(object)text);
			}
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			dictionary2.Add(ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.WeaponManager.GetString3(playerEquipmentTyp), dictionary);
			UpdateCommandsID_6(CommandsID.UpdatePlayerEquipment, dictionary2, ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager);
		}

		internal void UpdateBool(string utilityKey2, bool key41)
		{
			bool flag = false;
			if (ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.WeaponManager.Liststring.Contains(utilityKey2))
			{
				flag = ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.IsValid(utilityKey2);
				if (!flag.Equals(key41))
				{
					ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.Execute2(utilityKey2, key41);
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add(ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.WeaponManager.Liststring.IndexOf(utilityKey2).ToString(), key41 ? 1 : 0);
					UpdateCommandsID_6(CommandsID.UpdateBool, dictionary, ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager);
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Try send not available bool key: " + utilityKey2);
			}
		}

		internal void SetNick(string key10)
		{
			string text = key10;
			if (!(text == ProgressVersionSlotManager.ProgressPlayerSlotManager.Name))
			{
				ProgressVersionSlotManager.ProgressPlayerSlotManager.Name = text;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				if (text.Length > 20)
				{
					text = text.Substring(0, 20);
				}
				dictionary.Add("Nick", text);
				UpdateCommandsID_6(CommandsID.SetNick, dictionary, ProgressVersionSlotManager.ProgressPlayerSlotManager);
			}
		}

		internal void UpdatePlayerStatsV2(KillRateObject killRateObject, int id59, int id145, int id7, int id128, bool flag13, int id138, int? id71, bool flag2, int id96, string key23)
		{
			int? id712 = id71;
			DateTime date = PixelTime.Instance.DateTime.Date;
			string text = $"{date.Month}-{date.Day}-{date.Year}";
			ProgressStatsSlotManager progressStatsSlotManager2 = ProgressVersionSlotManager.ProgressStatsSlotManag;
			GameData5 kills = killRateObject._kills;
			decimal num = kills.Id2;
			decimal count = num;
			num = (int)count;
			decimal index = num;
			num = killRateObject.death.Id2;
			count = num;
			num = (int)count;
			bool isWin = killRateObject.isWin;
			count = num;
			num = index;
			progressStatsSlotManager2.Execute2(num, count, isWin, id59, id145, id7, id128, isValid, id138, id712, text, hasValue: false, 0, null);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			kills = killRateObject._kills;
			num = kills.Id2;
			object value = (int)num;
			dictionary.Add(LMManager.K, value);
			num = killRateObject.death.Id2;
			object value2 = (int)num;
			dictionary.Add(LMManager.D, value2);
			dictionary.Add(LMManager.W, killRateObject.isWin);
			dictionary.Add(PlayerStats.HEADSHOT_KEY, id59);
			dictionary.Add(PlayerStats.HIT_KEY, id145);
			dictionary.Add(PlayerStats.SHOOT_KEY, id7);
			dictionary.Add(PlayerStats.KILLSTREAK_KEY, id128);
			dictionary.Add("c", hasValue);
			dictionary.Add("tw", id138);
			dictionary.Add("sw", id96);
			dictionary.Add("sid", key23);
			dictionary.Add("dk", text);
			if (isValid)
			{
				dictionary["g"] = true;
			}
			if (id712.HasValue)
			{
				dictionary["gs"] = id712.Value.ToString();
			}
			UpdateCommandsID_6(CommandsID.UpdatePlayerStatsV2, dictionary, ProgressVersionSlotManager.ProgressStatsSlotManag);
		}

		internal void DeleteDailyStatKeys()
		{
			List<string> list = ProgressVersionSlotManager.ProgressStatsSlotManag.GetListstring();
			if (list != null && list.Count != 0)
			{
				ProgressVersionSlotManager.ProgressStatsSlotManag.Execute3(list);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("k", list);
				UpdateCommandsID_6(CommandsID.DeleteDailyStatKeys, dictionary, ProgressVersionSlotManager.ProgressStatsSlotManag);
			}
		}

		private bool CheckDictionaryobject(string id73, Dictionary<object, object> parameters3)
		{
			object value = null;
			object value2 = null;
			if (parameters3 != null && parameters3.TryGetValue(idKey, out value) && Convert.ToInt32(value) == 777)
			{
				_field_7.Remove(id73);
				Queue<object> queue = _queueObject;
				if (queue.Count >= 200)
				{
					queue.Dequeue();
					CurrentCommandBatchSize = CurrentCommandBatchSize + 1;
				}
				parameters3.TryGetValue(parametersKey, out value2);
				_queueObject.Enqueue(value2);
				return true;
			}
			return false;
		}

		private void UpdateProgress_19()
		{
			if (CurrentCommandBatchSize > 0 && Defs.IsEnabled)
			{
				UnityEngine.Debug.LogWarningFormat("[ProgressUpdater] {0} analytics commands dropped before progress sync (limit {1})", CurrentCommandBatchSize, 200);
			}
			Queue<object> queue = _queueObject;
			while (queue.Count > 0)
			{
				object data5 = _queueObject.Dequeue();
				string key52 = SuffixCommandIndex;
				List<ProgressLoadService> objectVal27 = new List<ProgressLoadService>();
				AddPurhasedGadget(key52, GetPv_2(777, key52, data5, objectVal27));
				queue = _queueObject;
			}
		}

		internal void SendProgressRoadUpdateRewardsProgress(int id37, List<LegacyParameterData> items18)
		{
			if (ProgressVersionSlotManager.ProgressRoadSlotManager.IsValid2(id37))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(ProgressSrpManager.Srp, id37);
				if (!items18.IsValid2())
				{
					List<string> value2 = items18.GetListstring();
					dictionary.Add(ProgressSrpManager.Tr, value2);
				}
				UpdateCommandsID_6(CommandsID.ProgressRoadUpdateRewardsProgress, dictionary, ProgressVersionSlotManager.ProgressRoadSlotManager);
			}
		}

		internal void SendProgressRoadSetTakenRewards(int id37, List<LegacyParameterData> items17)
		{
			List<LegacyParameterData> list = new List<LegacyParameterData>(items17);
			if (!ProgressVersionSlotManager.ProgressRoadSlotManager.IsValid3(id37, list))
			{
				return;
			}
			List<string> list2 = new List<string>();
			if (!list.IsValid2())
			{
				using (List<LegacyParameterData>.Enumerator enumerator = list.GetEnumerator())
				{
					LegacyParameterData legacyParameterDat5 = default;
					while (enumerator.MoveNext())
					{
						LegacyParameterData ValueN2 = enumerator.Current;
						ValueN2.ValueItem = enumerator.Current.ValueItem;
						ValueN2.ValueItem2 = enumerator.Current.ValueItem2;
						if (ValueN2.IsValid)
						{
							int? ValueItem = ValueN2.ValueItem;
							SaltedInt ValueItem2 = ValueN2.ValueItem2;
							legacyParameterDat5.CompareToStruct = ValueN2.CompareToStruct;
							legacyParameterDat5.ValueItem = ValueItem;
							legacyParameterDat5.ValueItem2 = ValueItem2;
							list2.Add(legacyParameterDat5.GetString());
						}
					}
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add(ProgressSrpManager.Rp, id37);
			dictionary.Add(ProgressSrpManager.Rr, list2);
			UpdateCommandsID_6(CommandsID.ProgressRoadSetTakenRewards, dictionary, ProgressVersionSlotManager.ProgressRoadSlotManager);
		}

		internal void SendProgressRoadUpdateStateMigration()
		{
			if (ProgressVersionSlotManager.ProgressRoadSlotManager.IsValid(id146: true))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				object value = 1;
				dictionary.Add(ProgressSrpManager.Icm, value);
				UpdateCommandsID_6(CommandsID.ProgressRoadUpdateStateMigration, dictionary, ProgressVersionSlotManager.ProgressRoadSlotManager);
			}
		}

		internal void SendPromocodeUsePromocode(string key20, int id46)
		{
			ProgressVersionSlotManager.ProgressPromocodeSlotManager.Execute(key20, id46);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["p"] = key20;
			dictionary["g"] = id46;
			UpdateCommandsID_6(CommandsID.PromocodeUsePromocode, dictionary, ProgressVersionSlotManager.ProgressPromocodeSlotManager);
		}

		private void UpdateDictionarystring_6(string id73, Dictionary<string, object> objectVal6, bool flag11, HashSet<string> hashSet)
		{
			Dictionary<string, object> Execute = default;
			if (flag11)
			{
				Func<int, bool> func = (int slotId) => CheckBool_5(id73, slotId);
				UpdateFuncint(id73, func, hashSet);
				if (objectVal6 != null)
				{
					UpdateIDictionarystring(_mapStringObject, objectVal6);
				}
				Dictionary<string, object> objectVal28 = _mapStringObject;
				Func<int, bool> boolVal = (int _) => false;
				Dictionary<string, object> dictionary = GetIDictionarystring_2(objectVal6, objectVal28, func, boolVal);
				if (dictionary.Count <= 0 && (objectVal6 == null || objectVal6.Count <= 0))
				{
					return;
				}
				Execute = dictionary;
			}
			else
			{
				HandleRb(id73);
				if (objectVal6 != null)
				{
					UpdateIDictionarystring(_mapStringObject, objectVal6);
				}
				Execute = objectVal6;
			}
			ProgressVersionSlotManager.Execute(Execute);
		}

		internal static HashSet<string> GetRefused(Dictionary<string, object> objectVal24)
		{
			object value = null;
			if (objectVal24 == null)
			{
				return null;
			}
			if (!objectVal24.TryGetValue("refused", out value))
			{
				return null;
			}
			object obj = value;
			if (obj is string)
			{
				return null;
			}
			if (!(obj is IEnumerable enumerable))
			{
				return null;
			}
			HashSet<string> hashSet = new HashSet<string>();
			IEnumerator enumerator = enumerable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				object current = enumerator.Current;
				if (current != null)
				{
					hashSet.Add(Convert.ToString(current));
				}
			}
			(enumerator as IDisposable)?.Dispose();
			if (hashSet.Count > 0)
			{
				return hashSet;
			}
			return null;
		}

		internal static List<string> GetIListstring(IList<string> items37, ISet<string> hashSet, Func<string, List<int>> items6, Func<int, bool> boolVal4, Func<string, SlotItemDiff> arg3 = null)
		{
			new HashSet<string>((from @group in GetIListstring_2(items37, (string commandIndex) =>
				{
					List<int> list = items6(commandIndex);
					if (list == null)
					{
						list = (List<int>)Enumerable.Empty<int>();
					}
					return list;
				}, arg3)
				where @group.Any((string commandIndex) =>
				{
					List<int> list = items6(commandIndex);
					return list == null || hashSet.Contains(commandIndex) || list.Any(boolVal4);
				})
				select @group).SelectMany((List<string> group) => group));
			return items37.Where((Func<string, bool>)RuntimeHelpers.GetUninitializedObject(typeof(Func<string, bool>))).ToList();
		}

		private void UpdateFuncint(string id73, Func<int, bool> boolVal4, HashSet<string> hashSet)
		{
			_setString.IntersectWith(GetListstring_5());
			List<string> commandIndices = GetIDictionarystring(id73, _field_6);
			commandIndices.Reverse();
			Dictionary<string, IDictionary> subcommands = new Dictionary<string, IDictionary>();
			Dictionary<object, object> batchPayload = null;
			if (!_setString.Remove(id73))
			{
				int cmdIdx = commands.FindIndex((Dictionary<string, object> c) => Convert.ToString(c[indexKey]) == id73);
				if (cmdIdx >= 0)
				{
					batchPayload = GetDictionarystring_4(commands[cmdIdx]);
					if (batchPayload != null)
					{
						foreach (IDictionary sub in GetIDictionary_3(batchPayload))
						{
							subcommands[Convert.ToString(sub[commandIndexKey])] = sub;
						}
						if (hashSet != null && commandIndices.Any(hashSet.Contains))
						{
							UpdateDictionaryobject_2(id73, batchPayload, commandIndices, subcommands, hashSet, boolVal4);
							return;
						}
					}
				}
			}
			List<List<string>> groups = GetIListstring_2(
				commandIndices,
				(string commandIndex) => subcommands.TryGetValue(commandIndex, out IDictionary val) ? GetIDictionary_4(val) : Enumerable.Empty<int>(),
				(string commandIndex) => subcommands.TryGetValue(commandIndex, out IDictionary val) ? GetIDictionary_5(val) : default);
			List<List<string>> replayed = groups.Count >= 2
				? groups.Where((List<string> group) =>
					group.All((Func<string, bool>)RuntimeHelpers.GetUninitializedObject(typeof(Func<string, bool>))) &&
					!group.SelectMany((string commandIndex) => GetIDictionary_4(subcommands[commandIndex])).Any(boolVal4)).ToList()
				: new List<List<string>>();
			List<string> remaining = commandIndices.Where((string commandIndex) => !replayed.Any((List<string> group) => group.Contains(commandIndex))).ToList();
			UpdateIEnumerablestring(Enumerable.Reverse(remaining), boolVal4);
			string shortId = string.IsNullOrEmpty(id73) ? "-" : (id73.Length <= 6 ? id73 : id73.Substring(0, 6));
			UpdateProgress_43($"rb {shortId} replay={replayed.Count}/{groups.Count}");
			if (replayed.Count == 0)
			{
				return;
			}
			_field_6[id73] = remaining;
			for (int i = 0; i < replayed.Count; i++)
			{
				List<IDictionary> subList = replayed[i].Select((string commandIndex) => subcommands[commandIndex]).ToList();
				HandlePv(id73, batchPayload, subList, replayed[i], i == 0);
			}
		}

		private void UpdateDictionaryobject_2(string id73, Dictionary<object, object> objectVal5, List<string> items37, Dictionary<string, IDictionary> parameters2, HashSet<string> hashSet, Func<int, bool> boolVal4)
		{
			Func<string, List<int>> items6 = (string commandIndex) =>
			{
				IDictionary value = null;
				return parameters2.TryGetValue(commandIndex, out value) ? GetIDictionary_4(value).ToList() : null;
			};
			Func<string, SlotItemDiff> arg3 = (string commandIndex) =>
			{
				IDictionary value = null;
				return (!parameters2.TryGetValue(commandIndex, out value)) ? default : GetIDictionary_5(value);
			};
			List<string> rolledBack = GetIListstring(items37, hashSet, items6, boolVal4, arg3);
			List<string> list = items37.Where((string commandIndex) => !(rolledBack.Contains(commandIndex) )).ToList();
			UpdateIEnumerablestring(Enumerable.Reverse(rolledBack), boolVal4);
			string arg = default;
			if (string.IsNullOrEmpty(id73))
			{
				arg = "-";
			}
			else
			{
				arg = ((id73.Length <= 6) ? id73 : id73.Substring(0, 6));
			}
			object arg2 = rolledBack.Count;
			object arg3 = list.Count;
			UpdateProgress_43($"rb {arg} refused={arg2} replay={arg3}");
			if (list.Count != 0)
			{
				_field_6[id73] = rolledBack;
				List<IDictionary> id91 = list.Select((string commandIndex) => parameters2[commandIndex]).ToList();
				HandlePv(id73, objectVal5, id91, list, isValid: true);
			}
		}

		internal static List<List<string>> GetIListstring_2(IList<string> items37, Func<string, IEnumerable<int>> items6, Func<string, SlotItemDiff> arg3 = null)
		{
			int i = 0;
			int value = 0;
			List<string> value2 = null;
			int[] parent = Enumerable.Range(0, items37.Count).ToArray();
			ParentData parentData2 = new ParentData
			{
				parent = parent
			};
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			int num = 0;
			while (true)
			{
				long count = num;
				if (num >= items37.Count)
				{
					break;
				}
				foreach (int item in items6(items37[num]))
				{
					if (dictionary.TryGetValue(item, out value))
					{
						Updateref(value, num, ref parentData2);
					}
					else
					{
						dictionary[item] = num;
					}
				}
				i = 0;
				num++;
			}
			if (arg3 != null)
			{
				items37.Select(arg3).ToArray();
				int index = 0;
				int val = 0;
				ICollection<int> collection = default;
				ICollection<int> collection2 = default;
				long step = default;
				long total = default;
				while (true)
				{
					long count = total;
					if (val >= items37.Count)
					{
						break;
					}
					int offset = 0;
					while (offset < items37.Count)
					{
						if (collection.Count >= collection2.Count && collection.Take(collection2.Count).SequenceEqual(collection2))
						{
							Updateref(index, offset, ref parentData2);
						}
						offset++;
						step += 16L;
					}
					i = 0;
					total = count;
					index++;
					total += 16L;
					val = index;
				}
			}
			List<List<string>> list = new List<List<string>>();
			Dictionary<int, List<string>> dictionary2 = new Dictionary<int, List<string>>();
			for (; i < items37.Count; i++)
			{
				int limit = i;
				while (true)
				{
					int[] array = parentData2.parent;
					if (array[limit] == limit)
					{
						break;
					}
					limit = (array[limit] = array[array[limit]]);
				}
				if (!dictionary2.TryGetValue(limit, out value2))
				{
					List<string> list2 = new List<string>();
					value2 = list2;
					dictionary2[limit] = list2;
					list.Add(list2);
				}
				value2.Add(items37[i]);
			}
			return list;
		}

		internal static IEnumerable<int> GetIDictionary_4(IDictionary command)
		{
			if (!command.Contains(hashesKey) || !(command[hashesKey] is IDictionary dictionary))
			{
				yield break;
			}
			foreach (object key in dictionary.Keys)
			{
				if (PathsManager.IsValid(Convert.ToString(key), out var slotId))
				{
					yield return slotId;
				}
			}
		}

		internal static SlotItemDiff GetIDictionary_5(IDictionary parameters3)
		{
			int id146 = 0;
			SlotItemDiff result = default;
			if (!parameters3.Contains("u"))
			{
				return result;
			}
			if (parameters3["u"] is string)
			{
				return result;
			}
			if (!(parameters3["u"] is IEnumerable enumerable))
			{
				return result;
			}
			List<int> list = new List<int>();
			IEnumerator enumerator = enumerable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (PathsManager.IsValid(Convert.ToString(enumerator.Current), out id146))
				{
					list.Add(id146);
				}
			}
			(enumerator as IDisposable)?.Dispose();
			string text = ((!parameters3.Contains(idKey)) ? null : Convert.ToString(parameters3[idKey]));
			List<int> value = default;
			if (!(text == 164.ToString()))
			{
				if (text == 66.ToString())
				{
					int count = ((list.Count <= 0 || list[list.Count - 1] != 279) ? list.Count : (list.Count - 1));
					value = list.Take(count).ToList();
					DictionaryEntry dictionaryEntry = new DictionaryEntry(list, value);
					return result;
				}
				DictionaryEntry dictionaryEntry2 = new DictionaryEntry(list, null);
				return result;
			}
			List<int> list2 = ((list.Count > 0) ? list : null);
			value = list2;
			DictionaryEntry dictionaryEntry3 = new DictionaryEntry(list, value);
			return result;
		}

		private Dictionary<object, object> GetObject_10(string id73)
		{
			int num = commands.FindIndex((Dictionary<string, object> c) => Convert.ToString(c[indexKey]) == id73);
			if (num < 0)
			{
				return null;
			}
			return GetDictionarystring_4(commands[num]);
		}

		private void HandlePv(string key40, Dictionary<object, object> objectVal19, List<IDictionary> id91, List<string> items19, bool flag7)
		{
			int num = (flag7 ? 1 : 0);
			object value = null;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (num != 0 && objectVal19.TryGetValue(parametersKey, out value) && value is IDictionary dictionary2)
			{
				IDictionaryEnumerator enumerator = dictionary2.GetEnumerator();
				object value2 = default;
				while (enumerator.MoveNext())
				{
					dictionary[Convert.ToString(((DictionaryEntry)enumerator.Current).Key)] = value2;
				}
				(enumerator as IDisposable)?.Dispose();
			}
			dictionary["c"] = id91.Select(GetIDictionary_6).ToList();
			string text = SuffixCommandIndex;
			_field_6[text] = items19;
			_setString.Add(text);
			UpdateDictionarystring_7(_pendingCommandRequestsByIndex, _mapUintString, key40, text, items19);
			Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
			dictionary3.Add(indexKey, text);
			Dictionary<object, object> dictionary4 = new Dictionary<object, object>();
			object value3 = 63;
			dictionary4.Add(idKey, value3);
			dictionary4.Add(indexKey, text);
			dictionary4.Add("pv", 2);
			dictionary4.Add(parametersKey, dictionary);
			dictionary3.Add(dataKey, dictionary4);
			HandleSc_2(dictionary3);
		}

		private void UpdateIEnumerableuint(string key50, IEnumerable<uint> items5)
		{
			HashSet<uint> liveIds = new HashSet<uint>(from callback in _pendingCommandRequestsByIndex.Values.SelectMany((List<CommandRequest> callbacks) => callbacks).Concat(_activeCommandRequests)
				select callback.CommandIndex);
			foreach (var entry in _mapUintString.Keys.Where((uint id) => !(liveIds.Contains(id) )).ToList())
			{
				_mapUintString.Remove(entry);
			}
			_ = liveIds;
			IEnumerator<uint> enumerator2 = items5.Where((Func<uint, bool>)RuntimeHelpers.GetUninitializedObject(typeof(Func<uint, bool>))).GetEnumerator();
			while (enumerator2.MoveNext())
			{
				_mapUintString[enumerator2.Current] = key50;
			}
			enumerator2?.Dispose();
		}

		internal static void UpdateDictionarystring_7(Dictionary<string, List<CommandRequest>> items39, IDictionary<uint, string> stringVal, string key40, string key2, ICollection<string> items19)
		{
			List<CommandRequest> value = null;
			List<CommandRequest> value2 = null;
			if (!items39.TryGetValue(key40, out value))
			{
				return;
			}
			List<CommandRequest> list = value;
			Func<CommandRequest, bool> predicate = (CommandRequest callback) =>
			{
				string value3 = null;
				return stringVal.TryGetValue(callback.CommandIndex, out value3) && items19.Contains(value3);
			};
			List<CommandRequest> list2 = list;
			List<CommandRequest> list3 = list.Where(predicate).ToList();
			if (list3.Count != 0)
			{
				list2.RemoveAll(list3.Contains);
				if (!items39.TryGetValue(key2, out value2))
				{
					value2 = (items39[key2] = new List<CommandRequest>());
				}
				value2.AddRange(list3);
			}
		}

		private static Dictionary<object, object> GetIDictionary_6(IDictionary parameters)
		{
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			IDictionaryEnumerator enumerator = parameters.GetEnumerator();
			while (enumerator.MoveNext())
			{
				object current = enumerator.Current;
				object key = ((DictionaryEntry)current).Key;
				dictionary[key] = ((DictionaryEntry)current).Value;
			}
			if (!(enumerator is IDisposable disposable))
			{
				return dictionary;
			}
			disposable.Dispose();
			return dictionary;
		}

		private void UpdateProgress_20()
		{
			HandleLvIndxKey(string.Empty);
			commands.Clear();
			_setString_2.Clear();
			_setString.Clear();
			HandlePrUpCmKeyCommandsCache_2();
			UpdateProgress_49();
		}

		private void UpdateProgress_21(string id73)
		{
			_setString_2.Remove(id73);
			_setString.Remove(id73);
			UpdateProgress_47(id73);
		}

		private bool CheckBool_4()
		{
			return commands.Any((Dictionary<string, object> objectVal18) => _setString_2.Contains(Convert.ToString(objectVal18[indexKey])));
		}

		internal void ChangeRank(GameMode gameMode, int id118, int id142)
		{
			if (id142 != ProgressVersionSlotManager.ProgressRankSlotManager.GetInt(gameMode, id118))
			{
				ProgressVersionSlotManager.ProgressRankSlotManager.Execute2(gameMode, id118, id142);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("g", (int)gameMode);
				dictionary.Add("m", id118);
				dictionary.Add("r", id142);
				UpdateCommandsID_6(CommandsID.ChangeRank, dictionary, ProgressVersionSlotManager.ProgressRankSlotManager);
			}
		}

		internal void UpdateProgress_22()
		{
		}

		internal void UpdateRankV2(int id75, int id142)
		{
			if (ProgressVersionSlotManager.ProgressRankSlotV2Manager.UpdateRankV2(id75, id142))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(QuestProgressKeys.T, id75);
				dictionary.Add(QuestProgressKeys.R, id142);
				UpdateCommandsID_6(CommandsID.UpdateRankV2, dictionary, ProgressVersionSlotManager.ProgressRankSlotV2Manager);
			}
		}

		internal void AddRating(int id20, AddRatingCause key56)
		{
			if (key56 == AddRatingCause.inMatch && id20 > 0)
			{
				ProgressVersionSlotManager.ProgressRatingSlotManager.Id2 += id20;
				RatingSystem.Execute(id20);
			}
			ProgressVersionSlotManager.ProgressRatingSlotManager.Id = Math.Max(0, ProgressVersionSlotManager.ProgressRatingSlotManager.Id + id20);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("dr", id20);
			dictionary.Add("c", (int)key56);
			UpdateCommandsID_6(CommandsID.AddRating, dictionary, ProgressVersionSlotManager.ProgressRatingSlotManager);
			if (Singleton<RatingSystem>.Instance != null)
			{
				Singleton<RatingSystem>.Instance.Execute2();
			}
		}

		internal void SetLeagueInTournament(int id147, int id93)
		{
			ProgressVersionSlotManager.ProgressRatingSlotManager.Id3 = id147;
			ProgressVersionSlotManager.ProgressRatingSlotManager.Id = id93;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("l", id147);
			dictionary.Add("r", id93);
			UpdateCommandsID_6(CommandsID.SetLeagueInTournament, dictionary, ProgressVersionSlotManager.ProgressRatingSlotManager);
			if (Singleton<RatingSystem>.Instance != null)
			{
				Singleton<RatingSystem>.Instance.Execute2();
			}
		}

		internal void UpdateDataObjectsMpnManager(DataObjectsMpnManager pixelPassPrtManage, string key58)
		{
			if (ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState == null)
			{
				ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState = new PlayerProgressState(null);
			}
			ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState.AccountTransferHelper = pixelPassPrtManage;
			ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState.Name = key58;
			ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.Execute();
		}

		internal void SendRouletteAdsSelectReward(int id143, int id98, Action<ProgressKey1528Manager> callback2)
		{
			if (ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState != null)
			{
				Func<Dictionary<string, object>> data4 = () => new Dictionary<string, object> { ["i"] = id143 };
				UpdateCommandsID_4(CommandsID.RouletteAdsSelectReward, data4, ProgressVersionSlotManager.ProgressRouletteAdsSlotManager, SnapshotCause.RouletteAdsSpin, GiveItemCause.RouletteAdsSpin, id98, callback2);
			}
			else
			{
				callback2?.Invoke(ProgressKey1528Manager.GetInstance3(null, "unavailable"));
			}
		}

		internal void UpdateLegacyParameterData_5(LegacyParameterData legacyParameterDat5)
		{
			if (ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState != null)
			{
				ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState.LegacyParameterData = legacyParameterDat5;
				ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.Execute();
			}
		}

		internal void SendRouletteAdsIncrementTotalSpins(int id9)
		{
			if (ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState != null)
			{
				ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState.Id += id9;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["c"] = ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState.Id;
				UpdateCommandsID_6(CommandsID.RouletteAdsIncrementTotalSpins, dictionary, ProgressVersionSlotManager.ProgressRouletteAdsSlotManager);
			}
		}

		internal void SendRouletteAdsAddGivenProgressBarReward(int id137)
		{
			if (ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState != null)
			{
				ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState.Execute(id137);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["n"] = id137;
				UpdateCommandsID_6(CommandsID.RouletteAdsAddGivenProgressBarReward, dictionary, ProgressVersionSlotManager.ProgressRouletteAdsSlotManager);
			}
		}

		internal void SendRouletteAdsIncrementOfferBuyCount(int id73)
		{
			if (ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState != null)
			{
				ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState.Execute2(id73);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = id73;
				dictionary["c"] = ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState.GetInt(id73);
				UpdateCommandsID_6(CommandsID.RouletteAdsIncrementOfferBuyCount, dictionary, ProgressVersionSlotManager.ProgressRouletteAdsSlotManager);
			}
		}

		internal void SendRouletteAdsEndSeason()
		{
			if (ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState != null)
			{
				ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState = null;
				Dictionary<string, object> data4 = new Dictionary<string, object>();
				UpdateCommandsID_6(CommandsID.RouletteAdsEndSeason, data4, ProgressVersionSlotManager.ProgressRouletteAdsSlotManager);
			}
		}

		internal void SendRouletteAdsSetWatchedVideo(int id127, int id98)
		{
			if (ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState != null)
			{
				ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState.Id4 = id98;
				ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState.Id2 = id127;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["c"] = id98;
				dictionary["d"] = id127;
				UpdateCommandsID_6(CommandsID.RouletteAdsSetWatchedVideo, dictionary, ProgressVersionSlotManager.ProgressRouletteAdsSlotManager);
			}
		}

		internal void SendRouletteAdsSetLastTimeAdView(long timestamp13)
		{
			if (ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState != null)
			{
				ProgressVersionSlotManager.ProgressRouletteAdsSlotManager.PlayerProgressState.Id3 = timestamp13;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["t"] = timestamp13;
				UpdateCommandsID_6(CommandsID.RouletteAdsSetLastTimeAdView, dictionary, ProgressVersionSlotManager.ProgressRouletteAdsSlotManager);
			}
		}

		internal string ProcessRunEventStart(int id41, ProgressFreeType progressFreeType, int id120)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["e"] = id41;
			dictionary["p"] = (int)progressFreeType;
			dictionary["c"] = id120;
			return GetCommandsID_2(CommandsID.RunEventStart, dictionary);
		}

		internal string ProcessRunEventRollOffer(int id41, string key31)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["e"] = id41;
			dictionary["t"] = key31;
			return GetCommandsID_2(CommandsID.RunEventRollOffer, dictionary);
		}

		internal string ProcessRunEventPick(int id41, string key31, int id132)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["e"] = id41;
			dictionary["t"] = key31;
			dictionary["i"] = id132;
			return GetCommandsID_2(CommandsID.RunEventPick, dictionary);
		}

		internal string ProcessRunEventMatchResult(int id41, ProgressWinType progressWinType, string key7, IReadOnlyDictionary<int, RunEventSlotManager.RunEventSlotManagerNested> arg)
		{
			IReadOnlyDictionary<int, RunEventSlotManager.RunEventSlotManagerNested> readOnlyDictionary = arg;
			IEnumerator<KeyValuePair<int, RunEventSlotManager.RunEventSlotManagerNested>> enumerator = null;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			IReadOnlyDictionary<int, RunEventSlotManager.RunEventSlotManagerNested> readOnlyDictionary2 = readOnlyDictionary;
			if (readOnlyDictionary != null)
			{
				IReadOnlyDictionary<int, RunEventSlotManager.RunEventSlotManagerNested> readOnlyDictionary3 = default;
				long num = default;
				foreach (KeyValuePair<int, RunEventSlotManager.RunEventSlotManagerNested> item in readOnlyDictionary2)
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string key = item.Key.ToString(invariantCulture);
					List<object> list = new List<object>();
					readOnlyDictionary = readOnlyDictionary3;
					list.Add((int)(object)readOnlyDictionary3);
					list.Add((int)num);
					dictionary[key] = list;
				}
			}
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			dictionary2["e"] = id41;
			string key2 = "r";
			string value = "win";
			if (progressWinType != ProgressWinType.Win)
			{
				value = "loss";
			}
			dictionary2[key2] = value;
			dictionary2["m"] = key7;
			dictionary2["ks"] = dictionary;
			CommandSourceTag commandSourceTag2 = new CommandSourceTag("battle", key7);
			CommandSourceTag commandSourceTag3 = default;
			commandSourceTag3.Value = commandSourceTag2.Value;
			dictionary2["src"] = commandSourceTag3.Select();
			return GetCommandsID_2(CommandsID.RunEventMatchResult, dictionary2);
		}

		internal string ProcessRunEventFinish(int id41, ProgressRetreatType progressRetreatTyp)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["e"] = id41;
			string key = "rs";
			string value = "complete";
			if (progressRetreatTyp != ProgressRetreatType.Complete)
			{
				value = "retreat";
			}
			dictionary[key] = value;
			return GetCommandsID_2(CommandsID.RunEventFinish, dictionary);
		}

		internal string ProcessRunEventClaim(int id41)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["e"] = id41;
			return GetCommandsID_2(CommandsID.RunEventClaim, dictionary);
		}

		internal string ProcessRunEventOfferShown(int id41, int id132)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["e"] = id41;
			dictionary["i"] = id132;
			return GetCommandsID_2(CommandsID.RunEventOfferShown, dictionary);
		}

		internal List<int> GetIdList_2(string key50)
		{
			object value = null;
			int id146 = 0;
			List<int> list = new List<int>();
			foreach (Dictionary<string, object> item in GetObject_19(key50))
			{
				if (item.TryGetValue("id", out value) && PathsManager.IsValid(Convert.ToString(value, CultureInfo.InvariantCulture), out id146))
				{
					list.Add(id146);
				}
			}
			return list;
		}

		internal void UpdateAction(Action callback4, Action<string> callback)
		{
			if (_countStartedSnapshots > 0)
			{
				GetAction_2((CommandRequest _) =>
				{
					callback4?.Invoke();
				});
				GetAction_2((CommandRequest callback) =>
				{
					callback?.Invoke(GetReasonKey(callback));
				}, CommandRequest.CommandRequestStatus.Fail);
			}
			else
			{
				UnityEngine.Debug.LogError("SubscribeRunEventResponse: call it between StartSnapshot and EndSnapshot");
			}
		}

		private string GetCommandsID_2(CommandsID commandId, Dictionary<string, object> data4)
		{
			List<ProgressLoadService> list = new List<ProgressLoadService>();
			list.Add(ProgressVersionSlotManager.RunEventSlotManager);
			return GetCommandsID(commandId, data4, list);
		}

		internal void UpdateProgress_23(string progressRetreatTyp)
		{
			isLastIndexChecked = true;
			GetListDictionarystring(commands, _setString_2, HandlePv_3);
		}

		internal void UpdateProgress_24(string progressRetreatTyp)
		{
			_setString_2.Clear();
			isLastIndexChecked = true;
			GetListDictionarystring(commands, _setString_2, HandlePv_3);
		}

		internal static void UpdateHashSetstring(HashSet<string> hashSet2, string id73, int key15)
		{
			if (key15 >= 0 && !string.IsNullOrEmpty(id73))
			{
				hashSet2.Add(id73);
			}
		}

		internal static void UpdateHashSetstring_2(HashSet<string> hashSet2)
		{
			hashSet2.Clear();
		}

		internal static int GetListDictionarystring(List<Dictionary<string, object>> objectVal11, HashSet<string> hashSet2, Action<Dictionary<object, object>> objectVal14)
		{
			int num = 0;
			for (int i = 0; i < objectVal11.Count; i++)
			{
				if (hashSet2.Contains(Convert.ToString(objectVal11[i][indexKey])))
				{
					continue;
				}
				object obj = objectVal11[i][dataKey];
				Dictionary<object, object> dictionary = (Dictionary<object, object>)obj;
				if (obj == null)
				{
					continue;
				}
				if (!(obj is Dictionary<object, object>))
				{
					if (!(obj is Dictionary<string, object>))
					{
						continue;
					}
					Dictionary<object, object> dictionary2 = ((Dictionary<string, object>)(object)dictionary).GetObject();
					dictionary = dictionary2;
					if (dictionary2 == null)
					{
						continue;
					}
				}
				objectVal14(dictionary);
				num++;
			}
			return num;
		}

		private void HandleSlots(CommandsID commandId, Dictionary<string, object> data4, ProgressLoadService progressStrSlotVal, SnapshotCause key26, GiveItemCause giveCause2, Action<ProgressKey1528Manager> callback2)
		{
			Action<ProgressKey1528Manager> wrappedCallback = _isFlag_4 ? callback2 : GetCh(callback2, data4, key26);
			UpdateSnapshotCause(key26);
			string index = SuffixCommandIndex;
			string position = 0.ToString();
			ProgressTimeoutManager delivery = new ProgressTimeoutManager(wrappedCallback);
			Coroutine timeout = null;
			Action<ProgressKey1528Manager> finish = (ProgressKey1528Manager result) =>
			{
				if (timeout != null)
				{
					CoroutineRunner.Execute(timeout);
					timeout = null;
				}
				delivery.Execute(result);
			};
			GetAction_2((CommandRequest callback) =>
			{
				List<Dictionary<string, object>> items17 = GetItems(position, index, callback.ResponseData);
				Dictionary<string, object> rollData = ProgressKey1528Manager.GetObject(GetRoll(position, callback.ResponseData))
					?? GetObject_11(index);
				Dictionary<string, object> slotsDict = null;
				if (callback.ResponseData != null && callback.ResponseData.TryGetValue("slots", out object slotsObj))
				{
					slotsDict = slotsObj as Dictionary<string, object>;
				}
				ProgressKey1528Manager result = ProgressKey1528Manager.GetInstance2(index, items17, rollData, slotsDict);
				if (result.IsEnabled)
				{
					UpdateListDictionarystring(result.WeaponTag, giveCause2);
					UpdateListDictionarystring_2(result.WeaponTag);
				}
				finish(result);
			});
			GetAction_2((CommandRequest callback) =>
			{
				finish(ProgressKey1528Manager.GetInstance3(index, ProgressKey1528Manager.GetString(callback.ResponseData)));
			}, CommandRequest.CommandRequestStatus.Fail);
			List<ProgressLoadService> slotList = new List<ProgressLoadService> { progressStrSlotVal };
			AddPurhasedGadget(index, GetPv_2((int)commandId, index, data4, slotList));
			progressStrSlotVal.Execute();
			UpdateDictionarystring_8();
			if (!Defs.IsEnabled3)
			{
				if (!delivery.IsEnabled)
				{
					timeout = CoroutineRunner.GetCoroutine3(30f, () =>
					{
						timeout = null;
						finish(ProgressKey1528Manager.GetInstance3(index, "timeout"));
					});
				}
			}
			else
			{
				finish(ProgressKey1528Manager.GetInstance3(index, "offline"));
			}
		}

		private void UpdateCommandsID_4(CommandsID commandId, Func<Dictionary<string, object>> data4, ProgressLoadService progressStrSlotVal, SnapshotCause key26, GiveItemCause giveCause2, int id98, Action<ProgressKey1528Manager> callback2)
		{
			ProgressHelper4 batch = new ProgressHelper4(id98);
			callback2 = GetCh(callback2, data4(), key26);
			int i = 0;
			UpdateSnapshotCause(key26);
			_isFlag_4 = true;
			try
			{
				for (; i < batch.Value; i++)
				{
					Closure_Helper26 closureHelper262 = default;
					int rollIndex = i;
					Dictionary<string, object> data42 = data4();
					Action<ProgressKey1528Manager> callback22 = (ProgressKey1528Manager result) =>
					{
						ProgressKey1528Manager ValueN23 = closureHelper262.batch.GetVector3(rollIndex, result);
						if (ValueN23 != null)
						{
							closureHelper262.onResult?.Invoke(ValueN23);
						}
					};
					HandleSlots(commandId, data42, progressStrSlotVal, key26, giveCause2, callback22);
				}
			}
			finally
			{
				_isFlag_4 = false;
			}
			UpdateDictionarystring_8();
		}

		private static Action<ProgressKey1528Manager> GetCh(Action<ProgressKey1528Manager> callback2, Dictionary<string, object> data4, SnapshotCause key26)
		{
			string metricId = null;
			if (data4 != null && data4.TryGetValue("i", out object idObj) && idObj != null)
			{
				if (data4.TryGetValue("ch", out object chObj) && chObj != null)
				{
					metricId = $"{idObj}:{chObj}";
				}
				else
				{
					metricId = Convert.ToString(idObj);
				}
			}
			HealthMetricsSpinManager action = HealthMetricsMoneyScreenManager.GetHealthMetricsSpinMan(metricId, (int)key26);
			if (action != null)
			{
				return (ProgressKey1528Manager result) =>
				{
					action.Execute(result.IsEnabled, result.Name);
					callback2?.Invoke(result);
				};
			}
			return callback2;
		}

		internal static string GetChKey(Dictionary<string, object> data4)
		{
			object value = null;
			object value2 = null;
			if (data4 != null && data4.TryGetValue("i", out value))
			{
				object obj = value;
				if (obj != null)
				{
					if (data4.TryGetValue("ch", out value2))
					{
						object rawObj = value2;
						if (rawObj != null)
						{
							return $"{obj}:{rawObj}";
						}
					}
					return Convert.ToString(obj);
				}
			}
			return null;
		}

		private static void UpdateListDictionarystring(List<Dictionary<string, object>> items17, GiveItemCause giveCause2)
		{
			GameData2 gameData22 = default;
			gameData22.Value2 = giveCause2;
			SaltedInt ValueN2 = gameData22.LegacyParameterData.ValueN2;
			GameData ValueN8 = gameData22.LegacyParameterData.ValueN8;
			foreach (Dictionary<string, object> item in items17)
			{
				LegacyParameterData ValueN2 = ProgressKey1528Manager.GetLegacyParameterData(item);
				LegacyParameterData ValueN3 = ValueN2;
				if (ValueN3.IsValid && ValueN3.CommandRequestStatus == OfferItemType.Weapon)
				{
					ResultItemsService ValueN2 = ResultItemsService.Instance;
					ValueN2 = ValueN3;
					if (ValueN2.GetOfferIconsManager2(ValueN2) is Key5531Manager { ItemRecord: var GetInt2 })
					{
						gameData22.LegacyParameterData.ValueN2 = ValueN2;
						gameData22.LegacyParameterData.ValueN8 = ValueN8;
						WeaponManager.Execute(GetInt2, gameData22);
					}
				}
			}
		}

		private static void UpdateListDictionarystring_2(List<Dictionary<string, object>> items17)
		{
			foreach (Dictionary<string, object> item in items17)
			{
				LegacyParameterData ValueN2 = ProgressKey1528Manager.GetLegacyParameterData(item);
				LegacyParameterData ValueN3 = ValueN2;
				if (ValueN3.IsValid && (ValueN3.CommandRequestStatus == OfferItemType.Hat || ValueN3.CommandRequestStatus == OfferItemType.Mask || ValueN3.CommandRequestStatus == OfferItemType.Cape || ValueN3.CommandRequestStatus == OfferItemType.Boots))
				{
					WearSkinsSavedNewWearSkinsManager ValueN2 = WearSkinsSavedNewWearSkinsManager.Instance;
					if (ValueN2 != null)
					{
						ValueN2 = ValueN3;
						ValueN2.Execute(ValueN2);
					}
				}
			}
		}

		private void HandleRoll(Dictionary<string, object> objectVal24)
		{
			object value = null;
			HandleItems(objectVal24);
			if (objectVal24.TryGetValue("roll", out value))
			{
				object obj = value;
				if (obj is Dictionary<string, object>)
				{
					object rawObj = obj;
					if (obj != null)
					{
						foreach (var entry in ((Dictionary<string, object>)rawObj))
						{
							KeyValuePair<string, object> current = entry;
							object value2 = entry.Value;
							KeyValuePair<string, object> keyValuePair = current;
							Dictionary<string, object> GetInstance = default;
							if (value2 == null)
							{
								GetInstance = null;
							}
							else
							{
								long num = 1L;
								if (!(value2 is Dictionary<string, object>))
								{
									num = 0L;
								}
								GetInstance = ((num != 0L) ? ((Dictionary<string, object>)value2) : null);
							}
							Dictionary<string, object> dictionary = ProgressKey1528Manager.GetObject(GetInstance);
							if (dictionary != null)
							{
								_field_2[keyValuePair.Key] = dictionary;
							}
						}
					}
				}
			}
			List<string> list = new List<string>();
			foreach (string key in _field_2.Keys)
			{
				if (!_field_8.ContainsKey(key))
				{
					list.Add(key);
				}
			}
			list.ForEach((string id73) =>
			{
				_field_2.Remove(id73);
			});
		}

		private Dictionary<string, object> GetObject_11(string id73)
		{
			Dictionary<string, object> value = null;
			if (id73 != null && _field_2.TryGetValue(id73, out value))
			{
				return value;
			}
			return null;
		}

		private static Dictionary<string, object> GetRoll(string key21, Dictionary<string, object> objectVal24)
		{
			Dictionary<string, object> result = null;
			object value = null;
			object value2 = null;
			if (objectVal24 != null && objectVal24.TryGetValue("roll", out value))
			{
				object obj = value;
				if (obj is Dictionary<string, object>)
				{
					if (obj != null && ((Dictionary<string, object>)obj).TryGetValue(key21, out value2))
					{
						object rawObj = value2;
						if (rawObj != null)
						{
							bool flag = true;
							if (!(rawObj is Dictionary<string, object>))
							{
								flag = false;
							}
							result = (flag ? ((Dictionary<string, object>)rawObj) : null);
						}
						return result;
					}
				}
			}
			return null;
		}

		private List<Dictionary<string, object>> GetItems(string key21, string key50, Dictionary<string, object> objectVal24)
		{
			object value = null;
			object value2 = null;
			object value3 = null;
			if (objectVal24 == null)
			{
				return GetObject_19(key50);
			}
			if (!objectVal24.TryGetValue("roll", out value2))
			{
				return GetObject_19(key50);
			}
			object obj = value2;
			if (!(obj is Dictionary<string, object>))
			{
				return GetObject_19(key50);
			}
			object rawObj = obj;
			if (obj == null)
			{
				return GetObject_19(key50);
			}
			if (!((Dictionary<string, object>)rawObj).TryGetValue(key21, out value3))
			{
				return GetObject_19(key50);
			}
			object entryObj = value3;
			Dictionary<string, object> dictionary = default;
			if (entryObj == null)
			{
				dictionary = null;
			}
			else
			{
				long num = 1L;
				if (!(entryObj is Dictionary<string, object>))
				{
					num = 0L;
				}
				dictionary = ((num != 0L) ? ((Dictionary<string, object>)entryObj) : null);
			}
			if (dictionary == null)
			{
				return GetObject_19(key50);
			}
			if (!dictionary.TryGetValue("items", out value))
			{
				return GetObject_19(key50);
			}
			object itemObj = value;
			if (!(itemObj is List<object>))
			{
				return GetObject_19(key50);
			}
			object dataObj = itemObj;
			if (itemObj != null)
			{
				List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
				value2 = list;
				foreach (object item in (List<object>)dataObj)
				{
					if (item is Dictionary<string, object>)
					{
						object nodeObj = item;
						if (item != null)
						{
							list.Add((Dictionary<string, object>)nodeObj);
						}
					}
				}
				return list;
			}
			return GetObject_19(key50);
		}

		internal void SendShopSetBuyTime(Dictionary<int, int> intVal5)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (KeyValuePair<int, int> item in intVal5)
			{
				dictionary.Add(item.Key.ToString(), item.Value);
			}
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			dictionary2["b"] = dictionary;
			UpdateCommandsID_6(CommandsID.ShopSetBuyTime, dictionary2, ProgressVersionSlotManager.ProgressShopSlotManager);
		}

		internal void UpdateSkinList(string CommandIndex, GameData2 gameData22 = default)
		{
			Instance.UpdateSnapshotCause(SnapshotCause.AddSkin);
			if (SkinsController.PGCompanystring.ContainsKey(CommandIndex) && SkinsController.IsValid(CommandIndex))
			{
				ProgressSkinsIdSlotManager progressStrSlotVal = ProgressVersionSlotManager.ProgressSkinsIdSlotManager;
				int id146 = SkinsController.PGCompanystring[CommandIndex];
				HandleOi(CommandsID.UpdateSkinList, UpdateAction.Add, progressStrSlotVal, id146, null, gameData22);
			}
			Instance.UpdateDictionarystring_8();
		}

		internal void UpdateSkinList_2(string CommandIndex)
		{
			if (SkinsController.PGCompanystring.ContainsKey(CommandIndex))
			{
				ProgressSkinsIdSlotManager progressStrSlotVal = ProgressVersionSlotManager.ProgressSkinsIdSlotManager;
				int id146 = SkinsController.PGCompanystring[CommandIndex];
				GameData2 gameData22 = default;
				SaltedInt ValueN2 = default;
				gameData22.LegacyParameterData.ValueN2 = ValueN2;
				GameData ValueN8 = default;
				gameData22.LegacyParameterData.ValueN8 = ValueN8;
				HandleOi(CommandsID.UpdateSkinList, UpdateAction.Remove, progressStrSlotVal, id146, null, gameData22);
			}
		}

		internal void UpdateSkinList_3(string key57, string key14)
		{
			if (SkinsController.PGCompanystring.ContainsKey(key57) && SkinsController.PGCompanystring.ContainsKey(key14))
			{
				ProgressSkinsIdSlotManager progressStrSlotVal = ProgressVersionSlotManager.ProgressSkinsIdSlotManager;
				int id146 = SkinsController.PGCompanystring[key57];
				int value = SkinsController.PGCompanystring[key14];
				int? num = value;
				GameData2 gameData22 = default;
				SaltedInt ValueN2 = default;
				gameData22.LegacyParameterData.ValueN2 = ValueN2;
				GameData ValueN8 = default;
				gameData22.LegacyParameterData.ValueN8 = ValueN8;
				HandleOi(CommandsID.UpdateSkinList, UpdateAction.Replace, progressStrSlotVal, id146, null, gameData22);
			}
		}

		internal void UpdateSnapshotCause(SnapshotCause snapshotCause)
		{
			if (Singleton<CoroutineRunner>.Instance != null && _snapshotValidate == null)
			{
				_snapshotValidate = Singleton<CoroutineRunner>.Instance.StartCoroutine(ValidateSnapshots());
			}
			if (_snapshotInitFrame == -1)
			{
				_snapshotInitFrame = Time.frameCount;
			}
			if (!IsR())
			{
				HandlePv_2();
			}
			_countStartedSnapshots++;
			_actualCauses.Add((int)snapshotCause);
		}

		internal uint GetAction(Action OnSuccess = null, CommandRequest.CommandRequestStatus arg5 = CommandRequest.CommandRequestStatus.Success, uint RequestId = 0u)
		{
			uint num = 0u;
			if (OnSuccess != null && _countStartedSnapshots > 0)
			{
				num = GetUint();
				_activeCommandRequests.Add(new CommandRequest
				{
					Status = arg5,
					RequestId = RequestId,
					OnSuccess = OnSuccess,
					CommandIndex = num
				});
			}
			return num;
		}

		internal uint GetAction_2(Action<CommandRequest> OnCompleted, CommandRequest.CommandRequestStatus arg5 = CommandRequest.CommandRequestStatus.Success, uint RequestId = 0u)
		{
			uint num = 0u;
			if (OnCompleted != null && _countStartedSnapshots > 0)
			{
				num = GetUint();
				_activeCommandRequests.Add(new CommandRequest
				{
					Status = arg5,
					RequestId = RequestId,
					OnCompleted = OnCompleted,
					CommandIndex = num
				});
			}
			return num;
		}

		internal void UpdateDictionarystring_8(Dictionary<string, object> objectVal8 = null)
		{
			_countStartedSnapshots--;
			List<int> list = _actualCauses;
			if (list.Count <= 0)
			{
				UnityEngine.Debug.LogError("[Snapshots] Actual types Count == 0 (possible call End without call Start first): \n" + Rilisoft.MiniJson.Json.Serialize(_currentSnapshot));
			}
			else
			{
				list.RemoveAt(list.Count - 1);
			}
			if (objectVal8 != null)
			{
				UpdateT(objectVal8, "a");
			}
			IsR();
			if (_countStartedSnapshots <= 0)
			{
				HandlePv_2();
			}
		}

		internal void UpdateProgress_25(uint index)
		{
			foreach (KeyValuePair<string, List<CommandRequest>> item in _pendingCommandRequestsByIndex)
			{
				item.Value.RemoveAll((CommandRequest x) => x.CommandIndex == index);
			}
			_activeCommandRequests.RemoveAll((CommandRequest x) => x.CommandIndex == index);
		}

		private void UpdateDictionaryobject_3(Dictionary<object, object> parameters3)
		{
			parameters3.Add("u", _actualCauses.ToArray());
			UpdateT(parameters3, "c");
		}

		private void UpdateT<T>(T id146, string utilityKey2)
		{
			bool flag = _currentSnapshot.ContainsKey(utilityKey2);
			Dictionary<string, object> dictionary = _currentSnapshot;
			List<T> value = default;
			Dictionary<string, object> dictionary2 = default;
			if (!flag)
			{
				List<T> list = new List<T>();
				list.Add(id146);
				value = list;
				dictionary2 = dictionary;
			}
			else
			{
				object obj = dictionary[utilityKey2];
				if (!(obj is List<T>))
				{
					UnityEngine.Debug.LogError("[Snapshots] Cant Add to Snapshot");
					return;
				}
				((List<T>)obj).Add(id146);
				dictionary2 = _currentSnapshot;
				value = (List<T>)obj;
			}
			dictionary2[utilityKey2] = value;
		}

		private void HandlePv_2()
		{
			if (_currentSnapshot.Count > 0)
			{
				_countStartedSnapshots = 0;
				string text = SuffixCommandIndex;
				Dictionary<object, object> dictionary = new Dictionary<object, object>();
				object value = 63;
				dictionary.Add(idKey, value);
				dictionary.Add(indexKey, text);
				dictionary.Add("pv", 2);
				Dictionary<string, object> value2 = new Dictionary<string, object>(_currentSnapshot);
				dictionary.Add(parametersKey, value2);
				_pendingCommandRequestsByIndex.Add(text, new List<CommandRequest>(_activeCommandRequests));
				_field_6[text] = _listString.ToList();
				AddPurhasedGadget(text, dictionary);
			}
			UpdateProgress_29();
		}

		private void UpdateProgress_26()
		{
			if (_snapshotInitFrame == -1)
			{
				_snapshotInitFrame = Time.frameCount;
			}
		}

		private void UpdateProgress_27()
		{
			_snapshotInitFrame = -1;
		}

		private bool IsR()
		{
			if (_snapshotInitFrame == Time.frameCount)
			{
				return true;
			}
			if (_snapshotInitFrame != -1)
			{
				string text = $"Frame {Time.frameCount}. Last Snapshot not sent. Possible not called End() in frame when called ";
				string str = Rilisoft.MiniJson.Json.Serialize(_currentSnapshot);
				string message = text + "Start() or exception occured. Snapshot is " + str;
				CoroutineRunner.GetCoroutine4(1, () =>
				{
					InhouseAnalytics.Instance.Execute5(message);
				});
				UpdateProgress_43("r " + string.Join(",", _actualCauses) + " send");
				HandlePv_2();
				return true;
			}
			UnityEngine.Debug.LogError("[Snapshots] Snapshot Frame not inited (possible call End without call Start first): \n" + Rilisoft.MiniJson.Json.Serialize(_currentSnapshot));
			return false;
		}

		private void UpdateSnapshotCause_2(SnapshotCause key26)
		{
			_actualCauses.Add((int)key26);
		}

		private void UpdateProgress_28()
		{
			List<int> list = _actualCauses;
			if (list.Count <= 0)
			{
				UnityEngine.Debug.LogError("[Snapshots] Actual types Count == 0 (possible call End without call Start first): \n" + Rilisoft.MiniJson.Json.Serialize(_currentSnapshot));
			}
			else
			{
				list.RemoveAt(list.Count - 1);
			}
		}

		private void UpdateProgress_29()
		{
			_activeCommandRequests.Clear();
			Dictionary<string, object> dictionary = _currentSnapshot;
			_countStartedSnapshots = 0;
			dictionary.Clear();
			_listString.Clear();
			_actualCauses.Clear();
			_snapshotInitFrame = -1;
		}

		private IEnumerator RunIEnumeratorCoroutine()
		{
			while (true)
			{
				yield return new WaitForEndOfFrame();
				if (_snapshotInitFrame != -1 && !IsR())
				{
					HandlePv_2();
				}
			}
		}

		private uint GetUint()
		{
			_nextRequestId++;
			return _nextRequestId;
		}

		private void HandleExecuteCallbacksException(string id73, CommandRequest.CommandRequestStatus Status, uint RequestId, Dictionary<string, object> objectVal24)
		{
			uint num = RequestId;
			CommandRequest.CommandRequestStatus CommandRequestStatus = Status;
			ProgressUpdater ValueN2 = this;
			long count = 0L;
			if (!_pendingCommandRequestsByIndex.ContainsKey(id73))
			{
				return;
			}
			List<CommandRequest> list = _pendingCommandRequestsByIndex[id73];
			uint index = default;
			CommandRequest.CommandRequestStatus commandRequestStatus2 = default;
			ProgressUpdater ValueN3 = default;
			object[] array2 = default;
			long val = default;
			for (object[] array = list.ToArray(); count < array.Length; count++)
			{
				CommandRequest commandRequest2 = (CommandRequest)array[(int)count];
				if (!list.Contains(commandRequest2))
				{
					continue;
				}
				try
				{
					if ((commandRequest2.OnSuccess != null || commandRequest2.OnCompleted != null) && commandRequest2.Status == CommandRequestStatus && (CommandRequestStatus != CommandRequest.CommandRequestStatus.Fail || num == commandRequest2.RequestId || commandRequest2.RequestId == 0))
					{
						commandRequest2.ResponseData = objectVal24;
						commandRequest2.OnSuccess?.Invoke();
						commandRequest2.OnCompleted?.Invoke(commandRequest2);
					}
				}
				catch (Exception ex)
				{
					Exception ex2 = ex;
					string text = null;
					string str = default;
					if (ex != null)
					{
						str = "ExecuteCallbacks Exception";
						text = ex2.ToString();
					}
					else
					{
						str = "ExecuteCallbacks Exception";
					}
					UnityEngine.Debug.LogError(str + text);
					num = index;
					CommandRequestStatus = commandRequestStatus2;
					ValueN2 = ValueN3;
					array = array2;
					count = val;
				}
			}
			ValueN2._pendingCommandRequestsByIndex.Remove(id73);
		}

		private void UpdateProgress_30()
		{
			_activeCommandRequests.Clear();
			_pendingCommandRequestsByIndex.Clear();
		}

		private void UpdateProgress_31(uint index2)
		{
			UnityEngine.Debug.LogWarning($"[Progress] update_progress refused err={index2}: {_field_3.Id2} of {_field_3.Id} reloads used, soft resync through get_progress and a replay of the queue instead of a reload");
			AsyncTaskMethodBuilder.Execute($"[Progress] soft resync err={index2}");
			if (!_isFlag_5)
			{
				_isFlag_5 = true;
				isLastIndexChecked = false;
				CoroutineRunner.Start(GetSoftResync());
			}
		}

		#endregion

		#region Core Sync, Coroutines & Validation

		private static IEnumerator EmptyCoroutine()
		{
			yield break;
		}

		private IEnumerator ValidateSnapshots()
		{
			while (true)
			{
				yield return new WaitForEndOfFrame();
				if (_snapshotInitFrame != -1 && !IsR())
				{
					HandlePv_2();
				}
			}
		}

		private IEnumerator GetSoftResync()
		{
			float deadline = Time.realtimeSinceStartup + 20f;
			yield return new WaitUntil(() => !CheckBool_4() || Time.realtimeSinceStartup > deadline);
			Task<Dictionary<string, object>> request = SlotsManager.GetObject(AccountCreatedManager.Name);
			deadline = Time.realtimeSinceStartup + 20f;
			yield return new WaitUntil(() => request.IsCompleted || Time.realtimeSinceStartup > deadline);
			_isFlag_5 = false;
			if (request.IsCompleted && !request.IsFaulted && !request.IsCanceled && request.Result != null && request.Result.Count != 0)
			{
				Dictionary<string, object> result = request.Result;
				Dictionary<string, object> objectVal28 = _mapStringObject;
				Func<int, bool> boolVal3 = (int slotId) => CheckBool_5(null, slotId);
				Func<int, bool> boolVal = (int _) => false;
				ProgressVersionSlotManager.Execute(GetIDictionarystring_2(result, objectVal28, boolVal3, boolVal));
				UpdateProgress_43($"soft resync {request.Result.Count} replay={commands.Count}");
				UpdateProgress_24("soft_resync");
			}
			else
			{
				UnityEngine.Debug.LogWarning($"[Progress] soft resync: get_progress returned no slots in {20f} s, local slots kept, queue of {commands.Count} dropped");
				UpdateProgress_20();
				isLastIndexChecked = true;
				InfoWindowController.Execute(EnglishManager.GetString("Key_1528"));
			}
		}

		internal void UpdateProgress_32()
		{
			if (!_isFlag_6 && !Defs.IsEnabled3)
			{
				_isFlag_6 = true;
				CoroutineRunner.Start(RunIEnumeratorCoroutine_2());
			}
		}

		private IEnumerator RunIEnumeratorCoroutine_2()
		{
			Task<Dictionary<string, object>> request = SlotsManager.GetObject(AccountCreatedManager.Name, _listInt);
			float deadline = Time.realtimeSinceStartup + 20f;
			yield return new WaitUntil(() => request.IsCompleted || Time.realtimeSinceStartup > deadline);
			_isFlag_6 = false;
			if (request.IsCompleted && !request.IsFaulted && !request.IsCanceled && request.Result != null && request.Result.Count != 0)
			{
				Dictionary<string, object> result = request.Result;
				Dictionary<string, object> objectVal28 = _mapStringObject;
				Func<int, bool> boolVal3 = (int slotId) => CheckBool_5(null, slotId);
				Func<int, bool> boolVal = (int _) => false;
				ProgressVersionSlotManager.Execute(GetIDictionarystring_2(result, objectVal28, boolVal3, boolVal));
				UpdateProgress_43($"currency resync {request.Result.Count}");
			}
			else
			{
				UnityEngine.Debug.LogWarning($"[Progress] currency resync: get_progress returned no slots in {20f} s, local currencies kept");
			}
		}

		internal void SendSteamDlcShopAddDlcId(string key37)
		{
			ProgressVersionSlotManager.ProgressSteamDlcShopSlotManager.Execute(key37);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = key37;
			UpdateCommandsID_6(CommandsID.SteamDlcShopAddDlcId, dictionary, ProgressVersionSlotManager.ProgressSteamDlcShopSlotManager);
		}

		internal void SendEGSDlcShopAddDlcId(string key37)
		{
			ProgressVersionSlotManager.ProgressEGSDlcShopSlotManager.Execute(key37);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = key37;
			UpdateCommandsID_6(CommandsID.EGSDlcShopAddDlcId, dictionary, ProgressVersionSlotManager.ProgressEGSDlcShopSlotManager);
		}

		internal void SendSubscription20Subscribe(int id73, long timestamp16, long? timestamp11, int? id121 = null, bool flag3 = false)
		{
			int? id1212 = id121;
			bool flag = flag3;
			ProgressSubscription20SlotManager progressSubscription20SlotManager2 = ProgressVersionSlotManager.ProgressSubscription20SlotManager;
			bool value = flag;
			progressSubscription20SlotManager2.Execute(id73, timestamp16, timestamp11, id1212, flag);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id73;
			dictionary["t"] = timestamp16;
			if (timestamp11.HasValue)
			{
				dictionary["s"] = timestamp11.Value;
			}
			if (id1212.HasValue)
			{
				int value2 = id1212.Value;
				flag = (byte)value2 != 0;
				dictionary["w"] = value2;
				short num = Convert.ToInt16(value);
				dictionary["a"] = (int)num;
			}
			UpdateCommandsID_6(CommandsID.Subscription20Subscribe, dictionary, ProgressVersionSlotManager.ProgressSubscription20SlotManager);
		}

		internal void SendSubscription20CollectReward(int id73, long timestamp14)
		{
			ProgressVersionSlotManager.ProgressSubscription20SlotManager.Execute(id73, timestamp14);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id73;
			dictionary["t"] = timestamp14;
			UpdateCommandsID_6(CommandsID.Subscription20CollectReward, dictionary, ProgressVersionSlotManager.ProgressSubscription20SlotManager);
		}

		internal void SendSubscription20CollectLastReward(int id73)
		{
			ProgressVersionSlotManager.ProgressSubscription20SlotManager.Execute3(id73);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id73;
			UpdateCommandsID_6(CommandsID.Subscription20CollectLastReward, dictionary, ProgressVersionSlotManager.ProgressSubscription20SlotManager);
		}

		internal void SendSubscription20RemoveSubscription(int id73)
		{
			ProgressVersionSlotManager.ProgressSubscription20SlotManager.Execute4(id73);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id73;
			UpdateCommandsID_6(CommandsID.Subscription20RemoveSubscription, dictionary, ProgressVersionSlotManager.ProgressSubscription20SlotManager);
		}

		internal void SendSubscription20SetPromotionLastBannerView(int id73, long id5)
		{
			ProgressVersionSlotManager.ProgressSubscription20SlotManager.Execute2(id73, id5);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id73;
			dictionary["t"] = id5;
			UpdateCommandsID_6(CommandsID.Subscription20SetPromotionLastBannerView, dictionary, ProgressVersionSlotManager.ProgressSubscription20SlotManager);
		}

		internal void SendSubscription20StopSubscription(int id73, long id5, Subscription20DeclineType? progressRetreatTyp = null)
		{
			Subscription20DeclineType? ValueN2 = progressRetreatTyp;
			ProgressVersionSlotManager.ProgressSubscription20SlotManager.Execute5(id73, id5, ValueN2);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id73;
			dictionary["t"] = id5;
			if (ValueN2.HasValue)
			{
				dictionary["r"] = (int)ValueN2.Value;
			}
			UpdateCommandsID_6(CommandsID.Subscription20StopSubscription, dictionary, ProgressVersionSlotManager.ProgressSubscription20SlotManager);
		}

		internal void SendSubscription20MarkExpiredShown(int id73)
		{
			ProgressVersionSlotManager.ProgressSubscription20SlotManager.Execute6(id73);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id73;
			UpdateCommandsID_6(CommandsID.Subscription20MarkExpiredShown, dictionary, ProgressVersionSlotManager.ProgressSubscription20SlotManager);
		}

		internal bool Checkout_7(int id41, out long timestamp9)
		{
			timestamp9 = default;
			int num = id41;
			object value = null;
			timestamp9 = 0L;
			Dictionary<string, object> dictionary = GetObject_12();
			if (dictionary != null)
			{
				if (dictionary.TryGetValue(num.ToString(CultureInfo.InvariantCulture), out value))
				{
					return Checkout_8(value, out timestamp9);
				}
			}
			return false;
		}

		internal void UpdateProgress_33(int id41, long timestamp9)
		{
			int id26 = id41;
			Dictionary<string, object> dictionary = GetObject_12();
			Dictionary<string, object> dictionary2 = dictionary;
			if (dictionary == null)
			{
				dictionary2 = new Dictionary<string, object>();
				ProgressVersionSlotManager.ProgressUtDiSlManager.Execute2(UtilityKey.TemplateEventStartFlags, dictionary2);
			}
			string key = id26.ToString(CultureInfo.InvariantCulture);
			if (dictionary2.ContainsKey(key) || dictionary2.Count < 128 || CheckDictionarystring(dictionary2, id26))
			{
				dictionary2[key] = timestamp9;
				_isFlag_7 = true;
			}
		}

		internal void UpdateProgress_34()
		{
			if (_isFlag_7)
			{
				UpdateUtilityDictionaryValue_3();
				_isFlag_7 = false;
			}
		}

		internal List<string> GetListstring_4(long timestamp7, long timestamp6)
		{
			long timestamp9 = 0L;
			List<string> list = new List<string>();
			Dictionary<string, object> dictionary = GetObject_12();
			if (dictionary == null)
			{
				return list;
			}
			using (Dictionary<string, object>.Enumerator enumerator = dictionary.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, object> current = enumerator.Current;
					object value = enumerator.Current.Value;
					KeyValuePair<string, object> keyValuePair = current;
					if (!Checkout_8(value, out timestamp9) || timestamp9 + timestamp6 <= timestamp7)
					{
						list.Add(keyValuePair.Key);
					}
				}
				return list;
			}
		}

		internal void UpdateICollectionstring_3(ICollection<string> iCollection)
		{
			if (iCollection == null || iCollection.Count == 0)
			{
				return;
			}
			Dictionary<string, object> dictionary = GetObject_12();
			if (dictionary == null)
			{
				return;
			}
			long num = 0L;
			foreach (string item in iCollection)
			{
				if (!string.IsNullOrEmpty(item) && dictionary.Remove(item))
				{
					num = 1L;
				}
			}
			if (num != 0L)
			{
				UpdateUtilityDictionaryValue_3();
				_isFlag_7 = false;
			}
		}

		internal bool CheckDictionaryint(Dictionary<int, long> longVal)
		{
			int result = 0;
			long timestamp9 = 0L;
			if (longVal == null)
			{
				return false;
			}
			Dictionary<string, object> dictionary = GetObject_12();
			if (dictionary != null)
			{
				foreach (var entry in dictionary)
				{
					if (int.TryParse(entry.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) && Checkout_8(entry.Value, out timestamp9))
					{
						longVal[result] = timestamp9;
					}
				}
				return longVal.Count > 0;
			}
			return false;
		}

		private static bool CheckDictionarystring(Dictionary<string, object> objectVal26, int id26)
		{
			long now = PixelTime.Id;
			int count = objectVal26.Count;
			int reason = 2;
			long expiredTimestamp = 0L;
			string oldestKey = null;
			long oldestTimestamp = long.MaxValue;
			string dropKey = null;
			foreach (KeyValuePair<string, object> entry in objectVal26)
			{
				if (Checkout_8(entry.Value, out long entryTime))
				{
					if (now <= 0L || entryTime + 2678400L > now)
					{
						if (entryTime < oldestTimestamp)
						{
							oldestTimestamp = entryTime;
							oldestKey = entry.Key;
						}
						continue;
					}
					dropKey = entry.Key;
					expiredTimestamp = entryTime;
					break;
				}
				dropKey = entry.Key;
				reason = 1;
				break;
			}
			if (dropKey != null)
			{
				objectVal26.Remove(dropKey);
				UpdateAnalyticsUnparsableType(dropKey, (AnalyticsUnparsableType)reason, expiredTimestamp, now, id26, count);
				return true;
			}
			if (oldestKey != null)
			{
				UnityEngine.Debug.LogWarning($"template event start flags limit {128} reached, dropping '{oldestKey}'");
				objectVal26.Remove(oldestKey);
				UpdateAnalyticsUnparsableType(oldestKey, (AnalyticsUnparsableType)3, oldestTimestamp, now, id26, count);
				return true;
			}
			return false;
		}

		private static void UpdateAnalyticsUnparsableType(string key43, AnalyticsUnparsableType analyticsUnparsabl, long timestamp9, long timestamp4, int id26, int id30)
		{
			AnalyticsWeaponManager.Execute7(Execute8: (int)((timestamp9 <= 0L || timestamp4 <= 0L) ? 4294967295L : Math.Min(Math.Max(timestamp4 - timestamp9, 0L), 2147483647L)), GetColor: InhouseAnalytics.Instance, key43: key43, analyticsUnparsabl: analyticsUnparsabl, id26: id26, id30: id30);
		}

		private static bool Checkout_8(object key47, out long timestamp9)
		{
			timestamp9 = 0L;
			if (key47 == null)
			{
				return false;
			}
			if (key47 is long longVal)
			{
				timestamp9 = longVal;
				return true;
			}
			string str = key47.ToString();
			if (string.IsNullOrEmpty(str))
			{
				return false;
			}
			if (long.TryParse(str, NumberStyles.Integer, CultureInfo.InvariantCulture, out timestamp9))
			{
				return true;
			}
			if (double.TryParse(str, NumberStyles.Float, CultureInfo.InvariantCulture, out double doubleVal))
			{
				timestamp9 = (long)doubleVal;
				return true;
			}
			return false;
		}

		private void UpdateUtilityDictionaryValue_3()
		{
			Dictionary<string, object> dictionary = GetObject_12();
			if (dictionary != null)
			{
				Dictionary<string, object> value = new Dictionary<string, object>(dictionary);
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				string key = 1.ToString();
				Dictionary<int, object> dictionary3 = new Dictionary<int, object>();
				dictionary3.Add(292, value);
				dictionary2.Add(key, dictionary3);
				UpdateCommandsID_6(CommandsID.UpdateUtilityDictionaryValue, dictionary2, ProgressVersionSlotManager.ProgressUtDiSlManager);
			}
		}

		private Dictionary<string, object> GetObject_12()
		{
			object obj = ProgressVersionSlotManager.ProgressUtDiSlManager.GetInt(UtilityKey.TemplateEventStartFlags);
			Dictionary<string, object> result = null;
			if (obj != null)
			{
				bool flag = true;
				if (!(obj is Dictionary<string, object>))
				{
					flag = false;
				}
				result = (flag ? ((Dictionary<string, object>)obj) : null);
			}
			return result;
		}

		private Dictionary<string, object> GetObject_13()
		{
			Dictionary<string, object> dictionary = GetObject_12();
			if (dictionary == null)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				ProgressVersionSlotManager.ProgressUtDiSlManager.Execute2(UtilityKey.TemplateEventStartFlags, dictionary2);
				dictionary = dictionary2;
			}
			return dictionary;
		}

		internal void SendTemplateEventStart(int id41)
		{
			ProgressVersionSlotManager.TemplateEventsSlotManager.Execute(id41);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["sv"] = ProvidersHelper.GetInt();
			GetAction_2((CommandRequest callback) =>
			{
				HandleSlots_2(id41, callback.ResponseData);
			});
			List<ProgressLoadService> list = new List<ProgressLoadService>();
			list.Add(ProgressVersionSlotManager.TemplateEventsSlotManager);
			GetCommandsID(CommandsID.TemplateEventStart, dictionary, list);
		}

		private static void HandleSlots_2(int id41, Dictionary<string, object> objectVal24)
		{
			object value = null;
			int num = 0;
			if (objectVal24 != null && objectVal24.TryGetValue("slots", out value))
			{
				object obj = value;
				if (obj is Dictionary<string, object>)
				{
					object rawObj = obj;
					if (obj != null)
					{
						string key = 91.ToString();
						if (((Dictionary<string, object>)rawObj).ContainsKey(key))
						{
							return;
						}
					}
				}
			}
			Dictionary<int, Dictionary<string, object>> dictionary = ProgressStaleDrawManager.GetObject(objectVal24);
			WbuManager ValueN22 = ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41);
			if (dictionary.Count == 0 || ValueN22 == null)
			{
				return;
			}
			foreach (var entry in dictionary)
			{
				ValueN22.Execute2(entry.Key, entry.Value);
			}
			ProgressVersionSlotManager.TemplateEventsSlotManager.Execute();
		}

		internal void SendTemplateEventStop(int id41)
		{
			ProgressVersionSlotManager.TemplateEventsSlotManager.Execute2(id41);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			UpdateCommandsID_6(CommandsID.TemplateEventStop, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal string ProcessTemplateEventPurchaseCell(int id41, int id2, int id55, LegacyParameterData legacyParameterDat4)
		{
			WbuManager ValueN22 = ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41);
			if (ValueN22 != null)
			{
				LegacyParameterData legacyParameterDat5 = legacyParameterDat4;
				SaltedInt ValueItem2 = legacyParameterDat4.ValueItem2;
				legacyParameterDat5.ValueItem = legacyParameterDat4.ValueItem;
				legacyParameterDat5.ValueItem2 = ValueItem2;
				ValueN22.Execute(id2, id55, legacyParameterDat5);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["p"] = id2;
			dictionary["c"] = id55;
			List<ProgressLoadService> list = new List<ProgressLoadService>();
			list.Add(ProgressVersionSlotManager.TemplateEventsSlotManager);
			return GetCommandsID(CommandsID.TemplateEventPurchaseCell, dictionary, list);
		}

		internal void SendTemplateEventSaveShownBanner(int id41, StartInfoStageEnum confrontationEvent)
		{
			WbuManager ValueN22 = ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41);
			if (ValueN22 != null)
			{
				ValueN22.Execute7(confrontationEvent);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = id41;
				dictionary["b"] = (int)confrontationEvent;
				UpdateCommandsID_6(CommandsID.TemplateEventSaveShownBanner, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
			}
		}

		internal void SendTemplateEventSaveShownExp(int id41, int id88)
		{
			WbuManager ValueN22 = ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41);
			if (ValueN22 != null)
			{
				ValueN22.Id = id88;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["e"] = id88;
			UpdateCommandsID_6(CommandsID.TemplateEventSaveShownExp, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal void SendTemplateEventSaveNumDay(int id41, int id80)
		{
			WbuManager ValueN22 = ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41);
			if (ValueN22 != null)
			{
				ValueN22.Id2 = id80;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["d"] = id80;
			UpdateCommandsID_6(CommandsID.TemplateEventSaveNumDay, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal void SendTemplateEventSaveRewardedCount(int id41, int id85)
		{
			WbuManager ValueN22 = ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41);
			if (ValueN22 != null)
			{
				ValueN22.Id3 = id85;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["r"] = id85;
			UpdateCommandsID_6(CommandsID.TemplateEventSaveRewardedCount, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal bool IsSlots(Dictionary<string, object> objectVal24, int id83)
		{
			Dictionary<string, object> dictionary = _mapStringObject;
			int num = id83;
			object value = null;
			string key = num.ToString();
			if (objectVal24 != null && ((IDictionary<string, object>)objectVal24).TryGetValue("slots", out value))
			{
				object obj = value;
				if (obj is Dictionary<string, object>)
				{
					if (obj != null && ((Dictionary<string, object>)obj).ContainsKey(key))
					{
						return !(((IDictionary<string, object>)dictionary).ContainsKey(key) );
					}
				}
			}
			return false;
		}

		internal static bool IsSlots(IDictionary<string, object> objectVal24, IDictionary<string, object> objectVal28, int id83)
		{
			int num = id83;
			object value = null;
			string key = num.ToString();
			if (objectVal24 != null && objectVal24.TryGetValue("slots", out value))
			{
				object obj = value;
				if (obj is Dictionary<string, object>)
				{
					if (obj != null && ((Dictionary<string, object>)obj).ContainsKey(key))
					{
						return !(objectVal28.ContainsKey(key) );
					}
				}
			}
			return false;
		}

		internal void SendTemplateEventSaveBuyCount(int id41, int id2, int id55, int id139)
		{
			ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41)?.Execute3(id2, id55, id139);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["p"] = id2;
			dictionary["c"] = id55;
			dictionary["b"] = id139;
			UpdateCommandsID_6(CommandsID.TemplateEventSaveBuyCount, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal void SendTemplateEventAddCellFlag(int id41, int id2, int id55, UnlockEnum noneEnum)
		{
			ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41)?.Execute5(id2, id55, noneEnum);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["p"] = id2;
			dictionary["c"] = id55;
			dictionary["f"] = (int)noneEnum;
			UpdateCommandsID_6(CommandsID.TemplateEventAddCellFlag, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal void SendTemplateEventSaveSpinData(int id41, int id2, long id67, int id98)
		{
			ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41)?.Execute7(id2, id67, id98);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["p"] = id2;
			dictionary["t"] = id67;
			dictionary["c"] = id98;
			UpdateCommandsID_6(CommandsID.TemplateEventSaveSpinData, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal void SendTemplateEventSaveSelectedTask(int id41, int id109, int id56)
		{
			ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41)?.Execute8(id109, id56);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["a"] = id109;
			dictionary["t"] = id56;
			UpdateCommandsID_6(CommandsID.TemplateEventSaveSelectedTask, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal void SendTemplateEventSaveCompletedTask(int id41, int id109, int id56)
		{
			ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41)?.Execute10(id109, id56);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["a"] = id109;
			dictionary["t"] = id56;
			UpdateCommandsID_6(CommandsID.TemplateEventSaveCompletedTask, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal void SendTemplateEventRemoveCompletedTasks(int id41, int id109, List<int> items3)
		{
			ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41)?.Execute11(id109, items3);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["a"] = id109;
			dictionary["t"] = items3;
			UpdateCommandsID_6(CommandsID.TemplateEventRemoveCompletedTasks, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal void SendTemplateEventAddEventFlag(int id41, ObtainedMainRewardsEnum noneEnum)
		{
			ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41)?.Execute4(noneEnum);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["f"] = (int)noneEnum;
			UpdateCommandsID_6(CommandsID.TemplateEventAddEventFlag, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal void SendTemplateEventSaveSkippedTasks(int id41, int id109, List<int> items3)
		{
			WbuManager ValueN22 = ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41);
			if (ValueN22 != null)
			{
				ValueN22.Execute9(id109, items3);
				ValueN22.Execute12(id109, items3);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["a"] = id109;
			dictionary["t"] = items3;
			UpdateCommandsID_6(CommandsID.TemplateEventSaveSkippedTasks, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal void SendTemplateEventRemoveSkippedTasks(int id41, int id109, List<int> items3)
		{
			ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41)?.Execute13(id109, items3);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["a"] = id109;
			dictionary["t"] = items3;
			UpdateCommandsID_6(CommandsID.TemplateEventRemoveSkippedTasks, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal void SendTemplateEventIncrementSkipTasksCount(int id41)
		{
			ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41)?.Execute14();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			UpdateCommandsID_6(CommandsID.TemplateEventIncrementSkipTasksCount, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal void SendTemplateEventAddProgressFlag(int id41, int id2, NoneEnum2 noneEnum)
		{
			ProgressVersionSlotManager.TemplateEventsSlotManager.GetGameHelper14(id41)?.Execute6(id2, noneEnum);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["p"] = id2;
			dictionary["f"] = (int)noneEnum;
			UpdateCommandsID_6(CommandsID.TemplateEventAddProgressFlag, dictionary, ProgressVersionSlotManager.TemplateEventsSlotManager);
		}

		internal string ProcessTemplateEventWheelSpinState(int id41, int id2, int id45, int id14, int id90)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["p"] = id2;
			dictionary["k"] = id45;
			dictionary["n"] = id14;
			dictionary["b"] = id90;
			List<ProgressLoadService> list = new List<ProgressLoadService>();
			list.Add(ProgressVersionSlotManager.TemplateEventsSlotManager);
			return GetCommandsID(CommandsID.TemplateEventWheelSpinState, dictionary, list);
		}

		internal static Dictionary<string, object> GetObject_14(int id41, int id2, int id45, int id14, int id90)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["p"] = id2;
			dictionary["k"] = id45;
			dictionary["n"] = id14;
			dictionary["b"] = id90;
			return dictionary;
		}

		internal string ProcessTemplateEventWheelRefresh(int id41, long timestamp15, int id133, int id61)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["t"] = timestamp15;
			dictionary["c"] = id133;
			dictionary["n"] = id61;
			List<ProgressLoadService> list = new List<ProgressLoadService>();
			list.Add(ProgressVersionSlotManager.TemplateEventsSlotManager);
			return GetCommandsID(CommandsID.TemplateEventWheelRefresh, dictionary, list);
		}

		internal static Dictionary<string, object> GetObject_15(int id41, long timestamp15, int id133, int id61)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["t"] = timestamp15;
			dictionary["c"] = id133;
			dictionary["n"] = id61;
			return dictionary;
		}

		internal string GetCommandsID_3(CommandsID commandId, Dictionary<string, object> data4)
		{
			List<ProgressLoadService> list = new List<ProgressLoadService>();
			list.Add(ProgressVersionSlotManager.TemplateEventsSlotManager);
			return GetCommandsID(commandId, data4, list);
		}

		internal static Dictionary<string, object> GetTid(int id41, int id2, string key4)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["p"] = id2;
			dictionary["tid"] = key4;
			return dictionary;
		}

		internal static Dictionary<string, object> GetObject_16(int id41)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			return dictionary;
		}

		internal void SendTemplateEventBingoDraw(int id41, int id2, int id70, Action<ProgressStaleDrawManager> callback3)
		{
			Dictionary<string, object> dictionary = GetObject_17(id41, id2);
			dictionary["k"] = id70;
			HandleTimeout(CommandsID.TemplateEventBingoDraw, dictionary, callback3);
		}

		internal void SendTemplateEventBingoPick(int id41, int id2, int id136, Action<ProgressStaleDrawManager> callback3)
		{
			Dictionary<string, object> dictionary = GetObject_17(id41, id2);
			dictionary["n"] = id136;
			HandleTimeout(CommandsID.TemplateEventBingoPick, dictionary, callback3);
		}

		internal void SendTemplateEventBingoClaimSquare(int id41, int id2, Action<ProgressStaleDrawManager> callback3)
		{
			HandleTimeout(CommandsID.TemplateEventBingoClaimSquare, GetObject_17(id41, id2), callback3);
		}

		internal void SendTemplateEventBingoClaimMain(int id41, int id2, Action<ProgressStaleDrawManager> callback3)
		{
			HandleTimeout(CommandsID.TemplateEventBingoClaimMain, GetObject_17(id41, id2), callback3);
		}

		private static Dictionary<string, object> GetObject_17(int id41, int id2)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id41;
			dictionary["p"] = id2;
			return dictionary;
		}

		private void HandleTimeout(CommandsID commandId, Dictionary<string, object> data4, Action<ProgressStaleDrawManager> callback3)
		{
			int num = 0;
			if (!Defs.IsEnabled3)
			{
				UpdateSnapshotCause(SnapshotCause.TemplateEventPurchaseCell);
				string position = num.ToString();
				string index = null;
				ProgressTimeoutManager2 delivery = new ProgressTimeoutManager2(callback3);
				Coroutine timeout = null;
				Action<ProgressStaleDrawManager> finish = (ProgressStaleDrawManager answer) =>
				{
					if (timeout != null)
					{
						CoroutineRunner.Execute(timeout);
						timeout = null;
					}
					delivery.Execute(answer);
				};
				GetAction_2((CommandRequest callback) =>
				{
					List<Dictionary<string, object>> list2 = GetObject_19(index);
					UpdateListDictionarystring(list2, GiveItemCause.TemplateEventPurchaseCell);
					Dictionary<string, object> ResponseData = callback.ResponseData;
					finish(ProgressStaleDrawManager.GetInstance2(ResponseData, GetRoll_2(position, ResponseData), list2));
				});
				GetAction_2((CommandRequest callback) =>
				{
					finish(ProgressStaleDrawManager.GetInstance3(ProgressKey1528Manager.GetString(callback.ResponseData), callback.ResponseData));
				}, CommandRequest.CommandRequestStatus.Fail);
				List<ProgressLoadService> list = new List<ProgressLoadService>();
				list.Add(ProgressVersionSlotManager.TemplateEventsSlotManager);
				index = GetCommandsID(commandId, data4, list);
				UpdateDictionarystring_8();
				if (!delivery.IsEnabled)
				{
					timeout = CoroutineRunner.GetCoroutine3(30f, () =>
					{
						timeout = null;
						finish(ProgressStaleDrawManager.GetInstance3("timeout"));
					});
				}
			}
			else
			{
				callback3?.Invoke(ProgressStaleDrawManager.GetInstance3("offline"));
			}
		}

		private static Dictionary<string, object> GetRoll_2(string key21, Dictionary<string, object> objectVal24)
		{
			object value = null;
			object value2 = null;
			if (objectVal24 != null && objectVal24.TryGetValue("roll", out value))
			{
				object obj = value;
				if (obj is Dictionary<string, object>)
				{
					if (obj != null && ((Dictionary<string, object>)obj).TryGetValue(key21, out value2))
					{
						object rawObj = value2;
						if (rawObj is Dictionary<string, object>)
						{
							return (Dictionary<string, object>)rawObj;
						}
					}
				}
			}
			return null;
		}

		internal bool TryTemporaryWeaponGrant(int id132, int Status, int id39, ProgressOfferType commandSourceTag, long timestamp3, long timestamp8, bool flag4 = false)
		{
			if (id132 != ClanLootboxPointBuffManager.Id)
			{
				if (timestamp8 > 0L)
				{
					if (ProgressTemporaryWeaponsSlotManager.IsValid(Status))
					{
						if (Status == 1 && id39 <= 0)
						{
							object[] array = new object[Status];
							array[0] = id132;
							UnityEngine.Debug.LogErrorFormat("TemporaryWeaponGrant weapon {0}: offer grant without temporary weapon id, the server fails 505 t=1 without id", array);
							return false;
						}
						if (ProgressVersionSlotManager.ProgressTemporaryWeaponsSlotManager.IsValid3(id132, Status, id39, commandSourceTag, timestamp3, timestamp8))
						{
							Dictionary<string, object> dictionary = new Dictionary<string, object>();
							dictionary.Add(KEY_I_3, id132);
							dictionary.Add(KEY_T_5, Status);
							object value3 = (int)commandSourceTag;
							dictionary.Add(KEY_S_5, value3);
							if (Status == 1)
							{
								dictionary.Add(KEY_Id_2, id39);
							}
							string key13 = commandSourceTag.ToString();
							GameData2 gameData2 = default;
							SaltedInt ValueN2 = default;
							gameData2.LegacyParameterData.ValueN2 = ValueN2;
							GameData ValueN8 = default;
							gameData2.LegacyParameterData.ValueN8 = ValueN8;
							dictionary["src"] = GetOther_2(gameData2, key13);
							if (flag4 && Status == 3)
							{
								object value5 = 1;
								dictionary.Add(KEY_Bind, value5);
							}
							UpdateCommandsID_6(CommandsID.TemporaryWeaponGrant, dictionary, ProgressVersionSlotManager.ProgressTemporaryWeaponsSlotManager);
							return true;
						}
						UnityEngine.Debug.LogWarningFormat("TemporaryWeaponGrant weapon {0} t={1}: bought out or already active, the server soft-refuses this 505", id132, Status);
						return false;
					}
					UnityEngine.Debug.LogErrorFormat("TemporaryWeaponGrant unknown type {0} for weapon {1}", Status, id132);
					return false;
				}
				UnityEngine.Debug.LogError("invalid server time in TemporaryWeaponGrant");
				return false;
			}
			UnityEngine.Debug.LogErrorFormat("TemporaryWeaponGrant ERROR_INDEX {0}", id132);
			return false;
		}

		internal bool TryTemporaryWeaponGrant_2(int id132, ProgressOfferType commandSourceTag)
		{
			if (id132 != ClanLootboxPointBuffManager.Id)
			{
				if (_countStartedSnapshots > 0)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add(KEY_I_3, id132);
					object value2 = 3;
					dictionary.Add(KEY_T_5, value2);
					object value3 = (int)commandSourceTag;
					dictionary.Add(KEY_S_5, value3);
					string key13 = commandSourceTag.ToString();
					GameData2 gameData2 = default;
					SaltedInt ValueN2 = default;
					gameData2.LegacyParameterData.ValueN2 = ValueN2;
					GameData ValueN8 = default;
					gameData2.LegacyParameterData.ValueN8 = ValueN8;
					dictionary["src"] = GetOther_2(gameData2, key13);
					UpdateCommandsID_6(CommandsID.TemporaryWeaponGrant, dictionary, ProgressVersionSlotManager.ProgressTemporaryWeaponsSlotManager);
					return true;
				}
				UnityEngine.Debug.LogErrorFormat("TemporaryWeaponAlternativeReward weapon {0}: 505 must ride a snapshot", id132);
				return false;
			}
			UnityEngine.Debug.LogErrorFormat("TemporaryWeaponAlternativeReward ERROR_INDEX {0}", id132);
			return false;
		}

		internal bool TryTemporaryWeaponRemove(int id132, long timestamp8)
		{
			if (id132 != ClanLootboxPointBuffManager.Id)
			{
				if (timestamp8 <= 0L)
				{
					UnityEngine.Debug.LogError("invalid server time in TemporaryWeaponRemove");
					return false;
				}
				if (ProgressVersionSlotManager.ProgressTemporaryWeaponsSlotManager.IsValid5(id132, timestamp8))
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add(KEY_I_3, id132);
					UpdateCommandsID_6(CommandsID.TemporaryWeaponRemove, dictionary, ProgressVersionSlotManager.ProgressTemporaryWeaponsSlotManager);
					return true;
				}
			}
			else
			{
				UnityEngine.Debug.LogErrorFormat("TemporaryWeaponRemove ERROR_INDEX {0}", id132);
			}
			return false;
		}

		internal bool IsInvalidServerTimeInTemporaryWeap(int id132, long timestamp8)
		{
			if (id132 != ClanLootboxPointBuffManager.Id)
			{
				if (timestamp8 > 0L)
				{
					return ProgressVersionSlotManager.ProgressTemporaryWeaponsSlotManager.IsValid5(id132, timestamp8);
				}
				UnityEngine.Debug.LogError("invalid server time in TemporaryWeaponRemove");
				return false;
			}
			UnityEngine.Debug.LogErrorFormat("TemporaryWeaponRemove ERROR_INDEX {0}", id132);
			return false;
		}

		internal void SendTemporaryWeaponRemove(int id132)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add(KEY_I_3, id132);
			UpdateCommandsID_6(CommandsID.TemporaryWeaponRemove, dictionary, ProgressVersionSlotManager.ProgressTemporaryWeaponsSlotManager);
		}

		internal bool TryTemporaryWeaponRenew(int id132, long timestamp8)
		{
			DataObjectsRealManager.DataObjectsRealManagNested arg7 = null;
			int Status = 0;
			string format = default;
			object[] args = default;
			if (id132 != ClanLootboxPointBuffManager.Id)
			{
				if (timestamp8 <= 0L)
				{
					UnityEngine.Debug.LogError("invalid server time in TemporaryWeaponRenew");
					return false;
				}
				if (_countStartedSnapshots > 0)
				{
					if (Checkout_9(id132, out arg7, out Status))
					{
						DataObjectsRealManager.DataObjectsRealManagNested DataObjectsRealManagNested = arg7;
						if (DataObjectsRealManagNested.Renewable)
						{
							long timestamp3 = DataObjectsRealManagNested.DurationHours * 3600000L + timestamp8;
							ProgressTemporaryWeaponsSlotManager ValueN2 = ProgressVersionSlotManager.ProgressTemporaryWeaponsSlotManager;
							DataObjectsRealManager.DataObjectsRealManagNested ValueN2 = DataObjectsRealManagNested;
							if (ValueN2.IsValid4(id132, ValueN2.Id, ValueN2.RenewLimit, timestamp3))
							{
								Dictionary<string, object> dictionary = new Dictionary<string, object>();
								Status = id132;
								dictionary.Add(KEY_I_3, id132);
								UpdateCommandsID_6(CommandsID.TemporaryWeaponRenew, dictionary, ProgressVersionSlotManager.ProgressTemporaryWeaponsSlotManager);
								return true;
							}
							object[] array = new object[2];
							Status = id132;
							array[0] = id132;
							array[1] = DataObjectsRealManagNested.RenewLimit;
							UnityEngine.Debug.LogWarningFormat("TemporaryWeaponRenew weapon {0}: not an active offer or subscription record or renew limit {1} reached", array);
							return false;
						}
					}
					object[] array2 = new object[1];
					Status = id132;
					array2[0] = id132;
					format = "TemporaryWeaponRenew weapon {0}: no renewable TemporaryWeapons config row for its record";
					args = array2;
				}
				else
				{
					object[] array3 = new object[1];
					Status = id132;
					array3[0] = id132;
					format = "TemporaryWeaponRenew weapon {0}: 508 must ride the purchase snapshot, the server soft-refuses it outside one";
					args = array3;
				}
			}
			else
			{
				object[] array4 = new object[1];
				Status = id132;
				array4[0] = id132;
				format = "TemporaryWeaponRenew ERROR_INDEX {0}";
				args = array4;
			}
			UnityEngine.Debug.LogErrorFormat(format, args);
			return false;
		}

		internal bool TryTemporaryWeaponBuyout(int id132)
		{
			DataObjectsRealManager.DataObjectsRealManagNested arg7 = null;
			int Status = 0;
			if (id132 != ClanLootboxPointBuffManager.Id)
			{
				if (_countStartedSnapshots > 0)
				{
					if (Checkout_9(id132, out arg7, out Status) && (arg7.Renewable || Status == 3))
					{
						if (ProgressVersionSlotManager.ProgressTemporaryWeaponsSlotManager.IsValid6(id132))
						{
							Dictionary<string, object> dictionary = new Dictionary<string, object>();
							Status = id132;
							dictionary.Add(KEY_I_3, id132);
							UpdateCommandsID_6(CommandsID.TemporaryWeaponBuyout, dictionary, ProgressVersionSlotManager.ProgressTemporaryWeaponsSlotManager);
							return true;
						}
						object[] array = new object[1];
						Status = id132;
						array[0] = id132;
						UnityEngine.Debug.LogWarningFormat("TemporaryWeaponBuyout weapon {0}: not an active offer or subscription record", array);
						return false;
					}
					object[] array2 = new object[1];
					Status = id132;
					array2[0] = id132;
					UnityEngine.Debug.LogErrorFormat("TemporaryWeaponBuyout weapon {0}: no renewable TemporaryWeapons config row for its offer record and no Subscription20 container for its subscription record", array2);
					return false;
				}
				object[] array3 = new object[1];
				Status = id132;
				array3[0] = id132;
				UnityEngine.Debug.LogErrorFormat("TemporaryWeaponBuyout weapon {0}: 507 must ride the purchase snapshot, the server soft-refuses it outside one", array3);
				return false;
			}
			object[] array4 = new object[1];
			Status = id132;
			array4[0] = id132;
			UnityEngine.Debug.LogErrorFormat("TemporaryWeaponBuyout ERROR_INDEX {0}", array4);
			return false;
		}

		private static bool Checkout_9(int id132, out DataObjectsRealManager.DataObjectsRealManagNested arg7, out int Status)
		{
			arg7 = default;
			Status = default;
			ProgressTemporaryWeaponsSlotManager.ProgressTemporaryWeaNested id57 = null;
			arg7 = null;
			Status = 0;
			if (ProgressVersionSlotManager.ProgressTemporaryWeaponsSlotManager.IsValid2(id132, out id57))
			{
				ProgressTemporaryWeaponsSlotManager.ProgressTemporaryWeaNested ProgressTemporaryWeaNested = id57;
				Status = ProgressTemporaryWeaNested.CommandRequestStatus;
				if (ProgressTemporaryWeaNested.CommandRequestStatus == 3)
				{
					arg7 = ServerWindowManager.Call(id132);
					return arg7 != null;
				}
				DataObjectsRealManager ValueN2 = PGCompany.MService<DataObjectsRealManager>.GetConfig(ConfigId.TemporaryWeapons);
				if (DataObjectsRealManager.IsValid(ValueN2) && ValueN2.IsValid2(ProgressTemporaryWeaNested.Id, out arg7))
				{
					return arg7.WeaponIndex == id132;
				}
			}
			return false;
		}

		internal void UpdateTrophyRoadLevel(int id95)
		{
			if (ProgressVersionSlotManager.ProgressTrophyRoadSlotManager.UpdateLevel(id95))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(ProgressHelper3.L, id95);
				UpdateCommandsID_6(CommandsID.UpdateTrophyRoadLevel, dictionary, ProgressVersionSlotManager.ProgressTrophyRoadSlotManager);
			}
		}

		internal void SendTrophyRoadGiveReward(int id95)
		{
			if (ProgressVersionSlotManager.ProgressTrophyRoadSlotManager.IsValid(id95))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(ProgressHelper3.L, id95);
				UpdateCommandsID_6(CommandsID.TrophyRoadGiveReward, dictionary, ProgressVersionSlotManager.ProgressTrophyRoadSlotManager);
			}
		}

		internal void SendTrophyRoadStartSeason(long id5, int id29)
		{
			ProgressVersionSlotManager.ProgressTrophyRoadSlotManager.Execute(id5, id29);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add(ProgressHelper3.T, id5);
			dictionary.Add(ProgressHelper3.Cs, id29);
			UpdateCommandsID_6(CommandsID.TrophyRoadStartSeason, dictionary, ProgressVersionSlotManager.ProgressTrophyRoadSlotManager);
		}

		internal void SendTrophyRoadEndSeason(long id5)
		{
			ProgressVersionSlotManager.ProgressTrophyRoadSlotManager.Execute2(id5);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add(ProgressHelper3.T, id5);
			UpdateCommandsID_6(CommandsID.TrophyRoadEndSeason, dictionary, ProgressVersionSlotManager.ProgressTrophyRoadSlotManager);
		}

		internal void SendTrophyRoadMarkEndSeason()
		{
			if (!ProgressVersionSlotManager.ProgressTrophyRoadSlotManager.IsEnabled)
			{
				ProgressVersionSlotManager.ProgressTrophyRoadSlotManager.Execute3();
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				object value = 1;
				dictionary.Add(ProgressHelper3.Ms, value);
				UpdateCommandsID_6(CommandsID.TrophyRoadMarkEndSeason, dictionary, ProgressVersionSlotManager.ProgressTrophyRoadSlotManager);
			}
		}

		internal void SendTutorialComplete(RanchoTutorialEnum ranchoTutorialEnum, string key26 = "")
		{
			if (!ProgressVersionSlotManager.ProgressTutorialSlotManager.IsValid(ranchoTutorialEnum))
			{
				ProgressVersionSlotManager.ProgressTutorialSlotManager.Execute(ranchoTutorialEnum);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["t"] = (int)ranchoTutorialEnum;
				if (!string.IsNullOrEmpty(key26))
				{
					dictionary.Add("c", key26);
				}
				UpdateCommandsID_6(CommandsID.TutorialComplete, dictionary, ProgressVersionSlotManager.ProgressTutorialSlotManager);
			}
		}

		internal void UpdateProgress_35()
		{
			object obj = ProgressVersionSlotManager.ProgressUtDiSlManager.GetInt(UtilityKey.FirstTutorial);
			if (obj == null || Convert.ToInt32(obj) <= 0)
			{
				return;
			}
			StartTriggerTypeService.Instance.Execute();
			string text = ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.GetString(PlayerEquipmentType.Weapons, Defs.Name3);
			string[] array = text.Split(new char[1] { '#' }, StringSplitOptions.None);
			int num = 0;
			int count = 0;
			while (num < array.Length)
			{
				if (!array[count].IsValid2())
				{
					num++;
					count++;
					continue;
				}
				array[3] = WeaponManager.Name2;
				array[5] = WeaponManager.Name;
				string utilityKey2 = Defs.Name3;
				string str = string.Join("#", array);
				if (!ProgressVersionSlotManager.ProgressPlayerEquipmentSlotManager.GetString(PlayerEquipmentType.Weapons, utilityKey2).Equals(str))
				{
					UpdatePlayerEquipment(PlayerEquipmentType.Weapons, utilityKey2, str);
				}
				break;
			}
		}

		internal void SendUniversalPromotionSetSeasonId(int id143)
		{
			ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.Execute(id143);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["s"] = id143;
			UpdateCommandsID_6(CommandsID.UniversalPromotionSetSeasonId, dictionary, ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager);
		}

		internal void SendUniversalPromotionStartPromotion_2(int id108, int id111, int id63, int timestamp2, int id106)
		{
			ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.Execute3(id108, id111, id63, timestamp2, id106);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id108;
			dictionary["s"] = id63;
			dictionary["c"] = id106;
			if (id111 > 0)
			{
				dictionary["p"] = id111;
			}
			if (timestamp2 > 0)
			{
				dictionary["e"] = timestamp2;
			}
			UpdateCommandsID_6(CommandsID.UniversalPromotionStartPromotion, dictionary, ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager);
		}

		internal void SendUniversalPromotionGenerate(int id108, List<LegacyParameterData> id84, List<LegacyParameterData> items16)
		{
			if (id84 == null && items16 == null)
			{
				return;
			}
			ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.Execute4(id108, id84, items16);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id108;
			if (id84 != null)
			{
				Dictionary<int, int> priceData = new Dictionary<int, int>();
				id84.ForEach((LegacyParameterData it) =>
				{
					Dictionary<int, int> dictionary2 = priceData;
					int key = it.ValueItem;
					SaltedInt ValueItem2 = it.ValueItem2;
					LegacyParameterData legacyParameterDat5 = it;
					legacyParameterDat5.ValueItem = it.ValueItem;
					legacyParameterDat5.ValueItem2 = ValueItem2;
					dictionary2[key] = legacyParameterDat5.GetInt();
				});
				dictionary["p"] = priceData;
			}
			if (items16 != null)
			{
				Dictionary<int, int> rewardsData = new Dictionary<int, int>();
				items16.ForEach((LegacyParameterData it) =>
				{
					Dictionary<int, int> dictionary2 = rewardsData;
					int key = it.ValueItem;
					SaltedInt ValueItem2 = it.ValueItem2;
					LegacyParameterData legacyParameterDat5 = it;
					legacyParameterDat5.ValueItem = it.ValueItem;
					legacyParameterDat5.ValueItem2 = ValueItem2;
					dictionary2[key] = legacyParameterDat5.GetInt();
				});
				dictionary["r"] = rewardsData;
			}
			UpdateCommandsID_6(CommandsID.UniversalPromotionGenerate, dictionary, ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager);
		}

		internal void SendUniversalPromotionSetGroupStartCounter(int id43, int id115)
		{
			ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.Execute5(id43, id115);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id43;
			dictionary["c"] = id115;
			UpdateCommandsID_6(CommandsID.UniversalPromotionSetGroupStartCounter, dictionary, ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager);
		}

		internal void SendUniversalPromotionSetGroupCooldownStartTime(int id43, int id18)
		{
			ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.Execute6(id43, id18);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id43;
			dictionary["c"] = id18;
			UpdateCommandsID_6(CommandsID.UniversalPromotionSetGroupCooldownStartTime, dictionary, ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager);
		}

		internal void SendUniversalPromotionBuyPromotion(int id108, int id5)
		{
			ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.IsValid3(id108, id5);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id108;
			dictionary["t"] = id5;
			UpdateCommandsID_6(CommandsID.UniversalPromotionBuyPromotion, dictionary, ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager);
		}

		internal void SendUniversalPromotionStopPromotion(int id108, int id5)
		{
			ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.Execute8(id108, id5);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id108;
			dictionary["t"] = id5;
			UpdateCommandsID_6(CommandsID.UniversalPromotionStopPromotion, dictionary, ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager);
		}

		internal void SendUniversalPromotionSetPromotionLastBannerView(int id108, int id5, int id47 = -1, int id119 = -1)
		{
			ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.Execute9(id108, id5);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = id108;
			dictionary["t"] = id5;
			if (id47 != -1 && ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.IsValid(id47))
			{
				dictionary["pa"] = id47;
			}
			if (id119 != -1 && ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.IsValid2(id119))
			{
				dictionary["ltv"] = id119;
			}
			UpdateCommandsID_6(CommandsID.UniversalPromotionSetPromotionLastBannerView, dictionary, ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager);
		}

		internal void SendUniversalPromotionSetGroupPromotionLastBannerView(int id76, int id10, int id27)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (id10 != -1 && ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.IsValid3(id76, id10))
			{
				dictionary["pa"] = id10;
			}
			if (id27 != -1 && ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager.IsValid4(id76, id27))
			{
				dictionary["ltv"] = id27;
			}
			if (dictionary.Count != 0)
			{
				dictionary["i"] = id76;
				UpdateCommandsID_6(CommandsID.UniversalPromotionSetGroupPromotionLastBannerView, dictionary, ProgressVersionSlotManager.ProgressUniversalPromotionSlotManager);
			}
		}

		internal void UpdateUtilityFlag(UtilityFlag noneEnum)
		{
			UpdateUtilityIds(UpdateAction.Add, noneEnum);
		}

		internal void UpdateUtilityFlag_2(UtilityFlag noneEnum)
		{
			UpdateUtilityIds(UpdateAction.Remove, noneEnum);
		}

		internal void UpdateUtilityFlag_3(UtilityFlag utilityFlag2, UtilityFlag utilityFlag)
		{
			UpdateUtilityIds(UpdateAction.Replace, utilityFlag2, utilityFlag);
		}

		private void UpdateUtilityIds(UpdateAction action, UtilityFlag id146, UtilityFlag id49 = UtilityFlag.None)
		{
			string value = ((int)id146).ToString();
			bool added = false;
			bool removed = false;
			switch (action)
			{
			case UpdateAction.Add:
				added = ProgressVersionSlotManager.ProgressUtIdSlManager.Execute(id146);
				break;
			case UpdateAction.Remove:
				removed = ProgressVersionSlotManager.ProgressUtIdSlManager.Execute2(id146);
				break;
			case UpdateAction.Replace:
				removed = ProgressVersionSlotManager.ProgressUtIdSlManager.Execute2(id49);
				added = ProgressVersionSlotManager.ProgressUtIdSlManager.Execute(id146);
				break;
			default:
				return;
			}
			int actionCode;
			if (added && removed)
			{
				actionCode = 3;
				string separator = ProgressVersionSlotManager.ProgressUtIdSlManager.Name;
				value = $"{id49}{separator}{id146}";
			}
			else if (added)
			{
				actionCode = 1;
			}
			else if (removed)
			{
				actionCode = 2;
			}
			else
			{
				return;
			}
			Dictionary<string, object> payload = new Dictionary<string, object>
			{
				[actionCode.ToString()] = value
			};
			UpdateCommandsID_6(CommandsID.UpdateUtilityIds, payload, ProgressVersionSlotManager.ProgressUtIdSlManager);
		}

		private static HashSet<int> GetHashSetint()
		{
			HashSet<int> hashSet = new HashSet<int>();
			hashSet.Add(52);
			foreach (UtilityKey key in _clientProfileKeyMap.Keys)
			{
				hashSet.Add((int)key);
			}
			return hashSet;
		}

		internal void UpdateUtilityKey_2(UtilityKey utilityKey2, object id146)
		{
			UpdateUtilityDictionaryValue_4(UpdateAction.Add, utilityKey2, id146);
		}

		internal void UpdateUtilityKey_3(UtilityKey utilityKey2, object id146 = null)
		{
			UpdateUtilityDictionaryValue_4(UpdateAction.Remove, utilityKey2, id146);
		}

		internal void UpdateUtilityKey_4(UtilityKey utilityKey, object id146)
		{
			object obj = ProgressVersionSlotManager.ProgressUtDiSlManager.GetInt(utilityKey);
			List<object> list = ((!(obj is List<object>)) ? new List<object>() : new List<object>((IEnumerable<object>)obj));
			list.Add(id146);
			UpdateUtilityDictionaryValue_4(UpdateAction.Add, utilityKey, list);
		}

		internal void UpdateUtilityKey_5(UtilityKey utilityKey, IEnumerable<object> items32)
		{
			object obj = ProgressVersionSlotManager.ProgressUtDiSlManager.GetInt(utilityKey);
			List<object> list = ((!(obj is List<object>)) ? new List<object>() : new List<object>((IEnumerable<object>)obj));
			IEnumerator<object> enumerator = items32.GetEnumerator();
			while (enumerator.MoveNext())
			{
				list.Add(enumerator.Current);
			}
			if (enumerator == null)
			{
				UpdateUtilityDictionaryValue_4(UpdateAction.Add, utilityKey, list);
				return;
			}
			enumerator.Dispose();
			UpdateUtilityDictionaryValue_4(UpdateAction.Add, utilityKey, list);
		}

		internal void UpdateUtilityKey_6(UtilityKey utilityKey, string utilityKey2, object id146)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			object obj = ProgressVersionSlotManager.ProgressUtDiSlManager.GetInt(utilityKey);
			if (obj is Dictionary<string, object>)
			{
				foreach (var entry in ((Dictionary<string, object>)obj))
				{
					dictionary[entry.Key] = entry.Value;
				}
			}
			dictionary[utilityKey2] = id146;
			UpdateUtilityDictionaryValue_4(UpdateAction.Add, utilityKey, dictionary);
		}

		internal object GetUtilityKey(UtilityKey utilityKey, string utilityKey2)
		{
			object value = null;
			object obj = ProgressVersionSlotManager.ProgressUtDiSlManager.GetInt(utilityKey);
			if (obj is Dictionary<string, object> && ((Dictionary<string, object>)obj).TryGetValue(utilityKey2, out value))
			{
				return value;
			}
			return null;
		}

		internal void UpdateUtilityKey_7(UtilityKey utilityKey, string utilityKey2)
		{
			object obj = ProgressVersionSlotManager.ProgressUtDiSlManager.GetInt(utilityKey);
			if (obj is Dictionary<string, object>)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>((IDictionary<string, object>)obj);
				dictionary.Remove(utilityKey2);
				UpdateUtilityDictionaryValue_4(UpdateAction.Add, utilityKey, dictionary);
			}
		}

		private void UpdateUtilityDictionaryValue_4(UpdateAction action, UtilityKey utilityKey2, object id146)
		{
			if (utilityKey2 == UtilityKey.None)
			{
				UnityEngine.Debug.LogError("Tring to " + action.ToString() + " NONE key");
				return;
			}
			UpdateAction effectiveAction = (id146 != null) ? action : UpdateAction.Remove;
			if (effectiveAction == UpdateAction.Add)
			{
				ProgressVersionSlotManager.ProgressUtDiSlManager.Execute2(utilityKey2, id146);
			}
			else if (effectiveAction == UpdateAction.Remove)
			{
				if (!ProgressVersionSlotManager.ProgressUtDiSlManager.IsValid3(utilityKey2))
				{
					return;
				}
				ProgressVersionSlotManager.ProgressUtDiSlManager.Execute2(utilityKey2);
			}
			else
			{
				return;
			}
			if (_clientProfileKeyMap.TryGetValue(utilityKey2, out string profileKey))
			{
				ProgressVersionSlotManager.ProgressUtDiSlManager.Execute();
				object profileVal = (effectiveAction == UpdateAction.Add) ? GetObject_18(id146) : null;
				HandleClientProfilePending();
				int seqId = _field_4.GetInt(profileKey, profileVal);
				HandleClientProfilePending_2();
				HandleKeys(profileKey, profileVal, seqId);
				return;
			}
			if (utilityKey2 == UtilityKey.SessionDayNumber)
			{
				ProgressVersionSlotManager.ProgressUtDiSlManager.Execute();
				return;
			}
			Dictionary<string, object> payload = new Dictionary<string, object>
			{
				[((int)action).ToString()] = new Dictionary<int, object>
				{
					[(int)utilityKey2] = GetObject_18(id146)
				}
			};
			if (effectiveAction == UpdateAction.Add && (utilityKey2 == UtilityKey.VipPurchasedDuration || utilityKey2 == UtilityKey.VipTotalDuration))
			{
				payload["src"] = GetOther_2(default, utilityKey2.ToString());
			}
			UpdateCommandsID_6(CommandsID.UpdateUtilityDictionaryValue, payload, ProgressVersionSlotManager.ProgressUtDiSlManager);
		}

		internal void UpdateProgress_36()
		{
			object value = null;
			HandleClientProfilePending();
			if (((IReadOnlyCollection<KeyValuePair<string, object>>)(Dictionary<string, object>)_field_4.GetProfileDictionary).Count == 0)
			{
				return;
			}
			foreach (KeyValuePair<UtilityKey, string> item in _clientProfileKeyMap)
			{
				KeyValuePair<UtilityKey, string> keyValuePair = item;
				if (!((IReadOnlyDictionary<string, object>)(Dictionary<string, object>)_field_4.GetProfileDictionary).TryGetValue(keyValuePair.Value, out value))
				{
					continue;
				}
				object obj = value;
				if (obj == null)
				{
					ProgressUtDiSlManager ValueN2 = ProgressVersionSlotManager.ProgressUtDiSlManager;
					int key = (int)keyValuePair.Key;
					if (ValueN2.IsValid3((UtilityKey)key))
					{
						ProgressVersionSlotManager.ProgressUtDiSlManager.Execute2((UtilityKey)key);
					}
				}
				else
				{
					ProgressVersionSlotManager.ProgressUtDiSlManager.Execute2(keyValuePair.Key, obj);
				}
			}
			ProgressVersionSlotManager.ProgressUtDiSlManager.Execute();
			foreach (string item2 in new List<string>(((IReadOnlyDictionary<string, object>)(Dictionary<string, object>)_field_4.GetProfileDictionary).Keys))
			{
				HandleKeys(item2, ((IReadOnlyDictionary<string, object>)(Dictionary<string, object>)_field_4.GetProfileDictionary)[item2], _field_4.GetInt2(item2));
			}
		}

		private static void UpdateProgress_37(string key44, object id146)
		{
			HandleClientProfilePending();
			int id116 = _field_4.GetInt(key44, id146);
			HandleClientProfilePending_2();
			HandleKeys(key44, id146, id116);
		}

		private static void HandleKeys(string key44, object id146, int id116)
		{
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			dictionary2.Add(key44, id146);
			dictionary.Add("keys", dictionary2);
			WebSocketManager instance = Singleton<WebSocketManager>.Instance;
			WebSocketHelper2 OnSuccess = (Dictionary<string, object> response, Dictionary<object, object> request, List<byte[]> attachments) =>
			{
				HandleErrCode(key44, id116, response);
			};
			instance.Send(ServerEventNames.ClientProfile, dictionary, OnSuccess);
		}

		private static void HandleErrCode(string key44, int id116, Dictionary<string, object> objectVal24)
		{
			int id146 = 0;
			string ValueN2 = null;
			objectVal24.IsValid<int>("err_code", out id146);
			objectVal24.IsValid<string>("status", out ValueN2);
			int num = id146;
			if (num == 0)
			{
				if (!(ValueN2 == "fail"))
				{
					if (_field_4.IsValid2(key44, id116))
					{
						HandleClientProfilePending_2();
					}
					return;
				}
				num = id146;
			}
			UnityEngine.Debug.LogWarning($"[Progress] client_profile {key44} fail: err_code={num}, ключ остаётся в очереди");
		}

		private static void HandleClientProfilePending()
		{
			string Execute = AccountCreatedManager.Name;
			if (_field_4.IsValid(Execute))
			{
				return;
			}
			Dictionary<string, object> Execute2 = default;
			if (Storager.IsValid("ClientProfilePending"))
			{
				object obj = Rilisoft.MiniJson.Json.Deserialize(Storager.GetString2("ClientProfilePending"));
				Execute2 = null;
				if (obj != null)
				{
					bool flag = true;
					if (!(obj is Dictionary<string, object>))
					{
						flag = false;
					}
					Execute2 = (flag ? ((Dictionary<string, object>)obj) : null);
				}
			}
			else
			{
				Execute2 = null;
			}
			_field_4.Execute(Execute2, Execute);
		}

		private static void HandleClientProfilePending_2()
		{
			Storager.Execute2("ClientProfilePending", Rilisoft.MiniJson.Json.Serialize(_field_4.GetObject()));
		}

		private static object GetObject_18(object id146)
		{
			if (id146 != null)
			{
				if (id146 is Dictionary<string, object>)
				{
					return new Dictionary<string, object>((IDictionary<string, object>)id146);
				}
				if (id146 is List<object>)
				{
					return new List<object>((IEnumerable<object>)id146);
				}
			}
			return id146;
		}

		internal void SendViewedEntrySetViewed(ProgressEventCenterType Status, string CommandIndex)
		{
			string text = ProgressVersionSlotManager.ProgressViewedSlotManager.GetString(Status, CommandIndex);
			if (!ProgressVersionSlotManager.ProgressViewedSlotManager.IsValid(text))
			{
				ProgressVersionSlotManager.ProgressViewedSlotManager.Execute(text);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = text;
				UpdateCommandsID_6(CommandsID.ViewedEntrySetViewed, dictionary, ProgressVersionSlotManager.ProgressViewedSlotManager);
			}
		}

		internal void SendViewedEntryRemoveViewed(ProgressEventCenterType Status, string CommandIndex)
		{
			string text = ProgressVersionSlotManager.ProgressViewedSlotManager.GetString(Status, CommandIndex);
			if (ProgressVersionSlotManager.ProgressViewedSlotManager.IsValid(text))
			{
				ProgressVersionSlotManager.ProgressViewedSlotManager.Execute2(text);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["i"] = text;
				UpdateCommandsID_6(CommandsID.ViewedEntryRemoveViewed, dictionary, ProgressVersionSlotManager.ProgressViewedSlotManager);
			}
		}

		internal void SendVip20UpdatePaymentType(int id141, long id67, PlayerPaymentType playerPaymentType)
		{
			int id1412 = id141;
			if (ProgressVersionSlotManager.ProgressVip20SlotManager.IsValid(id141, playerPaymentType))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				string value = id1412.ToString();
				dictionary.Add(ProgressIcmManager.O, value);
				object value2 = (int)playerPaymentType;
				dictionary.Add(ProgressIcmManager.Pt, value2);
				if (ProgressVersionSlotManager.ProgressVip20SlotManager.IsValid3(id1412, (int)id67))
				{
					object value3 = (int)id67;
					dictionary[ProgressIcmManager.T] = value3;
				}
				UpdateCommandsID_6(CommandsID.Vip20UpdatePaymentType, dictionary, ProgressVersionSlotManager.ProgressVip20SlotManager);
			}
		}

		internal void SendVip20BuyPromotion(int id141, long id67)
		{
			int num = id141;
			if (ProgressVersionSlotManager.ProgressVip20SlotManager.IsValid2(id141, (int)id67))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				string value = num.ToString();
				dictionary.Add(ProgressIcmManager.O, value);
				object value2 = (int)id67;
				dictionary.Add(ProgressIcmManager.T, value2);
				UpdateCommandsID_6(CommandsID.Vip20BuyPromotion, dictionary, ProgressVersionSlotManager.ProgressVip20SlotManager);
			}
		}

		internal void SendVip20UpdateState(bool flag5)
		{
			if (ProgressVersionSlotManager.ProgressVip20SlotManager.IsValid4(flag5))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				object value = (flag5 ? 1 : 0);
				dictionary.Add(ProgressIcmManager.Io, value);
				UpdateCommandsID_6(CommandsID.Vip20UpdateState, dictionary, ProgressVersionSlotManager.ProgressVip20SlotManager);
			}
		}

		internal void SendVip20ViewOverBanner(int id67)
		{
			if (ProgressVersionSlotManager.ProgressVip20SlotManager.IsValid5(id67))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(ProgressIcmManager.T, id67);
				if (ProgressVersionSlotManager.ProgressVip20SlotManager.IsValid4(id146: false))
				{
					object value2 = 0;
					dictionary[ProgressIcmManager.Io] = value2;
				}
				UpdateCommandsID_6(CommandsID.Vip20ViewOverBanner, dictionary, ProgressVersionSlotManager.ProgressVip20SlotManager);
			}
		}

		internal void SendVip20CompleteMigration()
		{
			if (ProgressVersionSlotManager.ProgressVip20SlotManager.IsValid6())
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				object value = 1;
				dictionary.Add(ProgressIcmManager.Icm, value);
				UpdateCommandsID_6(CommandsID.Vip20CompleteMigration, dictionary, ProgressVersionSlotManager.ProgressVip20SlotManager);
			}
		}

		internal void PurchaseWeaponSkin(int id129)
		{
			if (ProgressVersionSlotManager.ProgressUtDiSlManager.GetInt(UtilityKey.MigrateOldSkins) <= 0 && ProgressVersionSlotManager.ProgressWeaponSkinSlotManager.IsValid(id129, IsValid2: false))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(MatchStatsKeys.S, id129);
				GameData2 gameData2 = default;
				SaltedInt ValueN2 = default;
				gameData2.LegacyParameterData.ValueN2 = ValueN2;
				GameData ValueN8 = default;
				gameData2.LegacyParameterData.ValueN8 = ValueN8;
				dictionary.Add("src", GetOther_2(gameData2, "PurchaseWeaponSkin"));
				UpdateCommandsID_6(CommandsID.PurchaseWeaponSkin, dictionary, ProgressVersionSlotManager.ProgressWeaponSkinSlotManager);
			}
		}

		internal void EquipWeaponSkin(int id125, int id129)
		{
			int num = id125;
			if (ProgressVersionSlotManager.ProgressUtDiSlManager.GetInt(UtilityKey.MigrateOldSkins) <= 0 && ProgressVersionSlotManager.ProgressWeaponSkinSlotManager.EquipWeaponSkin(id125, id129, IsValid2: false))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add(num.ToString(), id129);
				UpdateCommandsID_6(CommandsID.EquipWeaponSkin, dictionary, ProgressVersionSlotManager.ProgressWeaponSkinSlotManager);
			}
		}

		internal void SendMarkWeaponSkinDiscovered(IEnumerable<int> items22)
		{
			IEnumerable<int> enumerable = ProgressVersionSlotManager.ProgressWeaponSkinsNotificationSlotManager.SendMarkWeaponSkinDiscovered(items22);
			if (enumerable != null && enumerable.Any())
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>(2);
				dictionary.Add("s", enumerable);
				UpdateCommandsID_6(CommandsID.MarkWeaponSkinDiscovered, dictionary, ProgressVersionSlotManager.ProgressWeaponSkinsNotificationSlotManager);
			}
		}

		internal void EquipWeaponSkinV2(Key12390Manager key12390Manager)
		{
			if (key12390Manager != null && !(key12390Manager.WeaponSkinSettings == null) && !key12390Manager.WeaponSkinSettings.WeaponTag.IsValid2())
			{
				int num = BattlePassLevelManager.Instance.GetInt(OfferItemType.Weapon, key12390Manager.WeaponSkinSettings.WeaponTag);
				if (num >= 1)
				{
					ProgressVersionSlotManager.ProgressWeaponSkinSlotV2Manager.Execute2(num, key12390Manager.ValueItem);
					Dictionary<string, int> dictionary = new Dictionary<string, int>(2);
					dictionary.Add("w", num);
					dictionary.Add("s", key12390Manager.ValueItem);
					UpdateCommandsID_6(CommandsID.EquipWeaponSkinV2, dictionary, ProgressVersionSlotManager.ProgressWeaponSkinSlotV2Manager);
					ProgressVersionSlotManager.ProgressWeaponSkinSlotV2Manager.UpdateSlotCounter(key12390Manager.WeaponSkinSettings.WeaponPrefabName, key12390Manager);
				}
			}
		}

		internal void SendUnequipWeaponSkinV2(Key12390Manager key12390Manager)
		{
			if (key12390Manager != null && !(key12390Manager.WeaponSkinSettings == null) && !key12390Manager.WeaponSkinSettings.WeaponTag.IsValid2())
			{
				int num = BattlePassLevelManager.Instance.GetInt(OfferItemType.Weapon, key12390Manager.WeaponSkinSettings.WeaponTag);
				if (num >= 1)
				{
					ProgressVersionSlotManager.ProgressWeaponSkinSlotV2Manager.Execute2(num);
					UpdateCommandsID_6(CommandsID.UnequipWeaponSkinV2, num, ProgressVersionSlotManager.ProgressWeaponSkinSlotV2Manager);
					ProgressVersionSlotManager.ProgressWeaponSkinSlotV2Manager.ApplySlotUpdate(key12390Manager.WeaponSkinSettings.WeaponPrefabName);
				}
			}
		}

		internal void UpdateWeaponKillsStats(int id132, int id117)
		{
			if (!HeldService.IsValid(id132))
			{
				ProgressVersionSlotManager.ProgressWeaponsSlotV17.Execute3(id132, id117);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("i", id132);
				dictionary.Add("k", id117);
				List<ProgressLoadService> list = new List<ProgressLoadService>();
				list.Add(ProgressVersionSlotManager.ProgressWeaponsSlotV17);
				UpdateCommandsID_6(CommandsID.UpdateWeaponKillsStats, dictionary, list);
			}
		}

		internal void AddWeaponV17(int id132, WeaponUpgradeData id12, GiveItemCause giveCause, string key26 = "", GameData2 gameData22 = default)
		{
			if (giveCause == GiveItemCause.TemporaryWeapon && !ProgressVersionSlotManager.ProgressTemporaryWeaponsSlotManager.IsValid(id132, PixelTime.Id * 1000L))
			{
				UnityEngine.Debug.LogErrorFormat("AddWeapon {0}: cause TemporaryWeapon without an active slot 102 record, the server soft-refuses this 132", id132);
			}
			WeaponUpgradeData prevWeapon = ProgressVersionSlotManager.ProgressWeaponsSlotV17.GetGameHelper8(id132);
			ProgressVersionSlotManager.ProgressWeaponsSlotV17.Execute(id132, id12);
			Dictionary<string, object> payload = new Dictionary<string, object>
			{
				["i"] = id132,
				["u"] = id12.GetObject(),
				["oc"] = (int)giveCause
			};
			string offerInfo = default;
			if (!offerInfo.IsValid2())
			{
				payload["oi"] = default;
			}
			payload["src"] = GetOther_2(default, giveCause.ToString());
			if (!string.IsNullOrEmpty(key26))
			{
				payload.Add("c", key26);
			}
			List<ProgressLoadService> slots = new List<ProgressLoadService>
			{
				ProgressVersionSlotManager.ProgressWeaponsSlotV17,
				ProgressVersionSlotManager.ProgressFiuSlV17Manage
			};
			UpdateCommandsID_6(CommandsID.AddWeaponV17, payload, slots);
			int changeCode = 1;
			if (prevWeapon != null)
			{
				if (id12.ValueN1 != prevWeapon.ValueN1 && id12.ItemRarity != prevWeapon.ItemRarity)
				{
					changeCode = 4;
				}
				else if (id12.ValueN1 == prevWeapon.ValueN1)
				{
					changeCode = (id12.ItemRarity != prevWeapon.ItemRarity) ? 3 : 0;
				}
				else
				{
					changeCode = 2;
				}
			}
			InhouseAnalytics.Instance.Execute10(id132, giveCause, id12.ValueN1, (int)id12.ItemRarity, changeCode);
		}

		internal void RemoveWeapon(int id132, RemoveWeaponCause removeCause)
		{
			if (ProgressVersionSlotManager.ProgressWeaponsSlotV17.RemoveWeapon(id132))
			{
				ProgressVersionSlotManager.ProgressWeaponsSlotV17.Call2(id132);
				if (removeCause != RemoveWeaponCause.TemporaryWeaponTakenByServer)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("i", id132);
					dictionary.Add("sc", (int)removeCause);
					List<ProgressLoadService> list = new List<ProgressLoadService>();
					list.Add(ProgressVersionSlotManager.ProgressWeaponsSlotV17);
					UpdateCommandsID_6(CommandsID.RemoveWeapon, dictionary, list);
				}
				else
				{
					ProgressVersionSlotManager.ProgressWeaponsSlotV17.Execute();
				}
			}
		}

		internal void AddTryGunBuffV17(int id73)
		{
			if (Defs.IsEnabled3)
			{
				return;
			}
			ProgressVersionSlotManager.ProgressWeaponsSlotV17.Execute2(id73);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (ProgressVersionSlotManager.ProgressWeaponsSlotV17.GetInt().ContainsKey(id73))
			{
				object value = default;
				string key = default;
				if (ProgressVersionSlotManager.ProgressWeaponsSlotV17.GetInt()[id73] > WeaponManager.Listfloat.Count)
				{
					ProgressVersionSlotManager.ProgressWeaponsSlotV17.IsValid(id73);
					value = id73;
					key = "r";
				}
				else
				{
					value = id73;
					key = "a";
				}
				dictionary.Add(key, value);
			}
			UpdateCommandsID_6(CommandsID.AddTryGunBuffV17, dictionary, ProgressVersionSlotManager.ProgressWeaponsSlotV17);
		}

		internal void AddTryGunV17(int id73, SeasonRewardData gameHelper22, string key56 = "")
		{
			if (!Defs.IsEnabled3)
			{
				ProgressVersionSlotManager.ProgressWeaponsSlotV17.AddTryGunV17(id73, gameHelper22);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("i", id73);
				dictionary.Add("t", gameHelper22.GetObject());
				if (!string.IsNullOrEmpty(key56))
				{
					dictionary.Add("c", key56);
				}
				UpdateCommandsID_6(CommandsID.AddTryGunV17, dictionary, ProgressVersionSlotManager.ProgressWeaponsSlotV17);
			}
		}

		internal bool TryRemoveTryGunV17(int id73, string key56 = "")
		{
			if (!Defs.IsEnabled3)
			{
				bool result = ProgressVersionSlotManager.ProgressWeaponsSlotV17.TryRemoveTryGunV17(id73);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("i", id73);
				if (!string.IsNullOrEmpty(key56))
				{
					dictionary.Add("c", key56);
				}
				UpdateCommandsID_6(CommandsID.RemoveTryGunV17, dictionary, ProgressVersionSlotManager.ProgressWeaponsSlotV17);
				return result;
			}
			return false;
		}

		internal void AddTryGunOfferV17(int id73, LeaderboardRewardData gameHelper23, string key56 = "")
		{
			if (!Defs.IsEnabled3)
			{
				ProgressVersionSlotManager.ProgressWeaponsSlotV17.TryRemoveTryGunV17(id73);
				ProgressVersionSlotManager.ProgressWeaponsSlotV17.AddTryGunOfferV17(id73, gameHelper23);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("i", id73);
				dictionary.Add("o", gameHelper23.GetObject());
				if (!string.IsNullOrEmpty(key56))
				{
					dictionary.Add("c", key56);
				}
				UpdateCommandsID_6(CommandsID.AddTryGunOfferV17, dictionary, ProgressVersionSlotManager.ProgressWeaponsSlotV17);
			}
		}

		internal bool TryRemoveTryGunOfferV17(int id73, string key56 = "")
		{
			if (!Defs.IsEnabled3)
			{
				bool result = ProgressVersionSlotManager.ProgressWeaponsSlotV17.TryRemoveTryGunOfferV17(id73);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("i", id73);
				if (!string.IsNullOrEmpty(key56))
				{
					dictionary.Add("c", key56);
				}
				UpdateCommandsID_6(CommandsID.RemoveTryGunOfferV17, dictionary, ProgressVersionSlotManager.ProgressWeaponsSlotV17);
				return result;
			}
			return false;
		}

		internal bool TryDecreaseTryGunMatchesCountV17(int id73, string key56 = "")
		{
			if (!Defs.IsEnabled3)
			{
				bool result = ProgressVersionSlotManager.ProgressWeaponsSlotV17.IsValid2(id73);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("i", id73);
				if (!string.IsNullOrEmpty(key56))
				{
					dictionary.Add("c", key56);
				}
				UpdateCommandsID_6(CommandsID.DecreaseTryGunMatchesCountV17, dictionary, ProgressVersionSlotManager.ProgressWeaponsSlotV17);
				return result;
			}
			return false;
		}

		internal void UpdateTryGunTimeV17(int id73, long id67, string key56 = "")
		{
			if (!Defs.IsEnabled3)
			{
				ProgressVersionSlotManager.ProgressWeaponsSlotV17.Call()[id73].Id = id67;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("i", id73);
				dictionary.Add("t", id67);
				if (!string.IsNullOrEmpty(key56))
				{
					dictionary.Add("c", key56);
				}
				UpdateCommandsID_6(CommandsID.UpdateTryGunTimeV17, dictionary, ProgressVersionSlotManager.ProgressWeaponsSlotV17);
			}
		}

		private static int GetGameHelper8(WeaponUpgradeData id12, bool flag, WeaponUpgradeData gameHelper8)
		{
			if (!flag)
			{
				if (id12.ValueN1 != gameHelper8.ValueN1)
				{
					if (id12.ItemRarity != gameHelper8.ItemRarity)
					{
						return 4;
					}
				}
				if (id12.ValueN1 == gameHelper8.ValueN1)
				{
					if (id12.ItemRarity != gameHelper8.ItemRarity)
					{
						return 3;
					}
					return 0;
				}
				return 2;
			}
			return 1;
		}

		internal void AddPurchasedWear(CategoryNames categoryNames, string CommandIndex, GameData2 gameData22 = default)
		{
			int ValueN210 = HatAdamant3Manager.GetInt(CommandIndex);
			string text = ProgressVersionSlotManager.ProgressWearSlotManager.GetString(categoryNames, ValueN210, IsValid2: false);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			List<ProgressLoadService> list = new List<ProgressLoadService>();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string value = GetString_3(text, ValueN210);
			dictionary.Add(OfferParamsKeys.W, value);
			if (categoryNames.Equals(CategoryNames.ArmorCategory))
			{
				object value2 = -1L;
				dictionary.Add(OfferParamsKeys.T, value2);
			}
			GameData2 ValueN2 = gameData22;
			SaltedInt ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN2 = ValueN2;
			GameData ValueN8 = default;
			ValueN2.LegacyParameterData.ValueN8 = ValueN8;
			string GetIEnumerablestring = default;
			if (!GetIEnumerablestring.IsValid2())
			{
				ValueN2 = gameData22;
				ValueN2.LegacyParameterData.ValueN2 = default;
				GameData ValueN2 = default;
				ValueN2.LegacyParameterData.ValueN8 = ValueN2;
				dictionary["oi"] = default;
				ValueN2.LegacyParameterData.ValueN2 = default;
				GameData ValueN3 = default;
				ValueN2.LegacyParameterData.ValueN8 = ValueN3;
				if (gameData22.Value != AddCurrencyCause.None)
				{
					ValueN2.LegacyParameterData.ValueN2 = default;
					GameData ValueN4 = default;
					ValueN2.LegacyParameterData.ValueN8 = ValueN4;
					dictionary["ca"] = (int)gameData22.Value;
				}
			}
			list.Add(ProgressVersionSlotManager.ProgressWearSlotManager);
			ValueN2 = gameData22;
			ValueN2.LegacyParameterData.ValueN2 = default;
			ValueN2.LegacyParameterData.ValueN8 = default;
			dictionary["src"] = GetOther_2(ValueN2, "AddPurchasedWear");
			UpdateCommandsID_6(CommandsID.AddPurchasedWear, dictionary, list);
		}

		private string GetString_3(string winEnum, int CommandIndex)
		{
			List<string> list = ProgressVersionSlotManager.ProgressWearSlotManager.OfferService.GetListstring(winEnum, OfferParamsKeys.ConstValue);
			string text = list[0];
			string value = ((list.Count <= 1) ? null : list[1]);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(text);
			stringBuilder.Append(OfferParamsKeys.ConstValue);
			stringBuilder.Append(CommandIndex);
			if (text.Equals(OfferParamsKeys.R))
			{
				stringBuilder.Append(OfferParamsKeys.ConstValue);
				stringBuilder.Append(value);
			}
			return stringBuilder.ToString();
		}

		internal void RemoveWearItemIndeces(List<int> items34)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["i"] = items34;
			UpdateCommandsID_6(CommandsID.RemoveWearItemIndeces, dictionary, ProgressVersionSlotManager.ProgressWearSlotManager);
		}

		internal void RemoveWearItemIndeces_2(Up1Manager up1Manager)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			ProgressVersionSlotManager.ProgressWearSlotManager.RemoveWearItemIndeces_2(up1Manager.CategoryNames, up1Manager.ValueItem);
			List<int> list = new List<int>();
			list.Add(up1Manager.ValueItem);
			dictionary["i"] = list;
			UpdateCommandsID_6(CommandsID.RemoveWearItemIndeces, dictionary, ProgressVersionSlotManager.ProgressWearSlotManager);
		}

		internal void EquipWearSkin(int id28, int id23)
		{
			int num = id23;
			int count = id28;
			if (!count.Equals(ClanLootboxPointBuffManager.Id) && !num.Equals(ClanLootboxPointBuffManager.Id))
			{
				ProgressWearSkinsSlotManager progressWearSkinsSlotManager2 = ProgressVersionSlotManager.ProgressWearSkinsSlotManager;
				int index = num;
				int val = count;
				int total = index;
				object id146 = index;
				int offset = val;
				progressWearSkinsSlotManager2.Execute2(val, id146);
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				dictionary.Add("i", offset);
				dictionary.Add("is", total);
				UpdateCommandsID_6(CommandsID.EquipWearSkin, dictionary, ProgressVersionSlotManager.ProgressWearSkinsSlotManager);
				ProgressVersionSlotManager.ProgressWearSkinsSlotManager.Execute(offset, total);
				FriendsController.ArmoryInfoScreenContro.SendAccessories();
			}
		}

		internal void SendUnequipWearSkin(int id28, int id23)
		{
			int id232 = id23;
			int num = id28;
			if (num.Equals(ClanLootboxPointBuffManager.Id) || id232.Equals(ClanLootboxPointBuffManager.Id))
			{
				return;
			}
			ProgressWearSkinsSlotManager progressWearSkinsSlotManager2 = ProgressVersionSlotManager.ProgressWearSkinsSlotManager;
			int count = num;
			if (!progressWearSkinsSlotManager2.IsValid(count, id232))
			{
				return;
			}
			int index = count;
			if (!index.Equals(ClanLootboxPointBuffManager.Id))
			{
				ProgressWearSkinsSlotManager progressWearSkinsSlotManager3 = ProgressVersionSlotManager.ProgressWearSkinsSlotManager;
				int val = index;
				if (progressWearSkinsSlotManager3.IsValid(val))
				{
					ProgressVersionSlotManager.ProgressWearSkinsSlotManager.Execute2(val);
					int id73 = val;
					UpdateCommandsID_6(CommandsID.UnequipWearSkin, val, ProgressVersionSlotManager.ProgressWearSkinsSlotManager);
					ProgressVersionSlotManager.ProgressWearSkinsSlotManager.Execute2(id73);
					FriendsController.ArmoryInfoScreenContro.SendAccessories();
				}
			}
		}

		internal void SendUnequipWearSkin(int id28)
		{
			int num = id28;
			if (!num.Equals(ClanLootboxPointBuffManager.Id))
			{
				ProgressWearSkinsSlotManager progressWearSkinsSlotManager2 = ProgressVersionSlotManager.ProgressWearSkinsSlotManager;
				int count = num;
				if (progressWearSkinsSlotManager2.IsValid(count))
				{
					ProgressVersionSlotManager.ProgressWearSkinsSlotManager.Execute2(count);
					int id73 = count;
					UpdateCommandsID_6(CommandsID.UnequipWearSkin, count, ProgressVersionSlotManager.ProgressWearSkinsSlotManager);
					ProgressVersionSlotManager.ProgressWearSkinsSlotManager.Execute2(id73);
					FriendsController.ArmoryInfoScreenContro.SendAccessories();
				}
			}
		}

		private string GetNotSlotCommandsStorageKeyCommandKey(string key59)
		{
			string text = key59;
			if (text == null)
			{
				text = string.Empty;
			}
			return "NotSlotCommandsStorageKey-commands-cache-" + text;
		}

		internal ProgressUpdater()
		{
			_notSendProgressData = new List<AchievementProgressData>();
			_cachedKey_3 = string.Empty;
			_sourceTagsStack = new List<CommandSourceTag>();
			_field = new Dictionary<int, List<int>>
			{
				{
					1007,
					new List<int> { 1, 3, 5 }
				},
				{
					2007,
					new List<int> { 1, 3, 5 }
				},
				{
					3007,
					new List<int> { 1, 3, 5 }
				},
				{
					4007,
					new List<int> { 2, 4, 6 }
				},
				{
					5007,
					new List<int> { 1, 3, 5 }
				},
				{
					6007,
					new List<int> { 5 }
				},
				{
					7007,
					new List<int> { 3, 5 }
				},
				{
					8007,
					new List<int> { 2, 4, 6 }
				},
				{
					9007,
					new List<int> { 0, 2, 4 }
				},
				{
					10007,
					new List<int> { 1, 3, 5 }
				},
				{
					11007,
					new List<int> { 0, 2, 4 }
				},
				{
					12007,
					new List<int> { 0, 2, 4 }
				},
				{
					13007,
					new List<int> { 2, 4, 6 }
				},
				{
					14007,
					new List<int> { 0, 2, 4 }
				},
				{
					15007,
					new List<int> { 0, 2, 4 }
				},
				{
					16007,
					new List<int> { 3, 5 }
				},
				{
					17007,
					new List<int> { 2, 4, 6 }
				},
				{
					18007,
					new List<int> { 0, 2, 4 }
				},
				{
					19007,
					new List<int> { 1, 3, 5 }
				},
				{
					20007,
					new List<int> { 0, 2, 4 }
				},
				{
					21007,
					new List<int> { 2, 4, 6 }
				},
				{
					22007,
					new List<int> { 5 }
				},
				{
					23007,
					new List<int> { 3, 5 }
				},
				{
					24007,
					new List<int> { 2, 4, 6 }
				},
				{
					25007,
					new List<int> { 1, 3, 5 }
				},
				{
					26007,
					new List<int> { 4, 6 }
				},
				{
					27007,
					new List<int> { 0, 2, 4 }
				},
				{
					28007,
					new List<int> { 4, 6 }
				},
				{
					29007,
					new List<int> { 2, 4, 6 }
				},
				{
					30007,
					new List<int> { 1, 3, 5 }
				},
				{
					31007,
					new List<int> { 1, 3, 5 }
				},
				{
					32007,
					new List<int> { 4, 6 }
				},
				{
					33007,
					new List<int> { 0, 2, 4 }
				}
			};
			_mapIntItem = new Dictionary<int, ProgressHelper>();
			_queueObject = new Queue<object>();
			_setString = new HashSet<string>();
			_mapUintString = new Dictionary<uint, string>();
			_field_2 = new Dictionary<string, Dictionary<string, object>>();
			_currentSnapshot = new Dictionary<string, object>();
			_listString = new List<string>();
			_actualCauses = new List<int>();
			_snapshotInitFrame = -1;
			_pendingCommandRequestsByIndex = new Dictionary<string, List<CommandRequest>>();
			_activeCommandRequests = new List<CommandRequest>();
			_queueString = new Queue<string>();
			_field_5 = new Queue<Dictionary<object, object>>();
			_listItem = new List<CommandsID>
			{
				CommandsID.InventoryAddItemExpiryOnServer,
				CommandsID.ClanBuildingsAddItems,
				CommandsID.AnalyticsProgress,
				CommandsID.TakeRewardForLeaderboard2023
			};
			commands = new List<Dictionary<string, object>>();
			_setString_2 = new HashSet<string>();
			_field_6 = new Dictionary<string, List<string>>();
			_field_7 = new Dictionary<string, Dictionary<ProgressLoadService, string[]>>();
			_field_8 = new Dictionary<string, List<Dictionary<string, object>>>();
			_queueString_2 = new Queue<string>();
			_mapStringInt = new Dictionary<string, int>();
			_mapStringObject = new Dictionary<string, object>();
			_setString_3 = new HashSet<string>();
			_setString_4 = new HashSet<string>();
			currentCommandIndexKey = "curComIndxKey";
			suffixCommandIndexKey = "sufComIndxKey";
			suffixCommandIndex = string.Empty;
			_lastValidIndex = string.Empty;
			WebSocketHelper.Execute(ServerEventNames.UpdateProgress, HandleErrCode_2);
			GameModeHubBattlesManager.Funclong = () => PixelTime.Id;
			GameModeHubBattlesManager.Funcint = Key19652Manager.GetInt;
			GameModeHubBattlesManager.Execute();
			Authorization.OnAuthorized += UpdateProgress_38;
			if (Authorization.Instance.IsAuthorized)
			{
				HandlePrUpCmKeyCommandsCache(AccountCreatedManager.Name);
				HandleNotSlotCommandsStorageKeyCommand_2(AccountCreatedManager.Name);
				Dictionary<string, Dictionary<ProgressLoadService, string[]>> t = _field_7;
				Dictionary<string, List<string>> items35 = _field_6;
				isInitLastValidIndex = false;
				UpdateIDictionarystring_2(t, items35, GetListstring_5());
				UpdateIDictionarystring(_mapStringObject, null);
			}
			ProgressErrCodeManager.OnStateChanged += UpdateProgress_48;
			AuthSceneController.OnAuthSceneReady += HandleNotSlotCommandsStorageKeyCommand_3;
			WebSocketMService.Execute += UpdateProgress_14;
		}

		private string GetPrUpCmKeyCommandsCacheKey(string key59)
		{
			string text = key59;
			if (text == null)
			{
				text = string.Empty;
			}
			return "PrUpCmKey-commands-cache-" + text;
		}

		private void HandlePrUpCmKeyCommandsCache(string key59)
		{
			string text = key59;
			commands.Clear();
			if (text.IsValid2())
			{
				return;
			}
			string str = ((text == null) ? string.Empty : text);
			if (!Storager.IsValid("PrUpCmKey-commands-cache-" + str))
			{
				string name = ((text == null) ? string.Empty : text);
				Storager.Execute2("PrUpCmKey-commands-cache-" + name, "[]");
			}
			if (text == null)
			{
				text = string.Empty;
			}
			if (Rilisoft.MiniJson.Json.Deserialize(Storager.GetString2("PrUpCmKey-commands-cache-" + text)) is List<object> list)
			{
				int num = 0;
				for (long count = 0L; count < list.Count; count = num)
				{
					object obj = list[num];
					Dictionary<string, object> item = ((obj != null) ? (obj as Dictionary<string, object>) : null);
					commands.Add(item);
					num++;
				}
			}
		}

		private void UpdateProgress_38()
		{
			HandlePrUpCmKeyCommandsCache(AccountCreatedManager.Name);
			HandleNotSlotCommandsStorageKeyCommand_2(AccountCreatedManager.Name);
			Dictionary<string, Dictionary<ProgressLoadService, string[]>> t = _field_7;
			Dictionary<string, List<string>> items35 = _field_6;
			isInitLastValidIndex = false;
			UpdateIDictionarystring_2(t, items35, GetListstring_5());
			UpdateIDictionarystring(_mapStringObject, null);
		}

		internal void UpdateProgress_39()
		{
			if (_paymentStateReachedFlag.Id2 >= 1)
			{
				if (!ProgressVersionSlotManager.ProgressUtIdSlManager.IsValid3(UtilityFlag.PayingUser))
				{
					UpdateUtilityIds(UpdateAction.Add, UtilityFlag.PayingUser);
				}
			}
			else if (ProgressVersionSlotManager.ProgressUtIdSlManager.IsValid3(UtilityFlag.PayingUser))
			{
				_paymentStateReachedFlag.Id2 = 1;
			}
		}

		private void HandlePrUpCmKeyCommandsCache_2()
		{
			if (commands.Count == 0 && ProgressUpdater.OnLastDeviceIdUpdated != null)
			{
				ProgressUpdater.OnLastDeviceIdUpdated();
			}
			string text = AccountCreatedManager.Name;
			if (text == null)
			{
				text = string.Empty;
			}
			Storager.Execute2("PrUpCmKey-commands-cache-" + text, Rilisoft.MiniJson.Json.Serialize(commands));
		}

		private Dictionary<object, object> GetPv_2(int commandId2, string id73, Dictionary<string, object> data4, ProgressLoadService progressStrSlotVal)
		{
			List<ProgressLoadService> list = new List<ProgressLoadService>();
			list.Add(progressStrSlotVal);
			return GetPv_2(commandId2, id73, data4, list);
		}

		private Dictionary<object, object> GetPv_2(int commandId2, string key52, object data5, List<ProgressLoadService> objectVal27)
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			Dictionary<ProgressLoadService, string[]> dictionary2 = new Dictionary<ProgressLoadService, string[]>();
			foreach (ProgressLoadService item in objectVal27)
			{
				dictionary.Add(item.GetInt(), item.GetString2());
				dictionary2.Add(item, new string[3]
				{
					item.GetString2(),
					item.GetString(),
					item.GetString()
				});
			}
			Dictionary<object, object> dictionary3 = new Dictionary<object, object>();
			dictionary3.Add(idKey, commandId2);
			if (_countStartedSnapshots <= 0)
			{
				dictionary3.Add(indexKey, key52);
			}
			else
			{
				dictionary3.Add(commandIndexKey, key52);
				_listString.Add(key52);
			}
			dictionary3.Add(parametersKey, data5);
			dictionary3.Add(hashesKey, dictionary);
			dictionary3.Add(versionKey, GlobalGameController.Name);
			dictionary3.Add("pv", 2);
			_field_7[key52] = dictionary2;
			return dictionary3;
		}

		private void UpdateCommandsID_5(object data4, CommandsID commandId, ProgressLoadService progressStrSlotVal)
		{
			List<ProgressLoadService> list = new List<ProgressLoadService>();
			list.Add(progressStrSlotVal);
			UpdateCommandsID_5(data4, commandId, list);
		}

		private void UpdateCommandsID_5(object data4, CommandsID commandId, List<ProgressLoadService> items25)
		{
			string key52 = SuffixCommandIndex;
			AddPurhasedGadget(key52, GetPv_2((int)commandId, key52, data4, items25));
		}

		private void UpdateCommandsID_6(CommandsID commandId, object data4, ProgressLoadService progressStrSlotVal, LogsSystemHelper logsSystemHelper = null)
		{
			if (!ProgressVersionSlotManager.List.Contains((SlotIDs)progressStrSlotVal.GetInt()))
			{
				if (logsSystemHelper != null)
				{
					object arg = commandId;
					string arg2 = Rilisoft.MiniJson.Json.Serialize(data4);
					logsSystemHelper.LootBoxManager(LogsSystemNoLoggingType.Display, $"{arg}: {arg2}");
				}
				List<ProgressLoadService> list = new List<ProgressLoadService>();
				list.Add(progressStrSlotVal);
				UpdateCommandsID_6(commandId, data4, list);
				return;
			}
			LogsSystemHelper ValueN22 = LogsSystemRuntimeManager.LogsSystemHelper2;
			if (ValueN22 != null)
			{
				object arg3 = commandId;
				string arg4 = Rilisoft.MiniJson.Json.Serialize(data4);
				ValueN22.LootBoxManager(LogsSystemNoLoggingType.Display, $"send {arg3}: {arg4}");
			}
			progressStrSlotVal.Execute();
			LogsSystemHelper ValueN32 = LogsSystemRuntimeManager.LogsSystemHelper2;
			if (ValueN32 != null)
			{
				object arg5 = (SlotIDs)progressStrSlotVal.GetInt();
				string arg6 = Rilisoft.MiniJson.Json.Serialize(progressStrSlotVal.GetObject());
				ValueN32.LootBoxManager(LogsSystemNoLoggingType.Display, $"save {arg5}: {arg6}");
			}
		}

		private void UpdateCommandsID_6(CommandsID commandId, object data4, List<ProgressLoadService> items25)
		{
			UpdateCommandsID_5(data4, commandId, items25);
			items25.ForEach((ProgressLoadService slot) =>
			{
				slot.Execute();
			});
		}

		private void AddPurhasedGadget(string key52, Dictionary<object, object> objectVal23)
		{
			if (!Defs.IsEnabled3)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary[indexKey] = key52;
				dictionary[dataKey] = objectVal23;
				if (!AuthSceneController.IsEnabled)
				{
					if (!CheckDictionaryobject(key52, objectVal23))
					{
						string text = GetDictionaryobject_2(objectVal23);
						string str = default;
						if (string.IsNullOrEmpty(key52))
						{
							str = "-";
						}
						else
						{
							str = ((key52.Length <= 6) ? key52 : key52.Substring(0, 6));
						}
						UpdateProgress_43("x " + text + " " + str);
						IsProgressInitialized = true;
						UpdateProgress_50(key52, string.Empty);
						if (Defs.IsEnabled)
						{
							UnityEngine.Debug.LogErrorFormat("ERROR! Команда с индексом {0} вызвалась до завершения инициализации прогресса!!", objectVal23[idKey]);
						}
						return;
					}
				}
				else
				{
					bool? flag = ProgressErrCodeManager.Bool;
					bool? isValid = flag;
					if (!flag.HasValue || !ProgressErrCodeManager.Bool.Value)
					{
						if (_countStartedSnapshots <= 0)
						{
							int num = Convert.ToInt32(((IDictionary)objectVal23)[(object)idKey]);
							if (num != 63 && !_setInt.Contains(num))
							{
								string name = SuffixCommandIndex;
								Dictionary<string, List<string>> dictionary2 = _field_6;
								List<string> list = new List<string>();
								list.Add(key52);
								dictionary2[name] = list;
								AddPurhasedGadget(name, GetPv(objectVal23, key52, name));
							}
							else
							{
								HandleSc_2(dictionary);
							}
						}
						else
						{
							objectVal23.Add("u", _actualCauses.ToArray());
							UpdateT(objectVal23, "c");
						}
						return;
					}
					string label = GetDictionaryobject_2(objectVal23);
					string rawText = GetString_5(key52);
					UpdateProgress_43("p " + label + " " + rawText);
					HandleLvIndxKey(key52);
					if (objectVal23 != null && objectVal23.ContainsKey(idKey))
					{
						int item = Convert.ToInt32(objectVal23[idKey]);
						if (_listItem.Contains((CommandsID)item))
						{
							_field_5.Enqueue(objectVal23);
							HandleNotSlotCommandsStorageKeyCommand(AccountCreatedManager.Name);
						}
					}
				}
				UpdateProgress_50(key52, string.Empty);
			}
			else
			{
				UpdateProgress_50(key52, string.Empty);
			}
		}

		private void HandleSc_2(Dictionary<string, object> objectVal20)
		{
			object obj = objectVal20[dataKey];
			Dictionary<object, object> dictionary = (Dictionary<object, object>)obj;
			if (!(obj is Dictionary<object, object>))
			{
				object rawObj = objectVal20[dataKey];
				Dictionary<string, object> Execute5 = null;
				if (rawObj != null)
				{
					bool flag = true;
					if (!(rawObj is Dictionary<string, object>))
					{
						flag = false;
					}
					Execute5 = (flag ? ((Dictionary<string, object>)rawObj) : null);
				}
				Dictionary<object, object> dictionary2 = Execute5.GetObject();
				dictionary = dictionary2;
				objectVal20[dataKey] = dictionary2;
			}
			NextCommandIndex = GetIDictionary(dictionary, NextCommandIndex);
			ProgressUtDiSlManager ValueN2 = ProgressVersionSlotManager.ProgressUtDiSlManager;
			Dictionary<int, string> dictionary3 = new Dictionary<int, string>();
			dictionary3.Add(ValueN2.GetInt(), ValueN2.GetString2(_setInt_2));
			string text = GetIDictionary_2(dictionary, dictionary3);
			if (text != null)
			{
				dictionary["sc"] = text;
			}
			commands.Add(objectVal20);
			HandlePrUpCmKeyCommandsCache_2();
			string[] array = new string[6]
			{
				"q ",
				GetDictionaryobject_2(dictionary),
				" ",
				null,
				null,
				null
			};
			string str = Convert.ToString(objectVal20[indexKey]);
			if (string.IsNullOrEmpty(str))
			{
				str = "-";
			}
			else if (str.Length > 6)
			{
				str = str.Substring(0, 6);
			}
			array[3] = str;
			array[4] = " ";
			string name = (isLastIndexChecked ? "s" : "w");
			array[5] = name;
			UpdateProgress_43(string.Concat(array));
			if (isLastIndexChecked)
			{
				HandlePv_3(dictionary);
			}
		}

		private void HandlePv_3(Dictionary<object, object> objectVal23)
		{
			objectVal23["d"] = DeviceIdProvider.Name ?? string.Empty;
			if (objectVal23.TryGetValue("pv", out object pvObj) && Convert.ToInt32(pvObj) == 2)
			{
				objectVal23["cf"] = BundleManager.Instance.Name;
				objectVal23["cfr"] = BundleManager.Instance.IsEnabled ? 1 : 0;
			}
			int sendResult = Singleton<WebSocketManager>.Instance.Send(ServerEventNames.UpdateProgress, objectVal23);
			string sentIndex = GetDictionaryobject(objectVal23);
			if (sendResult >= 0 && !string.IsNullOrEmpty(sentIndex))
			{
				_setString_2.Add(sentIndex);
			}
		}

		private static string GetDictionaryobject(Dictionary<object, object> parameters3)
		{
			if (parameters3.TryGetValue(indexKey, out object val) && val != null)
			{
				return Convert.ToString(val);
			}
			if (parameters3.TryGetValue(commandIndexKey, out object cmdVal) && cmdVal != null)
			{
				return Convert.ToString(cmdVal);
			}
			return string.Empty;
		}

		private void HandleErrCode_2(Dictionary<string, object> objectVal24, Dictionary<object, object> progressHelper, List<byte[]> items29)
		{
			if (objectVal24 == null)
			{
				return;
			}
			uint errCode = objectVal24.ContainsKey("err_code") ? Convert.ToUInt32(objectVal24["err_code"]) : 0u;
			string idxStr = objectVal24.ContainsKey(indexKey) ? Convert.ToString(objectVal24[indexKey]) : string.Empty;
			string cmdIdxStr = objectVal24.ContainsKey(commandIndexKey) ? Convert.ToString(objectVal24[commandIndexKey]) : string.Empty;
			string shortIdx = string.IsNullOrEmpty(idxStr) ? "-" : (idxStr.Length <= 6 ? idxStr : idxStr.Substring(0, 6));
			UpdateProgress_43($"a {shortIdx} {errCode}");
			if (IsResyncConfigs(errCode, idxStr, objectVal24) || IsCause(errCode, idxStr, objectVal24))
			{
				return;
			}
			bool hasReason = false;
			uint requestErrCode = 1409u;
			CommandRequest.CommandRequestStatus reqStatus = CommandRequest.CommandRequestStatus.Success;
			if (errCode == 1409 && objectVal24.ContainsKey("resync"))
			{
				AsyncTaskMethodBuilder.Execute("[Progress] update_progress resync i=" + idxStr);
				hasReason = objectVal24.ContainsKey("reason");
				Dictionary<string, object> resyncSlots = (objectVal24.TryGetValue("slots", out object slotsObj)) ? (slotsObj as Dictionary<string, object>) : null;
				HashSet<string> refused = GetRefused(objectVal24);
				UpdateDictionarystring_6(idxStr, resyncSlots, hasReason, refused);
				errCode = 0u;
				if (!hasReason)
				{
					requestErrCode = 0u;
				}
				else
				{
					reqStatus = CommandRequest.CommandRequestStatus.Fail;
				}
			}
			else if (errCode == 0)
			{
				HandleSlots_3(idxStr, objectVal24);
				HandleRoll(objectVal24);
				requestErrCode = 0u;
			}
			else
			{
				reqStatus = CommandRequest.CommandRequestStatus.Fail;
				requestErrCode = errCode;
			}
			HandleExecuteCallbacksException(idxStr, reqStatus, requestErrCode, objectVal24);
			if (errCode != 0)
			{
				HandleId(objectVal24, progressHelper);
				object reqIdVal = (progressHelper != null && progressHelper.TryGetValue("id", out object idObj)) ? idObj : null;
				AsyncTaskMethodBuilder.Execute(string.Format("[Progress] update_progress fail err={0} id={1} i={2}", errCode, reqIdVal, idxStr));
				string targetIdx = string.IsNullOrEmpty(cmdIdxStr) ? idxStr : cmdIdxStr;
				UpdateProgress_51(targetIdx);
				if (_cachedKey_4 == null)
				{
					bool hasSlotState = _field_7.ContainsKey(targetIdx);
					string failSummary = $"fail{errCode} st={(hasSlotState ? 1 : 0)}";
					if (objectVal24.TryGetValue("message", out object msgObj) && msgObj != null)
					{
						string msg = Convert.ToString(msgObj);
						if (msg.Length > 80)
						{
							msg = msg.Substring(0, 80);
						}
						failSummary = failSummary + " r=" + msg;
					}
					_cachedKey_4 = GetString_4(failSummary);
				}
				switch (_field_3.GetProgressHelper2Neste(errCode))
				{
				case ProgressHelper2.ProgressHelper2Nested.DisableProgress:
					UpdateProgress_20();
					ProgressErrCodeManager.Execute();
					break;
				case ProgressHelper2.ProgressHelper2Nested.ReloadBanned:
					UpdateProgress_20();
					UpdateProgress_30();
					UpdateProgress_29();
					LoadSceneManager.Execute(Execute2: true, Execute: true);
					break;
				case ProgressHelper2.ProgressHelper2Nested.Reload:
					UpdateProgress_20();
					UpdateProgress_30();
					UpdateProgress_29();
					LoadSceneManager.Execute(Execute2: false, Execute: true);
					ProgressUpdater.ProgressUpdated?.Invoke();
					break;
				case ProgressHelper2.ProgressHelper2Nested.SoftResync:
					_setString_2.Remove(idxStr);
					_setString.Remove(idxStr);
					UpdateProgress_47(idxStr);
					UpdateProgress_30();
					UpdateProgress_29();
					UpdateProgress_31(errCode);
					ProgressUpdater.ProgressUpdated?.Invoke();
					break;
				}
				ProgressUpdater.OnProgressReset?.Invoke();
			}
			else
			{
				_setString_2.Remove(idxStr);
				UpdateProgress_47(idxStr);
				if (hasReason && !string.IsNullOrEmpty(idxStr))
				{
					string accountName = AccountCreatedManager.Name;
					string prevKey = GetLvIndxKeyKey_2(accountName);
					if (accountName == _cachedKey_2 && prevKey == _cachedKey)
					{
						prevKey = _cachedKey_3;
					}
					_cachedKey_3 = prevKey;
					_cachedKey = idxStr;
					_cachedKey_2 = AccountCreatedManager.Name;
				}
				HandleLvIndxKey(idxStr);
				int? serverLcn = GetLcn(objectVal24);
				if (serverLcn.HasValue && commands.Count == 0)
				{
					NextCommandIndex = serverLcn.Value;
				}
			}
			UpdateProgress_50(idxStr, cmdIdxStr);
		}

		internal List<Dictionary<string, object>> GetObject_19(string id73)
		{
			List<Dictionary<string, object>> value = null;
			if (id73 != null && _field_8.TryGetValue(id73, out value))
			{
				return value;
			}
			return new List<Dictionary<string, object>>();
		}

		internal int? GetInt(string id73)
		{
			int value = 0;
			if (id73 != null && _mapStringInt.TryGetValue(id73, out value))
			{
				return value;
			}
			return null;
		}

		internal static int? GetCell(Dictionary<string, object> objectVal9)
		{
			object value = null;
			int id146 = 0;
			if (objectVal9 != null && objectVal9.TryGetValue("cell", out value))
			{
				object obj = value;
				if (obj != null && PathsManager.IsValid(Convert.ToString(obj), out id146))
				{
					return id146;
				}
			}
			return null;
		}

		private void HandleItems(Dictionary<string, object> objectVal24)
		{
			object value = null;
			object value2 = null;
			if (!objectVal24.TryGetValue("roll", out value))
			{
				return;
			}
			object obj = value;
			if (!(obj is Dictionary<string, object>))
			{
				return;
			}
			object rawObj = obj;
			if (obj == null)
			{
				return;
			}
			foreach (var entry in ((Dictionary<string, object>)rawObj))
			{
				KeyValuePair<string, object> current = entry;
				object value3 = entry.Value;
				KeyValuePair<string, object> keyValuePair = current;
				if (!(value3 is Dictionary<string, object>))
				{
					continue;
				}
				Dictionary<string, object> dictionary = ((0 == 0) ? ((Dictionary<string, object>)value3) : null);
				if (dictionary == null || !dictionary.TryGetValue("items", out value2))
				{
					continue;
				}
				object entryObj = value2;
				if (!(entryObj is List<object>))
				{
					continue;
				}
				List<object> list = ((0 == 0) ? ((List<object>)entryObj) : null);
				if (list == null)
				{
					continue;
				}
				List<Dictionary<string, object>> list2 = new List<Dictionary<string, object>>();
				foreach (object item in list)
				{
					if (item is Dictionary<string, object>)
					{
						Dictionary<string, object> dictionary2 = ((0 == 0) ? ((Dictionary<string, object>)item) : null);
						if (dictionary2 != null)
						{
							list2.Add(dictionary2);
						}
					}
				}
				Dictionary<string, List<Dictionary<string, object>>> dictionary3 = _field_8;
				string key = keyValuePair.Key;
				if (!dictionary3.ContainsKey(key))
				{
					_queueString_2.Enqueue(key);
				}
				_field_8[key] = list2;
				int? num = GetCell(dictionary);
				int? count = num;
				Dictionary<string, int> dictionary4 = _mapStringInt;
				if (!num.HasValue)
				{
					dictionary4.Remove(key);
				}
				else
				{
					dictionary4[key] = count.Value;
				}
			}
			while (_queueString_2.Count > 64)
			{
				string key2 = _queueString_2.Dequeue();
				_field_8.Remove(key2);
				_mapStringInt.Remove(key2);
			}
		}

		private void HandleSlots_3(string id73, Dictionary<string, object> objectVal24)
		{
			object value = null;
			Dictionary<string, object> dictionary = default;
			if (objectVal24.TryGetValue("slots", out value))
			{
				object obj = value;
				dictionary = ((obj != null) ? (obj as Dictionary<string, object>) : null);
			}
			else
			{
				dictionary = null;
			}
			if ((dictionary != null && dictionary.Count != 0) || _mapStringObject.Count != 0)
			{
				GetHashSetint_2(id73);
				Dictionary<string, object> objectVal28 = _mapStringObject;
				Func<int, bool> boolVal3 = (int slotId) => CheckBool_5(id73, slotId);
				Func<int, bool> boolVal = (Func<int, bool>)RuntimeHelpers.GetUninitializedObject(typeof(Func<int, bool>));
				Dictionary<string, object> dictionary2 = GetIDictionarystring_2(dictionary, objectVal28, boolVal3, boolVal);
				if (dictionary2.Count > 0 || (dictionary != null && dictionary.Count > 0))
				{
					ProgressVersionSlotManager.Execute(dictionary2);
				}
			}
		}

		internal static Dictionary<string, object> GetIDictionarystring_2(IDictionary<string, object> objectVal10, IDictionary<string, object> objectVal28, Func<int, bool> boolVal3, Func<int, bool> boolVal)
		{
			IDictionary<string, object> dictionary = objectVal10;
			int id146 = 0;
			int ValueN2 = 0;
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			foreach (string item in objectVal28.Keys.ToList())
			{
				if (PathsManager.IsValid(item, out id146) && (dictionary == null || !dictionary.ContainsKey(item)))
				{
					int arg = id146;
					if (!boolVal(arg))
					{
						if (boolVal3(arg))
						{
							continue;
						}
						dictionary2[item] = objectVal28[item];
					}
				}
				objectVal28.Remove(item);
			}
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
			}
			IEnumerator<KeyValuePair<string, object>> enumerator2 = dictionary.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				KeyValuePair<string, object> current2 = enumerator2.Current;
				KeyValuePair<string, object> keyValuePair = current2;
				string key = current2.Key;
				KeyValuePair<string, object> keyValuePair2 = keyValuePair;
				string key2 = key;
				if (PathsManager.IsValid(key, out ValueN2) && boolVal3(ValueN2))
				{
					objectVal28[key2] = keyValuePair2.Value;
				}
				else
				{
					dictionary2[key2] = keyValuePair2.Value;
				}
			}
			if (enumerator2 == null)
			{
				return dictionary2;
			}
			enumerator2.Dispose();
			return dictionary2;
		}

		internal static void UpdateIDictionarystring(IDictionary<string, object> objectVal28, IDictionary<string, object> objectVal)
		{
			if (objectVal != null)
			{
				IEnumerator<string> enumerator = objectVal.Keys.GetEnumerator();
				while (enumerator.MoveNext())
				{
					objectVal28.Remove(enumerator.Current);
				}
				enumerator?.Dispose();
			}
			else
			{
				objectVal28.Clear();
			}
		}

		private HashSet<int> GetHashSetint_2(string id73)
		{
			List<string> value = null;
			Dictionary<ProgressLoadService, string[]> value2 = null;
			List<string> list = new List<string>();
			list.Add(id73);
			if (_field_6.TryGetValue(id73, out value))
			{
				list.AddRange(value);
			}
			HashSet<int> hashSet = new HashSet<int>();
			using (List<string>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!_field_7.TryGetValue(enumerator.Current, out value2))
					{
						continue;
					}
					using (Dictionary<ProgressLoadService, string[]>.Enumerator enumerator2 = value2.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							KeyValuePair<ProgressLoadService, string[]> current2 = enumerator2.Current;
							string[] value3 = enumerator2.Current.Value;
							KeyValuePair<ProgressLoadService, string[]> keyValuePair = current2;
							if (value3[0] != value3[1])
							{
								hashSet.Add(keyValuePair.Key.GetInt());
							}
						}
					}
				}
				return hashSet;
			}
		}

		private List<string> GetListstring_5()
		{
			List<string> list = new List<string>(commands.Count);
			foreach (Dictionary<string, object> item in commands)
			{
				list.Add(item[indexKey].ToString());
			}
			return list;
		}

		internal static void UpdateIDictionarystring_2<T>(IDictionary<string, T> t, IDictionary<string, List<string>> items35, IList<string> items33)
		{
			HashSet<string> hashSet = new HashSet<string>(items33);
			foreach (var entry in items35.Keys.ToList())
			{
				string current = entry;
				if (!hashSet.Contains(current))
				{
					items35.Remove(current);
				}
			}
			foreach (List<string> value in items35.Values)
			{
				hashSet.UnionWith(value);
			}
			foreach (var entry in t.Keys.ToList())
			{
				string current3 = entry;
				if (!hashSet.Contains(current3))
				{
					t.Remove(current3);
				}
			}
		}

		private bool CheckBool_5(string id73, int id83)
		{
			List<string> pendingIds = GetListstring_5();
			foreach (var entry in GetIListstring_3(pendingIds, id73, _listString, _field_6))
			{
				if (!_field_7.TryGetValue(entry, out Dictionary<ProgressLoadService, string[]> slotMap))
				{
					continue;
				}
				foreach (ProgressLoadService key in slotMap.Keys)
				{
					if (key.GetInt() == id83)
					{
						return true;
					}
				}
			}
			return false;
		}

		internal static List<string> GetIListstring_3(IList<string> items33, string id73, IList<string> items42, IDictionary<string, List<string>> items35)
		{
			List<string> value = null;
			List<string> list = new List<string>(items42);
			for (int i = items33.IndexOf(id73) + 1; i < items33.Count; i++)
			{
				string text = items33[i];
				if (!(text == id73))
				{
					list.Add(text);
					if (items35.TryGetValue(text, out value))
					{
						list.AddRange(value);
					}
				}
			}
			return list;
		}

		private bool IsResyncConfigs(uint index2, string id73, Dictionary<string, object> objectVal24)
		{
			bool isConfigStale = index2 == 1410 && objectVal24.ContainsKey("resync_configs");
			if (isConfigStale && _setString_4.Remove(id73))
			{
				return true;
			}
			if (_isFlag_8)
			{
				_setString_3.Remove(id73);
				if (!isConfigStale)
				{
					if (index2 == 0)
					{
						_counter_2 = 0;
					}
					return false;
				}
				return true;
			}
			if (!isConfigStale)
			{
				if (index2 == 0)
				{
					_counter_2 = 0;
				}
				return false;
			}
			if (_counter_2 >= 3)
			{
				return false;
			}
			_counter_2++;
			_isFlag_8 = true;
			int generation = ++_counter;
			int cmdIdx = commands.FindIndex((Dictionary<string, object> c) => Convert.ToString(c[indexKey]) == id73);
			if (isLastIndexChecked && cmdIdx >= 0)
			{
				for (int i = cmdIdx + 1; i < commands.Count; i++)
				{
					_setString_3.Add(Convert.ToString(commands[i][indexKey]));
				}
			}
			isLastIndexChecked = false;
			string shortId = string.IsNullOrEmpty(id73) ? "-" : (id73.Length > 6 ? id73.Substring(0, 6) : id73);
			UpdateProgress_43($"cs {shortId} n={_counter_2}");
			AsyncTaskMethodBuilder.Execute($"[Progress] update_progress config_stale i={id73} n={_counter_2}");
			BundleManager.Instance.Execute(() => UpdateProgress_40(id73, generation));
			return true;
		}

		private void UpdateProgress_40(string id73, int id48)
		{
			if (_isFlag_8 && id48 == _counter)
			{
				HashSet<string> hashSet = _setString_4;
				_isFlag_8 = false;
				hashSet.UnionWith(_setString_3);
				_setString_3.Clear();
				int num = Math.Max(0, commands.FindIndex((Dictionary<string, object> c) => Convert.ToString(c[indexKey]) == id73));
				string text = id73;
				if (string.IsNullOrEmpty(text))
				{
					text = "-";
				}
				else if (text.Length > 6)
				{
					text = text.Substring(0, 6);
				}
				object arg = commands.Count - num;
				UpdateProgress_43($"cr {text} pend={arg}");
				List<Dictionary<string, object>> list = commands;
				for (int count = num; count < list.Count; count = num)
				{
					HandlePv_3(GetDictionarystring_4(commands[num]));
					list = commands;
					num++;
				}
				isLastIndexChecked = true;
			}
		}

		private void UpdateProgress_41()
		{
			_counter++;
			HashSet<string> hashSet = _setString_3;
			_isFlag_8 = false;
			hashSet.Clear();
			_setString_4.Clear();
		}

		private static Dictionary<object, object> GetDictionarystring_4(Dictionary<string, object> objectVal15)
		{
			object raw = objectVal15[dataKey];
			if (raw is Dictionary<object, object> objDict)
			{
				return objDict;
			}
			if (raw is Dictionary<string, object> strDict)
			{
				return strDict.GetObject();
			}
			return new Dictionary<object, object>();
		}

		internal void UpdateProgress_42()
		{
			UpdateProgress_30();
			UpdateProgress_29();
		}

		internal bool CheckBool_6(string key52)
		{
			if (commands.Count > 0 && key52 != GetLvIndxKeyKey_2(AccountCreatedManager.Name))
			{
				if (commands.FindIndex((Dictionary<string, object> c) => c[indexKey].ToString() == key52) >= 0)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		internal bool CheckBool_7(string key52)
		{
			if (commands.Count == 0 && !string.IsNullOrEmpty(key52))
			{
				return key52 != GetLvIndxKeyKey_2(AccountCreatedManager.Name);
			}
			return false;
		}

		internal void HandleDrop(string key52)
		{
			string localIndex = GetLvIndxKeyKey_2(AccountCreatedManager.Name);
			bool matchesLocal = key52 == localIndex;
			int matchIdx = matchesLocal
				? ((commands.Count != 0) ? 0 : -1)
				: commands.FindIndex((Dictionary<string, object> c) => c[indexKey].ToString() == key52);
			string shortSrv = string.IsNullOrEmpty(key52) ? "-" : (key52.Length > 6 ? key52.Substring(0, 6) : key52);
			string shortCli = string.IsNullOrEmpty(localIndex) ? "-" : (localIndex.Length > 6 ? localIndex.Substring(0, 6) : localIndex);
			UpdateProgress_43($"lvi srv={shortSrv} cli={shortCli} pend={commands.Count} n={matchIdx}");
			_counter++;
			_isFlag_8 = false;
			_setString_3.Clear();
			_setString_4.Clear();
			if (matchIdx < 0 && commands.Count > 0)
			{
				UpdateProgress_44("drop");
				commands.Clear();
				HandlePrUpCmKeyCommandsCache_2();
			}
			else if (matchIdx >= 0)
			{
				int exactIdx = commands.FindIndex((Dictionary<string, object> c) => c[indexKey].ToString() == key52);
				int removeCount = (exactIdx == -1) ? matchIdx : (matchIdx + 1);
				for (int i = 0; i < removeCount; i++)
				{
					commands.RemoveAt(0);
				}
				if (commands.Count == 0)
				{
					HandlePrUpCmKeyCommandsCache_2();
				}
				else
				{
					for (int i = 0; i < commands.Count; i++)
					{
						HandlePv_3(GetDictionarystring_4(commands[i]));
					}
				}
			}
			else
			{
				commands.Clear();
				HandlePrUpCmKeyCommandsCache_2();
			}
			isLastIndexChecked = true;
		}

		internal void HandleLoginDrop()
		{
			UpdateProgress_43($"login drop pend={commands.Count}");
			_counter++;
			HashSet<string> hashSet = _setString_3;
			_isFlag_8 = false;
			hashSet.Clear();
			_setString_4.Clear();
			if (commands.Count > 0)
			{
				UpdateProgress_44("login_drop");
			}
			UpdateProgress_46();
			if (!string.IsNullOrEmpty(LastValidIndexFromServer))
			{
				HandleLvIndxKey(LastValidIndexFromServer);
			}
			isLastIndexChecked = true;
		}

		internal void UpdateProgress_43(string objectVal7)
		{
			Queue<string> queue = _queueString;
			double num = Time.realtimeSinceStartup;
			double count = default;
			double index = default;
			if (num >= 0.0)
			{
				if (num == 0.5 && num == 0.5)
				{
					count = index;
					if (((long)index & 1L) != 0L)
					{
						count++;
					}
				}
				else
				{
					count = Math.Floor(num + 0.5);
				}
			}
			else if (num == -0.5)
			{
				count = index;
				if (((long)index & 1L) != 0L)
				{
					count--;
				}
			}
			else
			{
				count = Math.Ceiling(num - 0.5);
			}
			queue.Enqueue($"{(int)count} {objectVal7}");
			Queue<string> queue2 = _queueString;
			Queue<string> queue3 = queue2;
			while (queue2.Count > 24)
			{
				queue3.Dequeue();
				queue3 = _queueString;
				queue2 = queue3;
			}
		}

		private void UpdateProgress_44(string progressRetreatTyp)
		{
			InhouseAnalytics.Instance.Execute6(GetString_4(progressRetreatTyp));
		}

		private string GetString_4(string progressRetreatTyp)
		{
			object[] array = new object[4] { progressRetreatTyp, null, null, null };
			string text = GetLvIndxKeyKey_2(AccountCreatedManager.Name);
			if (string.IsNullOrEmpty(text))
			{
				text = "-";
			}
			else if (text.Length > 6)
			{
				text = text.Substring(0, 6);
			}
			array[1] = text;
			array[2] = commands.Count;
			array[3] = string.Join(" | ", _queueString);
			string str = string.Format("{0} lvi={1} pend={2} | {3}", array);
			string result = str;
			if (str.Length > 1000)
			{
				result = str.Substring(str.Length - 1000);
			}
			_queueString.Clear();
			return result;
		}

		internal static string GetMessageKey(uint index2, bool flag12, Dictionary<string, object> objectVal24)
		{
			object value = null;
			string text = $"fail{index2} st={(flag12 ? 1 : 0)}";
			if (objectVal24 != null && objectVal24.TryGetValue("message", out value))
			{
				object obj = value;
				if (obj != null)
				{
					string str = Convert.ToString(obj);
					int length = str.Length;
					string name = " r=";
					if (length > 80)
					{
						str = str.Substring(0, 80);
					}
					text = text + name + str;
				}
			}
			return text;
		}

		private void UpdateProgress_45()
		{
			if (_cachedKey_4 != null)
			{
				InhouseAnalytics.Instance.Execute6(_cachedKey_4);
				_cachedKey_4 = null;
			}
		}

		private static string GetString_5(string id73)
		{
			if (string.IsNullOrEmpty(id73))
			{
				return "-";
			}
			if (id73.Length > 6)
			{
				return id73.Substring(0, 6);
			}
			return id73;
		}

		private static string GetDictionaryobject_2(Dictionary<object, object> parameters3)
		{
			object value = null;
			object value2 = null;
			object value3 = null;
			if (parameters3 != null && parameters3.TryGetValue(idKey, out value))
			{
				if (parameters3.TryGetValue(parametersKey, out value2))
				{
					object obj = value2;
					if (obj is Dictionary<string, object>)
					{
						if (obj != null && ((Dictionary<string, object>)obj).TryGetValue("c", out value3))
						{
							object rawObj = value3;
							if (rawObj is List<Dictionary<object, object>>)
							{
								object entryObj = rawObj;
								if (rawObj != null)
								{
									object arg = value;
									string separator = ",";
									string format = "{0}[{1}]";
									Func<Dictionary<object, object>, object> selector = (Dictionary<object, object> c) =>
									{
										object value4 = null;
										bool flag = c.TryGetValue(idKey, out value4);
										return (!flag) ? "?" : ((string)value4);
									};
									IEnumerable<object> values = ((IEnumerable<Dictionary<object, object>>)entryObj).Select(selector);
									return string.Format(format, arg, string.Join(separator, values));
								}
							}
						}
					}
				}
				return Convert.ToString(value);
			}
			return "?";
		}

		internal void UpdateProgress_46()
		{
			commands.Clear();
			_setString_2.Clear();
			HandlePrUpCmKeyCommandsCache_2();
		}

		private void UpdateProgress_47(string key52)
		{
			int num = commands.FindIndex((Dictionary<string, object> c) => c[indexKey].ToString() == key52);
			if (num >= 0)
			{
				commands.RemoveAt(num);
				HandlePrUpCmKeyCommandsCache_2();
			}
		}

		private string GetLcnKeyKey(string key59)
		{
			string text = key59;
			if (text == null)
			{
				text = string.Empty;
			}
			return "lcnKey-" + text;
		}

		private string GetLvIndxKeyKey(string key59)
		{
			string text = key59;
			if (text == null)
			{
				text = string.Empty;
			}
			return "lvIndxKey-" + text;
		}

		public string GetLvIndxKeyKey_2(string key59)
		{
			string text = key59;
			if (!isInitLastValidIndex)
			{
				if (text == null)
				{
					text = string.Empty;
				}
				_lastValidIndex = Storager.GetString2("lvIndxKey-" + text);
				isInitLastValidIndex = true;
			}
			return _lastValidIndex;
		}

		public void HandleLvIndxKey(string id73)
		{
			_lastValidIndex = id73;
			string text = AccountCreatedManager.Name;
			if (text == null)
			{
				text = string.Empty;
			}
			Storager.Execute2("lvIndxKey-" + text, _lastValidIndex);
			isInitLastValidIndex = true;
		}

		internal void HandleIndex(Dictionary<string, object> objectVal21)
		{
			string text = null;
			string id146 = null;
			string ValueN2 = null;
			if (objectVal21 != null)
			{
				bool flag = objectVal21.IsValid<string>("index", out id146);
				string str = (flag ? id146 : null);
				LastValidIndexFromServer = str;
				text = ((!objectVal21.IsValid<string>("device_id", out ValueN2)) ? string.Empty : ValueN2);
			}
			else
			{
				LastValidIndexFromServer = null;
			}
			DeviceOfLastValidIndexFromServer = text;
			LastDeviceIdUpdated = true;
			if (ProgressUpdater.OnCommandsSent != null)
			{
				ProgressUpdater.OnCommandsSent();
			}
		}

		private void UpdateProgress_48()
		{
			UpdateProgress_46();
			UpdateProgress_49();
		}

		private void UpdateProgress_49()
		{
			_field_7.Clear();
			_field_6.Clear();
			UpdateIDictionarystring(_mapStringObject, null);
		}

		private void UpdateProgress_50(string id73, string key19)
		{
			if (_field_6.ContainsKey(id73))
			{
				_field_6[id73].ForEach((string key54) =>
				{
					_field_7.Remove(key54);
				});
				_field_6.Remove(id73);
			}
			_field_7.Remove(id73);
		}

		private void UpdateProgress_51(string key27)
		{
			if (!_field_7.ContainsKey(key27))
			{
				return;
			}
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			Dictionary<int, object[]> dictionary2 = new Dictionary<int, object[]>();
			using (Dictionary<ProgressLoadService, string[]>.Enumerator enumerator = _field_7[key27].GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<ProgressLoadService, string[]> current = enumerator.Current;
					ProgressLoadService key = enumerator.Current.Key;
					KeyValuePair<ProgressLoadService, string[]> keyValuePair = current;
					int key2 = key.GetInt();
					object[] array = new object[3];
					ProgressLoadService key3 = keyValuePair.Key;
					string[] value = keyValuePair.Value;
					ProgressLoadService progressLoadService2 = key3;
					string GetObject = value[0];
					array[0] = progressLoadService2.GetObject(GetObject);
					string getObject2 = value[1];
					array[1] = progressLoadService2.GetObject(getObject2);
					array[2] = value[2];
					dictionary2[key2] = array;
				}
			}
			Dictionary<object, object> dictionary3 = dictionary;
			dictionary3[key27] = dictionary2;
			Singleton<WebSocketManager>.Instance.Send(ServerEventNames.LoggingSlotFail, dictionary3);
		}

		private void HandleId(Dictionary<string, object> objectVal24, Dictionary<object, object> progressHelper)
		{
			if (Defs.IsEnabled)
			{
				UnityEngine.Debug.LogError(string.Format("[{0}] update progress ID={1}({2}) was failed by server. Game will be reloaded. See full log below.{3}", GetType().Name, (CommandsID)progressHelper["id"], progressHelper["id"], Environment.NewLine) + "Request: " + Environment.NewLine + BestHTTP.JSON.Json.Encode(progressHelper) + Environment.NewLine + "Response: " + Environment.NewLine + BestHTTP.JSON.Json.Encode(objectVal24) + Environment.NewLine);
			}
		}

		private void UpdateDictionaryobject_4(Dictionary<object, object> parameters3)
		{
			if (parameters3 != null && parameters3.ContainsKey(idKey))
			{
				int item = Convert.ToInt32(parameters3[idKey]);
				if (_listItem.Contains((CommandsID)item))
				{
					_field_5.Enqueue(parameters3);
					HandleNotSlotCommandsStorageKeyCommand(AccountCreatedManager.Name);
				}
			}
		}

		private void HandleNotSlotCommandsStorageKeyCommand(string key59)
		{
			string text = key59;
			if (text == null)
			{
				text = string.Empty;
			}
			Storager.Execute2("NotSlotCommandsStorageKey-commands-cache-" + text, Rilisoft.MiniJson.Json.Serialize(_field_5.ToList()));
		}

		private void HandleNotSlotCommandsStorageKeyCommand_2(string key59)
		{
			_field_5.Clear();
			if (key59.IsValid2())
			{
				return;
			}
			object parsed = Rilisoft.MiniJson.Json.Deserialize(Storager.GetString("NotSlotCommandsStorageKey-commands-cache-" + (key59 ?? string.Empty), "[]"));
			if (!(parsed is List<object> list) || list.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] is Dictionary<object, object> objDict)
				{
					_field_5.Enqueue(objDict);
				}
				else if (list[i] is Dictionary<string, object> strDict)
				{
					_field_5.Enqueue(strDict.GetObject());
				}
			}
		}

		private void HandleNotSlotCommandsStorageKeyCommand_3()
		{
			if (!AuthSceneController.IsEnabled)
			{
				return;
			}
			bool? flag = ProgressErrCodeManager.Bool;
			bool? isValid = flag;
			if (!flag.HasValue || !ProgressErrCodeManager.Bool.Value)
			{
				UpdateSnapshotCause(SnapshotCause.SendWaitingNotSlotCommands);
				Queue<Dictionary<object, object>> queue = _field_5;
				while (queue.Count > 0)
				{
					Dictionary<object, object> objectVal23 = _field_5.Dequeue();
					AddPurhasedGadget(SuffixCommandIndex, objectVal23);
					queue = _field_5;
				}
				if (_cachedKey_4 != null)
				{
					InhouseAnalytics.Instance.Execute6(_cachedKey_4);
					_cachedKey_4 = null;
				}
				UpdateProgress_19();
				UpdateDictionarystring_8();
				string text = AccountCreatedManager.Name;
				if (text == null)
				{
					text = string.Empty;
				}
				Storager.Execute2("NotSlotCommandsStorageKey-commands-cache-" + text, Rilisoft.MiniJson.Json.Serialize(_field_5.ToList()));
			}
		}

		private bool CheckBool_8(int id83)
		{
			return CheckBool_5(null, id83);
		}

		internal static int Getref(int id149, ref ParentData P_1)
		{
			int num = id149;
			int[] array = P_1.parent;
			int[] array2 = array;
			while (array[num] != num)
			{
				int count = array2[array2[num]];
				int index = num;
				num = count;
				array2[index] = count;
				array2 = P_1.parent;
				array = array2;
			}
			return num;
		}

		internal static void Updateref(int id149, int id140, ref ParentData P_2)
		{
			int num = id140;
			int count = id149;
			int[] array = P_2.parent;
			int[] array2 = array;
			while (array[count] != count)
			{
				int index = array2[array2[count]];
				int val = count;
				count = index;
				array2[val] = index;
				array2 = P_2.parent;
				array = array2;
			}
			int[] array3 = P_2.parent;
			while (array2[num] != num)
			{
				int total = array3[array3[num]];
				int offset = num;
				num = total;
				array3[offset] = total;
				array3 = P_2.parent;
				array2 = array3;
			}
			if (count != num)
			{
				P_2.parent[Math.Max(count, num)] = Math.Min(count, num);
			}
		}

		private bool CheckDictionarystring_2(Dictionary<string, object> objectVal18)
		{
			return _setString_2.Contains(Convert.ToString(objectVal18[indexKey]));
		}

		private void UpdateProgress_52(string id73)
		{
			_field_2.Remove(id73);
		}

		private void UpdateProgress_53(string key54)
		{
			_field_7.Remove(key54);
		}

		#endregion
	}
}