using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Kernys.Bson;

public class World : Il2CppSystem.Object
{
	[StructLayout(LayoutKind.Explicit)]
	public struct ReviveKey
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_pos;

		private static readonly System.IntPtr NativeFieldInfoPtr_type;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector2i_LayerType_0;

		[FieldOffset(0)]
		public Vector2i pos;

		[FieldOffset(8)]
		public ReviveData.LayerType type;

		static ReviveKey()
		{
			Il2CppClassPointerStore<ReviveKey>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<World>.NativeClassPtr, "ReviveKey");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReviveKey>.NativeClassPtr);
			NativeFieldInfoPtr_pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReviveKey>.NativeClassPtr, "pos");
			NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReviveKey>.NativeClassPtr, "type");
			NativeMethodInfoPtr__ctor_Public_Void_Vector2i_LayerType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReviveKey>.NativeClassPtr, 100675053);
		}

		[CallerCount(0)]
		public unsafe ReviveKey(Vector2i pos, ReviveData.LayerType type)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&pos);
			*(ReviveData.LayerType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &type;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Vector2i_LayerType_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public unsafe Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReviveKey>.NativeClassPtr, (System.IntPtr)(nint)Unsafe.AsPointer(ref this)));
		}
	}

	public enum BlockClass
	{
		GroundGeneric,
		GroundSoft,
		GroundHard,
		GroundMining,
		GroundVegetation,
		GroundIndestructible,
		WeaponGeneric,
		WeaponBlade,
		WeaponPickaxe,
		WeaponGun,
		WeaponPickaxePoor,
		WeaponPickaxeGood,
		WeaponPickaxeEpic
	}

	public enum BlockMaterialClass
	{
		Generic,
		Metal,
		Stone,
		Wood,
		Ground,
		Tree,
		Indestructible,
		Cow,
		Sheep,
		Chicken,
		HardStone,
		EventItemStPatricks,
		Gooey,
		EventItemSummer,
		Sauna,
		Crystal,
		END_OF_ENUM
	}

	public enum BlockType
	{
		None,
		SoilBlock,
		CaveWall,
		Bedrock,
		Granite,
		Sand,
		SandStone,
		Lava,
		Marble,
		Obsidian,
		Grass,
		Rose,
		Sunflower,
		Lily,
		Blueberry,
		MetalPlate,
		WoodenPlatform,
		Ice,
		Water,
		GreyBrick,
		RedBrick,
		YellowBrick,
		WhiteBrick,
		BlackBrick,
		WoodWall,
		WoodBlock,
		WoodenBackground,
		JungleGrass,
		MetalPlatform,
		Microwave,
		WoodenTable,
		Brazier,
		WindowFrame,
		GreenJello,
		YellowJello,
		BlueJello,
		RedJello,
		Tree,
		BasicFace,
		BasicEyebrows,
		BasicEyeballs,
		BasicPupil,
		BasicMouth,
		BasicLegs,
		BasicTorso,
		BasicTopArm,
		BasicBottomArm,
		BasicEyelashes,
		PantsBatman,
		ShoesBatman,
		WeaponClaymore,
		WeaponExecutionerAxe,
		WeaponKatana,
		WeaponPickAxe,
		WeaponPitchFork,
		WeaponShortSword,
		WeaponSpartanSword,
		WeaponWalkingCane,
		WeaponGunBeretta,
		SandyCaveWall,
		LunarSoil,
		MoonRock,
		MoonBackground,
		MartianSoil,
		MartianRock,
		MartianBackground,
		MagicStuff,
		QuickSand,
		RedWallpaper,
		RedBlock,
		YellowBlock,
		BlueBlock,
		WhiteBlock,
		BlackBlock,
		Sign,
		Mushroom,
		Door,
		StoneBackground,
		WoodPanel,
		LavaLamp,
		SmallChest,
		GreenBlock,
		PurpleBlock,
		OrangeBlock,
		LightBlueBlock,
		GreyBlock,
		PinkBlock,
		FlowerWallpaper,
		WoodenChair,
		Pineapple,
		Corn,
		Lantern,
		ClassicPainting,
		RubberDuck,
		IronBlock,
		ClearJello,
		Fireplace,
		ClayPot,
		Armchair,
		GlassDoor,
		FloorLamp,
		FruitTray,
		BrownBlock,
		Strawberry,
		Shoji,
		GardenGnome,
		Oven,
		Cabinet,
		OldTV,
		SpikeTrap,
		EntrancePortal,
		FireTrap,
		LEDSign,
		DungeonWall,
		DungeonDoor,
		RedBrickWallpaper,
		BrownBrickWallpaper,
		YellowBrickWallpaper,
		ClownWallpaper,
		IllusorySoilBlock,
		HugeMetalFan,
		Shrubbery,
		Tapestry,
		CastleWallpaper,
		CastleWall,
		CastleDoor,
		IronChandelier,
		Throne,
		GreekColumn,
		Fountain,
		Torch,
		TileWhite,
		Stereos,
		ExtraSpeaker,
		HotTub,
		Safe,
		ATM,
		CubistPainting,
		ModernPainting,
		ImperialWallpaper,
		GoldenToilet,
		ModernSculpture,
		GoldBlock,
		BlackLeatherChair,
		SellOMat,
		LightBlueWallpaper,
		Hummer,
		Sandbag,
		ArmyTent,
		PlywoodWallpaper,
		BarbedWire,
		Tracktor,
		Wheat,
		Scarecrow,
		BarnWall,
		BarnDoor,
		PicketFence,
		Hayblock,
		ShirtBatman,
		MaskBatman,
		CapeBatman,
		PantsSweat,
		ShoesBrown,
		ShoesRubberBootsYellow,
		GlassesBasic,
		GlassesNerdy,
		GlassesRed,
		GlassesWhite,
		GlassesSunBasic,
		BeardBasic,
		BeardGoatee,
		BeardLong,
		BeardBlack,
		HatAcademic,
		HatCapBlue,
		HatCapGreen,
		HatCapPink,
		HatCapRed,
		HatCapWhite,
		MaskExecutioner,
		HatFireFighter,
		HatGolfBeret,
		MaskMedievalKnight,
		HatNavy,
		HatNurse,
		MaskPaperBagBrown,
		HatPolice,
		MaskSkimask,
		HatSombrero,
		HatStetson,
		HatStrawHat,
		HatTennisHeadband,
		HatTopHat,
		HatWoolcapGreen,
		HairBeadedBlack,
		HairBradedBlack,
		HairLongBlonde,
		HairLongBrown,
		HairLongGolden,
		HairLongPink,
		HairLongCurlyBrown,
		HairPigtailRed,
		HairPunkBlue,
		HairAfroDark,
		HairArchyGrey,
		HairBuzzCutBrown,
		HairCasualBrown,
		HairClownRed,
		HairPonytailBrown,
		HairSideyBlack,
		HairSpikyBlack,
		HairSpikyBrown,
		ShirtTBlack,
		ShirtTSkullRed,
		CapeSparta,
		WingsDemon,
		WeaponGunRevolver,
		WeaponGunAK47,
		Chicken,
		Cow,
		Sheep,
		ScifiPanel1,
		ScifiPanel2,
		ScifiPanel3,
		ScifiBackground1,
		ScifiBackground2,
		ScifiLights,
		ScifiDoor,
		ScifiGenerator,
		ScifiCrate,
		ScifiTable,
		HauntedMirror,
		Chains,
		CandleStand,
		Gravestone,
		SlimeBackground,
		Diploma,
		WireFence,
		WoodenBarrel,
		MetalBarrel,
		WindowFrameWooden,
		YardLamp,
		Bookshelf,
		GreyBrickWallpaper,
		RustyPlate,
		JunkBackground,
		FireBarrel,
		JunkBlock,
		WastelandWall,
		BulletRiddledWall,
		RustyBackground,
		DeadTree,
		RadioactiveBarrel,
		UraniumBlock,
		WindowFrameBroken,
		DottedPinkBlock,
		SheetMetalBlack,
		SheetMetalDirty,
		FishBowl,
		PurpleJello,
		CircuitBoard,
		StarryWallpaper,
		ManekiNekoR,
		Bed,
		BookPodium,
		Gargoyle,
		Fridge,
		Coffin,
		WindowFrameTinted,
		WallpaperTorn,
		WoodenBackgroundLight,
		NoteBoard,
		GlassDoorTinted,
		Dice,
		Gramophone,
		GlassCabinet,
		BarStool,
		HelloBot,
		WatermelonBlock,
		ArrowSign,
		StopSign,
		PlayNoteA,
		PlayNoteASharp,
		PlayNoteB,
		PlayNoteC,
		PlayNoteCSharp,
		PlayNoteD,
		PlayNoteDSharp,
		PlayNoteE,
		PlayNoteF,
		PlayNoteFSharp,
		PlayNoteG,
		PlayNoteGSharp,
		RatingBoard,
		MagicCauldron,
		VortexPortal,
		GlassBlock,
		Fishtank,
		FlatScreenTV,
		WaterBed,
		IronFence,
		CactusBlock,
		PottedPlant,
		SkullBlock,
		DiscoBall,
		AmateurRadio,
		DeskTopPC,
		MetalChairYellow,
		MetalChairBlue,
		MetalChairRed,
		MetalChairPink,
		MetalChairGreen,
		TVChair,
		Sargophagus,
		TrashCan,
		HeartDecoration,
		OpenSign,
		DecorativeSword,
		MarbleFireplace,
		Bat,
		Bathtub,
		ParrotCage,
		StainedGlassWindow,
		Mailbox,
		FireHydrant,
		SwingChair,
		MirrorWardrobe,
		SuitOfArmor,
		SteelBlock,
		Portal,
		CeilingLampWhite,
		Fungi,
		CatDecoration,
		WallpaperWhiteStriped,
		CoatRack,
		DiscoBlock,
		Whiteboard,
		MammothIceBlock,
		PosterHeavyMetal,
		MakeupTable,
		MetalTableRound,
		Wardrobe,
		CoatRackSheriff,
		EndLavaRock,
		EndLava,
		TightsRed,
		TailTiger,
		ShirtFlash,
		ShirtHeart,
		PantsCamo,
		HatWolf,
		DressPink,
		ShoesLightBlue,
		ShoesLoafers,
		CoatLong,
		PantsSaggy,
		ShoesUggBoots,
		DressWhite,
		ShirtSweaterWhite,
		JacketBlack,
		ShoesGroxsYellow,
		ShirtJerseyPurple,
		ShoesFootwraps,
		HatFedoraGreen,
		PantsLeatherBlack,
		PantsShortsJean,
		PantsJeansGreen,
		GlovesWhite,
		HatFedoraRed,
		CoatRain,
		SuitOnepiece,
		HatHardHat,
		ShirtSoccer,
		ShirtAdventurer,
		PantsAdventurer,
		ShoesAdventurer,
		PantsSoccer,
		NoseClown,
		PantsCargo,
		PantsJeansRed,
		ShoesOnepiece,
		ShoesSneakersRed,
		EarPointy,
		HeadphonesBlack,
		HairBlue,
		HairLongBlack,
		HatAdventurer,
		BeardMoustache,
		MaskCarneval,
		MaskDevil,
		GlassesMirrorShades,
		GlassesSkiGogglesWhite,
		SuitToga,
		HatFedoraBlack,
		HatHeadScarfLightBlueHead,
		MaskMime,
		HatGlassHelmet,
		GloveMittensPink,
		SuitScifi,
		ShirtJerseyGreen,
		ShirtTSkullBlack,
		HairPunkGreen,
		DressLongBlue,
		TightsWhite,
		SuitClown,
		ShirtDressWhite,
		ShirtBlouseRed,
		ShoesBallerinaWhite,
		SkirtGreen,
		SkirtRed,
		LockSmall,
		LockMedium,
		LockLarge,
		LockWorld,
		LockGold,
		LockDiamond,
		LockClan,
		HatCapWoolWhite,
		WorldKey,
		CheckPoint,
		BonusBox1,
		BonusBox2,
		BonusBox3,
		BonusBoxVIP1,
		PennantBlack,
		SnowBlock,
		IceBackground,
		ShoesBallerinaRed,
		ShoesBallerinaBlack,
		JacketSuede,
		DressSkaterYellow,
		PantsJeansGanstaBaggy,
		ShoesBasketballGansta,
		ShirtJerseyGanstaRed,
		NeckChainGanstaGold,
		SkirtFarmDenim,
		SuitFarmOveralls,
		ShirtFarmPlaidRed,
		WeaponSickleFarm,
		WeaponMicrophoneGansta,
		GlovesRingGanstaBlin,
		PantsLeatherMedievalBrown,
		TunicMedievalExecutioners,
		TunicMedievalLords,
		ShirtMedievalPeasantRags,
		ShirtMedievalRingMail,
		CapeMedievalLords,
		GlovesMittensWoolWhite,
		ShirtWoolWhite,
		GloveClown,
		ShoesClown,
		PantsMedievalLords,
		BonusArrowSign,
		Buzzsaw,
		BonusBlackBackground,
		BonusBlackBlock,
		BonusBlackBlockHole,
		BonusBlackPillar,
		BonusBoxVIP2,
		BonusBoxVIP3,
		BonusConcreteBackground,
		BonusConcreteGrey,
		BonusCushionBackground1,
		BonusCushionBackground2,
		BonusDarksBackground,
		BonusFenceLeft,
		BonusFenceMiddle,
		BonusFenceRight,
		BonusGrandPrize,
		BonusLightbarsBackground,
		BonusLightCeiling,
		BonusLightWall,
		BonusNumber1,
		BonusNumber2,
		BonusNumber3,
		BonusNumber4,
		BonusNumber5,
		BonusRailing,
		BonusRedBackground1,
		BonusRedBackground2,
		BonusShinyBlock,
		BonusSign,
		BonusStarsBackground,
		BonusVioletBlock,
		BonusBlueBackground1,
		BonusBlueBackground2,
		BonusVioletBackground1,
		BonusVioletBackground2,
		BonusOrangeBackground1,
		BonusOrangeBackground2,
		BonusBlueDotBlock,
		BonusVioletDotBlock,
		BonusPlatform,
		Egg,
		PotionMilk,
		TileRed,
		TileOrange,
		TileYellow,
		TilePink,
		TileBlue,
		TileGreen,
		TileGlass,
		ArmChairLeopard,
		CountryBlockBrazil,
		CountryBlockDenmark,
		CountryBlockFinland,
		CountryBlockFrance,
		CountryBlockGermany,
		CountryBlockItaly,
		CountryBlockNorway,
		CountryBlockRussia,
		CountryBlockSpain,
		CountryBlockSweden,
		CountryBlockUK,
		ClassicSculpture,
		JumpsuitMale,
		CastleWallBackground,
		Underwear,
		FarmFence,
		OrbDesertBackground,
		OrbForestBackground,
		OrbIceBackground,
		OrbNightBackground,
		OrbSpaceBackground,
		OrbStarBackground,
		TutorialBot,
		JumpsuitFemale,
		HatJumpsuitMale,
		HatJumpsuitFemale,
		BonusBigSign001,
		BonusBigSign002,
		BonusBigSign003,
		BonusBigSign004,
		BonusBigSign005,
		BonusBigSign006,
		BonusBigSign007,
		BonusGrandPrizeLowerLeft,
		BonusGrandPrizeLowerRight,
		BonusGrandPrizeUpperLeft,
		BonusGrandPrizeUpperRight,
		HatSanta,
		HairSanta,
		ShoesSanta,
		PantsSanta,
		ShirtSanta,
		BeardSanta,
		MaskAlien1,
		MaskAlien2,
		SuitAlien1,
		SuitAlien2,
		ShirtHospitalGown,
		ShoesSneakersPink,
		ShoesSneakersGreen,
		ShirtTanktopGreen,
		ShirtTanktopBlack,
		TightsBlack,
		HatHeadScarfBlack,
		HatHeadScarfRed,
		ShirtBlouseOrange,
		ShoesSuitAlien1,
		ShoesSuitAlien2,
		SkirtMaxiYellow,
		DressMaxiLightGreen,
		DressDecoMaxiLightGreen,
		DressDecoLongBlue,
		HatSlouchyBeanieGrey,
		HeadphonesRed,
		HeadphonesBlue,
		PinkJello,
		LightBlueJello,
		GlowingContainer,
		GlassesNerdyPurple,
		EarringsGold,
		CapeGreen,
		DressDecoSkaterYellow,
		GloveSuitAlien1,
		GloveSuitAlien2,
		WeaponGlowStickRed,
		WeaponGlowStickBlue,
		WeaponGlowStickGreen,
		HairBuzzCutWhite,
		HairLongOrange,
		HairBlondeSpiky,
		HairPonytailBlonde,
		GloveLeather,
		DressDecoWhite,
		WingsPixie,
		MiniatureSpaceship,
		ScifiCratePile,
		ScifiComputer,
		BonusDoorVIP,
		HairAdminJaakko,
		JacketAdminJaakko,
		PantsJeansAdminJaakko,
		ShoesSneakersAdminJaakko,
		WeaponKatanaAdminJaakko,
		BackKatanaNoHiltAdminJaakko,
		GlassesAdminJaakko,
		WeaponSantaCane,
		HeadphonesAdminJaakko,
		DaHoodSign,
		PileOfMoney,
		DollarsBackground,
		MoneyBackground,
		RedVelvetBackground,
		BlingBlingBlock,
		BackKatanaHiltAdminJaakko,
		ShoesRubberBootsRed,
		WingsDarkPixie,
		ContactLensesRed,
		GlassesScifi,
		StrawberryBlock,
		PineappleBlock,
		KiwiBlock,
		ShoesAdminCommander,
		GlovesAdminCommander,
		SuitAdminCommander,
		HatHelmetVisorUpAdminCommander,
		HatHelmetVisorDownAdminCommander,
		GloveMittensRed,
		GloveMittensGreen,
		PantsElf,
		ShoesElf,
		HatElf,
		CoatElf,
		CandyCaneBlock,
		GingerbreadBlock,
		HollyWreath,
		Snowman,
		ChristmasRibbonGreen,
		ChristmasRibbonRed,
		ChristmasTree,
		WinterBells,
		ChristmasWallpaperRed,
		ChristmasWallpaperBlue,
		PantsKrampus,
		ShoesKrampus,
		HairKrampus,
		HatHornsKrampus,
		ReindeerLights,
		ChristmasLights,
		CoatKrampus,
		ScarfRed,
		ScarfGreen,
		EarMuffsRed,
		Icicles,
		WeaponCandyCane,
		CapeFrost,
		HatchWooden,
		HatchMetal,
		Skulls,
		Spider,
		AlienEye,
		StitchedSkinBlock,
		GhostBackground,
		GutsBackground,
		CloudPlatform,
		ShirtHoodieGrey,
		DressSkaterLightBlue,
		GlassesEyepatch,
		CapeTowel,
		GlassesScifiRed,
		GlassesScifiGreenVIP,
		GlassesMonocle,
		WeaponShortSwordGolden,
		WeaponFlameSword,
		WeaponSwordAdminMidnightWalker,
		SuitAdminMidnightWalker,
		CandyBlockGreen,
		CandyBlockRed,
		CandyBlockPink,
		CandyBlockBlue,
		CandyBlockCyan,
		CandyBlockYellow,
		CandyWatermelonBlock,
		CandySpiralBlock,
		MilkChocolateBlock,
		DarkChocolateBlock,
		CandyLaceBackground,
		ChocolateBackground,
		Cake,
		LiquorishBlock,
		CandyBackground,
		DarkChocolateDecoratedBlock,
		MaskRobbers,
		ShirtPonchoLightGreen,
		SuitJumpPrison,
		HatCandyKing,
		HatWinterPurple,
		HatWonky,
		MaskTeddyPink,
		MaskTeddyBlue,
		PantsShortsLove,
		DressBallerina,
		ShoesBallerinaLacedPink,
		ShoesLeisure,
		PantsLeisure,
		ShirtLeisure,
		PantsCandyShorts,
		ShoesChoco,
		ShoesCandyShoes,
		WeaponLollipop,
		ShoesHeffnerSlippers,
		BeardMoustachePink,
		HairCottonCandy,
		HeartBlock,
		GummyBearOrange,
		GummyBearGreen,
		GummyBearRed,
		OrbCandyBackground,
		CandyPillar,
		CoatHeffner,
		HairHairbandBlack,
		HeartWallpaper,
		DressCocktailBubblegum,
		ShoesBubbleGum,
		NeckRedRubyAdminEndless,
		HairAdminEndless,
		CoatAdminEndless,
		MaskAdminEndless,
		SuitTeddyPink,
		SuitTeddyBlue,
		ShoesTeddyPink,
		ShoesTeddyBlue,
		WingsCherubPink,
		SuitOverallsCandy,
		WeaponCandySceptre,
		GlassesSunHeart,
		CoatCandy,
		HairPonytailRed,
		HairLongPurple,
		WeaponAdminBanHammer,
		PantsCamoBlue,
		HatSlouchyBeanieBlue,
		ShoesSneakersWhite,
		ShirtJerseyYellow,
		CoatRainBlue,
		ShirtTSkullBlue,
		ShirtTanktopBlue,
		SkirtYellow,
		HatStetsonBeige,
		ShirtTGrey,
		CapeAchievementBlue,
		AchievementMedalBronze,
		AchievementMedalSilver,
		AchievementMedalGold,
		AchievementGobletBronze,
		AchievementGobletSilver,
		AchievementGobletGold,
		MaskPlagueDoc,
		PotOfGems,
		CloverLeafBackground,
		IrishBalloons,
		LuckyHorseshoe,
		CloverLeafBlock,
		GreenGiftwrapBackground,
		PennantGreen,
		MushroomGreen,
		RainbowBackground,
		LeprechaunGnome,
		GoldenHorseshoe,
		LuckyCloverLeaf,
		PotOfGold,
		WindowClover,
		HairAdminDev,
		PantsSpandexGreen,
		GlovesWristbandStPaddy,
		HatStetsonGreen,
		HairBobstyleGreen,
		DressIrishMaid,
		HatTophatIrish,
		CoatLeprechaun,
		PantsLeprechaun,
		ShoesLeprechaun,
		CoatGnome,
		PantsShortsGnome,
		GlassesRoundGlassesGreen,
		ScarfIrish,
		HairStPaddy,
		BeardStPaddy,
		ShoesGnome,
		HatStPaddy,
		WeaponFluteStPaddy,
		IrishPennantString,
		InfluencerWickerHat,
		QuestNPC,
		CloverLeaf,
		WeaponSwordGallowglass,
		HatBowlerLeprechaun,
		WeaponStickLeprechaun,
		CapeLeprechaunCape,
		WingsCloverWings,
		MaskIrishCharm,
		NeckLuckyCharm,
		WeaponGuitarAdminDev,
		BeardAdminDev,
		LockPlatinum,
		HatHelmetLion,
		HatCapBlack,
		HatTophatDecoBlack,
		HatBunnyEarsPink,
		EasterBlockBlue,
		EasterBlockGreen,
		EasterBlockPurple,
		EasterBlockRed,
		EasterBlockYellow,
		EasterSpheresBackground,
		EasterStripesBackground,
		EasterTilesBackground,
		EasterEggDecorationOrange,
		EasterEggDecorationBlue,
		EasterEggDecorationViolet,
		EasterEggBasket,
		EasterEggTrophy,
		WaterColorBlock,
		BunnyPlushToy,
		ChickPlushToy,
		Serpentine,
		SerpentineAndEggs,
		TailEasterBunny,
		NoseEasterBunny,
		WeaponAxeEaster,
		ShoesEasterBunny,
		ShardGreen,
		ShardRed,
		ShardBlue,
		ShardYellow,
		ShardOrange,
		ShardClear,
		ShardPink,
		ShardGrey,
		ShardAir,
		ShardFire,
		ShardWater,
		ShardEarth,
		ShardSpirit,
		ShardElectro,
		ShardSilicon,
		ShardDoom,
		ShardAmber,
		ShardPixie,
		ShardCircuit,
		ShardMagic,
		ShardFusion,
		ShardEaster,
		ShardNightmare,
		ShardHeart,
		Replicator,
		OrbHalloweenTowerBackground,
		BlueprintHatHelmetVisorPWR,
		BlueprintGlovesPWR,
		BlueprintShoesPWR,
		BlueprintSuitPWR,
		BlueprintWeaponSwordLaserGreen,
		BlueprintWeaponSwordLaserRed,
		BlueprintWeaponSwordLaserBlue,
		BlueprintOrbSpaceBackground,
		BlueprintCapeDark,
		BlueprintMaskBunnyDark,
		BlueprintSuitBunnyDark,
		BlueprintShoesBunnyDark,
		BlueprintMaskTiki,
		BlueprintJetPackPlasma,
		BlueprintNecklaceGlimmer,
		BlueprintWeaponSwordFlaming,
		HatHelmetVisorPWR,
		GlovesPWR,
		ShoesPWR,
		SuitPWR,
		WeaponSwordLaserGreen,
		WeaponSwordLaserRed,
		WeaponSwordLaserBlue,
		CapeDark,
		MaskBunnyDark,
		SuitBunnyDark,
		ShoesBunnyDark,
		MaskTiki,
		JetPackPlasma,
		NecklaceGlimmer,
		ShirtHoodieSupport,
		WingsDragonBlue,
		JetPackSoda,
		LockWorldDark,
		MaskChick,
		SuitChick,
		ShoesChick,
		MaskBunnyGreen,
		SuitBunnyGreen,
		ShoesBunnyGreen,
		HairChick,
		CapeEasterWitch,
		HatBunnyEars,
		MaskEggDetector,
		HatEasterWitchHeadScarf,
		WeaponEasterBranch,
		ShoesEasterWitch,
		DressEasterWitch,
		WeaponEasterWitchBroom,
		GlovesSkiGlovesGreen,
		ShoesSkiBoots,
		SuitOverallsSkiSuitRetro,
		HairSkimaskedBlonde,
		HairSkimaskedBrown,
		HairSkimaskedBlack,
		HairFringeSpikyBrown,
		ContactLensesBlue,
		ContactLensesGreen,
		ContactLensesGold,
		ContactLensesBrown,
		ContactLensesSilver,
		ContactLensesPurple,
		ContactLensesWhite,
		ContactLensesPink,
		ContactLensesTurquoise,
		HairUndercutLongBlonde,
		HairUndercutLongBrown,
		HairUndercutLongBlack,
		HairUndercutLongRed,
		HairUndercutWavyBrown,
		HairUndercutWavyReddish,
		HairUndercutWavyBlack,
		HairUndercutWavyBlonde,
		HairRockaBillyBlack,
		HairJPopRed,
		HairJPopBlue,
		HairJPopPurple,
		HairJPopGreen,
		HairAfroBrown,
		HairAfroBlack,
		HairAfroReddish,
		HairCurlyCurtainsBlonde,
		HairCurlyCurtainsBlack,
		HairCurlyCurtainsBrown,
		HairEmoBlack,
		GlovesRingFrost,
		GlovesRingGoblin,
		HairPuffyBlue,
		HairPuffyRed,
		HairSideyBrown,
		HairSiippaLongBrown,
		HairSiippaLongBlack,
		HairSiippaLongRed,
		HairZefBlonde,
		HairZefBrown,
		HairSpikyPunkBlue,
		HairSpikyPunkRed,
		HairMohawkGreen,
		HairMohawkRed,
		HairLongArchyBlonde,
		HairLongArchyRed,
		HairFringeSpikyBlonde,
		HairFringeSpikyBlack,
		HairFringeSpikyPink,
		Deflector,
		PinballBumper,
		SpringBoard,
		TrapdoorMetalPlatform,
		PoisonTrap,
		Elevator,
		SpikeBall,
		ShootingLaser,
		TeslaSphere,
		MovingPlatform,
		PressurePlate,
		ForceField,
		GlueBlock,
		GiftBox,
		ScoreBoard,
		FinishLine,
		StartPoint,
		DeathCounter,
		CapeAdminMidnightWalkerDouble,
		CapeAdminMidnightWalkerParachute,
		MaskHorseHead,
		OrientalTeaSet,
		ToriiGate,
		Hokora,
		YinYangBlock,
		SamuraiBlock,
		SamuraiBackground,
		TaikoDrum,
		KatanaDecoration,
		CherryBonsai,
		Bamboo,
		BambooWall,
		ManekiNekoL,
		DailyQuestNPC,
		HatHelmetSamuraiRed,
		ShirtSamuraiArmorRed,
		PantsSamuraiArmorRedBlack,
		ShoesSamuraiArmorYellowBlack,
		HatHelmetSamuraiBlack,
		ShirtSamuraiArmorBlack,
		PantsSamuraiArmorRedYellow,
		ShoesSamuraiArmorWhiteBrown,
		MaskSamuraiRed,
		MaskSamuraiBlack,
		GloveNinjaPurple,
		GloveNinjaGreyBlue,
		GloveNinjaDarkRed,
		HatHoodNinjaPurple,
		HatHoodNinjaBlue,
		MaskNinjaRed,
		ShirtNinjaBlue,
		ShirtNinjaPurple,
		ShirtNinjaDarkRed,
		PantsNinjaBlue,
		PantsNinjaDark,
		PantsNinjaGrey,
		ShoesNinjaGrey,
		ShoesNinjaRed,
		ShoesNinjaPurple,
		DressGeishaBlue,
		DressGeishaRed,
		HairSamurai,
		HairShogun,
		HairGeisha,
		WeaponSai,
		WeaponSamuraiKatana,
		WeaponNaginata,
		ShoesGeishaRed,
		ShoesGeishaBlack,
		PantsBrokenHoleBlack,
		ShirtHoodieSupportFemale,
		GlassesRetro,
		TailDevil,
		HatSteampunk,
		BlueprintHatHelmetSamuraiBlack,
		BlueprintMaskSamuraiBlack,
		BlueprintShogunArmorShirt,
		BlueprintShogunArmorPants,
		BlueprintShogunShoes,
		BlueprintShogunKatana,
		WeaponShogunKatana,
		CapeShogunRed,
		BackDecorativeBackKatana,
		BlueprintShogunCape,
		HairBuzzcutBlack,
		ShirtHoodieMod,
		SandCastleSmall,
		SandCastleMedium,
		SandCastleLarge,
		SunUmbrellaBlue,
		SunUmbrellaRed,
		SunUmbrellaGold,
		ShirtSportsTopBlue,
		ShirtSportsTopRed,
		ShirtSportsTopGold,
		PantsSpeedosBlue,
		PantsSpeedosRed,
		PantsSpeedosGolden,
		GlassesSunBlue,
		GlassesSunRed,
		GlassesSunGolden,
		NeckFloaterDuck,
		NeckFloaterWalrus,
		NeckFloaterDog,
		ShoesFlippersBlue,
		ShoesFlippersRed,
		ShoesFlippersGold,
		MaskSnorkelBlue,
		MaskSnorkelRed,
		MaskSnorkelGold,
		WeaponGunWaterSmall,
		WeaponGunWaterMedium,
		WeaponGunWaterLarge,
		WeaponSummerHammer,
		CollectableQuestSummer,
		QuestStarterItemSummer,
		BreakableItemQuestSummer,
		Fertilizer,
		ShirtLifeVestOrange,
		WeaponSurfboardGreen,
		WeaponSurfboardYellow,
		WeaponSurfboardPurple,
		HairTrump,
		LifeBuoy,
		LifeGuardChair,
		EntrancePortalMover,
		HairAdminEndlessDeath,
		ShirtTopAdminEndlessDeath,
		GlassesAdminEndlessDeath,
		WristBandsAdminEndlessDeath,
		ShoesAdminEndlessDeath,
		PantsAdminEndlessDeath,
		WingsSongo,
		FamiliarGremlin1A,
		FamiliarGremlin2A,
		FamiliarGremlin3A,
		FamiliarGremlin4A,
		FamiliarGremlin4B,
		FamiliarGremlin5A,
		FamiliarGremlin5C,
		FamiliarCrow1A,
		FamiliarCrow2A,
		FamiliarBunny1A,
		FamiliarBunny2A,
		FamiliarBunny3A,
		FamiliarBunny4A,
		FamiliarBunny4B,
		FamiliarBot1A,
		FamiliarBot2A,
		FamiliarBot3A,
		FamiliarBot3B,
		FAMFoodCookieRed,
		FAMFoodCookieBlue,
		FAMFoodCookiePurple,
		FAMFoodCookieGreen,
		FAMFoodCookieYellow,
		FAMFoodCandyRed,
		FAMFoodCandyBlue,
		FAMFoodCandyPurple,
		FAMFoodCandyGreen,
		FAMFoodCandyYellow,
		FAMFoodJelloRed,
		FAMFoodJelloBlue,
		FAMFoodJelloPurple,
		FAMFoodJelloGreen,
		FAMFoodJelloYellow,
		FAMFoodSandwichRed,
		FAMFoodSandwichBlue,
		FAMFoodSandwichPurple,
		FAMFoodSandwichGreen,
		FAMFoodSandwichYellow,
		WindowCastle,
		FAMFoodMachine,
		FAMEvolverator,
		FamiliarNinjaPickle1A,
		FamiliarWhale1A,
		KiddieRide,
		LegendarySoilBlock,
		LockWorldBattle,
		LockBattle,
		BattleBarrierBasic,
		BattleScoreBoard,
		LockPart,
		BoneDust,
		FossilPuzzle,
		FossilTRexPart1,
		FossilTRexPart2,
		FossilTRexPart3,
		FossilTRexPart4,
		FossilTRexPart5,
		FossilTRexPart6,
		FossilTRexPart7,
		FossilTRexPart8,
		FossilTRexPart9,
		FossilAlligatorPart1,
		FossilAlligatorPart2,
		FossilAlligatorPart3,
		FossilAlligatorPart4,
		FossilAngelPart1,
		FossilAngelPart2,
		FossilAngelPart3,
		FossilAngelPart4,
		CheeseBlock,
		Concrete1x1Block,
		Concrete1x2Block,
		Concrete2x2Block,
		GlowBlockBlue,
		GlowBlockGreen,
		GlowBlockOrange,
		GlowBlockRed,
		HazardBlock,
		MetalStudded,
		ArmoredBackground,
		DiagonalCheckerBlack,
		DiagonalCheckerBlue,
		DiagonalCheckerRed,
		HerringboneTilesDirty,
		HerringboneTilesGrey,
		IllusionGreyBackground,
		IllusionRedBackground,
		JailBackground,
		LavaBackground,
		MetalBackground1,
		MetalBackground2,
		MetalBackground3,
		MoireSquareBackground,
		SpiralMosaic,
		TileBlack,
		UnslipperyMetal,
		FenceWooden,
		HousePlant,
		OldWallLamp,
		Vine,
		ToiletSeat,
		WeaponCleaver,
		HatBucketRed,
		BeardGoateeBlack,
		HatHelmetVisorPWRRed,
		GlovesPWRRed,
		ShoesPWRRed,
		SuitPWRRed,
		BlueprintHatHelmetVisorPWRRed,
		BlueprintGlovesPWRRed,
		BlueprintShoesPWRRed,
		BlueprintSuitPWRRed,
		MoireRoundBackground,
		GreenScreen,
		HairLongNutturaBlack,
		HairLongNutturaBrown,
		HairEmoBlue,
		HairEmoRed,
		HairLongStripedBlackPurple,
		WeaponBone,
		HatHelmetBone,
		SuitArmorBone,
		WeaponMace,
		HatHelmetVikingChainMail,
		HatHelmetVikingSkyrim,
		HatHelmetVikingTHorns,
		HatHelmetVikingSimpleMasked,
		HatHelmetVikingSideIron,
		HatHelmetVikingWarlord,
		HatHelmetVikingThor,
		HatHoodVikingLadyBlonde,
		HatHoodVikingLadyBrown,
		HairVikingSideyBrown,
		HairVikingSideyBlack,
		HairVikingSideyBlonde,
		HairVikingMaidenBraidFrontBlonde,
		HairVikingMaidenBraidSideBlonde,
		HairVikingMaidenBraidSideBrown,
		HairVikingOpenBrown,
		HairVikingOdinLongWhite,
		BeardOdinLongWhite,
		BeardVikingLongBrown,
		BeardVikingBrown,
		BeardVikingBlonde,
		BeardVikingBlack,
		BeardVikingSideburnsBrown,
		FacialVikingMoustacheBrown,
		ShoesVikingWarlord,
		CoatVikingWarlord,
		CapeVikingWarlord,
		DressVikingShieldmaidenGreen,
		ShoesVikingShieldmaidenGreen,
		ShoesVikingBerserker,
		PantsVikingBerserker,
		ShirtVikingBerserker,
		CapeVikingBerserker,
		ShoesVikingThor,
		CoatVikingThor,
		CoatVikingSeer,
		CoatDracula,
		ShirtVikingWarriorChainmail,
		ShoesVikingWarriorBrown,
		ShirtVikingWarriorLeather,
		ShoesVikingWarriorStrapped,
		MaskMummy,
		CoatVikingLady,
		HairJHorror,
		ShoesVikingLadyPurple,
		HatVikingSwordThroughHead,
		WeaponVikingAxeDouble,
		WeaponVikingAxeGreat,
		WeaponVikingAxeCurved,
		WeaponVikingAxeMedium,
		WeaponVikingSword,
		WeaponVikingSpear,
		WeaponVikingShieldRed,
		WeaponVikingShieldGreen,
		WeaponVikingShieldBlue,
		WeaponVikingShieldThor,
		WeaponVikingHammerThor,
		BackhandItemVikingShield,
		WingsValkyria,
		VampireFangs,
		VikingBlock,
		VikingArmorBlock,
		VikingWoodBackground,
		VikingStoneBackground,
		VikingRuneBackground,
		VikingWoodenWall1,
		VikingWoodenWall2,
		VikingWoodenWall3,
		VikingWoodenWall4,
		RunestoneBlue,
		RunestoneRed,
		RunestoneGreen,
		RunestoneOrange,
		Bonfire,
		VikingWeaponRack,
		RavenTree,
		VikingShieldDecoration,
		VikingFigurehead,
		BackhandItemVikingShieldGold,
		BackhandItemVikingShieldIron,
		BlueprintWingsValkyria,
		WeaponSeerStaff,
		OrbCemeteryBackground,
		HairDracula,
		GlovesRingDemon,
		HatHornsDemon,
		HatBrainsOut,
		MaskJason,
		MaskPumpkin,
		CapeDracula,
		DressCountessBathory,
		HatBrownFedora,
		ShirtKruger,
		GlovesKrugerClaw,
		PantsKruger,
		MaskKruger,
		WeaponScythe,
		WeaponPoisonBlade,
		WeaponBreadKnife,
		DressMistressOfTheDark,
		HairMistressOfTheDark,
		MaskPaintSkull,
		MaskCorpsePaint,
		FamiliarGhost1A,
		FamiliarSkull1A,
		FamiliarPumpkin1A,
		FamiliarEye1A,
		MaskHoodBlack,
		MaskPinhead,
		CoatPinhead,
		HairCountessBathory,
		HairChucky,
		OverallsChucky,
		MaskChuckyScars,
		PotionWerewolf,
		CostumeWerewolf,
		MaskPhantom,
		MaskNamelessGhoul,
		MaskIt,
		MaskFrankenstein,
		MaskCthulhu,
		MaskSawBillyPuppet,
		WingsDarkCherub,
		MaskSkull,
		ContactLensesSnake,
		BlackCandles,
		PumpkinLantern,
		Ghost,
		DungeonWallBars,
		OuijaBoard,
		ElectricChair,
		Spikes,
		ChurchBell,
		SpiderWeb,
		Blood,
		Acid,
		StonePlatform,
		TombStone,
		MimicCoffin,
		CheckpointBonfire,
		CapeMidnight,
		WingsCthulhu,
		BlueprintCapeMidnight,
		CollectableLostSoulHalloween,
		ZombieTrap,
		Fog,
		BattleBarrierBones,
		DemonAltar,
		SpiritCage,
		RuleBot,
		SpiralPillar,
		FamiliarGhost2A,
		FamiliarGhost2B,
		FamiliarSkull2A,
		Headstone,
		CelticCross,
		GraveSlant,
		TowerGrandPrizeLowerLeft,
		TowerGrandPrizeLowerRight,
		TowerGrandPrizeUpperLeft,
		TowerGrandPrizeUpperRight,
		WotwTrophy,
		AIEnemySpawnerBasic,
		NetherLavaFall,
		NetherBridge,
		NetherCaveBackground,
		NetherChainRingBlock,
		NetherCrumbles,
		NetherFirefly,
		NetherGlowPlant,
		NetherGrass,
		NetherGreystone,
		NetherLavastone,
		NetherMushrooms,
		NetherPillar,
		NetherPlatform,
		NetherRedstone,
		NetherRedstoneGlow,
		NetherStalactitesTop,
		NetherStalactitesBottom,
		NetherSupport,
		NetherTileBackground1,
		NetherTileBackground2,
		NetherGiftBox,
		DoorMarker,
		OrbNetherBackground,
		JumpsuitAnniversary,
		CapeAdminMidnightWalkerLongJump,
		CapeAdminMidnightWalkerNormal,
		TreasureSpawner,
		CheckPointSpawner,
		NetherTreasure,
		FireBallShooterTrap,
		ConsumableRedScroll,
		ConsumableRedScrollLarge,
		ConsumableNetherFlameStone,
		HatVainamoinen,
		HatPilgrim,
		TurkeyMeal,
		NetherFireTrap,
		NetherSpikeTrap,
		NetherFireBallShooterTrap,
		NetherDeathCounter,
		WeaponNetherBlade,
		HatNetherHood,
		ShoesNetherPaws,
		TailNetherTail,
		PantsNetherPants,
		ShirtNetherArmor,
		BackhandItemNetherShield,
		NetherExit,
		NetherKey,
		NetherCrystal,
		WingsAnniversary,
		FamiliarNetherBall1A,
		FinnishPennant,
		FireworksSmall1,
		FireworksSmall2,
		FireworksSmall3,
		FireworksSmall4,
		FireworksMedium1,
		FireworksMedium2,
		FireworksMedium3,
		FireworksLarge1,
		FireworksLarge2,
		FireworksHuge1,
		MaskSnowman,
		SuitSnowman,
		HairIcicleMohawk,
		MoustacheFrostache,
		WeaponFrostSpear,
		SkirtXmas17,
		HatXmas17Blonde,
		HatXmas17Brunette,
		HatXmas17Black,
		ShoesXmas17Red,
		ShirtHoodieXmas17,
		ScarfXmas17,
		NecklaceFrost,
		ShirtXmas17Sweater,
		BackhandItemFrostShield,
		ConsumableXmasPresent,
		GingerbreadSign,
		GingerbreadFence,
		SnowyFence,
		SnowLantern,
		BlueprintNecklaceFrost,
		ShoesIceSkatesXmas17,
		FamiliarNinjaPickle2A,
		FamiliarSnowman1A,
		FamiliarSnowman2A,
		FamiliarSnowman3A,
		FamiliarBunny2B,
		FamiliarGremlin2B,
		FamiliarPenguin1A,
		FamiliarPenguin2A,
		FamiliarPenguin3A,
		WeaponFrostSword,
		ConsumableBloodScroll,
		NetherVendorBackground1,
		NetherVendorBackground2,
		NetherVendorBackground3,
		NetherVendorBackground4,
		NetherVendorBackground5,
		NetherVendorBackground6,
		NetherVendorBackground7,
		NetherVendorBackground8,
		NetherVendorBackground9,
		NetherVendorBackground10,
		NetherVendorBackground11,
		NetherVendorBackground12,
		AnniversaryCake,
		AnniversaryPortal,
		VendorNPC,
		NetherBarsBackground1,
		NetherBarsBackground2,
		NetherBarsBackground3,
		NetherBarsBackground4,
		NetherCandleHoleBackground,
		NetherWallCandle,
		NetherConcrete,
		NetherConcreteA,
		NetherMetalBlock,
		NetherPots,
		NetherTileBackground3,
		WeaponDarkSword,
		HatNetherMask,
		WeaponNetherAxe,
		BlueprintJetPackDark,
		JetPackDark,
		FertilizerLarge,
		ShardNether,
		ConsumableNetherSpark,
		DeepNetherExit,
		MagicSpeechBubbleDark,
		NetherSign,
		HatRoyale,
		NetherConcreteDirty,
		HatWinterCap,
		GlassesClearLight,
		NecklaceUntouchable,
		Bush1,
		Bush2,
		Bush3,
		GrassTall,
		HangingLeaves,
		Rocks1,
		Rocks2,
		TreeStump,
		VegetationBlock1,
		TreeTrunk1,
		ConsumableCameraSelfie,
		ConsumableCameraWorld,
		ConsumableCameraValentinesDay,
		HubNeonText1A,
		HubNeonText1B,
		HubNeonText1C,
		HubNeonText1D,
		HubNeonText1E,
		HubNeonText1F,
		HubNeonText2A,
		HubNeonText2B,
		HubNeonText2C,
		HubNeonText2D,
		HubNeonText2E,
		HubNeonText2F,
		ScifiArrow,
		ScifiBackground3,
		ScifiBackground4,
		ScifiBlock1,
		ScifiBlock2,
		ScifiBlock3,
		ScifiBlock4,
		ScifiBlock5,
		ScifiInterface1,
		ScifiPillar1,
		ScifiWindow1,
		ScifiWindow2,
		ScifiWindow3,
		HubSignDailyBonus1,
		HubSignDailyBonus2,
		HubSignDailyBonus3,
		HubSignDailyQuest1,
		HubSignDailyQuest2,
		HubSignDailyQuest3,
		HubSignEvents1,
		HubSignEvents2,
		HubSignEvents3,
		HubSignHelp1,
		HubSignHelp2,
		HubSignHelp3,
		HubSignNether1,
		HubSignNether2,
		HubSignNether3,
		HubSignWOTW1,
		HubSignWOTW2,
		HubSignWOTW3,
		BoomBox,
		ConsumableValentinesDayPresent,
		InfoNPC,
		ShoesHighheelsPink,
		DressMaidPink,
		HatBowtiePink,
		GlovesWristbandPink,
		EarRingPink,
		HatTieraCandyQueen,
		WeaponUmbrellaPink,
		ShirtRainbow,
		CapeLove,
		MouthTeethCandy,
		BackhandItemHeartShield,
		BeardPink,
		MaskBubbleGum,
		MaskPacifierPink,
		MaskPacifierBlue,
		HairAfroPink,
		ContactLensesPinkLove,
		HairHarlequin,
		FamiliarHeart1A,
		FamiliarHeart2A,
		FamiliarHeart2B,
		WeaponDusterRainbow,
		HatUnicornHornPink,
		DressMaidBlue,
		CookieBlock,
		RosePink,
		CupidStatue,
		PortalWOTW,
		BubblegumMachine,
		DrippingChocolateBackground,
		NeonHeart,
		JellybeanPile,
		BlueprintCapeLove,
		GlassesVisorAchievement,
		ShirtBaseballHeart,
		Spotlight,
		PWETerminal,
		HubSignPWE1,
		HubSignPWE2,
		HubSignPWE3,
		SuitUnelias,
		IcePlatform,
		GluePlatform,
		RedJelloPlatform,
		ConcretePlatform,
		MaskGas,
		CoatLeafBoi,
		BeardLeaf,
		HairLeaf,
		WeaponStaffLeaf,
		ShirtHoodieGreen,
		MaskTurtle,
		ShoesTurtle,
		SuitTurtle,
		GlassesTintedGreen,
		GlassesFunnyMan,
		WeaponSwordGreen,
		HatMushroom,
		SuitMushroom,
		FamiliarClover1A,
		FamiliarClover2A,
		HatHelmetGreen,
		HairIrishRed,
		WingsLeaf,
		NeonOrangeBackground,
		NeonGreenBackground,
		NeonBlueBackground,
		NeonVioletBackground,
		BigTileBlue,
		BigTileGrey,
		BigTileBrown,
		BigTileRed,
		BigTileGreen,
		DirtyWall1,
		DirtyWall2,
		GlowWireGreen,
		GlowWiresOrange,
		RuinSlantBackground,
		RuinSlantBrokenBackground,
		RuinTileBackground,
		WoodenPlankBackground,
		SpheresBlueBackground,
		SpheresRedBackground,
		SpheresGreyBackground,
		SpheresGreenBackground,
		WirefenceBackground,
		BloodClawMarks,
		BloodDrip,
		BloodSplash,
		CobraStatue,
		ConstructionBarricade,
		LeaningPlanks,
		MayanStatue,
		OldBrickPile,
		PotteryCracked,
		RuinsPillar,
		ShovelInSand,
		Shower,
		TrafficCone,
		TwistedWoodPillar,
		BeigeBrick,
		BlueBrick,
		CoalBlock,
		MetalSlant,
		RedDarkBlock,
		RuinSlant,
		RuinSlantPattern1,
		RuinSlantPattern2,
		RuinWall,
		RuinWallBroken,
		RuinWallMossy,
		ContactLensesWearyEyes,
		FossilPicaPart1,
		FossilPicaPart2,
		FossilPicaPart3,
		FossilPicaPart4,
		ButterflyDaySmall,
		ButterflyDayLarge,
		ButterflyNightSmall,
		ButterflyNightLarge,
		ButterflyDayZebraLongtail,
		ButterflyDayTigerLongtail,
		ButterflyDayEmpress,
		ButterflyDayOrangeTipper,
		ButterflyDayPinkHeart,
		ButterflyDayBlackLightning,
		ButterflyDayMonkeyBum,
		ButterflyDayGardenMaid,
		ButterflyDayNightSky,
		ButterflyDayBlueEmperor,
		ButterflyDayGrayGlassWing,
		ButterflyDayRedOrchae,
		ButterflyDayRainbowChitoria,
		ButterflyDayPearlHeath,
		ButterflyDaySmallTortoiseshell,
		ButterflyDaySmallBrimstone,
		ButterflyDayBlueEyedEmpress,
		ButterflyDayAdmiral,
		ButterflyDayBirchGlider,
		ButterflyDayBlueBottom,
		ButterflyDayPinkCheeks,
		ButterflyDayNeonStriper,
		ButterflyDayShadowLongtail,
		ButterflyDayOrangeTigerTip,
		ButterflyDayApollon,
		ButterflyDayBlueIvory,
		ButterflyDayPaleLegate,
		ButterflyDayLiliumHaste,
		ButterflyDayLavaAglais,
		ButterflyDayPurpleHaze,
		ButterflyDayCrushPearl,
		ButterflyDayDirtyLemon,
		ButterflyDayAzureFlapper,
		ButterflyDayVioletColossus,
		ButterflyDayPinkDelight,
		ButterflyDayBlueKnight,
		ButterflyDayGreenDwarf,
		ButterflyDayYellowDwarf,
		ButterflyDayBlueDwarf,
		ButterflyDayPaperKite,
		ButterflyNightDiaperMoth,
		ButterflyNightRoseMoth,
		ButterflyNightPoisonWing,
		ButterflyNightGreenNurse,
		ButterflyNightSalamanderMoth,
		ButterflyNightSirenHawkMoth,
		ButterflyNightPolillaGigante,
		ButterflyNightCamouflageMoth,
		ButterflyNightWhiteNun,
		ButterflyNightGreenNun,
		ButterflyNightBedstrawHawkMoth,
		ButterflyNightStudMoth,
		ButterflyNightBittyweeHawkMoth,
		ButterflyNightPeacockMoth,
		ButterflyNightBlueNight,
		ButterflyNightLemonMoth,
		ButterflyNightSkullHawkMoth,
		ButterflyNightWillowherbHawkMoth,
		ButterflyNightPeacockBehemoth,
		ButterflyNightRedDotMoth,
		ButterflyNightBurpMoth,
		ButterflyNightBloodMoth,
		ButterflyNightLavaMoth,
		ButterflyNightEmeraldHawkMoth,
		BackTurtleShell,
		HatWingDecorationRaven,
		HubSignButterfly1,
		HubSignButterfly2,
		HubSignButterfly3,
		OrbCityBackground,
		WingsButterfly,
		FamiliarButterfly1A,
		ShirtHoodieNether,
		ContactLensesMulticolored,
		GlassesButterfly,
		ScarfButterfly,
		MaskRamSkull,
		Keg,
		GreenBrick,
		HatEggbasket,
		HatSpring,
		HatCatEarsBlue,
		HatBunnyEarsFloppyPink,
		MaskSuperBunnyBlue,
		MaskSuperBunnyPink,
		WeaponCarrot,
		HairSpikyJPopYellow,
		MouthTeethBunny,
		WeaponMachette,
		HairArtemis,
		HairPartzival,
		WillowCatkin,
		EasterChicks,
		PsychoBunny,
		SpringFlowers,
		Calendar13Fri,
		PicnicTable,
		ConsumableEasterEggPresent,
		EasterEggPrize1,
		EasterEggPrize2,
		EasterEggPrize3,
		EasterEggPrize4,
		EasterEggPrize5,
		EasterEggPrize6,
		EasterEggPrize7,
		HatEasterRichboy,
		ShoesEasterRichboy,
		CoatEasterRichboy,
		GlassesEasterRichboy,
		WeaponCaneEasterRichboy,
		NetherGroupPortal,
		Moai,
		HairSpikyJPopBlue,
		HairSpikyJPopRed,
		HairSpikyJPopBlack,
		PantsEasterRichboy,
		WeaponEggHunterTribe,
		SkirtEggHunterTribe,
		TopEggHunterTribe,
		MaskEggHunterTribe,
		HatPacifist,
		JumpsuitBruceLee,
		ShirtClassyBlack,
		PantsClassyBlack,
		ShoesClassyBlack,
		ShirtPunk,
		PantsPunk,
		ShoesPunk,
		HairPunkPurple,
		EarringPunk,
		BeardPiercingPunk,
		PantsJeansBlue,
		ShirtJeanVest,
		ShirtConstructionVest,
		HatConstructionHelmet,
		DressClassyBlack,
		ShirtSuspendersWhite,
		ShirtMcFlyVest,
		PantsBaggyOrange,
		PantsDropping,
		ShirtCollegeBlue,
		ShirtCollegeRed,
		HatRapperScarfWhite,
		HatSkaterCapBlue,
		HatPorkPieRed,
		HatFlatCapWhite,
		HatCapWithScarfBlue,
		HairRapperBraids,
		NeckRapperGold,
		ShoesBasketballWhite,
		WeaponShovel,
		MaskBoxHead,
		ShirtTopRapperBlack,
		ACUnit,
		CanopyBlue,
		CanopyRed,
		ConcreteElementDark1,
		ConcreteElementDark2,
		ConcreteElementDark3,
		ConcreteElementLight1,
		ConcreteElementLight2,
		ConcreteElementLight3,
		DrainPipeDark,
		DrainPipeLight,
		EmergencyStairsGrey,
		EmergencyStairsRed,
		FuseBox,
		FuseBoxWall,
		Graffiti1a,
		Graffiti1b,
		Graffiti1c,
		Graffiti1d,
		Graffiti1e,
		Graffiti1f,
		Graffiti2a,
		Graffiti2b,
		Graffiti2c,
		Graffiti2d,
		Graffiti2e,
		Graffiti2f,
		Graffiti3a,
		Graffiti3b,
		Graffiti3c,
		Graffiti3d,
		Graffiti4a,
		Graffiti4b,
		Graffiti4c,
		Graffiti4d,
		Graffiti4e,
		Graffiti4f,
		Graffiti5a,
		Graffiti5b,
		UrbanWoodenFence,
		Graffiti6,
		MetalBeamBlock,
		MetalBeamPlatform,
		MetalBeamsBackground,
		MetalElementBackgroundBlack1,
		MetalElementBackgroundBlack2,
		MetalElementBackgroundGrey1,
		MetalElementBackgroundGrey2,
		MetalElementBackgroundBrown1,
		MetalElementBackgroundBrown2,
		NeonSignIcecream,
		NeonSignSoda,
		OldTyres,
		PavementDark,
		PavementLight,
		PhoneLinePole,
		PipeBlock,
		ScaffoldBackground1,
		ScaffoldBackground2,
		SkyscraperWindow1,
		SkyscraperWindow2,
		SkyscraperWindow3,
		SkyscraperWindow4,
		SewageDrain,
		SewerPipeBlack,
		SewerPipeRusty,
		SignElectricity,
		SignExclamation,
		SignFalling,
		StoreBackground1,
		StoreBackground2,
		StoreBackground3,
		StreetBench,
		StreetFence,
		TrafficLights,
		Truss,
		TVAntenna,
		UrbanArrowSign,
		UrbanPoster1,
		UrbanPoster2,
		RecyclerBasic,
		Pinata,
		Spraycan,
		MaskStreetArtist,
		ScarfStreetArtist,
		PantsStreetArtist,
		ShirtStreetArtist,
		ShoesStreetArtist,
		ShoesSloMo,
		HatFedoraWhite,
		HatFedoraPink,
		HatFedoraPeige,
		HatFedoraYellow,
		Glasses3D,
		ContactLensesRadioActive,
		HatHazMat,
		SuitHazMat,
		Poop,
		WeaponBaseballBat,
		LabBackDoor1,
		LabBackDoor2,
		LabBackDoor3,
		LabBackDoor4,
		LabBackground1,
		LabBackground2,
		LabBackground3,
		LabBackground4,
		LabFence,
		LabBlockBlue1,
		LabBlockBlue2,
		LabBlockGreen1,
		LabBlockGreen2,
		LabBlockGrey2,
		LabComputer1,
		LabComputer2,
		LabElectricWireBlue,
		LabElectricWireLarge,
		LabElectricWireRed,
		LabEquipment1,
		LabEquipment2,
		LabEquipment3,
		LabGreenCanister,
		LabGreenCanisterCube,
		LabGreenCanisterHoseCenter,
		LabGreenCanisterHoseLeft,
		LabGreenCanisterHoseRight,
		LabHangingWires1,
		LabHangingWires2,
		LabHoseLarge,
		LabLightLine,
		LabLightRed,
		LabLightRound,
		LabMeter,
		LabPlatform,
		LabPoster1,
		LabPoster2,
		LabRobotArm1,
		LabRobotArm2,
		LabServer1,
		LabSwitch1,
		LabWallHole,
		LabWhiteboard,
		LabWindow1,
		LabWindow2,
		LabWindow3,
		LabWindow4,
		LabRayMachine,
		MaskTopHeadHeroBlack,
		MaskTopHeadHeroBlue,
		MaskTopHeadHeroGreen,
		MaskTopHeadHeroRed,
		MaskTopHeadHeroPurple,
		LabEnterPortal,
		LabExitPortal,
		MaskEyesHeroBlack,
		MaskEyesHeroBlue,
		MaskEyesHeroGreen,
		MaskEyesHeroRed,
		MaskEyesHeroPurple,
		BluePortal,
		ConsumableBlueParticle,
		DeflectorSuper,
		ElectricTrap,
		LaserShooterTrap,
		LabPoisonTrap,
		LaserBeamTrap,
		GravityModifier,
		ShirtSuperHeroBlue,
		PantsSuperHeroBlue,
		ShirtSuperHeroBlack,
		PantsSuperHeroBlack,
		ShirtSuperHeroPurple,
		PantsSuperHeroPurple,
		ShirtSuperHeroGreen,
		PantsSuperHeroGreen,
		ShirtSuperHeroRed,
		PantsSuperHeroRed,
		GlovesSuperHeroRed,
		ShoesSuperHeroRed,
		GlovesSuperHeroWhite,
		ShoesSuperHeroWhite,
		ShoesSuperHeroPurple,
		ShoesSuperHeroGreen,
		MaskSuperHeroBlue,
		MaskSuperHeroRed,
		CapeSuperHeroPurple,
		CapeSuperHeroBlack,
		MaskSuperHeroKettle,
		MaskSuperHeroGreen,
		MaskSuperHeroBlack,
		EarsSuperHeroFox,
		TailSuperHeroFox,
		WeaponSuperHeroShieldGreen,
		ShirtSuperHeroineBlack,
		PantsSuperHeroineBlack,
		GlovesSuperHeroineWristBlack,
		ShirtLabCoat,
		ShoesSuperHeroineBlack,
		HairSuperHeroineBlack,
		HairSuperHeroGreen,
		GlassesSuperHeroVisorRed,
		WeaponShoutGun,
		ShoesBouncy,
		JetPackLongJump,
		LabBossBackground1,
		LabBossBackground2,
		LabBossBuilding1,
		LabBossBuilding2,
		LabFan,
		LabHangarDoor1,
		LabHangarDoor2,
		LabHangarDoor3,
		LabHangarDoor4,
		LabHangarDoorEdges1,
		LabHangarDoorEdges2,
		LabHangarDoorEdges3,
		LabHangarDoorEdges4,
		LabHangarDoorEdges5,
		LabHangarDoorEdges6,
		LabHangarDoorEdges7,
		LabHangarDoorEdges8,
		LabPortalEnterSign,
		LabPortalExitSign,
		BattleBarrierLab,
		LabGiftBox,
		WeaponLaserGunSmall,
		GlovesCrabHands,
		WorldHologram,
		SpotlightFloor,
		CapeSuperHeroGenericBlue,
		CapeSuperHeroGenericBlack,
		CapeSuperHeroGenericGreen,
		CapeSuperHeroGenericRed,
		CapeSuperHeroGenericPurple,
		NukeDecoration,
		MaskSuperHeroineBlack,
		SuperHeroPinballBumper,
		SuperHeroSpringBoard,
		SoilFadeBlockMedium,
		SoilFadeBlockDark,
		PantsHeroTightsBlack,
		PantsHeroTightsBlue,
		PantsHeroTightsRed,
		PantsHeroTightsGreen,
		PantsHeroTightsPurple,
		QuantumSafe,
		GlassesBlindfold,
		HatHeadbandRed,
		HatHeroHoodBlack,
		GlovesSuperHeroBlack,
		ShoesSuperHeroBlack,
		TailCatBlack,
		HatEarsCatBlack,
		WeaponCrowbar,
		SuitInvisibility,
		PantsSummerShorts,
		DressSummerRed,
		HatSummerHiabi,
		GlassesSummerRed,
		ShirtSailorSweater,
		HatSummerWide,
		WeaponFish,
		HatOctopus,
		WeaponIceCream,
		MaskScubagear,
		WingsFishfins,
		WeaponHarpoon,
		ShoesRollerblades,
		GoldenPopsicleStatue,
		WeaponSunHammer,
		NeckFloaterTurtle,
		GiantClam,
		HoneyCombBackground,
		KettleGrill,
		SandCastleCommon,
		SlicedPineappleBlock,
		Sunchair,
		TikiTorch,
		TurtleFloaterProp,
		XtremeSpeaker,
		WildBeeHive,
		SunUmbrellaCommon,
		FlowerArrangement,
		OrbBlueSkyBackground,
		FamiliarTurtle1A,
		FamiliarTurtle2A,
		FamiliarTurtle3A,
		FamiliarSun1A,
		FamiliarSun2A,
		FamiliarSquid1A,
		FamiliarSquid2A,
		FamiliarSquid3A,
		FamiliarSquid4A,
		FamiliarSquid4B,
		SurfStand,
		TikiBar,
		HatHelmetLords,
		GlassesScifiVisorBlack,
		WeaponGunLaserScifi,
		WeaponSwordSlayer,
		BlueprintWeaponGunAK47,
		BlueprintGlassesScifiVisorBlack,
		SuitUnisexSwimsuit,
		FavouriteWorldsProp,
		DisplayBlock,
		ShardGunmetal,
		RuleBotWeapon,
		HatHelmetVisorPWRBlack,
		GlovesPWRBlack,
		ShoesPWRBlack,
		SuitPWRBlack,
		HatFishFin,
		Graffiti7a,
		Graffiti7b,
		Graffiti7c,
		Graffiti7d,
		Graffiti7e,
		Graffiti7f,
		DressFantasyRed,
		ShoesFantasyRed,
		BlueprintHatHelmetVisorPWRBlack,
		BlueprintGlovesPWRBlack,
		BlueprintShoesPWRBlack,
		BlueprintSuitPWRBlack,
		Mannequin,
		CoatFantasyWoodElf,
		PantsFantasyWoodElf,
		ShoesFantasyWoodElf,
		HairFantasyWoodElf,
		MaskFantasyWoodElf,
		WeaponSwordsDualWoodElf,
		CapeFantasyWoodElf,
		EarsFantasyElf,
		CoatFantasyHighElf,
		PantsFantasyHighElf,
		ShoesFantasyHighElf,
		HairFantasyHighElf,
		HatFantasyHighElf,
		CapeFantasyHighElf,
		WeaponLanceHighElf,
		HatHalo,
		WingsGoldNBlack,
		HatHelmetChaos,
		ShirtArmorChaos,
		PantsChaos,
		ShoesChaos,
		WeaponSwordChaos,
		WeaponSwordBlood,
		ShirtSuperHeroSirLaser,
		PantsSuperHeroSirLaser,
		ShoesSuperHeroSirLaser,
		GlovesSuperHeroSirLaser,
		ShirtSuperHeroGloomyClubber,
		PantsSuperHeroGloomyClubber,
		ShoesSuperHeroGloomyClubber,
		BackSuperHeroGloomyDualSticks,
		WeaponSuperHeroGloomyDualSticks,
		MaskSuperHeroGloomyClubber,
		BackhandItemFantasyHighElf,
		CapeBerserkerPolar,
		MaskHorseHeadUnicorn,
		DoorLevelVIP,
		DoorLevel,
		DoorVIP,
		HatchLevelVIP,
		HatchLevel,
		HatchVIP,
		SuitOnepiecePink,
		VIPNeonSign,
		StereosGreen,
		LockWorldNoob,
		HomeWorldEdgeBlock,
		VegetationBackground,
		FantasyBlueIndentBackground1,
		FantasyBlueIndentBackground2,
		FantasyBlueIndentBackground3,
		FantasyBluePatternBackground1,
		FantasyBluePatternBackground2,
		FantasyBlueShinglesBackground,
		FantasyLightBrickBackground,
		FantasyLightTileBackground,
		FantasyLightWindow1,
		FantasyLightWindow2,
		FantasyLightWindow3,
		FantasyLightWindow4,
		FantasyMetalBackground,
		FantasyPurpleBrickBackground,
		FantasyPurpleIndentBackground1,
		FantasyPurpleIndentBackground2,
		FantasyPurpleIndentBackground3,
		FantasyPurpleTileBackground,
		FantasyPurpleWindow1,
		FantasyPurpleWindow2,
		FantasyPurpleWindow3,
		FantasyPurpleWindow4,
		FantasyDarkBlock1,
		FantasyDarkBlock2,
		FantasyDarkBlock3,
		FantasyLightBlock1,
		FantasyLightBlock2,
		FantasyLightBlock3,
		FantasyLightBlock4,
		FantasyMetalRingBlock,
		FantasyBlueLight,
		FantasyRedLight,
		FantasyCrateWooden,
		FantasyDarkBanner,
		FantasyDarkFenceTall,
		FantasyDarkPillar,
		FantasyDarkSign,
		FantasyDarkSupportBeam,
		FantasyLightBanner,
		FantasyLightFence,
		FantasyLightPillar,
		FantasyLightSign,
		FantasyLightSupportBeam,
		FantasyWell,
		HatHelmetBloodLord,
		ShirtBloodLord,
		PantsBloodLord,
		ShoesBloodLord,
		PantsFaun,
		BeardFaun,
		HatHornsFaun,
		NeckFaun,
		EarsFaun,
		TailFaun,
		CoatWarlock,
		StorageForUntradeables,
		EyebrowsFaun,
		EarsOrc,
		FantasyScrollTable,
		FantasySwordInStone,
		WeaponSwordExcalibur,
		LockWorldOutline,
		BeardMoustacheHandlebarBlack,
		HatJingasa,
		WeaponCrookStaff,
		CoatElfMage,
		HatHornsElk,
		HatHoodBloodLord,
		HatHornsTormentor,
		BeardHornsTormentor,
		TailTormentor,
		ContactLensesTormentor,
		HatHelmetPaladin,
		ShirtArmorPaladin,
		PantsPaladin,
		ShoesPaladin,
		WeaponMacePaladin,
		WingsTormentor,
		WeaponScytheWarlock,
		HatHoodWarlock,
		HatHoodElfMage,
		CapeChaos,
		BackhandItemChaosShield,
		OrangeJello,
		BlackJello,
		Firefly,
		FantasyLightWindow5,
		FantasyLightWindow6,
		PotionHealing,
		PotionDamageBlocks,
		PotionDamageFighting,
		PotionSpeechBubbleElf,
		PotionWarpToExit,
		PotionWarpToKey,
		PotionInstantGrowth,
		FantasyPlatformLight,
		FantasyPlatformDark,
		BeardOrcChin,
		ShirtTopTribalOrc,
		PantsSkirtTribalOrc,
		ShoesTribalOrc,
		HairTribalOrc,
		VegetationBlockBrown,
		VegetationBlockSilver,
		VegetationBackgroundBrown,
		VegetationBackgroundSilver,
		TreeTrunkSilver,
		FantasyThroneDark,
		FantasyThroneLight,
		FantasyDrippingSlime1,
		FantasyDrippingSlime2,
		PotionCureLycanthropy,
		NetherSoul,
		LabBolt,
		WeaponOrcClub,
		TutorialQuestNPC,
		WeaponSwordCalibur,
		RuleBotPotion,
		WeaponThrowableAxe,
		HairInfluencerTery,
		BeardInfluencerTery,
		PotionSpeechBubbleOrc,
		ExtraDropSnail,
		ExtraDropShinyPebble,
		ExtraDropFeather,
		OverallsPlainBlack,
		OverallsSkeleton,
		OldAltar,
		Recall,
		SlimeShooterTrap,
		SpikeTrapHalloween,
		UnholyGround,
		UnholyBackground,
		ShirtBlackbird,
		GlovesBlackbird,
		ShoesBlackbird,
		MaskBlackbird,
		CapeBlackbird,
		ShirtStraightJacket,
		MaskScarecrow,
		MaskScream,
		MaskFlaming,
		WingsRaven,
		JetPackLongJumpPumpkin,
		WingsSkeleton,
		MaskCrow,
		WeaponGuitarCrow,
		MaskHannibal,
		HatTopHatRocker,
		HairCrow,
		CoatCrow,
		PantsCrow,
		MaskDemonic,
		FamiliarBat1A,
		WeaponGunGoldenEagle,
		WeaponThrowableHammer,
		FamiliarPoop1A,
		WeaponSwordButcher,
		WeaponInsultingBat,
		WeaponFlyingCane,
		CapePurpleHeroGlide,
		WeaponMaceOfCorruption,
		MaskTormentor,
		WaterDarkRiver,
		FogDark,
		SwordThrone,
		HalloweenCandy,
		BurnedBackground,
		PantsBlackbird,
		ShirtArmorPumpkinBlackTower,
		PantsPumpkinBlackTower,
		MaskPumpkinBlackTower,
		WeaponSwordPumpkinBlackTower,
		BackhandItemShieldPumpkinBlackTower,
		BloodyChest,
		AntiqueChair,
		ZombieTrapRed,
		AntiqueTable,
		PumpkinLanternBlack,
		ShirtHoodiePurple,
		PantsSweatPurple,
		CoatRobecaster,
		OverallsMummy,
		TailWolf,
		SkullBlockGolden,
		BatAlbino,
		TombStoneMarble,
		HugeMetalFanRed,
		SmallChestBlackGold,
		SoilBlockDark,
		SoilBlockGrey,
		FishingRodBambooBasic,
		FishingRodBambooFine,
		FishingRodBambooSuperior,
		FishingRodBambooFlawless,
		FishingRodFiberglassBasic,
		FishingRodFiberglassFine,
		FishingRodFiberglassSuperior,
		FishingRodFiberglassFlawless,
		FishingRodCarbonFiberBasic,
		FishingRodCarbonFiberFine,
		FishingRodCarbonFiberSuperior,
		FishingRodCarbonFiberFlawless,
		FishingRodTitaniumBasic,
		FishingRodTitaniumFine,
		FishingRodTitaniumSuperior,
		FishingRodTitaniumFlawless,
		FishHerringTiny,
		FishHerringSmall,
		FishHerringMedium,
		FishHerringLarge,
		FishHerringHuge,
		FishKingfishTiny,
		FishKingfishSmall,
		FishKingfishMedium,
		FishKingfishLarge,
		FishKingfishHuge,
		FishButterflyfishTiny,
		FishButterflyfishSmall,
		FishButterflyfishMedium,
		FishButterflyfishLarge,
		FishButterflyfishHuge,
		FishGoldfishTiny,
		FishGoldfishSmall,
		FishGoldfishMedium,
		FishGoldfishLarge,
		FishGoldfishHuge,
		FishCarpTiny,
		FishCarpSmall,
		FishCarpMedium,
		FishCarpLarge,
		FishCarpHuge,
		FishHalibutTiny,
		FishHalibutSmall,
		FishHalibutMedium,
		FishHalibutLarge,
		FishHalibutHuge,
		FishSeaAnglerTiny,
		FishSeaAnglerSmall,
		FishSeaAnglerMedium,
		FishSeaAnglerLarge,
		FishSeaAnglerHuge,
		FishTunaTiny,
		FishTunaSmall,
		FishTunaMedium,
		FishTunaLarge,
		FishTunaHuge,
		LureWorm,
		LureBreadcrumb,
		LureSmallMinnowGreen,
		LureSmallMinnowPink,
		LureTungstenJigBlack,
		LureTungstenJigRed,
		LureSpoonGold,
		LureSpoonStripes,
		LureSpoonNeon,
		LureJigTwirltailPurple,
		LureJigTwirltailGreen,
		LureFlyYellow,
		LureFlyRed,
		LureJerkGreen,
		LureJerkRed,
		LureGoldenSpinner,
		LureGreenSpinner,
		LureLongMinnowSilver,
		LureLongMinnowBlue,
		LureGlowstickGreen,
		LureGlowstickRed,
		FishingIngredientBottle,
		FishingIngredientBoot,
		FishingIngredientAnchor,
		FishingIngredientPropeller,
		FishingIngredientSeaShell,
		FishingIngredientWheel,
		FishingIngredientGlasses,
		FishingIngredientPearl,
		FishingIngredientRing,
		TrophyFishHerring,
		TrophyFishKingfish,
		TrophyFishButterflyfish,
		TrophyFishGoldfish,
		TrophyFishCarp,
		TrophyFishHalibut,
		TrophyFishSeaAngler,
		TrophyFishTuna,
		TrophyFishingTournamentFirst,
		TrophyFishingTournamentSecond,
		TrophyFishingTournamentThird,
		FishingTackleStation,
		FishingRecycler,
		FishingGearStation,
		FishingRodUpgradeStation,
		CoatNetherWright,
		ShirtArmoredWalker,
		PantsArmoredWalker,
		ShoesArmoredWalker,
		HatHelmetArmoredWalker,
		WeaponSwordArmoredWalker,
		HatHelmetOldDiveSuit,
		OverallsOldDiveSuit,
		GlovesOldDiveSuit,
		ShoesOldDiveSuit,
		FishmongerBackground1,
		FishmongerBackground2,
		FishmongerBackground3,
		FishmongerBackground4,
		FishmongerBackground5,
		FishmongerBackground6,
		FishmongerBackground7,
		FishmongerBackground8,
		FishmongerBackground9,
		FishTournamentBackground1,
		FishTournamentBackground2,
		FishTournamentBackground3,
		FishTournamentBackground4,
		FishTournamentBackground5,
		FishTournamentBackground6,
		FishTournamentBackground7,
		FishTournamentBackground8,
		FishTournamentBackground9,
		FishingScoreBoard,
		GlovesArmoredWalker,
		FishFashionBackground1,
		FishFashionBackground2,
		FishFashionBackground3,
		FishFashionBackground4,
		FishFashionBackground5,
		FishFashionBackground6,
		FishFashionBackground7,
		FishFashionBackground8,
		FishFashionBackground9,
		FishUpgradeBackground1,
		FishUpgradeBackground2,
		FishUpgradeBackground3,
		FishUpgradeBackground4,
		FishUpgradeBackground5,
		FishUpgradeBackground6,
		FishUpgradeBackground7,
		FishUpgradeBackground8,
		FishUpgradeBackground9,
		RobeStaffCaster,
		HatFisherRainYellow,
		ShirtFisherRainYellow,
		PantsFisherWoodenLeg,
		BeardFisherSeadog,
		HatFisherRodman,
		ShirtFisherRodman,
		ShoesFisherRodmanSandals,
		BackhandItemFisherRodmanNet,
		BackFisherRodmanBasket,
		HatFisherProBlue,
		GlassesFisherProBlue,
		MaskFisherScarfProBlue,
		OverallsFisherProBlue,
		HatFisherBaitHatBlue,
		HatFisherBaitHatGreen,
		ShirtFisherVestPeige,
		ShirtFisherVestGreen,
		HatFisherFishHead,
		ShoesFisherFishes,
		TailFisherWorm,
		HatFisherSnufnomad,
		NeckFisherScarfSnufnomad,
		MaskFisherPipeBubble,
		MaskFisherWhistle,
		NeckFisherTalisman,
		TopEarRingFisherBait,
		PantsXMasCalendar,
		GlovesXMasCalendar,
		HatHoodXMasCalendar,
		ShoesXMasCalendar,
		HubSignFishing1,
		HubSignFishing2,
		HatLuckyCapRed,
		BeardMoustacheStanLee,
		GlassesStanLee,
		PeoplesChoiceAward,
		ShirtSuperheroTridentist,
		PantsSuperheroTridentist,
		GlovesSuperheroTridentist,
		ShoesSuperheroTridentist,
		WeaponSuperheroTridentist,
		MaskSuperheroTridentist,
		TeethSuperheroTridentist,
		OnepieceGingerbread,
		HatHollyWreath,
		HatAntlersReindeer,
		HatCrownFrostLord,
		WeaponSceptreFrostLord,
		WeaponHandBell,
		HatXmasBeanieRed,
		HatXmasBeanieGreen,
		HatXMasTophat,
		WingsWinter,
		FamiliarSnowperson1A,
		PotionSpeechBubbleSanta,
		RedCandle,
		DungeonDoorWhite,
		SoilFrosted,
		PennantWhite,
		WOTWWorldsProp,
		TrophyFishingTournamentFirstBaby,
		TrophyFishingTournamentSecondBaby,
		TrophyFishingTournamentThirdBaby,
		TrophyFishingTournamentFirstFisherman,
		TrophyFishingTournamentSecondFisherman,
		TrophyFishingTournamentThirdFisherman,
		AnniversaryCake2,
		AnniversaryRadio,
		WeaponAnniversarySword,
		CapeSuperheroDaBomba,
		ShirtSuperheroDaBomba,
		PantsSuperheroDaBomba,
		GlovesSuperheroDaBomba,
		ShoesSuperheroDaBomba,
		MaskSuperheroDaBomba,
		MoustacheSuperheroDaBomba,
		FamiliarCoffeeCup1A,
		ShirtAugmented,
		PantsAugmented,
		ShoesAugmented,
		MaskAugmented,
		HatAntennasAugmented,
		GlassesMonocleAugmented,
		HatHelmetGalacticChampion,
		ShirtGalacticChampion,
		PantsGalacticChampion,
		ShoesGalacticChampion,
		WeaponSwordLaserClaymore,
		WeaponGunGalacticChampion,
		TailNanotech,
		PantsStellarScout,
		ShirtStellarScout,
		HatHelmetStellarScout,
		EarsHeadphonesScifi,
		BeardRavenous,
		HairTentacles,
		HatExtraEyes,
		BeardTrunkNose,
		WeaponDualWinterAxes,
		HatWinterSeal,
		WeaponSuperheroDaBomba,
		HatCrownFae,
		HatWeddingVeil,
		DressWedding,
		EarRingRuby,
		GloveRingRuby,
		HairPinkbowtieBlonde,
		WeaponBoquette,
		HairClassyBlack,
		ShirtTuxedo,
		PantsTuxedo,
		ShoesTuxedo,
		HairIcecream,
		WeaponCandyFloss,
		GlassesLovePatch,
		WingsHeart,
		HatHelmetVisorPWRPink,
		GlovesPWRPink,
		ShoesPWRPink,
		SuitPWRPink,
		BlueprintHatHelmetVisorPWRPink,
		BlueprintGlovesPWRPink,
		BlueprintShoesPWRPink,
		BlueprintSuitPWRPink,
		PinkBrick,
		HeartTrap,
		BaroqueBed,
		CandySpikes,
		Graffiti8a,
		Graffiti8b,
		Graffiti8c,
		Graffiti8d,
		Graffiti8e,
		Graffiti8f,
		Graffiti8g,
		Graffiti8h,
		Graffiti8i,
		HeartSign,
		HangingHearts,
		ConsumableMessageBottleEmpty,
		ConsumableMessageBottleNote,
		FossilDragonPart1,
		FossilDragonPart2,
		FossilDragonPart3,
		FossilDragonPart4,
		FossilDragonPart5,
		FossilDragonPart6,
		FossilDragonPart7,
		HairBieberBrown,
		HairWitcher,
		HairBobRoss,
		HairJPopBlack,
		HairJPopBlonde,
		HairHighPonytailPurple,
		HairTentacious,
		HairPonytailBluePurple,
		HairOldtimer,
		HairSideyBlack2,
		HairLovejoy,
		PocketGamerAward,
		HatSheriff,
		HatHelmetLeaf,
		ShirtArmorLeaf,
		PantsLeaf,
		ShoesLeaf,
		BackhandItemShieldLeaf,
		WeaponSwordClaymoreLeaf,
		WeaponSwordRapierClover,
		FamiliarStpatrickTreasure1A,
		FamiliarStpatrickTreasure2A,
		HatBowtieGreen,
		EarEarringGreen,
		NeckTieGreen,
		HatBowlerPatrick,
		SkirtKiltGreen,
		WingsFaerie,
		DressFaerieGreen,
		WeaponPaintbrushGreen,
		ShirtSmokingJacketBlue,
		GemSoil,
		CelticColumn,
		FairyDust,
		WeaponGlovesBoxing,
		Graffiti9a,
		Graffiti9b,
		Graffiti9c,
		Graffiti9d,
		Graffiti9e,
		Graffiti9f,
		Graffiti9g,
		Graffiti9h,
		Graffiti9i,
		TailPeafowl,
		MaskBunnynator,
		SuitBunnynator,
		ShoesBunnynator,
		GlovesBunnynator,
		WeaponGunBunnynator,
		MaskEggHunterTribe19,
		TailSuperheroRetributor,
		ShirtSuperheroRetributor,
		PantsSuperheroRetributor,
		JetPackLongJumpRetributor,
		MaskSuperheroRetributor,
		WingsSuperheroBuzzkill,
		ShirtSuperheroBuzzkill,
		PantsSuperheroBuzzkill,
		ShoesSuperheroBuzzkill,
		MaskSuperheroBuzzkill,
		LabGreenCanisterHoseShort,
		TutorialSleepPod,
		TutorialSleepPodOpen,
		TutorialFloorCenter,
		TutorialFloorRight,
		TutorialFloorLeft,
		TutorialCable,
		HairSuperheroBuzzkill,
		HieroglyphA03,
		HieroglyphA04,
		HieroglyphA05,
		HieroglyphA06,
		HieroglyphB03,
		HieroglyphB04,
		HieroglyphB05,
		HieroglyphB06,
		HieroglyphB07,
		HieroglyphC01,
		HieroglyphC02,
		HieroglyphC03,
		HieroglyphC04,
		HieroglyphC05,
		HieroglyphC06,
		HieroglyphC07,
		HieroglyphC08,
		HieroglyphD01,
		HieroglyphD02,
		HieroglyphD03,
		HieroglyphD04,
		HieroglyphD05,
		HieroglyphD06,
		HieroglyphD07,
		HieroglyphD08,
		HieroglyphE02,
		HieroglyphE03,
		HieroglyphE04,
		HieroglyphE05,
		HieroglyphE06,
		HieroglyphE07,
		HieroglyphF01,
		HieroglyphF02,
		HieroglyphF03,
		HieroglyphF04,
		HieroglyphF05,
		HieroglyphF06,
		HieroglyphF07,
		HieroglyphF08,
		HieroglyphG01,
		HieroglyphG02,
		HieroglyphG03,
		HieroglyphG04,
		HieroglyphG05,
		HieroglyphG06,
		HieroglyphG07,
		HieroglyphG08,
		HieroglyphH02,
		HieroglyphH03,
		HieroglyphH04,
		HieroglyphH05,
		HieroglyphH06,
		HieroglyphH07,
		HieroglyphI01,
		HieroglyphI02,
		HieroglyphI03,
		HieroglyphI04,
		HieroglyphI05,
		HieroglyphI06,
		HieroglyphI07,
		HieroglyphI08,
		HieroglyphJ01,
		HieroglyphJ02,
		HieroglyphJ03,
		HieroglyphJ04,
		HieroglyphJ05,
		HieroglyphJ06,
		HieroglyphJ07,
		HieroglyphJ08,
		HieroglyphK02,
		HieroglyphK03,
		HieroglyphK04,
		HieroglyphK05,
		HieroglyphK06,
		HieroglyphK07,
		HieroglyphL01,
		HieroglyphL02,
		HieroglyphL03,
		HieroglyphL04,
		HieroglyphL05,
		HieroglyphL06,
		HieroglyphL07,
		HieroglyphL08,
		HieroglyphM01,
		HieroglyphM02,
		HieroglyphM03,
		HieroglyphM04,
		HieroglyphM05,
		HieroglyphM06,
		HieroglyphM07,
		HieroglyphM08,
		HieroglyphN03,
		HieroglyphN04,
		HieroglyphN05,
		HieroglyphN06,
		HieroglyphO01,
		HieroglyphO02,
		HieroglyphO03,
		HieroglyphO04,
		HieroglyphO05,
		HieroglyphO06,
		HieroglyphO07,
		HieroglyphO08,
		HieroglyphP02,
		HieroglyphP03,
		HieroglyphP04,
		HieroglyphP05,
		HieroglyphP06,
		HieroglyphP07,
		HieroglyphQ02,
		HieroglyphQ03,
		HieroglyphQ04,
		HieroglyphQ05,
		HieroglyphQ06,
		HieroglyphQ07,
		HieroglyphBlank,
		WeaponSuperheroBuzzkill,
		WeaponGunEasterBazooka,
		Graffiti10a,
		Graffiti10b,
		Graffiti10c,
		Graffiti10d,
		Graffiti10e,
		Graffiti10f,
		Graffiti10g,
		Graffiti10h,
		Graffiti10i,
		WingsFaerieEaster,
		HatEasterFlowers,
		DressFaerieEaster,
		SuitBarrel,
		TutorialCablePortal,
		LabBackground1HitThrough,
		LabBackground4HitThrough,
		HieroglyphBlender01,
		HieroglyphBlender02,
		HieroglyphBlender03,
		HieroglyphBlender04,
		HieroglyphBlender05,
		HieroglyphBlender06,
		HieroglyphBlender07,
		HieroglyphBlender08,
		HieroglyphTextA01,
		HieroglyphTextA02,
		HieroglyphTextA03,
		HieroglyphTextA04,
		HieroglyphTextB01,
		HieroglyphTextB02,
		HieroglyphTextB03,
		HieroglyphTextB04,
		DarknessStatueA01,
		DarknessStatueA02,
		DarknessStatueA03,
		DarknessStatueA04,
		DarknessStatueA05,
		DarknessStatueA06,
		DarknessStatueA07,
		DarknessStatueA08,
		DarknessStatueA08A,
		DarknessStatueA09,
		DarknessStatueA10,
		DarknessStatueA11,
		DarknessStatueA11A,
		DarknessStatueA11AB,
		DarknessStatueA11ABC,
		DarknessStatueA11AC,
		DarknessStatueA11BC,
		DarknessStatueA12,
		DarknessStatueB01,
		DarknessStatueB02,
		DarknessStatueB03,
		DarknessStatueB04,
		DarknessStatueB05,
		DarknessStatueB06,
		DarknessStatueB07,
		DarknessStatueB08,
		DarknessStatueB09,
		DarknessStatueB10,
		DarknessStatueB11,
		DarknessStatueB12,
		LightStatueA01,
		LightStatueA02,
		LightStatueA03,
		LightStatueA04,
		LightStatueA05,
		LightStatueA06,
		LightStatueA07,
		LightStatueA08,
		LightStatueA08A,
		LightStatueA09,
		LightStatueA10,
		LightStatueA11,
		LightStatueA11A,
		LightStatueA11AB,
		LightStatueA11ABC,
		LightStatueA11AC,
		LightStatueA11BC,
		LightStatueA12,
		LightStatueB01,
		LightStatueB02,
		LightStatueB03,
		LightStatueB04,
		LightStatueB05,
		LightStatueB06,
		LightStatueB07,
		LightStatueB08,
		LightStatueB09,
		LightStatueB10,
		LightStatueB11,
		LightStatueB12,
		DarknessEntrance,
		LightEntrance,
		BrokenComputer,
		PantsBunny,
		GlovesSuperheroRetributor,
		StalactitesBrown,
		StalactitesGrey,
		StalagmitesBrown,
		StalagmitesGrey,
		RiftPortal,
		AlienCrackedBlock,
		AlienCraterBlock,
		AlienCryptoniteBlock,
		AlienFlowers,
		AlienLightPlant,
		AlienMushroom,
		AlienPoisonPlant,
		AlienPurpleBackground,
		AlienRockBlock,
		AlienBlockRuins1,
		AlienBlockRuins2,
		AlienPillarRuins,
		AlienSlime,
		AlienSoilBlock,
		AlienTentacleTrap,
		AlienTree,
		AlienArrowSign,
		AlienBackgroundDark1,
		AlienBackgroundDark2,
		AlienBackgroundDark3,
		AlienBackgroundDark4,
		AlienBackgroundDark5,
		AlienBackgroundDark6,
		AlienBackgroundPurple1,
		AlienBackgroundPurple2,
		AlienBackgroundPurple3,
		AlienBackgroundPurple4,
		AlienBackgroundPurple5,
		AlienBackgroundPurple6,
		AlienBlockBlue1,
		AlienBlockBlue2,
		AlienBlockBlue3,
		AlienBlockBlue4,
		AlienBlockDark1,
		AlienBlockDark2,
		AlienBlockDark3,
		AlienBlockDark4,
		AlienChair,
		AlienChest,
		AlienColumn,
		AlienComputer,
		AlienDarkWindow,
		AlienPurpleWindow,
		AlienElevator,
		AlienLightGreen,
		AlienLightPurple,
		AlienHangingLightGreen,
		AlienHangingLightPurple,
		AlienInfoScreen,
		AlienLaserTrap,
		AlienLightPillar,
		AlienMine,
		AlienPipes,
		AlienPlatform,
		AlienPodBlue,
		AlienPodPurple,
		AlienSign,
		AlienTable,
		AlienTurret,
		AdTV,
		FamiliarLock1A,
		FamiliarLock2A,
		FamiliarLock3A,
		FamiliarLock4A,
		FamiliarLock5A,
		FamiliarLock6A,
		FamiliarLock6B,
		FamiliarLock6C,
		FamiliarLock7A,
		FamiliarGem1A,
		FamiliarGem2A,
		FamiliarGem3A,
		FamiliarGem4A,
		FamiliarGem5A,
		FamiliarBlockSoil1A,
		FamiliarBlockWood1A,
		FamiliarBlockMarble1A,
		FamiliarBlockSteel1A,
		FamiliarBlockObsidian1A,
		FamiliarBlockMagicstuff1A,
		FamiliarBlockSand1A,
		FamiliarBlockGranite1A,
		FamiliarBlockWater1A,
		FamiliarBlockLava1A,
		BackDecorativeBackpack,
		HatEarsFoxySkin,
		NeckSpaceStrapsPurple,
		NeckSpaceStrapsGreen,
		MaskDeepOne,
		WingsMechanicalGolden,
		AlienStonesBlock,
		TailAlien,
		GlovesRingYellow,
		GlovesRingTurquoise,
		GlovesRingRose,
		ContactLensesAlien,
		BlueprintWingsMechanicalGolden,
		MessagingComputer,
		BlueprintWeaponSwordLaserClaymore,
		KukouriBlockBlack,
		Pinata2019,
		HatSombrero2019,
		SuitSuperheroHulkBlue,
		SuperHeroAltar,
		WeaponWiringTool,
		WiringTriggerSwitch,
		WiringTriggerButton,
		WiringTriggerLever,
		WiringTriggerPressurePad,
		WiringTriggerProximitySensor,
		WiringLogicGateAND,
		WiringLogicGateNAND,
		WiringLogicGateOR,
		WiringLogicGateNOR,
		WiringLogicGateXOR,
		WiringLogicGateXNOR,
		WiringLogicGateNOT,
		FireballTriggerTrap,
		OnOffLight,
		DisappearingBlock,
		WeatherMachine,
		HatFrog,
		WeaponSunUmbrella,
		GlassesSwimGoggles,
		NeckFloaterCat,
		DressHawaiian,
		ShirtFakeMuscles,
		PantsMermaid,
		NeckHawaiianFlowers,
		ShoesBeachSlippers,
		WeaponLifeguardFloater,
		BackSharkFin,
		SoapBubbleMachine,
		Outhouse,
		CampingTent,
		ColaFridge,
		WiringInput,
		WiringOutput,
		WiringInputAndOutput,
		WeaponTridentPoseidon,
		HatCrownPoseidon,
		CapePoseidon,
		HatHavaiianFlower,
		PantsShortsLifeguard,
		HatSummerTurquoise,
		WiringLogicGateRANDOMIZER,
		YoutubeAward,
		ConsumableEpicPWRStone,
		FlameConstantTrap,
		SpikeTriggerTrap,
		WiringLogicGateDELAYTIMER,
		WiringLogicGateSIGNALHOLDER,
		WiringLogicGateTIMER,
		WiringLogicGateSIGNALDIVIDER,
		GreenRedLight,
		WiringTriggerButtonScifi,
		WiringTriggerPushButton,
		WiringTriggerGroundLeverWooden,
		WiringTriggerSwitchScifi,
		WiringTriggerPowerSwitch,
		PoisonConstantTrap,
		TrafficLightBlock,
		HatHelmetIceHockey,
		TrapdoorWired,
		WarningLight,
		PalmTree,
		MaskTurtlesHeroTurquoise,
		MaskTurtlesHeroYellow,
		MaskTurtlesHeroPink,
		MaskTurtlesHeroOrange,
		NeckHeroUtilityBeltTurquoise,
		NeckHeroUtilityBeltYellow,
		NeckHeroUtilityBeltPink,
		NeckHeroUtilityBeltOrange,
		WiringLogicGateTOGGLE,
		WiringTriggerButtonStone,
		ShirtSailor,
		PantsSailor,
		HatScarfSailor,
		PantsWheelchair,
		SuitSuperheroHulkRed,
		SuitSuperheroHulkGreen,
		SuitSuperheroHulkBlack,
		SuitSuperheroHulkPink,
		IronBarsBackground,
		SailBottom,
		SailMiddle,
		SailTop,
		ShipWall,
		ShipWallEnforced,
		ShipWallSupported,
		StoneBrickWall,
		StoneBrickWallBroken,
		StoneBrickWallIndent1,
		StoneBrickWallIndent2,
		StoneBrickWallIndent3,
		StoneBrickWallIndent4,
		StoneBrickWallIndent5,
		StoneBrickWallIndent6,
		TimberWall,
		TimberWallSupported,
		TimberWallWindow,
		DeadEyeBase,
		ShipGunPort,
		WoodenShipHull,
		WoodenShipHullFramed,
		WoodenShipHullNailed,
		WoodenShipHullEnforced,
		CannonBalls,
		ChainDarkLarge,
		ChainDarkMedium,
		ChainDarkSmall,
		DeadEyes,
		GunnyBags,
		LongDinnerTable,
		OilLantern,
		PierSupportPole,
		PirateCannon,
		PirateFlag,
		Ratlines,
		RopeFence,
		RopeOnTheWall,
		ShipBoom,
		ShipCabinSupport,
		ShipMast,
		ShipPlatform,
		ShipRope,
		ShipWheel,
		ShipWoodenRailing,
		GreenParrot,
		TortureCage,
		WoodenBucket,
		WoodenCupboard,
		WoodenPier,
		WoodenStool,
		Barnacles,
		CoralGorgonian,
		CoralMontipora,
		CoralTable,
		CoralTube,
		JellyfishBlue,
		JellyfishElectric,
		PufferFishTrap,
		SeaGrass,
		SeastarLarge,
		SeastarSmall,
		Seaweed,
		SunkenAnchor,
		SunkenDivingHelmet,
		WaterFall,
		BloodFall,
		AcidFall,
		WaterDarkRiverFall,
		EarPirateRing,
		HairPirateDreadlocks,
		HatPrivateerRed,
		HatPrivateerBlue,
		HatPrivateerPurple,
		GlassesPirateEyepatch,
		BeardPirateBlackBeard,
		HatBlackBeard,
		CoatBlackBeard,
		PantsBlackBeard,
		ShoesBlackBeard,
		DressColonialLady,
		GlassesEyesmudge,
		HatBuccaneer,
		ShirtBuccaneer,
		PantsBuccaneer,
		CoatNavalOfficer,
		HairWigNavalOfficer,
		HatNavalOfficer,
		PantsNavalOfficer,
		ShoesNavalOfficer,
		CoatPirateCaptain,
		HatPirateCaptain,
		PantsPirateCaptain,
		ShoesPirateCaptain,
		ShirtPirateCaribbean,
		PantsPirateCaribbean,
		BeardPirateCaribbean,
		WeaponSwordFalchion,
		WeaponSwordRapier,
		WeaponSwordSabre,
		WeaponAxeBoarding,
		WeaponGunFlintlock,
		HatColonialLady,
		FamiliarParrot1A,
		FamiliarParrot2A,
		FamiliarParrot3A,
		FamiliarParrot4A,
		ThinRope,
		ShirtBirdTribe,
		PantsBirdTribe,
		MaskBirdTribe,
		HairBirdTribe,
		MaskPixelbot,
		HatPixelJester,
		MaskPixelJester,
		OverallsPixelJester,
		ShoesPixelJester,
		WeaponClubPixelJester,
		WeaponGoldenClaymore,
		GlassesSilver,
		CapeThousandDays,
		MaskSnorkelGreen,
		ShoesFlippersGreen,
		SuitMannequin,
		PantsWoodyTwoLegs,
		WeaponStaffCaster,
		ArmchairWhite,
		BathtubGolden,
		BedBlack,
		ClassicPaintingLarge,
		GlassPlatform,
		FireplaceGothic,
		LanternBlue,
		LanternRed,
		LanternGreen,
		MirrorOval,
		MirrorRectangle,
		Oil,
		PunchingBag,
		RockPillar,
		SandWall,
		SofaBrown,
		Telescope,
		TilePurple,
		TileGlassRed,
		TileGlassYellow,
		TileGlassGreen,
		TileGlassBlue,
		TileGlassPurple,
		TileGlassBlack,
		TreeTrunkBlock,
		TreeTrunkWall,
		WallShelfWooden,
		WashingMachine,
		WaterClear,
		WaterClearFall,
		HatHelmetJigasa,
		HatHoodNinjaBlack,
		MaskSamuraiGolden,
		WeaponSwordNinjato,
		ShirtNinjaBlack,
		ShirtArmorKnight,
		PantsArmorKnight,
		HatHelmetArmorKnight,
		WeaponSwordKnight,
		BlueprintShirtArmorKnight,
		BlueprintPantsArmorKnight,
		BlueprintHatHelmetArmorKnight,
		BlueprintWeaponSwordKnight,
		WeaponSwordWooden,
		CapeAchievement120,
		FishDumbFishTiny,
		FishDumbFishSmall,
		FishDumbFishMedium,
		FishDumbFishLarge,
		FishDumbFishHuge,
		LureRadioactiveWorm,
		FishAcidPufferTiny,
		FishAcidPufferSmall,
		FishAcidPufferMedium,
		FishAcidPufferLarge,
		FishAcidPufferHuge,
		TrophyFishAcidPuffer,
		TrophyFishDumbFish,
		ConsumableTreasureChestBronze,
		ConsumableTreasureChestSilver,
		ConsumableTreasureChestGolden,
		ConsumableGemPouchBronze,
		ConsumableGemPouchSilver,
		ConsumableGemPouchGolden,
		ConsumableTreasureKeyBronze,
		ConsumableTreasureKeySilver,
		ConsumableTreasureKeyGolden,
		OrbWeatherNone,
		OrbWeatherHeavyRain,
		OrbWeatherPixelTrail,
		PixelBlockToledo,
		PixelBlockCabSav,
		PixelBlockTawnyPort,
		PixelBlockCopperRust,
		PixelBlockChestnutRose,
		PixelBlockRajah,
		PixelBlockAlbescentWhite,
		PixelBlockStarship,
		PixelBlockApple,
		PixelBlockSalem,
		PixelBlockEden,
		PixelBlockBlack,
		PixelBlockShipGray,
		PixelBlockSaltBox,
		PixelBlockAmethystSmoke,
		PixelBlockMoonRaker,
		PixelBlockWhite,
		PixelBlockAnakiwa,
		PixelBlockCyan,
		PixelBlockScienceBlue,
		PixelBlockResolutionBlue,
		PixelBlockBlackRock,
		PixelBlockValhalla,
		PixelBlockSeance,
		PixelBlockBrilliantRose,
		PixelBlockClassicRose,
		PixelBlockSaffron,
		PixelBlockTango,
		PixelBlockRed,
		PixelBlockTamarillo,
		PixelBlockDeluge,
		PixelBlockAstronaut,
		PixelBackgroundToledo,
		PixelBackgroundCabSav,
		PixelBackgroundTawnyPort,
		PixelBackgroundCopperRust,
		PixelBackgroundChestnutRose,
		PixelBackgroundRajah,
		PixelBackgroundAlbescentWhite,
		PixelBackgroundStarship,
		PixelBackgroundApple,
		PixelBackgroundSalem,
		PixelBackgroundEden,
		PixelBackgroundBlack,
		PixelBackgroundShipGray,
		PixelBackgroundSaltBox,
		PixelBackgroundAmethystSmoke,
		PixelBackgroundMoonRaker,
		PixelBackgroundWhite,
		PixelBackgroundAnakiwa,
		PixelBackgroundCyan,
		PixelBackgroundScienceBlue,
		PixelBackgroundResolutionBlue,
		PixelBackgroundBlackRock,
		PixelBackgroundValhalla,
		PixelBackgroundSeance,
		PixelBackgroundBrilliantRose,
		PixelBackgroundClassicRose,
		PixelBackgroundSaffron,
		PixelBackgroundTango,
		PixelBackgroundRed,
		PixelBackgroundTamarillo,
		PixelBackgroundDeluge,
		PixelBackgroundAstronaut,
		ColorOMat,
		PortalPassword,
		WeaponGunBazookaDubstep,
		BlueprintWeaponGunBazookaDubstep,
		OilFall,
		ScreenshotForbidden,
		OrbWeatherSandStorm,
		OrbWeatherLightRain,
		OrbWeatherLightSnow,
		OrbWeatherSnowStorm,
		MaskTentacleshooter,
		GlovesFlameEnemy,
		EarsTiger,
		ExtraDropFragmentLight,
		ExtraDropFragmentDark,
		OrbWeatherDeepNether,
		ShirtHoodieOrange,
		ShoesLemmy,
		PantsLemmy,
		ShirtLemmy,
		Graffiti11a,
		Graffiti11b,
		Graffiti11c,
		Graffiti11d,
		Graffiti11e,
		Graffiti11f,
		Graffiti11g,
		Graffiti11h,
		Graffiti11i,
		ClanTotem,
		HairPuffyYellow,
		HairSpikyJPopGreen,
		HairCynthia,
		HairAfroAuburn,
		HairEtika,
		HairArchyBlack,
		HairPuffyPurple,
		HairDeVil,
		HairCurlyCurtainsPink,
		HairFringeSpikyBlue,
		HairLongRedBlack,
		HairFringeSpikyGreen,
		HairCarrotTop,
		HairKhaleesiBlonde,
		WingsDarkSprite,
		HatHaloBlood,
		WeaponSpiritClaw,
		MaskTaunter,
		HatHelmetDemonic,
		ContactLensesScreamingEyes,
		MaskScaryFace,
		TailTaunter,
		HatHornsTaunter,
		ShirtScaryGreenStripe,
		MaskGhoulFemale,
		HairFranksBride,
		SuitGhost,
		HatImmisCat,
		NecklaceSpectral,
		BlueprintNecklaceSpectral,
		HatCleaverThroughHead,
		HalloweenCannon,
		OrbWeatherHalloween,
		ClanQuestBot,
		OrbWeatherHalloweenTower,
		BlueprintSuitGhost,
		Cockroach,
		MaskHauntedMonkey,
		ShirtHauntedMonkey,
		PantsHauntedMonkey,
		TailHauntedMonkey,
		WeaponDualBananas,
		BlueprintWeaponSwordWolfBlade,
		WeaponSwordWolfBlade,
		BlueprintWeaponSwordFish,
		WeaponSwordFish,
		ShirtFrostBorn,
		PantsFrostBorn,
		ShoesFrostBorn,
		HoodFrostBorn,
		WeaponSwordFrostBorn,
		BackhandItemShieldFrostBorn,
		HatHelmetRacingSanta,
		BeardSideburnsSanta,
		HatWinterHat,
		OverallsPenguin,
		HatHoodPenguin,
		BlueprintJetPackSnow,
		JetPackSnow,
		FamiliarOwlSnow1A,
		BlueprintWeaponStaffSunrise,
		WeaponStaffSunrise,
		WingsCombo,
		MaskFacePaintClanLight,
		MaskFacePaintClanDark,
		ShirtHoodieClanLight,
		ShirtHoodieClanDark,
		WingsClanLight,
		WingsClanDark,
		WeaponSwordClanLight,
		WeaponSwordClanDark,
		MaskGasClanLight,
		MaskGasClanDark,
		GlassesVisorClanLight,
		GlassesVisorClanDark,
		HatCrownClanLight,
		HatCrownClanDark,
		NecklaceClanLight,
		NecklaceClanDark,
		WeaponShieldClanLight,
		WeaponShieldClanDark,
		FamiliarClanLight1A,
		FamiliarClanDark1A,
		ShirtFatSanta,
		GlovesWristbandsRed,
		HatWoolyBlue,
		HatWoolyRed,
		HubSignClans1,
		HubSignClans2,
		HubSignClans3,
		MaskKitsune,
		HatTophatSilly,
		DoorClan,
		Graffiti12a,
		Graffiti12b,
		Graffiti12c,
		Graffiti12d,
		Graffiti12e,
		Graffiti12f,
		Graffiti12g,
		Graffiti12h,
		Graffiti12i,
		Graffiti13a,
		Graffiti13b,
		Graffiti13c,
		Graffiti13d,
		Graffiti13e,
		Graffiti13f,
		MaskFaceScarfRed,
		SafeBox,
		MaskFaceScarfGreen,
		WeaponGunIceRifle,
		HatBaseballCapRed,
		FamiliarLock7B,
		HubSignBank1,
		HubSignBank2,
		HubSignBank3,
		BankBackground1,
		BankBackground2,
		BankBackground3,
		BankBackground4,
		BankBackground5,
		BankBackground6,
		BankBackground7,
		BankBackground8,
		BankBackground9,
		BankBackground10,
		BankBackground11,
		ShardFrost,
		LockBattleFaction,
		BattleScoreBoardFaction,
		CheckPointFactionDark,
		CheckPointFactionLight,
		PortalFactionDark,
		PortalFactionLight,
		DoorFactionDark,
		DoorFactionLight,
		DonationBox,
		GuestBook,
		LockWorldBattleFaction,
		HatChineseCapRed,
		WeaponSwordSabreChinese,
		AnniversaryCake3,
		AnniversaryJukebox,
		PaperLantern,
		GoldenRatStatue,
		BlueprintWeaponSwordHellhound,
		WeaponSwordHellhound,
		WeaponAxeClover,
		HatPatricksHorned,
		HatEarsCatGreen,
		ShirtTartan,
		SkirtTartan,
		ShoesTartan,
		HatTartan,
		HairAfroGreen,
		SuitMorphsuitGreen,
		DecorativeRedFan,
		HatCrownRat,
		FireworksHuge2,
		CapeAdminMidnightWalkerTriple,
		WiringTriggerPressurePadSecret,
		DisappearingBlockSecret01,
		DisappearingBlockSecret02,
		DisappearingBlockSecret03,
		DarknessFactionLight,
		LightFactionLight,
		TimeFactionLight,
		PowerLift,
		TeslaSphereConstant,
		ShirtHoodieBlue,
		ShardFlame,
		DonationBoxValentines,
		ShirtPinkTuxedo,
		WeaponSwordHeartBreaker,
		ShirtGopnik,
		PantsGopnik,
		HatHeartAntennas,
		ToffeeBlock,
		DressWedding20,
		SofaRed,
		CottonCandyPlatform,
		OrbWeatherHearts,
		ShirtHoodiePink,
		HeartLamp,
		CandyCanePlatform,
		BlueprintWeaponSwordBananasplit,
		WeaponSwordBananasplit,
		PantsSnake,
		Graffiti14a,
		Graffiti14b,
		Graffiti14c,
		Graffiti14d,
		Graffiti14e,
		Graffiti14f,
		Graffiti14g,
		Graffiti14h,
		Graffiti14i,
		Graffiti15a,
		Graffiti15b,
		Graffiti15c,
		Graffiti15d,
		Graffiti15e,
		Graffiti15f,
		Graffiti15g,
		Graffiti15h,
		Graffiti15i,
		ShirtPyjamasPink,
		PantsPyjamasPink,
		MaskOldTV,
		LoreBot,
		LoreSign,
		WingsPegasus,
		NecklaceWorm,
		FishPiranhaTiny,
		FishPiranhaSmall,
		FishPiranhaMedium,
		FishPiranhaLarge,
		FishPiranhaHuge,
		TrophyFishPiranha,
		WeaponGunPlasmaBazooka,
		ShirtSchoolUniMale,
		PantsSchoolUniMale,
		ShirtSchoolUniFemale,
		SkirtSchoolUniFemale,
		PixelBlockBalticSea,
		PixelBlockBittersweet,
		PixelBlockBracken,
		PixelBlockCafeRoyale,
		PixelBlockDarkTan,
		PixelBlockDodgerBlue,
		PixelBlockEndeavour,
		PixelBlockForestGreen,
		PixelBlockJapaneseLaurel,
		PixelBlockKorma,
		PixelBlockTuscany,
		PixelBackgroundBalticSea,
		PixelBackgroundBittersweet,
		PixelBackgroundBracken,
		PixelBackgroundCafeRoyale,
		PixelBackgroundDarkTan,
		PixelBackgroundDodgerBlue,
		PixelBackgroundEndeavour,
		PixelBackgroundForestGreen,
		PixelBackgroundJapaneseLaurel,
		PixelBackgroundKorma,
		PixelBackgroundTuscany,
		PixelPlatformToledo,
		PixelPlatformCabSav,
		PixelPlatformTawnyPort,
		PixelPlatformCopperRust,
		PixelPlatformChestnutRose,
		PixelPlatformRajah,
		PixelPlatformAlbescentWhite,
		PixelPlatformStarship,
		PixelPlatformApple,
		PixelPlatformSalem,
		PixelPlatformEden,
		PixelPlatformBlack,
		PixelPlatformShipGray,
		PixelPlatformSaltBox,
		PixelPlatformAmethystSmoke,
		PixelPlatformMoonRaker,
		PixelPlatformWhite,
		PixelPlatformAnakiwa,
		PixelPlatformCyan,
		PixelPlatformScienceBlue,
		PixelPlatformResolutionBlue,
		PixelPlatformBlackRock,
		PixelPlatformValhalla,
		PixelPlatformSeance,
		PixelPlatformBrilliantRose,
		PixelPlatformClassicRose,
		PixelPlatformSaffron,
		PixelPlatformTango,
		PixelPlatformRed,
		PixelPlatformTamarillo,
		PixelPlatformDeluge,
		PixelPlatformAstronaut,
		PixelPlatformBalticSea,
		PixelPlatformBittersweet,
		PixelPlatformBracken,
		PixelPlatformCafeRoyale,
		PixelPlatformDarkTan,
		PixelPlatformDodgerBlue,
		PixelPlatformEndeavour,
		PixelPlatformForestGreen,
		PixelPlatformJapaneseLaurel,
		PixelPlatformKorma,
		PixelPlatformTuscany,
		BlueprintWeaponSwordMantel,
		WeaponSwordMantel,
		BlueprintWeaponAxeOutlander,
		WeaponAxeOutlander,
		WingsEmerald,
		OverallsRobochick,
		GlovesRobochick,
		MaskRobochick,
		WeaponGunTeslapistol,
		BlueprintWeaponGunTeslapistol,
		BlueprintWeaponSwordTentacle,
		WeaponSwordTentacle,
		PetDog,
		ShirtTuxedoGreen,
		HatEarmuffsSilencer,
		MaskLiarsNose,
		MaskSurgicalWhite,
		LureLuckyLure,
		MaskEggHunterTribe20,
		WeaponEggHunterTribe20,
		EarRingGoldspeech,
		FamiliarByteCoin1A,
		ConsumableNetherPresent,
		WeaponNetherKey,
		WeaponDualNetherBlades,
		PotionDamageFightingNetherMiniboss1,
		OverallsHotDog,
		HatFoil,
		HatHelmetVisorPWRYellow,
		GlovesPWRYellow,
		ShoesPWRYellow,
		SuitPWRYellow,
		BlueprintHatHelmetVisorPWRYellow,
		BlueprintGlovesPWRYellow,
		BlueprintShoesPWRYellow,
		BlueprintSuitPWRYellow,
		HatStrawberry,
		HatCookingPot,
		HatTrafficCone,
		MaskBanditSkull,
		MaskOwl,
		MaskEarth,
		MaskSynthwave,
		HatAlienController,
		SuitSuperheroHulkYellow,
		HatCrab,
		HatHelmetLegionaryPlain,
		HatHelmetLegionaryOfficer,
		HatHelmetLegionaryGeneral,
		HatHelmetSpartan,
		ShoesLegionary,
		ShoesSpartan,
		ShirtLegionaryPlain,
		ShirtLegionaryOfficer,
		ShirtSpartan,
		TogaSenator,
		HatCrownSenator,
		HatHelmetGladiator,
		PetCat,
		PetSlime,
		GlovesSpartanWristGuards,
		DressGreek,
		SuitSleevlesRed,
		HatSombrero2020,
		Pinata2020,
		VirtualPetDog,
		VirtualPetCat,
		VirtualPetSlime,
		DressWaterfall,
		HatIceCream,
		GlassesSunRetrospectacular,
		NeckFloaterDoughnut,
		WeaponVihta,
		WingsWatermelon,
		WeaponStaffStarfish,
		PetShopBackground1,
		PetShopBackground2,
		PetShopBackground3,
		PetShopBackground4,
		PetShopBackground5,
		PetShopBackground6,
		PetShopBackground7,
		PetShopBackground8,
		PetShopBackground9,
		PetShopBackground10,
		PetShopBackground11,
		PetShopBackground12,
		PetShopBackground13,
		PetShopBackground14,
		PetShopBackground15,
		OverallsBanana,
		RobesLight,
		HubSignPetShop1,
		HubSignPetShop2,
		HubSignPetShop3,
		HubSignPetShop4,
		HubSignPetShop5,
		HubSignPetShop6,
		PetFoodDogBasic,
		PetFoodDogPremium,
		PetFoodCatBasic,
		PetFoodCatPremium,
		PetFoodSlimeBasic,
		PetFoodSlimePremium,
		PetMedicineBasic,
		PetMedicinePremium,
		FamiliarTeddy1A,
		FamiliarTeddy2A,
		FamiliarTeddy3A,
		HatHoodLight,
		HatHelmetSpace,
		ShoesSpace,
		GlowesSpace,
		OverallsSpace,
		HatHelmetLight,
		ShirtArmorLight,
		PantsArmorLight,
		ShoesLight,
		HatHelmetHercules,
		ShirtArmorHercules,
		WeaponClubHercules,
		WeaponSpearRoman,
		WeaponSwordSpartan,
		WeaponSwordRoman,
		BackHandShieldRoman,
		BackHandShieldSpartan,
		WiringTriggerPressurePadCustom,
		CeilingLampLight,
		CeilingLampDark,
		WiringTriggerPuzzleLoreLight,
		WiringTriggerPuzzleLoreDark,
		FamiliarCrown1A,
		BubblegumMachinePink,
		ConsumableBubblegumTokenBronze,
		ConsumableBubblegumTokenSilver,
		ConsumableBubblegumTokenGold,
		WeaponPopsicle,
		HatHaloSpectral,
		JetPackSpectral,
		WingsSpectral,
		ContactLensesSpectral,
		NecklaceRainbow,
		GlassesVisorSpectral,
		WeaponSwordSpectral,
		WeaponGunSpectral,
		HairSpectral,
		BlueprintWeaponSwordPiranha,
		WeaponSwordPiranha,
		MetalBackgroundSpecial,
		BackgroundCryptic01,
		BackgroundCryptic02,
		BackgroundCryptic03,
		BackgroundCryptic04,
		BackgroundCryptic05,
		BackgroundCryptic06,
		BlockFaction1,
		BlockFaction2,
		HairDreadlocksBlue,
		ShirtBeachBelly,
		HatBeach,
		SkirtTowel,
		PantsShortsGreen,
		WeaponBoomerang,
		HatSteam3yo,
		OrbLightingNone,
		OrbLightingDark,
		TempleBrick1,
		TempleBrick2,
		TempleBrick3,
		TempleBlock,
		TempleBlockDecorative1,
		TempleBlockDecorative2,
		TempleBrickBackground,
		TempleIndentTopBackground,
		TempleIndentMiddleBackground,
		TempleIndentBottomBackground,
		TempleStripesBackground,
		TemplePlainBackground,
		TemplePatternBackground,
		TemplePlainDirtyBackground,
		TempleDecorationTopLeftBackground,
		TempleDecorationTopRightBackground,
		TempleDecorationBottomLeftBackground,
		TempleDecorationBottomRightBackground,
		TempleDecorationTopBackground,
		TempleDecorationBottomBackground,
		TempleDecorationLeftBackground,
		TempleDecorationRightBackground,
		TempleDecorationStoneBackground,
		TempleDarkPlainBackground,
		TempleDarkStipesBackground,
		TempleDarkDecorationBackground,
		TemplePillar,
		TempleRocks,
		TempleWoodenPlatform,
		TempleStonePlatform,
		TempleStoneTable,
		TempleBench,
		TempleWoodenSupport,
		TempleBrazier,
		TempleHangingBrazier,
		TempleRoofLeft,
		TempleRoofRight,
		IvyPlant,
		SaunaStove,
		SoapBubbleMachineFrog,
		ArtificialSun,
		PortalCryptic,
		PortalPixelMines,
		PortalMineExit,
		MiningCartClaim,
		MiningTombStone,
		ConsumableMineKeyLevel2,
		ConsumableMineKeyLevel3,
		ConsumableMineKeyLevel4,
		ConsumableMineKeyLevel5,
		OrbLightingMining,
		MiningLightCrystalSmall,
		MiningLightCrystalMedium,
		MiningLightCrystalLarge,
		MiningTimeCrystalSmall,
		MiningTimeCrystalMedium,
		MiningTimeCrystalLarge,
		MiningSoil1,
		MiningSoil2,
		MiningSoil3,
		MiningSoil4,
		MiningSoil5,
		MiningRockHard2,
		MiningRockHard3,
		MiningLava1,
		MiningBedrock3,
		MiningRockSoft1,
		MiningBedrock2,
		MiningRockMedium1,
		MiningRockHard1,
		MiningBedrock1,
		MiningWoodBlock1,
		MiningGemStoneDiamond,
		MiningGemStoneEmerald,
		MiningGemStoneMoonStone,
		MiningGemStoneOpal,
		MiningGemStoneRuby,
		MiningGemStoneSapphire,
		MiningGemStoneSunStone,
		MiningGemStoneTopaz,
		MiningGemStoneZircon,
		MiningBackground1,
		MiningBackground2,
		MiningBackground3,
		MiningBackground4,
		MiningBackground5,
		MiningBackground6,
		MiningBackground7,
		MiningBackground8,
		MiningGemDiamondTiny,
		MiningGemDiamondSmall,
		MiningGemDiamondMedium,
		MiningGemDiamondLarge,
		MiningGemDiamondHuge,
		MiningGemEmeraldTiny,
		MiningGemEmeraldSmall,
		MiningGemEmeraldMedium,
		MiningGemEmeraldLarge,
		MiningGemEmeraldHuge,
		MiningGemMoonStoneTiny,
		MiningGemMoonStoneSmall,
		MiningGemMoonStoneMedium,
		MiningGemMoonStoneLarge,
		MiningGemMoonStoneHuge,
		MiningGemOpalTiny,
		MiningGemOpalSmall,
		MiningGemOpalMedium,
		MiningGemOpalLarge,
		MiningGemOpalHuge,
		MiningGemRubyTiny,
		MiningGemRubySmall,
		MiningGemRubyMedium,
		MiningGemRubyLarge,
		MiningGemRubyHuge,
		MiningGemSapphireTiny,
		MiningGemSapphireSmall,
		MiningGemSapphireMedium,
		MiningGemSapphireLarge,
		MiningGemSapphireHuge,
		MiningGemSunStoneTiny,
		MiningGemSunStoneSmall,
		MiningGemSunStoneMedium,
		MiningGemSunStoneLarge,
		MiningGemSunStoneHuge,
		MiningGemTopazTiny,
		MiningGemTopazSmall,
		MiningGemTopazMedium,
		MiningGemTopazLarge,
		MiningGemTopazHuge,
		MiningGemZirconTiny,
		MiningGemZirconSmall,
		MiningGemZirconMedium,
		MiningGemZirconLarge,
		MiningGemZirconHuge,
		MiningEntranceBackground0,
		MiningEntranceBackground1,
		MiningEntranceBackground2,
		MiningEntranceBackground3,
		MiningEntranceBackground4,
		MiningEntranceBackground5,
		MiningEntranceBackground6,
		MiningEntranceBackground7,
		MiningEntranceBackground8,
		MiningEntranceBackground9,
		MiningEntranceBackground10,
		MiningEntranceBackground11,
		MiningEntranceBackground12,
		MiningEntranceBackground13,
		MiningEntranceBackground14,
		MiningEntranceBackground15,
		MiningEntranceBackground16,
		MiningEntranceBackground17,
		MiningEntranceBackground18,
		MiningEntranceBackground19,
		MiningEntranceBackground20,
		MiningEntranceBackground21,
		MiningShaftBackground0,
		MiningShaftBackground1,
		MiningShaftBackground2,
		MiningShaftBackground3,
		MiningShaftBackground4,
		MiningShaftBackground5,
		MiningCartProp,
		InvisibleBackground,
		WeaponPickaxeCrappy,
		WeaponPickaxeFlimsy,
		WeaponPickaxeBasic,
		WeaponPickaxeSturdy,
		WeaponPickaxeHeavy,
		WeaponPickaxeMaster,
		WeaponPickaxeEpic,
		TrophyMiningGemstoneDiamond,
		TrophyMiningGemstoneEmerald,
		TrophyMiningGemstoneMoonStone,
		TrophyMiningGemstoneOpal,
		TrophyMiningGemstoneRuby,
		TrophyMiningGemstoneSapphire,
		TrophyMiningGemstoneSunStone,
		TrophyMiningGemstoneTopaz,
		TrophyMiningGemstoneZircon,
		PortalMiningEntry,
		MiningHideEntrancePortalWater,
		NecklacePendantBrightness,
		NecklacePendantMoment,
		GlassesDeepDweller,
		GlassesExcavator,
		HatBandHeadlamp,
		HatHelmetMining,
		HatHelmetExcavator,
		HatDeepDweller,
		GlassesMonocleAppraisal,
		ShoesExcavator,
		GlovesExcavator,
		ShoesDeepDweller,
		MoustacheExcavator,
		BeardDeepDweller,
		BackMinerBackpack,
		MaskGasMiner,
		HatEarsMouse,
		TailMouse,
		ShirtDeepDweller,
		PantsDeepDweller,
		BackhandItemCanaryBird,
		OrbWeatherMining,
		MiningMushrooms1,
		MiningMushrooms2,
		MiningMushrooms3,
		MiningCrate1,
		MiningIngredientShoe,
		MiningIngredientRustyNail,
		MiningIngredientRope,
		MiningIngredientTinCan,
		MiningIngredientMatchBox,
		MiningIngredientBucket,
		MiningIngredientGoldTooth,
		MiningIngredientSilverCoin,
		MiningIngredientPocketWatch,
		ShirtExcavator,
		OrbLightingLesserDark,
		OrbLightingGreatDark,
		MiningStalactitesTop,
		MiningStalactitesBottom,
		MiningRocks1,
		MiningRocks2,
		MiningStackedRocks1,
		MiningStackedRocks2,
		MiningCrate2,
		MiningCrate3,
		MiningBat,
		MiningSpider,
		MiningTorch,
		MiningNuggetBronze,
		MiningNuggetSilver,
		MiningNuggetGold,
		MiningNuggetPlatinum,
		HatHelmetWatermelon,
		MaskFaceSkull,
		CapeNecromancer,
		ConsumableMiningPickaxeRepairKit,
		MiningNuggetDark,
		HubSignMining1,
		HubSignMining2,
		HubSignMining3,
		HubSignMining4,
		HubSignMining5,
		HubSignMining6,
		MiningWheelOfFortune,
		MiningDarkStone,
		ConsumableMiningToken,
		JetPackLongJumpAchievement,
		MiningDarkVendorBackground1,
		MiningDarkVendorBackground2,
		MiningDarkVendorBackground3,
		MiningDarkVendorBackground4,
		MiningDarkVendorBackground5,
		MiningDarkVendorBackground6,
		MiningDarkVendorBackground7,
		MiningDarkVendorBackground8,
		MiningDarkVendorBackground9,
		ShirtHoodieWhite,
		WeaponAxeBone,
		WeaponSwordSabreGolden,
		CoatWitchHunter,
		PantsWitchHunter,
		HatWitchHunter,
		ShoesWitchHunter,
		MaskWitchHunter,
		WeaponDualWitchHunter,
		WeaponCrossbowMechanical,
		WeaponSwordSwiftSlicer,
		FamiliarBabyFireWyvern1A,
		HatHelmetMiningGolden,
		WeaponPickaxeDark,
		FishingRodCarbonFiberDark,
		WingsTripple,
		CoatRainRed,
		JetRaceBasicBlock1,
		JetRaceBasicBlock2,
		JetRaceBasicBlock3,
		JetRaceBasicBlock4,
		JetRaceBasicBlock5,
		JetRaceBasicBlock6,
		JetRaceBasicBlock7,
		JetRaceBasicBlock8,
		JetRaceBasicBlock9,
		JetRaceBasicBlock10,
		JetRaceBasicBlock11,
		JetRaceBasicBlock12,
		JetRaceBasicBlock13,
		JetRaceBasicBlock14,
		JetRaceBasicBlock15,
		JetRaceBasicBlock16,
		JetRaceBasicBlock17,
		JetRaceBasicBlock18,
		JetRaceBasicBlock19,
		JetRaceBasicBlock20,
		JetRaceBasicBlock21,
		JetRaceBasicBlock22,
		JetRaceBasicBlock23,
		JetRaceBasicBlock24,
		JetRaceBasicBlock25,
		JetRaceBasicBlock26,
		JetRaceBasicBlock27,
		JetRaceBasicBlock28,
		JetRaceBasicBlock29,
		JetRaceBasicBlock30,
		JetRaceBasicBlock31,
		JetRaceBackgroundIndent1,
		JetRaceBackgroundIndent2,
		JetRaceBackgroundIndent3,
		JetRaceBackgroundIndent4,
		JetRaceBackgroundIndent5,
		JetRaceBackgroundIndent6,
		JetRaceBackgroundIndent7,
		JetRaceBackgroundTiles1,
		JetRaceBackgroundTiles2,
		JetRaceBackgroundTiles3,
		JetRaceBackgroundTiles4,
		JetRaceBackgroundPlate,
		JetRaceBackgroundWindow1,
		JetRaceBackgroundWindow2,
		JetRaceBackgroundWindow3,
		JetRaceBackgroundWindow4,
		JetRaceBackgroundWindow5,
		JetRaceBackgroundWindow6,
		MountFlyingJetRed,
		JetRaceAirVent,
		JetRaceAwardGate1,
		JetRaceAwardGate2,
		JetRaceAwardGate3,
		JetRaceDoor,
		JetRaceElectronicsPanel,
		JetRaceHalogenLamp,
		JetRacePillar,
		JetRacePinballBumper,
		JetRaceDoorEdge,
		JetRaceSquarePillar,
		JetRacePipe,
		JetRaceSpeedBoost,
		JetRaceWireVertical,
		MaskDraugr,
		MaskFacehugger,
		MaskDarkIfrit,
		WingsFlaming,
		WingsGhost,
		WingsDarkIfrit,
		SuitGhostBlue,
		BeardDarkIfrit,
		PantsDarkIfrit,
		SuitMorphsuitBlack,
		PantsJorogumo,
		IngredientZombieHand,
		FishingIngredientFishBone,
		TorchUnholy,
		HelloBotSkeleton,
		OrbJetRaceBackground,
		MaskBurger,
		RobesCultist,
		WeaponSwordsDualSpirit,
		GlowesBraceletDarkEfreet,
		JetRaceBasicBlock32,
		JetRaceBasicBlock33,
		JetRaceElectricWireLarge,
		JetRaceForcefieldStart,
		JetRaceElectricConstantTrap,
		JetRaceTrampoline,
		JetRacePlasmaBlock,
		MountFlyingUfoBasic,
		MountFlyingPropellerWooden,
		MountFlyingRocketSkull,
		OverallsJetPilot,
		HatHelmetJetPilot,
		MaskOxygenJetPilot,
		OverallsBumblebee,
		HatBumblebee,
		GlassesBumblebee,
		WingsBumblebee,
		HatFlightCaptain,
		CoatFlightCaptain,
		PantsFlightCaptain,
		ShirtFlightCaptain,
		CoatAviator,
		PantsAviator,
		HatAviatorBrown,
		HatAviatorBlack,
		GlassesAviator,
		NeckScarfAviator,
		HatForeheadGlasses,
		CoatPilotGreen,
		CoatPilotBrown,
		GlassesPilot,
		HatHelmetRacerVisorUpYellow,
		HatHelmetRacerVisorUpRed,
		HatHelmetRacerVisorUpGreen,
		HatHelmetRacerVisorUpBlue,
		HatHelmetRacerVisorUpWhite,
		HatHelmetRacerVisorUpBlack,
		HatHelmetRacerYellow,
		HatHelmetRacerRed,
		HatHelmetRacerGreen,
		HatHelmetRacerBlue,
		HatHelmetRacerWhite,
		HatHelmetRacerBlack,
		MaskOxygenRacerYellow,
		MaskOxygenRacerRed,
		MaskOxygenRacerGreen,
		MaskOxygenRacerBlue,
		MaskOxygenRacerWhite,
		MaskOxygenRacerBlack,
		HatHelmetSpaceFighterPilot1,
		HatHelmetSpaceFighterPilot2,
		OverallsSpaceFighterPilot,
		MoustacheBaron,
		HatTiaraGoldenWings,
		HatTiaraBirdTribeShaman,
		NeckAmuletBirdTribeShaman,
		WingsBirdTribeShaman,
		TailBirdTribeShaman,
		BackParachute,
		HatParatrooperBeretPurple,
		HatPropeller,
		HatSideCapBlue,
		HatSideCapBrown,
		HatSideCapGreen,
		FamiliarKite1A,
		GlassesPilotVisorBlack,
		GlassesPilotVisorClear,
		GlassesPilotVisorRed,
		GlassesPilotVisorGreen,
		GlassesPilotVisorBlue,
		GlassesPilotVisorYellow,
		HatEarmuffsPink,
		MountFlyingBathtub,
		MountFlyingRocketBomb,
		MountFlyingEasterEgg,
		MountFlyingHotRod,
		MountFlyingPropellerYellow,
		MountFlyingPropellerFighter,
		MountFlyingPropellerBlue,
		MountFlyingStarFighter,
		MountFlyingJetBlue,
		MountFlyingRocketSpace,
		MountFlyingSantaSledge,
		JetRaceFinishline,
		RuleBotMount,
		JetRaceMysteryChest,
		JetRaceIngredientSilver,
		JetRaceIngredientGold,
		JetRaceCrestSilver,
		JetRaceCrestGold,
		JetRaceGroupPortal,
		JetRaceMysteryChestBackground1,
		JetRaceMysteryChestBackground2,
		JetRaceMysteryChestBackground3,
		JetRaceMysteryChestBackground4,
		JetRaceMysteryChestSign,
		ShirtXmasWoollyRed,
		PantsSeasonalRed,
		HatSeasonalRed,
		HatPomPomPink,
		NeckScarfSeasonalBlue,
		MaskNoseRudolf,
		HoodieXmasBlack,
		JetRaceMountVendorBackground1,
		JetRaceMountVendorBackground2,
		JetRaceMountVendorBackground3,
		JetRaceMountVendorBackground4,
		JetRaceMountVendorBackground5,
		JetRaceMountVendorBackground6,
		JetRaceMountVendorSign,
		JetRaceInfoNPCBackground1,
		JetRaceInfoNPCBackground2,
		JetRaceInfoNPCBackground3,
		JetRaceInfoNPCBackground4,
		JetRaceInfoNPCBackground5,
		JetRaceInfoNPCBackground6,
		JetRaceInfoNPCSign,
		JetRaceMountVendorBackground7,
		JetRaceMountVendorBackground8,
		JetRaceMountVendorBackground9,
		JetRaceInfoNPCBackground7,
		JetRaceInfoNPCBackground8,
		JetRaceInfoNPCBackground9,
		JetRaceMysteryChestBackground5,
		JetRaceMysteryChestBackground6,
		JetRaceStartBackground1,
		JetRaceStartBackground2,
		JetRaceStartBackground3,
		JetRaceStartBackground4,
		JetRaceStartBackground5,
		JetRaceStartBackground6,
		JetRaceStartBackground7,
		JetRaceStartBackground8,
		JetRaceStartBackground9,
		JetRaceStartSign,
		HatBabyCloud,
		JetRaceMine,
		JetRacePercentageBlock1,
		JetRacePercentageBlock2,
		JetRacePercentageBlock3,
		JetRaceCyanDoorEdge,
		JetRaceCyanSquarePillar,
		JetRaceBackgroundTilesCyan,
		HatWinterFox,
		ShoesWinterFox,
		GlowesWinterFox,
		OverallsWinterFox,
		TailWinterFox,
		HatCrownIceQueen,
		DressIceQueen,
		CapeIceQueen,
		WeaponStaffIceQueen,
		MaskFlamingIce,
		OrbWeatherAuroraBorealis,
		SnowDrift,
		RobesIceShaman,
		HatHoodIceShaman,
		WeaponStaffIceShaman,
		HairPuffyGreen,
		HairBieberBlack,
		HairCottonCandyDream,
		HairSemilongBlonde,
		HairShortAnimeRed,
		HairCrewcutPink,
		HairCrewcutBlue,
		HairStarbridge,
		HairExotic,
		HairCurlySideyBrown,
		HairRetroPotBrown,
		HairEilish,
		HairPamela,
		HairBiden,
		GlassesThick,
		NeckTieBlue,
		FrostTrap,
		FrostConstantTrap,
		GrassFrosted,
		HangingLeavesSilver,
		RocksSnowy1,
		RocksSnowy2,
		SnowPillar,
		SpikesIce,
		VineSilver,
		BushSnowy1,
		BushSnowy2,
		BushSnowy3,
		TreeStumpSnowy,
		TorchBlue,
		WeaponGunSnowball,
		MountFlyingTurboSledge,
		FamiliarBabyWaterWyvern1A,
		AnniversaryCake4,
		GuestBookAnniversary,
		LoreBotLeft,
		BestSetBackground1,
		BestSetBackground2,
		BestSetBackground3,
		BestSetBackground4,
		BestSetBackground5,
		BestSetBackground6,
		BestSetBackground7,
		BestSetBackground8,
		BestSetBackground9,
		BestSetNeonSign,
		BestSetPhotoSign,
		BestSetPlatform,
		BestSetSpotLightLeft,
		BestSetSpotLightRight,
		BestSetPhotoBooth,
		ShirtArmorCandyKnight,
		PantsArmorCandyKnight,
		HatHelmetArmorCandyKnight,
		WeaponSwordCandyKnight,
		ShirtTuxedoRed,
		PantsTuxedoRed,
		FamiliarPhoenix1A,
		WeaponSwordAcidFlame,
		HatHelmetOx,
		HatOrientalRed,
		PantsBrokenHoleBlue,
		BestSetTrophy,
		ShirtVestedRed,
		ShirtWintercoatYellow,
		HatHoodWinterCoatYellow,
		FamiliarBabyEarthWyvern1A,
		FamiliarBabyAirWyvern1A,
		FamiliarBabyLightWyvern1A,
		FamiliarBabyDarkWyvern1A,
		ShoesWinterbootsYellow,
		ShirtBowlingBlack,
		ContactLensesOdin,
		FamiliarSeagul1A,
		FamiliarSwallow1A,
		FamiliarBee1A,
		ShirtWintercoatBlue,
		HatHoodWinterCoatBlue,
		ShirtWintercoatPink,
		HatHoodWinterCoatPink,
		ShirtWintercoatGreen,
		HatHoodWinterCoatGreen,
		WeaponSwordCrimson,
		ShoesCandyKnight,
		JewelBlockBlack,
		JewelBlockBlue,
		JewelBlockCyan,
		JewelBlockGreen,
		JewelBlockOrange,
		JewelBlockRed,
		JewelBlockTurquoise,
		JewelBlockPurple,
		JewelBlockWhite,
		JewelBlockYellow,
		TurquoiseBlock,
		BounceBlobGreen,
		BounceBlobOrange,
		BounceBlobPurple,
		SinkWhite,
		GrassExtraTall,
		LeavesPlant,
		DecorativePinkFan,
		GoldenOxStatue,
		FishingTutorialSign,
		WallClockAnalog,
		ForSaleSign,
		PebblePillar,
		WoodenSignPlanks,
		RoadMarkerStone,
		FireExtinguisher,
		TrapdoorWoodenPlatform,
		AlienCactus,
		WeaponBaseballbatStPatricks,
		WeaponEggHunterTribe21,
		MaskEggHunterTribe21,
		WingsStPatricks21,
		DressEasterYellow,
		WeaponStPatricks21,
		ShirtCollegePurple,
		MaskDragonBlue,
		LureNoob,
		DiagonalLargeTiles,
		DiagonalLargePlating,
		HatCrownStPatricks,
		MaskFaceStPatricks,
		BeardStubbed,
		WeaponGunStPatricks,
		DressStPatricks,
		PantsBorat,
		BeardZappa,
		OverallsPickle,
		HatHoodGreen,
		CandyWorm,
		LoveThrone,
		WeaponChineseDualMaces,
		MountFlyingJetSpaceWarrior,
		WeaponEasterBynnyrai,
		ShirtEasterBunnyrai,
		PantsEasterBunnyrai,
		HatHelmetEasterBunnyrai,
		ShoesEasterBunnyrai,
		HatEasterEggShell,
		EarsCatAlbino,
		SignLocalized,
		LureCrabBait,
		FishCrabTiny,
		FishCrabSmall,
		FishCrabMedium,
		FishCrabLarge,
		FishCrabHuge,
		MaskBunnyrai,
		TrophyFishCrab,
		MonolithPuzzle,
		MonolithLightPart1,
		MonolithLightPart2,
		MonolithLightPart3,
		MonolithLightPart4,
		MonolithLightPart5,
		MonolithLightPart6,
		MonolithLightPart7,
		MonolithLightPart8,
		MonolithDarkPart1,
		MonolithDarkPart2,
		MonolithDarkPart3,
		MonolithDarkPart4,
		MonolithDarkPart5,
		MonolithDarkPart6,
		MonolithDarkPart7,
		MonolithDarkPart8,
		SuitSwimsuitRetro,
		SuitSwimsuitPink,
		DressLongSummerYellow,
		NeckFannyBag,
		GoldenCask,
		HotTubGolden,
		GoldDust,
		PotionSpeechBubbleCrescentTongue,
		BlueprintChassisMountFlyingJetSpaceWarrior,
		ChassisMountFlyingJetSpaceWarrior,
		GlassPot,
		PotionDamageBlocksElixirOfFlame,
		FishingRodBambooReinforced,
		Naphtha,
		NaphthaFall,
		Fluff,
		AncientPressureCooker,
		PlasticBlockTransparent,
		NeckFloaterFlamingo,
		ArcheologyBoxBackground01,
		ArcheologyBoxBackground02,
		ArcheologyBoxBackground03,
		ArcheologyBoxBackground04,
		ArcheologyBoxBackground05,
		ArcheologyBoxBackground06,
		ArcheologyBoxBackground07,
		ArcheologyBoxBackground08,
		ArcheologyBoxBackground09,
		ArcheologyBoxBackgroundDark01,
		ArcheologyBoxBackgroundDark02,
		ArcheologyBoxBackgroundDark03,
		ArcheologyBoxBackgroundDark04,
		ArcheologyBoxBackgroundDark05,
		ArcheologyBoxBackgroundDark06,
		ArcheologyBoxBackgroundDark07,
		ArcheologyBoxBackgroundDark08,
		ArcheologyBoxBackgroundDark09,
		JetRaceIngredientEaster,
		HatHelmetMiningFlameBooster,
		SignSwitchableTextWooden,
		MaskCostumePig,
		SuitCostumePig,
		ShoesCostumePig,
		GlovesCostumePig,
		TailCostumePig,
		MaskCostumeWolf,
		SuitCostumeWolf,
		ShoesCostumeWolf,
		GlovesCostumeWolf,
		TailCostumeWolf,
		MaskCostumeKangaroo,
		SuitCostumeKangaroo,
		ShoesCostumeKangaroo,
		GlovesCostumeKangaroo,
		TailCostumeKangaroo,
		MaskCostumeMallard,
		SuitCostumeMallard,
		ShoesCostumeMallard,
		GlovesCostumeMallard,
		MaskCostumeCat,
		SuitCostumeCat,
		ShoesCostumeCat,
		GlovesCostumeCat,
		TailCostumeCat,
		MaskCostumeDog,
		SuitCostumeDog,
		ShoesCostumeDog,
		GlovesCostumeDog,
		TailCostumeDog,
		MaskCostumeMouse,
		SuitCostumeMouse,
		ShoesCostumeMouse,
		GlovesCostumeMouse,
		TailCostumeMouse,
		MaskCostumeRacoon,
		SuitCostumeRacoon,
		ShoesCostumeRacoon,
		GlovesCostumeRacoon,
		TailCostumeRacoon,
		WeaponSwordLava,
		WeaponSwordLightning,
		MaskCarnivorousPlant,
		SuitCamouflageSoilblock,
		WingsDrakeBlue,
		HatSombrero2021,
		FamiliarLordOfElementsWyvern1A,
		HatSummerPride,
		MaskClanBot,
		Pinata2021,
		JetRaceAwardGateEaster,
		WeaponGunGoldenM16,
		BestSetHallOfFameProp,
		MaskRedOnion,
		Card157Consumable,
		CardPackBasic,
		CardPackStarter,
		CardPackUncommonOne,
		CardPackRareOne,
		CardPackUltraRareOne,
		CardPackLegendaryOne,
		CardPackGoldenLegendaryOne,
		HubSignBattleCards1,
		HubSignBattleCards2,
		HubSignBattleCards3,
		HubSignBattleCards4,
		HubSignBattleCards5,
		HubSignBattleCards6,
		HubSignBattleCards7,
		HubSignBattleCards8,
		HubSignBattleCards9,
		Card157GoldConsumable,
		Card158Consumable,
		Card158GoldConsumable,
		Card159Consumable,
		Card159GoldConsumable,
		Card160Consumable,
		Card160GoldConsumable,
		Card161Consumable,
		Card161GoldConsumable,
		CardBackSpecial01Consumable,
		WingsMechanical,
		WingsOcean,
		WeaponShieldApollo,
		WeaponBeeHiveStaff,
		CapeDoggo,
		GlassesShutterPink,
		HatPastaBowl,
		HatTurbanBlue,
		GlassesTintedRed,
		BackBackpackWanderer,
		AirTrampoline,
		GiantSunflower,
		JetRaceAwardGateCard160,
		JetRaceAwardGateCard160Gold,
		BlueprintWingsMechanical,
		BlueprintCapeDoggo,
		BlueprintBackBackpackWanderer,
		SoapBubbleMachineSun,
		ShoesSocksWithSandals,
		HatSummerVogue,
		ShoesSummerBouncy,
		CardNPCBackground,
		CardSeasonsTrophyFirst,
		CardSeasonsTrophySecond,
		CardSeasonsTrophyThird,
		WeaponLongsword,
		BackhandItemKiteShield,
		HatIronHelmet,
		MaskFaceTentacles,
		WingsIonThrusters,
		BlueprintWingsIonThrusters,
		TinyChest,
		WeaponScytheSpirit,
		WeaponArcaneSpell,
		MaskNosferatu,
		MaskScorcher,
		MaskGolemGolden,
		WeaponBladesTurok,
		WingsScorcher,
		WingsWhirlwindHair,
		HatCrownMedusa,
		TailScorcher,
		HatHornsScorcher,
		PantsScorcher,
		JetPackLongJumpExplosive,
		BlueprintJetPackLongJumpExplosive,
		WingsBackgoyle,
		BlueprintWingsBackgoyle,
		JetPackLongJumpAncientGolem,
		BlueprintJetPackLongJumpAncientGolem,
		DarkGhost,
		BoneFence,
		AcidBubbles,
		OrbWeatherArmageddon,
		Card162Consumable,
		Card162GoldConsumable,
		Card163Consumable,
		Card163GoldConsumable,
		CardBackSpecial02Consumable,
		WeaponSwordInferno,
		JetRaceIngredientHalloween,
		JetRaceAwardGateHalloween,
		JetRaceIngredientXmas,
		JetRaceAwardGateXmas,
		SuitGhostPurple,
		MaskAnubis,
		IglooBlock,
		SkirtAnubis,
		SnowmanBeheaded,
		BackhandItemAnubisShield,
		ShoesAnubis,
		ShirtAnubis,
		WingsNightmare,
		MiniGnome,
		WeaponSwordAnubis,
		HatWoolcapBlack,
		HatTopHatWhite,
		WeaponShuriken,
		NeckScarfXMas,
		GlassesEternalTears,
		WeaponPlunger,
		HatConeFestive,
		MaskEggHunterTribe22,
		HatSombreroGeneric,
		ShinglesHorizontalRedBackground,
		ShinglesHorizontalGreenBackground,
		ShinglesVerticalRedBackground,
		ShinglesVerticalGreenBackground,
		WingsRetroButterfly,
		DressWeddingPink,
		WeaponHatEgghunterTribe22,
		CapeUndead,
		JetPackLongJumpDimensionArms,
		WingsIceBlade,
		WhoopeeCushion,
		TreeTop,
		TreeTopSnowy,
		TreeTopSilver,
		TreeTrunkSnowy,
		SewerPipeBronze,
		WoodenDrawer,
		CoffeeMaker,
		BoltedDarkBackground,
		ArabicIndentBackground1,
		ArabicIndentBackground2,
		ArabicIndentBackground3,
		ArabicIndentBackground4,
		ArabicBricksBackground,
		UnderwaterPillar,
		PinataGeneric,
		CaishenStatue,
		DecorativeGoldenFan,
		AnniversaryCakeGeneric,
		WeaponSwordDadaoJade,
		CommonClam,
		NoveltyBeachBall,
		ToyBoat,
		WeaponSwordCyberBlade,
		BlueprintWingsRetroButterfly,
		BlueprintCapeUndead,
		BlueprintJetPackLongJumpDimensionArms,
		SuitMorphsuitWhite,
		HatHelmetVisorPWRWhite,
		GlovesPWRWhite,
		ShoesPWRWhite,
		SuitPWRWhite,
		BlueprintHatHelmetVisorPWRWhite,
		BlueprintGlovesPWRWhite,
		BlueprintShoesPWRWhite,
		BlueprintSuitPWRWhite,
		ContactLensesFrost,
		WeaponMaceFrostGiants,
		SuitSuperheroHulkWhite,
		AnniversaryDisplayBlock,
		WeaponGuitarStPatricks,
		ShirtArmorValentine2022,
		PantsArmorValentine2022,
		HatHelmetArmorValentine2022,
		WeaponSwordValentine2022,
		HatWizard,
		MaskCoffee,
		FamiliarLightbulb1A,
		NeckEmeraldEagleStone,
		HatCandle,
		HatSiren,
		HatPoop,
		BeardGaribaldi,
		WeaponSwordNetherCrystal,
		HairKhaleesiBlack,
		WingsDrakePurpleWhite,
		GlassesVisorRed,
		HairSpikyJPopWhite,
		HatHaloBloodBlack,
		HatSteampunkPurple,
		MaskDragonGreen,
		CapeMedievalLordsGhost,
		CapeMedievalLordsBlue,
		BeardMoustacheHandlebarOrange,
		WeaponSuperheroTridentistRed,
		WingsDragonBlack,
		WingsDrakeOrange,
		WingsSpriteYellow,
		BlueprintHatHaloBloodBlack,
		WingsAngelic,
		WeaponSwordChain,
		MaskWickedWitch,
		HatWickedWitch,
		RobesWickedWitch,
		WeaponBroomWickedWitch,
		WingsOneWing,
		PantsSeaHag,
		WeaponHammerSpirit,
		ContactLensesDarkness,
		MaskRectangleHead,
		MaskMummyRoyal,
		WeaponSandalSummer,
		WeaponCrossbowStake,
		WingsKitsuneTail,
		WingsSinisterMoth,
		MaskGhoulWintersEnd,
		WeaponScytheWintersEnd,
		WeaponStaffStPatricks,
		HatMitreStPatricks,
		WingsJadeStPatricks,
		WeaponSwordJadeStPatricks,
		HairAfroDeepBlue,
		HairAfroBlonde,
		HairJHorrorRed,
		HairJHorrorBlackWhite,
		HairEmoGreen,
		HairZefLightBrown,
		HairLongViolet,
		HairLongRed,
		HairLongStripedBlackWhite,
		HairPartzivalGreen,
		HairKhaleesiBrown,
		HairPixieRed,
		HairModestRed,
		HairFloweryRed,
		HairBubblegumBlue,
		WeaponHatEgghunterTribe,
		MaskEggHunterTribe23,
		OverallsRoborooster,
		MaskRoborooster,
		GlovesRoborooster,
		WeaponIcecreamSummer,
		WeaponCrossbowSummer,
		WeaponStaffPoolNoodle,
		WeaponStaffSolar,
		NeckFloaterFrog,
		DressSummerGreen,
		DressSummerStriped,
		EarringsSummer,
		NecklaceSummer,
		SummerBicycle,
		PicnicBasket,
		PottedTomato,
		LawnChair,
		SoapBubbleMachineCrab,
		SprinklerFlower,
		FamiliarBubbly1A,
		WeaponGunMelon,
		WingsWater,
		WeaponFireClaw,
		WingsGargoyle,
		PantsSpiderMechanical,
		WeaponAxeSpirit,
		JetPackLongJumpHelpingHands,
		WeaponSicklesDual,
		MaskGargoyle,
		MaskDoll,
		ShirtGargoyle,
		PantsGargoyle,
		TailGargoyle,
		CapeLiving,
		SuitGhostOrange,
		WeaponSwordBorealis,
		PantsBlizzard,
		WeaponXmasOrnamentRed,
		WeaponXmasOrnamentSilver,
		WeaponSackSanta,
		WeaponGunSnowman,
		FamiliarLion1A,
		FamiliarSugarglider1A,
		MaskTeddyRed,
		SuitTeddyRed,
		ShoesTeddyRed,
		WeaponCrossbowValentine,
		HatHaloGreen,
		WingsCherubGreen,
		WeaponHorseshoe,
		MouthTeethGold,
		WeaponUmbrellaShamrock,
		HatTopHatBunny,
		MaskMoai,
		MaskEggHunterTribe24,
		WeaponEggHunterGrenade,
		SandCastleGeneric,
		WeaponSwordThunderbolt,
		SunloverSunflower,
		NeckFloaterDolphin,
		FairyLights,
		WeaponFrisbee,
		WeaponFrisbeeAlt,
		BeachGnome,
		DressSummerPurple,
		SoapBubbleMachineOctopus,
		YardFlamingo,
		WingsDragonfly,
		WingsPhoenix,
		WeaponLanternSummer,
		LawnChairAlt,
		WeaponStaffPoolNoodleAlt,
		WingsDryad,
		PantsSnail,
		WeaponSwordSpiritKatana,
		HairCrimson,
		HatBlackCat,
		MaskDryad,
		WeaponGunPumpkin,
		MaskPlantMonster,
		ShirtDryad,
		PantsDryad,
		HatHornsDryad,
		WingsFlesh,
		SuitGhostRed,
		ConsumableRedScroll01,
		ConsumableRedScroll02,
		ConsumableRedScroll03,
		ConsumableRedScroll04,
		ConsumableRedScroll05,
		NetherCaveBackground1and2,
		NetherCaveBackground3and4,
		NetherCrumbles1and2,
		NetherCrumbles3and4,
		NetherGlowPlant1and2,
		NetherGlowPlant3and4,
		NetherGrass1and2,
		NetherGrass3and4,
		NetherStalactitesTop1and2,
		NetherStalactitesTop3and4,
		NetherStalactitesBottom1and2,
		NetherStalactitesBottom3and4,
		NetherMushrooms1and2,
		NetherMushrooms3and4,
		NetherGreystone1and2,
		NetherGreystone3and4,
		NetherLavastone1and2,
		NetherLavastone3and4,
		NetherRedstone1and2,
		NetherRedstone3and4,
		NetherRedstoneGlow1and2,
		NetherRedstoneGlow3and4,
		OrbNetherBackground1and2,
		OrbNetherBackground3and4,
		END_OF_THE_ENUM
	}

	public enum LayerType
	{
		Block,
		Background,
		Water,
		Wiring
	}

	public enum GemType
	{
		Gem1,
		Gem2,
		Gem3,
		Gem4,
		Gem5
	}

	public enum WorldLayoutType
	{
		Basic,
		BasicWithBots,
		PerformanceTestFull,
		PerformanceTestFullWithoutBots,
		PerformanceTestFullWithoutCollectables,
		PerformanceTestFullWithoutBotsAndCollectables,
		EmptyWhenIniting,
		PerformanceTestMedium,
		BasicWithCollectables,
		PerformanceTestFullWithoutBotsAndCollectablesAndTrees,
		PerformanceTestFullWithoutTrees,
		PerformanceTestMediumWithoutBots,
		PerformanceTestMediumWithoutCollectables,
		PerformanceTestMediumWithoutBotsAndCollectables,
		PerformanceTestMediumWithoutBotsAndCollectablesAndTrees,
		PerformanceTestMediumWithoutTrees,
		HalloweenTower,
		NetherWorld,
		DeepNether,
		SecretBaseLaboratory,
		HomeWorld,
		GeneratedMine,
		JetRace
	}

	public enum BasicWorldBiome
	{
		Forest,
		Empty,
		Winter,
		Desert,
		Alien
	}

	public enum AIEnemyActionState
	{
		None,
		Waiting,
		Active
	}

	public enum AIPetActionState
	{
		None,
		Waiting,
		Active
	}

	public enum SpecialWorldDataType
	{
		None,
		NetherWorldSpecialWorldData,
		DeepNetherSpecialWorldData,
		SecretBaseLaboratorySpecialWorldData,
		GeneratedMineSpecialWorldData,
		JetRaceSpecialWorldData
	}

	public enum SpecialWorldDataEvent
	{
		None,
		Initialize,
		Start,
		PlayerGameOver,
		PlayerComplete,
		Complete,
		End,
		Timer,
		AIEnemyKilled,
		CollectedCollectable,
		BlockDestroyed,
		PlayerDied,
		LootDropped
	}

	public enum LayerBackgroundType
	{
		ForestBackground,
		NightBackground,
		SpaceBackground,
		DesertBackground,
		IceBackground,
		StarBackground,
		CandyBackground,
		HalloweenTowerBackground,
		CemeteryBackground,
		NetherBackground,
		CityBackground,
		BlueSkyBackground,
		JetRaceBackground,
		NetherBackground1and2,
		NetherBackground3and4
	}

	public enum WeatherType
	{
		None,
		HeavyRain,
		PixelTrail,
		SandStorm,
		LightRain,
		LightSnow,
		SnowStorm,
		DeepNether,
		Halloween,
		HalloweenTower,
		Hearts,
		Mining,
		AuroraBorealis,
		Armageddon,
		END_OF_ENUM
	}

	public enum LightingType
	{
		None,
		Dark,
		Mining,
		LesserDark,
		GreatDark,
		END_OF_ENUM
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct LayerBlockBackground
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_blockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_hitsRequired;

		private static readonly System.IntPtr NativeFieldInfoPtr_hitBuffer;

		private static readonly System.IntPtr NativeFieldInfoPtr_lastHitTime;

		private static readonly System.IntPtr NativeFieldInfoPtr_isWaitingForBlock;

		private static readonly System.IntPtr NativeFieldInfoPtr_waitingBlockIndex;

		[FieldOffset(0)]
		public BlockType blockType;

		[FieldOffset(4)]
		public int hitsRequired;

		[FieldOffset(8)]
		public int hitBuffer;

		[FieldOffset(16)]
		public Il2CppSystem.DateTime lastHitTime;

		[FieldOffset(24)]
		[MarshalAs(UnmanagedType.U1)]
		public bool isWaitingForBlock;

		[FieldOffset(28)]
		public int waitingBlockIndex;

		static LayerBlockBackground()
		{
			Il2CppClassPointerStore<LayerBlockBackground>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<World>.NativeClassPtr, "LayerBlockBackground");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LayerBlockBackground>.NativeClassPtr);
			NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBlockBackground>.NativeClassPtr, "blockType");
			NativeFieldInfoPtr_hitsRequired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBlockBackground>.NativeClassPtr, "hitsRequired");
			NativeFieldInfoPtr_hitBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBlockBackground>.NativeClassPtr, "hitBuffer");
			NativeFieldInfoPtr_lastHitTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBlockBackground>.NativeClassPtr, "lastHitTime");
			NativeFieldInfoPtr_isWaitingForBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBlockBackground>.NativeClassPtr, "isWaitingForBlock");
			NativeFieldInfoPtr_waitingBlockIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBlockBackground>.NativeClassPtr, "waitingBlockIndex");
		}

		public unsafe Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LayerBlockBackground>.NativeClassPtr, (System.IntPtr)(nint)Unsafe.AsPointer(ref this)));
		}
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct LayerBlock
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_blockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_hitsRequired;

		private static readonly System.IntPtr NativeFieldInfoPtr_hitBuffer;

		private static readonly System.IntPtr NativeFieldInfoPtr_lastHitTime;

		private static readonly System.IntPtr NativeFieldInfoPtr_isWaitingForBlock;

		private static readonly System.IntPtr NativeFieldInfoPtr_waitingBlockIndex;

		private static readonly System.IntPtr NativeFieldInfoPtr_isWaitingBlockTree;

		[FieldOffset(0)]
		public BlockType blockType;

		[FieldOffset(4)]
		public int hitsRequired;

		[FieldOffset(8)]
		public int hitBuffer;

		[FieldOffset(16)]
		public Il2CppSystem.DateTime lastHitTime;

		[FieldOffset(24)]
		[MarshalAs(UnmanagedType.U1)]
		public bool isWaitingForBlock;

		[FieldOffset(28)]
		public int waitingBlockIndex;

		[FieldOffset(32)]
		[MarshalAs(UnmanagedType.U1)]
		public bool isWaitingBlockTree;

		static LayerBlock()
		{
			Il2CppClassPointerStore<LayerBlock>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<World>.NativeClassPtr, "LayerBlock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LayerBlock>.NativeClassPtr);
			NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBlock>.NativeClassPtr, "blockType");
			NativeFieldInfoPtr_hitsRequired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBlock>.NativeClassPtr, "hitsRequired");
			NativeFieldInfoPtr_hitBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBlock>.NativeClassPtr, "hitBuffer");
			NativeFieldInfoPtr_lastHitTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBlock>.NativeClassPtr, "lastHitTime");
			NativeFieldInfoPtr_isWaitingForBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBlock>.NativeClassPtr, "isWaitingForBlock");
			NativeFieldInfoPtr_waitingBlockIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBlock>.NativeClassPtr, "waitingBlockIndex");
			NativeFieldInfoPtr_isWaitingBlockTree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBlock>.NativeClassPtr, "isWaitingBlockTree");
		}

		public unsafe Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LayerBlock>.NativeClassPtr, (System.IntPtr)(nint)Unsafe.AsPointer(ref this)));
		}
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct LayerWiring
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_blockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_hitsRequired;

		private static readonly System.IntPtr NativeFieldInfoPtr_hitBuffer;

		private static readonly System.IntPtr NativeFieldInfoPtr_lastHitTime;

		private static readonly System.IntPtr NativeFieldInfoPtr_isWaitingForBlock;

		private static readonly System.IntPtr NativeFieldInfoPtr_waitingBlockIndex;

		[FieldOffset(0)]
		public BlockType blockType;

		[FieldOffset(4)]
		public int hitsRequired;

		[FieldOffset(8)]
		public int hitBuffer;

		[FieldOffset(16)]
		public Il2CppSystem.DateTime lastHitTime;

		[FieldOffset(24)]
		[MarshalAs(UnmanagedType.U1)]
		public bool isWaitingForBlock;

		[FieldOffset(28)]
		public int waitingBlockIndex;

		static LayerWiring()
		{
			Il2CppClassPointerStore<LayerWiring>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<World>.NativeClassPtr, "LayerWiring");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LayerWiring>.NativeClassPtr);
			NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerWiring>.NativeClassPtr, "blockType");
			NativeFieldInfoPtr_hitsRequired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerWiring>.NativeClassPtr, "hitsRequired");
			NativeFieldInfoPtr_hitBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerWiring>.NativeClassPtr, "hitBuffer");
			NativeFieldInfoPtr_lastHitTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerWiring>.NativeClassPtr, "lastHitTime");
			NativeFieldInfoPtr_isWaitingForBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerWiring>.NativeClassPtr, "isWaitingForBlock");
			NativeFieldInfoPtr_waitingBlockIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerWiring>.NativeClassPtr, "waitingBlockIndex");
		}

		public unsafe Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LayerWiring>.NativeClassPtr, (System.IntPtr)(nint)Unsafe.AsPointer(ref this)));
		}
	}

	public sealed class ProximitySensorHelper : Il2CppSystem.ValueType
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_ids;

		public unsafe List<int> ids
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ids);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<int>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ids)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		static ProximitySensorHelper()
		{
			Il2CppClassPointerStore<ProximitySensorHelper>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<World>.NativeClassPtr, "ProximitySensorHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProximitySensorHelper>.NativeClassPtr);
			NativeFieldInfoPtr_ids = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProximitySensorHelper>.NativeClassPtr, "ids");
		}

		public ProximitySensorHelper(System.IntPtr pointer)
			: base(pointer)
		{
		}

		public ProximitySensorHelper()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProximitySensorHelper>.NativeClassPtr))
		{
		}
	}

	public enum BattleState
	{
		Off,
		DefaultBattle,
		FactionBattle
	}

	public class WorldBasicInfo : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_worldId;

		private static readonly System.IntPtr NativeFieldInfoPtr_worldName;

		private static readonly System.IntPtr NativeFieldInfoPtr_worldOwnerId;

		private static readonly System.IntPtr NativeFieldInfoPtr_worldOwnerName;

		private static readonly System.IntPtr NativeFieldInfoPtr_ratingAverage;

		private static readonly System.IntPtr NativeFieldInfoPtr_ratingCount;

		private static readonly System.IntPtr NativeFieldInfoPtr_worldTag;

		private static readonly System.IntPtr NativeFieldInfoPtr_worldOfTheWeekDate;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ReadDataFromBSON_Public_Void_BSONObject_0;

		public unsafe string worldId
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldId);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldId)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string worldName
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldName);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldName)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string worldOwnerId
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldOwnerId);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldOwnerId)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string worldOwnerName
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldOwnerName);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldOwnerName)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe float ratingAverage
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ratingAverage);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ratingAverage)) = num;
			}
		}

		public unsafe int ratingCount
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ratingCount);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ratingCount)) = num;
			}
		}

		public unsafe WorldTag worldTag
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldTag);
				return *(WorldTag*)num;
			}
			set
			{
				*(WorldTag*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldTag)) = worldTag;
			}
		}

		public unsafe Il2CppSystem.DateTime worldOfTheWeekDate
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldOfTheWeekDate);
				return *(Il2CppSystem.DateTime*)num;
			}
			set
			{
				*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldOfTheWeekDate)) = dateTime;
			}
		}

		static WorldBasicInfo()
		{
			Il2CppClassPointerStore<WorldBasicInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldBasicInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldBasicInfo>.NativeClassPtr);
			NativeFieldInfoPtr_worldId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldBasicInfo>.NativeClassPtr, "worldId");
			NativeFieldInfoPtr_worldName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldBasicInfo>.NativeClassPtr, "worldName");
			NativeFieldInfoPtr_worldOwnerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldBasicInfo>.NativeClassPtr, "worldOwnerId");
			NativeFieldInfoPtr_worldOwnerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldBasicInfo>.NativeClassPtr, "worldOwnerName");
			NativeFieldInfoPtr_ratingAverage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldBasicInfo>.NativeClassPtr, "ratingAverage");
			NativeFieldInfoPtr_ratingCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldBasicInfo>.NativeClassPtr, "ratingCount");
			NativeFieldInfoPtr_worldTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldBasicInfo>.NativeClassPtr, "worldTag");
			NativeFieldInfoPtr_worldOfTheWeekDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldBasicInfo>.NativeClassPtr, "worldOfTheWeekDate");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldBasicInfo>.NativeClassPtr, 100675054);
			NativeMethodInfoPtr_ReadDataFromBSON_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldBasicInfo>.NativeClassPtr, 100675055);
		}

		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 157253, RefRangeEnd = 157256, XrefRangeStart = 157244, XrefRangeEnd = 157253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldBasicInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldBasicInfo>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 157293, RefRangeEnd = 157296, XrefRangeStart = 157256, XrefRangeEnd = 157293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadDataFromBSON(BSONObject bson)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReadDataFromBSON_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public WorldBasicInfo(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class RatingPair : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_userId;

		private static readonly System.IntPtr NativeFieldInfoPtr_rating;

		private static readonly System.IntPtr NativeFieldInfoPtr_ratingPairUserIdKey;

		private static readonly System.IntPtr NativeFieldInfoPtr_RatingPairRatingKey;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetAsBSON_Public_BSONObject_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0;

		public unsafe string userId
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_userId);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_userId)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe byte rating
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rating);
				return *(byte*)num;
			}
			set
			{
				*(byte*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rating)) = b;
			}
		}

		public unsafe static string ratingPairUserIdKey
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ratingPairUserIdKey, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ratingPairUserIdKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string RatingPairRatingKey
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_RatingPairRatingKey, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_RatingPairRatingKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		static RatingPair()
		{
			Il2CppClassPointerStore<RatingPair>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<World>.NativeClassPtr, "RatingPair");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RatingPair>.NativeClassPtr);
			NativeFieldInfoPtr_userId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RatingPair>.NativeClassPtr, "userId");
			NativeFieldInfoPtr_rating = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RatingPair>.NativeClassPtr, "rating");
			NativeFieldInfoPtr_ratingPairUserIdKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RatingPair>.NativeClassPtr, "ratingPairUserIdKey");
			NativeFieldInfoPtr_RatingPairRatingKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RatingPair>.NativeClassPtr, "RatingPairRatingKey");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RatingPair>.NativeClassPtr, 100675056);
			NativeMethodInfoPtr_GetAsBSON_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RatingPair>.NativeClassPtr, 100675057);
			NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RatingPair>.NativeClassPtr, 100675058);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 157297, RefRangeEnd = 157299, XrefRangeStart = 157296, XrefRangeEnd = 157297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RatingPair()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RatingPair>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 157299, XrefRangeEnd = 157312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BSONObject GetAsBSON()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAsBSON_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 157320, RefRangeEnd = 157322, XrefRangeStart = 157312, XrefRangeEnd = 157320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RatingPair(BSONObject bson)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RatingPair>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public RatingPair(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class ScorePair : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_userId;

		private static readonly System.IntPtr NativeFieldInfoPtr_raceTimeInMilliseconds;

		private static readonly System.IntPtr NativeFieldInfoPtr_deaths;

		private static readonly System.IntPtr NativeFieldInfoPtr_scorePairUserIdKey;

		private static readonly System.IntPtr NativeFieldInfoPtr_scorePairTimeKey;

		private static readonly System.IntPtr NativeFieldInfoPtr_scorePairDeathCountKey;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetAsBSON_Public_BSONObject_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0;

		public unsafe string userId
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_userId);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_userId)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe double raceTimeInMilliseconds
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_raceTimeInMilliseconds);
				return *(double*)num;
			}
			set
			{
				*(double*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_raceTimeInMilliseconds)) = num;
			}
		}

		public unsafe int deaths
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deaths);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deaths)) = num;
			}
		}

		public unsafe static string scorePairUserIdKey
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_scorePairUserIdKey, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_scorePairUserIdKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string scorePairTimeKey
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_scorePairTimeKey, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_scorePairTimeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe static string scorePairDeathCountKey
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_scorePairDeathCountKey, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_scorePairDeathCountKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		static ScorePair()
		{
			Il2CppClassPointerStore<ScorePair>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<World>.NativeClassPtr, "ScorePair");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScorePair>.NativeClassPtr);
			NativeFieldInfoPtr_userId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScorePair>.NativeClassPtr, "userId");
			NativeFieldInfoPtr_raceTimeInMilliseconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScorePair>.NativeClassPtr, "raceTimeInMilliseconds");
			NativeFieldInfoPtr_deaths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScorePair>.NativeClassPtr, "deaths");
			NativeFieldInfoPtr_scorePairUserIdKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScorePair>.NativeClassPtr, "scorePairUserIdKey");
			NativeFieldInfoPtr_scorePairTimeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScorePair>.NativeClassPtr, "scorePairTimeKey");
			NativeFieldInfoPtr_scorePairDeathCountKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScorePair>.NativeClassPtr, "scorePairDeathCountKey");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScorePair>.NativeClassPtr, 100675060);
			NativeMethodInfoPtr_GetAsBSON_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScorePair>.NativeClassPtr, 100675061);
			NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScorePair>.NativeClassPtr, 100675062);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 157322, XrefRangeEnd = 157323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScorePair()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScorePair>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 157323, XrefRangeEnd = 157340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BSONObject GetAsBSON()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAsBSON_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 157355, RefRangeEnd = 157357, XrefRangeStart = 157340, XrefRangeEnd = 157355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScorePair(BSONObject bson)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScorePair>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public ScorePair(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class BeamPart : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_blockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_isDamageActive;

		private static readonly System.IntPtr NativeFieldInfoPtr_itemID;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_0;

		public unsafe BlockType blockType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockType);
				return *(BlockType*)num;
			}
			set
			{
				*(BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockType)) = blockType;
			}
		}

		public unsafe bool isDamageActive
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isDamageActive);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isDamageActive)) = flag;
			}
		}

		public unsafe int itemID
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemID);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemID)) = num;
			}
		}

		static BeamPart()
		{
			Il2CppClassPointerStore<BeamPart>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<World>.NativeClassPtr, "BeamPart");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BeamPart>.NativeClassPtr);
			NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BeamPart>.NativeClassPtr, "blockType");
			NativeFieldInfoPtr_isDamageActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BeamPart>.NativeClassPtr, "isDamageActive");
			NativeFieldInfoPtr_itemID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BeamPart>.NativeClassPtr, "itemID");
			NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BeamPart>.NativeClassPtr, 100675064);
		}

		[CallerCount(0)]
		public unsafe BeamPart(BlockType blockType, int itemID)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BeamPart>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&blockType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &itemID;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public BeamPart(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	[ObfuscatedName("World+<ReInitFromBSON>d__400")]
	public sealed class _ReInitFromBSON_d__400 : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr___1__state;

		private static readonly System.IntPtr NativeFieldInfoPtr___2__current;

		private static readonly System.IntPtr NativeFieldInfoPtr___4__this;

		private static readonly System.IntPtr NativeFieldInfoPtr_bson;

		private static readonly System.IntPtr NativeFieldInfoPtr__isTutorialWorld_5__2;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

		public unsafe int __1__state
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state)) = num;
			}
		}

		public unsafe Il2CppSystem.Object __2__current
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
			}
		}

		public unsafe World __4__this
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<World>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)world));
			}
		}

		public unsafe BSONObject bson
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bson);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bson)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bSONObject));
			}
		}

		public unsafe bool _isTutorialWorld_5__2
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__isTutorialWorld_5__2);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__isTutorialWorld_5__2)) = flag;
			}
		}

		public unsafe virtual Il2CppSystem.Object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
		}

		public unsafe virtual Il2CppSystem.Object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
		}

		static _ReInitFromBSON_d__400()
		{
			Il2CppClassPointerStore<_ReInitFromBSON_d__400>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<World>.NativeClassPtr, "<ReInitFromBSON>d__400");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<_ReInitFromBSON_d__400>.NativeClassPtr);
			NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_ReInitFromBSON_d__400>.NativeClassPtr, "<>1__state");
			NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_ReInitFromBSON_d__400>.NativeClassPtr, "<>2__current");
			NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_ReInitFromBSON_d__400>.NativeClassPtr, "<>4__this");
			NativeFieldInfoPtr_bson = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_ReInitFromBSON_d__400>.NativeClassPtr, "bson");
			NativeFieldInfoPtr__isTutorialWorld_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_ReInitFromBSON_d__400>.NativeClassPtr, "<isTutorialWorld>5__2");
			NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_ReInitFromBSON_d__400>.NativeClassPtr, 100675065);
			NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_ReInitFromBSON_d__400>.NativeClassPtr, 100675066);
			NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_ReInitFromBSON_d__400>.NativeClassPtr, 100675067);
			NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_ReInitFromBSON_d__400>.NativeClassPtr, 100675068);
			NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_ReInitFromBSON_d__400>.NativeClassPtr, 100675069);
			NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_ReInitFromBSON_d__400>.NativeClassPtr, 100675070);
		}

		[CallerCount(0)]
		public unsafe _ReInitFromBSON_d__400(int _003C_003E1__state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<_ReInitFromBSON_d__400>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&_003C_003E1__state);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 157357, XrefRangeEnd = 157903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 157903, XrefRangeEnd = 157908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public _ReInitFromBSON_d__400(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private sealed class MethodInfoStoreGeneric_GetItemsOfTypeInArea_Public_Il2CppArrayBase_1_T_Int32_Int32_Int32_Int32_byref_Il2CppStructArray_1_Vector2i_0<T>
	{
		internal static System.IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)new MethodInfo(IL2CPP.il2cpp_method_get_object(NativeMethodInfoPtr_GetItemsOfTypeInArea_Public_Il2CppArrayBase_1_T_Int32_Int32_Int32_Int32_byref_Il2CppStructArray_1_Vector2i_0, Il2CppClassPointerStore<World>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_worldLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_battleScoreLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_factionBattleScoreLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldBackground;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldWeatherType;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldLightingType;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldBlockBackgroundLayer;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldBlockLayer;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldBlockWaterLayer;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldBlockWiringLayer;

	private static readonly System.IntPtr NativeFieldInfoPtr_proximitySensorsHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldItemsData;

	private static readonly System.IntPtr NativeFieldInfoPtr_lockWorldDataHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_lockSmallDataHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_canBattleBeOnBySmallLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_canBattleBeOnByWorldLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_ruleDataHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_ruleWeaponDataHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_rulePotionDataHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_ruleMountDataHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_ruleWeaponAllowedRange;

	private static readonly System.IntPtr NativeFieldInfoPtr_wiringItemsData;

	private static readonly System.IntPtr NativeFieldInfoPtr_wiringTimersHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_wiringConnectionCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_wiringTimerCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_deflectorMapPointsHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_plantedSeeds;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldID;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldName;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldSizeX;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldSizeY;

	private static readonly System.IntPtr NativeFieldInfoPtr_bedrockRows;

	private static readonly System.IntPtr NativeFieldInfoPtr_isBlockBackgroundAndCollectableInsideBedrockCheckDone;

	private static readonly System.IntPtr NativeFieldInfoPtr_isBlockWaterCleanupDone;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerStartPosition;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerSpawnPoint;

	private static readonly System.IntPtr NativeFieldInfoPtr_musicIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_ambientIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldLayoutType;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldType;

	private static readonly System.IntPtr NativeFieldInfoPtr_backgroundPositionX;

	private static readonly System.IntPtr NativeFieldInfoPtr_backgroundPositionY;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldBoundsTopX;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldBoundsTopY;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldBoundsRightX;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldBoundsRightY;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldBoundsBottomX;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldBoundsBottomY;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldBoundsLeftX;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldBoundsLeftY;

	private static readonly System.IntPtr NativeFieldInfoPtr_performanceTestCollectableOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentActiveEvent;

	private static readonly System.IntPtr NativeFieldInfoPtr_inventoryId;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldItemId;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldLayoutTypeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldBackgroundTypeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldWeatherTypeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldLightingTypeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldMusicIndexKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldGravityModeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldStartPointKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldSizeSettingsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldSizeXKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldSizeYKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldBackgroundPositionXKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldBackgroundPositionYKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldBoundsTopXKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldBoundsTopYKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldBoundsRightXKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldBoundsRightYKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldBoundsBottomXKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldBoundsBottomYKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldBoundsLeftXKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldBoundsLeftYKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_BlockLayerKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_BackgroundLayerKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WaterLayerKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WiringLayerKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_BlockLayerHitsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_BackgroundLayerHitsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WaterLayerHitsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WiringLayerHitsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_BlockLayerHitBuffersKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_BackgroundLayerHitBuffersKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WaterLayerHitBuffersKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WiringLayerHitBuffersKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_CollectablesKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_PlantedSeedsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldItemsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WiringItemsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WiringTimerUpdateRequiredKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldRandomEventsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_InventoryIdKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldItemIdKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldRatingsKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldRaceScoresKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_RatingBoardCountKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_RatingBoardDateTimeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_PlayerMaxDeathsCountKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_WorldTagKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_ClanIDKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_QuestStarterItemSummerCountKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_BlockBackgroundAndCollectableInsideBedrockCheckKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_BlockWaterCleanupKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_ModuleWidthKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_ModuleHeightKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_BlockTypeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_collectables;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldRandomEventData;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldRatings;

	private static readonly System.IntPtr NativeFieldInfoPtr_ratingBoardPlacementTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_amountOfRatingBoardsInWorld;

	private static readonly System.IntPtr NativeFieldInfoPtr_amountOfQuestStarterItemSummersInWorld;

	private static readonly System.IntPtr NativeFieldInfoPtr_wiringTimerUpdateRequired;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldRaceScores;

	private static readonly System.IntPtr NativeFieldInfoPtr_puzzleSolver;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentWorldTag;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanID;

	private static readonly System.IntPtr NativeFieldInfoPtr_reviveList;

	private static readonly System.IntPtr NativeFieldInfoPtr_nearestLockMapPointsHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_nearestMapPointHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempCanPlayerChangeBackgroundILockSmallInPlayerMapPoint;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempCanPlayerChangeBackgroundAccessFlagForPlayer;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempCanPlayerChangeBackgroundAccessFlagForWorldLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempILockSmallForIsBattleOn;

	private static readonly System.IntPtr NativeFieldInfoPtr_collectableAmountInMapPointCounter;

	private static readonly System.IntPtr NativeFieldInfoPtr_toRemove;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempCanPlayerSetILockSmallInPlayerMapPoint;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempCanPlayerSetILockSmallInTargetMapPoint;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForPlayer;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForTarget;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForWorldLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempCanPlayerSetCurrentEntrancePortalMapPoint;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempCanPlayerSetILockSmallCurrentEntrancePortal;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForCurrentEntrancePortalSmalLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForCurrentEntrancePortalWorldLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempGetSeedMapPositionVector;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyState;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiPetState;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerMaxDeathsCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_gravityMode;

	private static readonly System.IntPtr NativeFieldInfoPtr_damageBeamsHorizontals;

	private static readonly System.IntPtr NativeFieldInfoPtr_damageBeamsVerticals;

	private static readonly System.IntPtr NativeFieldInfoPtr_checkDamageBeamByStartPointMapPointHelper;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLockSmallDataHelper_Public_List_1_ILockSmall_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRuleDataHelper_Public_IRule_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRuleWeaponDataHelper_Public_IRuleWeapon_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRulePotionDataHelper_Public_IRulePotion_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRuleMountDataHelper_Public_IRuleMount_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsFlyingMountAllowed_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNewInventoryId_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNewWorldItemId_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitWorld_Public_Void_String_WorldLayoutType_String_BasicWorldBiome_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoPerformanceTestCollectables_Private_Void_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetDefaultWorldSize_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetDefaultBedrockRows_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetDefaultBackgroundPosition_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetWorldBounds_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWorldOriginalStartPosition_Public_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesWorldContainsOtherMusicPlayers_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetRuleHelper_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetRuleHelper_Public_Void_IRule_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetRuleWeaponHelper_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetRuleWeaponHelper_Public_Void_IRuleWeapon_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetRulePotionHelper_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetRulePotionHelper_Public_Void_IRulePotion_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetRuleMountHelper_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetRuleMountHelper_Public_Void_IRuleMount_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRulesStringForSign_Public_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRuleWeaponsStringForSign_Public_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRulePotionsStringForSign_Public_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRuleMountsStringForSign_Public_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetLockWorldHelper_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLockWorldHelper_Public_ILockWorld_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesWorldHaveSmallLocks_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesWorldLockHaveRights_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetLockSmallHelper_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLockSmallHelper_Public_ILockSmall_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsMapPointFreeFromLockSmallMapPoints_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsMapPointSuitableForIgnoreEmptyAreaLock_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLockSmallWhichLockAreaContainsMapPoint_Public_ILockSmall_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetNearestLockMapPointHelpers_Private_List_1_Vector2i_Vector2i_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNewLockMapPoints_Public_List_1_Vector2i_BlockType_Vector2i_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanPlayerChangeBackgroundLockCheck_Public_Boolean_Vector2i_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesPlayerHaveRightToGoPortal_Public_Boolean_PlayerData_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckCanPlayerUsePortal_Public_Boolean_PlayerData_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ValidatePortalEntry_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsLockDecayedWhenPlayerHitsIt_Public_Boolean_WorldItemBase_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsBattleOn_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsBattleOn_Public_Boolean_Vector2i_byref_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBattleState_Public_BattleState_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBattleState_Public_BattleState_Vector2i_byref_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ToggleAllPlayerBattleLockBattles_Public_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGravityModifierMapPoints_Public_List_1_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanPlayerEditGuestBookEntry_Public_Boolean_PlayerData_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanPlayerAddGuestBookEntry_Public_Boolean_PlayerData_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanPlayerTakeDonationBoxItems_Public_Boolean_PlayerData_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanPlayerAddDonationBoxItems_Public_Boolean_PlayerData_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPortalByEntryPointID_Public_WorldItemBase_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitWorldAfterLoad_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitWorldHelper_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ReInitWorldHelper_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ModifyLayerBlockBackgroundArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppStructArray_1_LayerBlockBackground_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ModifyLayerBlockArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppStructArray_1_LayerBlock_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ModifyLayerBlockArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppStructArray_1_LayerWiring_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ModifyWorldItemBaseArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppReferenceArray_1_WorldItemBase_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ModifyWiringItemBaseArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppReferenceArray_1_WiringItemBase_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ModifySeedDataArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppReferenceArray_1_SeedData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ModifyProximitySensorsDataArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppReferenceArray_1_ProximitySensorHelper_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBackgroundType_Public_LayerBackgroundType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWeatherType_Public_WeatherType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLightingType_Public_LightingType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockBackgroundType_Public_BlockType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockBackgroundType_Public_BlockType_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockBackgroundHitsLeft_Public_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockBackgroundHitBuffersLeft_Public_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFirstMapPointOfBlockType_Public_Vector2i_BlockType_LayerType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockTypeForWiring_Public_BlockType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockTypeForWiring_Public_BlockType_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockType_Public_BlockType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockType_Public_BlockType_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockHitsLeft_Public_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockHitBuffersLeft_Public_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockWaterType_Public_BlockType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockWaterType_Public_BlockType_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockWaterHitsLeft_Public_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockWaterHitBuffersLeft_Public_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockWiringType_Public_BlockType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockWiringType_Public_BlockType_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockWiringHitsLeft_Public_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockWiringHitBuffersLeft_Public_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerStartPosition_Public_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerSpawnPosition_Public_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetPlayerSpawnPosition_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ResetSpawnPositionToStartPoint_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWorldItemData_Public_WorldItemBase_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWorldItemData_Public_WorldItemBase_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWorldItemData_Public_WorldItemBase_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWorldItemDataMapPoint_Public_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWiringItemData_Public_WiringItemBase_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWiringItemData_Public_WiringItemBase_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWiringItemDataMapPoint_Public_Vector2i_WiringItemBase_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ContainsBlock_Public_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockCountInWorld_Public_Int32_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockBackgroundCountInWorld_Public_Int32_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockWaterCountInWorld_Public_Int32_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockWiringCountInWorld_Public_Int32_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockCountInWorldFromAnyLayer_Public_Int32_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIPetsCountInWorld_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsWaitingForBlock_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetIsWaitingForBlock_Public_Void_Boolean_Vector2i_Int32_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsWaitingForBackground_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetIsWaitingForBackground_Public_Void_Boolean_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsWaitingForWater_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetIsWaitingWater_Public_Void_Boolean_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsWaitingForWiring_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetIsWaitingWiring_Public_Void_Boolean_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ResetAllWaitingBlocks_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetBackgroundType_Public_Void_LayerBackgroundType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetWeatherType_Public_Void_WeatherType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetLightingType_Public_Void_LightingType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetBlockBackground_Public_Boolean_BlockType_Vector2i_String_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetBlockBackground_Public_Boolean_BlockType_Int32_Int32_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetBlock_Public_Boolean_BlockType_Vector2i_String_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetBlock_Public_Boolean_BlockType_Int32_Int32_String_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckShouldTrapBeOn_Public_Boolean_Vector2i_Boolean_List_1_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckShouldTrapBeOnByWiring_Public_Boolean_Vector2i_List_1_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetBlockWater_Public_Boolean_BlockType_Vector2i_String_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetBlockWater_Public_Boolean_BlockType_Int32_Int32_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetBlockWiring_Public_Boolean_BlockType_Vector2i_String_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetBlockWiring_Public_Boolean_BlockType_Int32_Int32_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsCollectableAmountFull_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCollectablesCount_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsCollectableAmountFullInMapPoint_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsValidItemDropPoint_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsMapPointInWorld_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsMapPointInWorld_Public_Boolean_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsBlockBackgroundMapPointInSuitableArea_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsBlockBackgroundMapPointInSuitableArea_Public_Boolean_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsBlockWiringMapPointInSuitableArea_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsBlockWiringMapPointInSuitableArea_Public_Boolean_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsMapPointNearEnough_Public_Boolean_Vector2i_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsWorldScreenshotAllowed_Public_Boolean_Vector2i_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanHitBlockBackground_Public_Boolean_Vector2i_String_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HitBlockBackground_Public_Boolean_Vector2i_BlockType_String_Boolean_PlayerData_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanHitBLock_Public_Boolean_Vector2i_String_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HitBlock_Public_Boolean_Vector2i_BlockType_String_Boolean_PlayerData_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanHitBlockWater_Public_Boolean_Vector2i_String_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HitBlockWater_Public_Boolean_Vector2i_BlockType_String_Boolean_PlayerData_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanHitBlockWiring_Public_Boolean_Vector2i_String_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HitBlockWiring_Public_Boolean_Vector2i_BlockType_String_Boolean_PlayerData_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ReviveObjects_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsBlockReviving_Public_Boolean_ReviveKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddCollectable_Public_CollectableData_BlockType_Int16_InventoryItemType_Vector2i_InventoryItemBase_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddCollectableGems_Public_Il2CppReferenceArray_1_CollectableData_Int16_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveCollectableIfPossible_Public_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AreCollectablesBlockedByColliderBlocks_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AreGiftBoxesEmpty_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesWorldContainUntradeableBlocks_Public_Boolean_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesMapPointSupportTool_Public_Boolean_Vector2i_PlayerTool_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesWiringMapPointSupportTool_Public_Boolean_Vector2i_PlayerTool_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesPlayerHaveRightToSetPet_Public_Boolean_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesPlayerHaveRightInteractPet_Public_Boolean_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesWorldHaveSpaceForBlocks_Public_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesPlayerHaveRightToModifyMapPoint_Public_Boolean_Vector2i_String_Boolean_BlockType_PlayerData_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesPlayerHaveRightToModifyItemData_Public_Boolean_Vector2i_PlayerData_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesPlayerHaveRightToModifyItemDataByMinorRightsLockSmall_Public_Boolean_ILockSmall_Vector2i_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesPlayerHaveRightToModifyItemDataByMinorRightsLockWorld_Public_Boolean_Vector2i_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanNotModifyItemDataByMinorRightsHelper_Private_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesPlayerHaveRightToAccessDoor_Public_Boolean_Vector2i_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanSetBlockByClanRights_Public_Boolean_Int32_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanPlayerSetBlockByPlayerPointAndTargetPoint_Public_Boolean_Vector2i_Vector2i_BlockType_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanPlayerSetBlockByPlayerPointAndTargetPointEntrancePortalHelper_Private_Boolean_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetOwnerOfTheMapPoint_Public_String_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetOwnerOfTheMapPointPlayerID_Public_String_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMapPointAccessToLock_Public_List_1_String_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PutOrCrossbreedSeedTo_Public_SeedData_Vector2i_BlockType_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSeedDataAt_Public_SeedData_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSeedDataAt_Public_SeedData_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSeedMapPosition_Public_Vector2i_SeedData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddPlantedSeed_Private_SeedData_Vector2i_SeedData_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FertilizeTree_Private_SeedData_Vector2i_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ForceSetPlantedSeed_Public_Void_Vector2i_SeedData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemovePlantedSeed_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlocksByteArray_Public_Il2CppStructArray_1_Byte_LayerType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlocksHitsLeftByteArray_Public_List_1_Int32_LayerType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlocksHitBuffersLeftByteArray_Public_List_1_Int32_LayerType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWorldSizeSettingsFromBSON_Public_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateLayersFromBSON_Public_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateLayerFromByteArray_Private_Void_LayerType_Il2CppStructArray_1_Byte_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateLayerHitsFromBSON_Public_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateLayerHitsFromByteIntList_Private_Void_LayerType_List_1_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateLayerHitBuffersFromBSON_Public_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateLayerHitBuffersFromByteIntList_Private_Void_LayerType_List_1_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemsOfTypeInArea_Public_Il2CppArrayBase_1_T_Int32_Int32_Int32_Int32_byref_Il2CppStructArray_1_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateCollectablesBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWorldRandomEventsBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GeneratePlantedSeedsBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWorldItemsDataBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWiringItemsDataBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWorldLayoutTypeBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWorldBackgroundTypeBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWorldWeatherTypeBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWorldLightingTypeBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWorldMusicIndexBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWorldGravityModeBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWorldStartPointBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWorldSizeSettingsTypeBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWorldRatingsBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWorldRaceScoresBson_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEverythingAsBSON_Public_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ReInitFromBSON_Public_IEnumerator_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetAIEnemyActionState_Public_Void_AIEnemyActionState_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyActionState_Public_AIEnemyActionState_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetAIPetActionState_Public_Void_AIPetActionState_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIPetActionState_Public_AIPetActionState_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShouldBLockBackgroundUseAlternativeSprite_Public_Boolean_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShouldBLockUseAlternativeSprite_Public_Boolean_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShouldBLockWaterUseAlternativeSprite_Public_Boolean_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWaterFallAnimation_Public_WaterFallAnimationType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWaterFallAnimation_Public_WaterFallAnimationType_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckShouldSetTrapActivatedTicks_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsReservedBlockFree_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WorldItemUpdate_Public_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PetDataUpdate_Public_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ProcessWorldItemBaseItem_Private_Void_byref_WorldItemBase_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdatePortalWOTWData_Public_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShowRadioSignMessages_Public_Void_ChatMessage_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWorldRatingsAverage_Public_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWorldRatingsCount_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateRatingListFromBson_Public_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateWorldRaceScoresFromBson_Public_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetWorldRandomEventRunning_Public_Void_WorldRandomEventType_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRunningWorldRandomEventType_Public_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShouldPlayMusicByRandomEventStatus_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerMaxDeathsCount_Public_Int32_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetPlayerMaxDeathsCount_Public_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsDeathCounterActive_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRaceScores_Public_List_1_ScorePair_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesBreakingDestroyPuzzle_Public_Boolean_Vector2i_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesBreakingDestroyPuzzle_Public_Boolean_Int32_Int32_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetDeflectorMapPointsHelper_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGravityMode_Public_GravityMode_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetGravityMode_Public_Void_GravityMode_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsDamageBeamActiveInMapPoint_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetActiveDamageBeamBlockType_Public_BlockType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDamageBeamHorizontalMapPointsByItemID_Public_List_1_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDamageBeamVerticalMapPointsByItemID_Public_List_1_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ActivateDamageBeamHorizontalInMapPoint_Public_Void_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ActivateDamageBeamVerticalInMapPoint_Public_Void_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DeactivateDamageBeamHorizontalInMapPoint_Public_Void_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DeactivateDamageBeamVerticalInMapPoint_Public_Void_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddDamageBeamHorizontalInMapPoint_Public_Void_Vector2i_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddDamageBeamVerticalInMapPoint_Public_Void_Vector2i_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveDamageBeamHorizontalInMapPoint_Public_Boolean_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveDamageBeamVerticalInMapPoint_Public_Boolean_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveHorizontalDamageBeamByItemID_Public_List_1_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveVerticalDamageBeamByItemID_Public_List_1_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckDamageBeamByStartPoint_Public_List_1_Vector2i_Vector2i_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateBasicWorld_Private_Void_BasicWorldBiome_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRandomTopRowXPosition_Private_Int32_Random_Il2CppStructArray_1_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CreateLargeTree_Private_Void_Vector2i_Int32_BlockType_BlockType_Random_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CreateSmallTree_Private_Void_Vector2i_Int32_BlockType_BlockType_Random_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TreeTrunkHelper_Private_Void_Vector2i_Int32_BlockType_Random_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenerateHomeWorld_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsPlayerBelowMapPointValidForFishingStart_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AreMapPointsValidForFishing_Public_Boolean_Vector2i_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AreMapPointsValidForFishing_Public_Boolean_Vector2i_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WiringItemBaseUpdate_Public_Void_Vector2i_WiringItemBase_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WiringItemClientUpdate_Public_Void_WorldItemBase_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EvaluateWiringWire_Public_Void_Vector2i_Vector2i_SignalState_HashSet_1_Vector2i_Dictionary_2_Vector2i_Int32_byref_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EvaluateWiringItemEffect_Public_Void_Vector2i_Vector2i_SignalState_EvaluationType_HashSet_1_Vector2i_Dictionary_2_Vector2i_SignalState_byref_List_1_Vector2i_byref_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EvaluateWiringItemEffectForConstantWiringWireableItems_Public_Void_Vector2i_Vector2i_SignalState_EvaluationType_HashSet_1_Vector2i_Dictionary_2_Vector2i_SignalState_byref_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWiringOutputState_Public_SignalState_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsWiringItemBaseConnectedToAnyTrigger_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWiringLogicGateOutputState_Private_SignalState_Vector2i_HashSet_1_Vector2i_byref_Dictionary_2_Vector2i_SignalState_byref_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetWiringWireableItemState_Private_Void_WorldItemBase_Boolean_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConnectWiringItemsLocally_Public_Void_Vector2i_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DisconnectWiringItemsLocally_Public_Void_Vector2i_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConnectWiringItems_Private_Vector2i_Vector2i_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DisconnectWiringItems_Private_Vector2i_Vector2i_Vector2i_byref_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWiringRootItemMapPointsForWiringItemBase_Public_Void_Vector2i_HashSet_1_Vector2i_byref_List_1_Vector2i_byref_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HasAnyWiringTriggerAsAnyRootItem_Public_Boolean_Vector2i_HashSet_1_Vector2i_byref_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ValidateWiringData_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ForceRemoveWiringData_Private_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveWiringDataIfRequired_Private_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearWiringItemData_Private_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetProximitySensorsHelper_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddProximitySensorToHelper_Public_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveProximitySensorFromHelper_Public_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsProximitySensorNearEnough_Public_Boolean_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsProximitySensorNearEnough_Public_Boolean_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetProximitySensorIDs_Public_List_1_Int32_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EnableWiringTimerUpdate_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DisableWiringTimerUpdate_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetClanID_Public_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetClanID_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesWorldHaveClanTotems_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesWorldHaveClanQuestBots_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Il2CppSystem.Object worldLock
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldLock);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldLock)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
		}
	}

	public unsafe Il2CppSystem.Object battleScoreLock
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_battleScoreLock);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_battleScoreLock)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
		}
	}

	public unsafe Il2CppSystem.Object factionBattleScoreLock
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_factionBattleScoreLock);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_factionBattleScoreLock)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
		}
	}

	public unsafe LayerBackgroundType worldBackground
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBackground);
			return *(LayerBackgroundType*)num;
		}
		set
		{
			*(LayerBackgroundType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBackground)) = layerBackgroundType;
		}
	}

	public unsafe WeatherType worldWeatherType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldWeatherType);
			return *(WeatherType*)num;
		}
		set
		{
			*(WeatherType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldWeatherType)) = weatherType;
		}
	}

	public unsafe LightingType worldLightingType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldLightingType);
			return *(LightingType*)num;
		}
		set
		{
			*(LightingType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldLightingType)) = lightingType;
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<LayerBlockBackground>> worldBlockBackgroundLayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBlockBackgroundLayer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<LayerBlockBackground>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBlockBackgroundLayer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<LayerBlock>> worldBlockLayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBlockLayer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<LayerBlock>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBlockLayer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<LayerBlock>> worldBlockWaterLayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBlockWaterLayer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<LayerBlock>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBlockWaterLayer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<LayerWiring>> worldBlockWiringLayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBlockWiringLayer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<LayerWiring>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBlockWiringLayer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<ProximitySensorHelper>> proximitySensorsHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_proximitySensorsHelper);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<ProximitySensorHelper>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_proximitySensorsHelper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<WorldItemBase>> worldItemsData
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldItemsData);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<WorldItemBase>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldItemsData)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe ILockWorld lockWorldDataHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lockWorldDataHelper);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ILockWorld>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lockWorldDataHelper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lockWorld));
		}
	}

	public unsafe List<ILockSmall> lockSmallDataHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lockSmallDataHelper);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<ILockSmall>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lockSmallDataHelper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe bool canBattleBeOnBySmallLock
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_canBattleBeOnBySmallLock);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_canBattleBeOnBySmallLock)) = flag;
		}
	}

	public unsafe bool canBattleBeOnByWorldLock
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_canBattleBeOnByWorldLock);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_canBattleBeOnByWorldLock)) = flag;
		}
	}

	public unsafe IRule ruleDataHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ruleDataHelper);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IRule>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ruleDataHelper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rule));
		}
	}

	public unsafe IRuleWeapon ruleWeaponDataHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ruleWeaponDataHelper);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IRuleWeapon>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ruleWeaponDataHelper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ruleWeapon));
		}
	}

	public unsafe IRulePotion rulePotionDataHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rulePotionDataHelper);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IRulePotion>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rulePotionDataHelper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rulePotion));
		}
	}

	public unsafe IRuleMount ruleMountDataHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ruleMountDataHelper);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IRuleMount>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ruleMountDataHelper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ruleMount));
		}
	}

	public unsafe int ruleWeaponAllowedRange
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ruleWeaponAllowedRange);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ruleWeaponAllowedRange)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<WiringItemBase>> wiringItemsData
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringItemsData);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<WiringItemBase>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringItemsData)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Dictionary<Vector2i, IWiringTimer> wiringTimersHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringTimersHelper);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<Vector2i, IWiringTimer>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringTimersHelper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe int wiringConnectionCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringConnectionCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringConnectionCount)) = num;
		}
	}

	public unsafe int wiringTimerCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringTimerCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringTimerCount)) = num;
		}
	}

	public unsafe List<Vector2i> deflectorMapPointsHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deflectorMapPointsHelper);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deflectorMapPointsHelper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<SeedData>> plantedSeeds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_plantedSeeds);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<SeedData>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_plantedSeeds)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe string worldID
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldID);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldID)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string worldName
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldName);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldName)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe int worldSizeX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldSizeX);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldSizeX)) = num;
		}
	}

	public unsafe int worldSizeY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldSizeY);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldSizeY)) = num;
		}
	}

	public unsafe int bedrockRows
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bedrockRows);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bedrockRows)) = num;
		}
	}

	public unsafe bool isBlockBackgroundAndCollectableInsideBedrockCheckDone
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBlockBackgroundAndCollectableInsideBedrockCheckDone);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBlockBackgroundAndCollectableInsideBedrockCheckDone)) = flag;
		}
	}

	public unsafe bool isBlockWaterCleanupDone
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBlockWaterCleanupDone);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBlockWaterCleanupDone)) = flag;
		}
	}

	public unsafe Vector2i playerStartPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerStartPosition);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerStartPosition)) = vector2i;
		}
	}

	public unsafe Vector2i playerSpawnPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerSpawnPoint);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerSpawnPoint)) = vector2i;
		}
	}

	public unsafe int musicIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_musicIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_musicIndex)) = num;
		}
	}

	public unsafe Il2CppStructArray<int> ambientIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ambientIndex);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ambientIndex)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe WorldLayoutType worldLayoutType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldLayoutType);
			return *(WorldLayoutType*)num;
		}
		set
		{
			*(WorldLayoutType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldLayoutType)) = worldLayoutType;
		}
	}

	public unsafe WorldType worldType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldType);
			return *(WorldType*)num;
		}
		set
		{
			*(WorldType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldType)) = worldType;
		}
	}

	public unsafe float backgroundPositionX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundPositionX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundPositionX)) = num;
		}
	}

	public unsafe float backgroundPositionY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundPositionY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundPositionY)) = num;
		}
	}

	public unsafe float worldBoundsTopX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsTopX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsTopX)) = num;
		}
	}

	public unsafe float worldBoundsTopY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsTopY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsTopY)) = num;
		}
	}

	public unsafe float worldBoundsRightX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsRightX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsRightX)) = num;
		}
	}

	public unsafe float worldBoundsRightY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsRightY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsRightY)) = num;
		}
	}

	public unsafe float worldBoundsBottomX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsBottomX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsBottomX)) = num;
		}
	}

	public unsafe float worldBoundsBottomY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsBottomY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsBottomY)) = num;
		}
	}

	public unsafe float worldBoundsLeftX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsLeftX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsLeftX)) = num;
		}
	}

	public unsafe float worldBoundsLeftY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsLeftY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldBoundsLeftY)) = num;
		}
	}

	public unsafe int performanceTestCollectableOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_performanceTestCollectableOffset);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_performanceTestCollectableOffset)) = num;
		}
	}

	public unsafe WorldRandomEventType currentActiveEvent
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentActiveEvent);
			return *(WorldRandomEventType*)num;
		}
		set
		{
			*(WorldRandomEventType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentActiveEvent)) = worldRandomEventType;
		}
	}

	public unsafe int inventoryId
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventoryId);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventoryId)) = num;
		}
	}

	public unsafe int worldItemId
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldItemId);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldItemId)) = num;
		}
	}

	public unsafe static string WorldKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldLayoutTypeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldLayoutTypeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldLayoutTypeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldBackgroundTypeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldBackgroundTypeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldBackgroundTypeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldWeatherTypeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldWeatherTypeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldWeatherTypeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldLightingTypeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldLightingTypeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldLightingTypeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldMusicIndexKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldMusicIndexKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldMusicIndexKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldGravityModeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldGravityModeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldGravityModeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldStartPointKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldStartPointKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldStartPointKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldSizeSettingsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldSizeSettingsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldSizeSettingsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldSizeXKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldSizeXKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldSizeXKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldSizeYKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldSizeYKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldSizeYKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldBackgroundPositionXKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldBackgroundPositionXKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldBackgroundPositionXKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldBackgroundPositionYKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldBackgroundPositionYKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldBackgroundPositionYKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldBoundsTopXKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldBoundsTopXKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldBoundsTopXKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldBoundsTopYKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldBoundsTopYKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldBoundsTopYKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldBoundsRightXKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldBoundsRightXKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldBoundsRightXKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldBoundsRightYKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldBoundsRightYKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldBoundsRightYKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldBoundsBottomXKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldBoundsBottomXKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldBoundsBottomXKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldBoundsBottomYKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldBoundsBottomYKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldBoundsBottomYKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldBoundsLeftXKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldBoundsLeftXKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldBoundsLeftXKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldBoundsLeftYKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldBoundsLeftYKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldBoundsLeftYKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string BlockLayerKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_BlockLayerKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_BlockLayerKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string BackgroundLayerKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_BackgroundLayerKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_BackgroundLayerKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WaterLayerKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WaterLayerKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WaterLayerKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WiringLayerKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WiringLayerKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WiringLayerKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string BlockLayerHitsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_BlockLayerHitsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_BlockLayerHitsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string BackgroundLayerHitsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_BackgroundLayerHitsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_BackgroundLayerHitsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WaterLayerHitsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WaterLayerHitsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WaterLayerHitsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WiringLayerHitsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WiringLayerHitsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WiringLayerHitsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string BlockLayerHitBuffersKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_BlockLayerHitBuffersKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_BlockLayerHitBuffersKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string BackgroundLayerHitBuffersKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_BackgroundLayerHitBuffersKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_BackgroundLayerHitBuffersKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WaterLayerHitBuffersKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WaterLayerHitBuffersKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WaterLayerHitBuffersKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WiringLayerHitBuffersKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WiringLayerHitBuffersKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WiringLayerHitBuffersKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string CollectablesKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_CollectablesKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_CollectablesKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string PlantedSeedsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_PlantedSeedsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_PlantedSeedsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldItemsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldItemsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldItemsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WiringItemsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WiringItemsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WiringItemsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WiringTimerUpdateRequiredKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WiringTimerUpdateRequiredKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WiringTimerUpdateRequiredKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldRandomEventsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldRandomEventsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldRandomEventsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string InventoryIdKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_InventoryIdKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_InventoryIdKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldItemIdKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldItemIdKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldItemIdKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldRatingsKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldRatingsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldRatingsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldRaceScoresKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldRaceScoresKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldRaceScoresKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string RatingBoardCountKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_RatingBoardCountKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_RatingBoardCountKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string RatingBoardDateTimeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_RatingBoardDateTimeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_RatingBoardDateTimeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string PlayerMaxDeathsCountKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_PlayerMaxDeathsCountKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_PlayerMaxDeathsCountKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string WorldTagKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_WorldTagKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_WorldTagKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string ClanIDKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ClanIDKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ClanIDKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string QuestStarterItemSummerCountKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_QuestStarterItemSummerCountKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_QuestStarterItemSummerCountKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string BlockBackgroundAndCollectableInsideBedrockCheckKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_BlockBackgroundAndCollectableInsideBedrockCheckKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_BlockBackgroundAndCollectableInsideBedrockCheckKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string BlockWaterCleanupKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_BlockWaterCleanupKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_BlockWaterCleanupKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string ModuleWidthKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ModuleWidthKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ModuleWidthKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string ModuleHeightKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ModuleHeightKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ModuleHeightKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string BlockTypeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_BlockTypeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_BlockTypeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe List<CollectableData> collectables
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectables);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<CollectableData>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectables)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe List<WorldRandomEventData> worldRandomEventData
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldRandomEventData);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<WorldRandomEventData>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldRandomEventData)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe List<RatingPair> worldRatings
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldRatings);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<RatingPair>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldRatings)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe Il2CppSystem.DateTime ratingBoardPlacementTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ratingBoardPlacementTime);
			return *(Il2CppSystem.DateTime*)num;
		}
		set
		{
			*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ratingBoardPlacementTime)) = dateTime;
		}
	}

	public unsafe int amountOfRatingBoardsInWorld
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountOfRatingBoardsInWorld);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountOfRatingBoardsInWorld)) = num;
		}
	}

	public unsafe int amountOfQuestStarterItemSummersInWorld
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountOfQuestStarterItemSummersInWorld);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountOfQuestStarterItemSummersInWorld)) = num;
		}
	}

	public unsafe bool wiringTimerUpdateRequired
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringTimerUpdateRequired);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringTimerUpdateRequired)) = flag;
		}
	}

	public unsafe List<ScorePair> worldRaceScores
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldRaceScores);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<ScorePair>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldRaceScores)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe WorldPuzzleSolver puzzleSolver
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_puzzleSolver);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<WorldPuzzleSolver>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_puzzleSolver)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)worldPuzzleSolver));
		}
	}

	public unsafe WorldTag currentWorldTag
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentWorldTag);
			return *(WorldTag*)num;
		}
		set
		{
			*(WorldTag*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentWorldTag)) = worldTag;
		}
	}

	public unsafe int clanID
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanID);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanID)) = num;
		}
	}

	public unsafe Dictionary<ReviveKey, ReviveData> reviveList
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_reviveList);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<ReviveKey, ReviveData>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_reviveList)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe List<Vector2i> nearestLockMapPointsHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nearestLockMapPointsHelper);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nearestLockMapPointsHelper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe Vector2i nearestMapPointHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nearestMapPointHelper);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nearestMapPointHelper)) = vector2i;
		}
	}

	public unsafe ILockSmall tempCanPlayerChangeBackgroundILockSmallInPlayerMapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerChangeBackgroundILockSmallInPlayerMapPoint);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ILockSmall>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerChangeBackgroundILockSmallInPlayerMapPoint)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lockSmall));
		}
	}

	public unsafe bool tempCanPlayerChangeBackgroundAccessFlagForPlayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerChangeBackgroundAccessFlagForPlayer);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerChangeBackgroundAccessFlagForPlayer)) = flag;
		}
	}

	public unsafe bool tempCanPlayerChangeBackgroundAccessFlagForWorldLock
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerChangeBackgroundAccessFlagForWorldLock);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerChangeBackgroundAccessFlagForWorldLock)) = flag;
		}
	}

	public unsafe ILockSmall tempILockSmallForIsBattleOn
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempILockSmallForIsBattleOn);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ILockSmall>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempILockSmallForIsBattleOn)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lockSmall));
		}
	}

	public unsafe int collectableAmountInMapPointCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectableAmountInMapPointCounter);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectableAmountInMapPointCounter)) = num;
		}
	}

	public unsafe Dictionary<ReviveKey, ReviveData> toRemove
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_toRemove);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<ReviveKey, ReviveData>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_toRemove)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe ILockSmall tempCanPlayerSetILockSmallInPlayerMapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetILockSmallInPlayerMapPoint);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ILockSmall>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetILockSmallInPlayerMapPoint)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lockSmall));
		}
	}

	public unsafe ILockSmall tempCanPlayerSetILockSmallInTargetMapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetILockSmallInTargetMapPoint);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ILockSmall>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetILockSmallInTargetMapPoint)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lockSmall));
		}
	}

	public unsafe bool tempCanPlayerSetAccessFlagForPlayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForPlayer);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForPlayer)) = flag;
		}
	}

	public unsafe bool tempCanPlayerSetAccessFlagForTarget
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForTarget);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForTarget)) = flag;
		}
	}

	public unsafe bool tempCanPlayerSetAccessFlagForWorldLock
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForWorldLock);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForWorldLock)) = flag;
		}
	}

	public unsafe Vector2i tempCanPlayerSetCurrentEntrancePortalMapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetCurrentEntrancePortalMapPoint);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetCurrentEntrancePortalMapPoint)) = vector2i;
		}
	}

	public unsafe ILockSmall tempCanPlayerSetILockSmallCurrentEntrancePortal
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetILockSmallCurrentEntrancePortal);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ILockSmall>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetILockSmallCurrentEntrancePortal)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lockSmall));
		}
	}

	public unsafe bool tempCanPlayerSetAccessFlagForCurrentEntrancePortalSmalLock
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForCurrentEntrancePortalSmalLock);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForCurrentEntrancePortalSmalLock)) = flag;
		}
	}

	public unsafe bool tempCanPlayerSetAccessFlagForCurrentEntrancePortalWorldLock
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForCurrentEntrancePortalWorldLock);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForCurrentEntrancePortalWorldLock)) = flag;
		}
	}

	public unsafe Vector2i tempGetSeedMapPositionVector
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempGetSeedMapPositionVector);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempGetSeedMapPositionVector)) = vector2i;
		}
	}

	public unsafe AIEnemyActionState aiEnemyState
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyState);
			return *(AIEnemyActionState*)num;
		}
		set
		{
			*(AIEnemyActionState*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyState)) = aIEnemyActionState;
		}
	}

	public unsafe AIPetActionState aiPetState
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiPetState);
			return *(AIPetActionState*)num;
		}
		set
		{
			*(AIPetActionState*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiPetState)) = aIPetActionState;
		}
	}

	public unsafe int playerMaxDeathsCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerMaxDeathsCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerMaxDeathsCount)) = num;
		}
	}

	public unsafe GravityMode gravityMode
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gravityMode);
			return *(GravityMode*)num;
		}
		set
		{
			*(GravityMode*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gravityMode)) = gravityMode;
		}
	}

	public unsafe Dictionary<Vector2i, Dictionary<int, BeamPart>> damageBeamsHorizontals
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_damageBeamsHorizontals);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<Vector2i, Dictionary<int, BeamPart>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_damageBeamsHorizontals)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe Dictionary<Vector2i, Dictionary<int, BeamPart>> damageBeamsVerticals
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_damageBeamsVerticals);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<Vector2i, Dictionary<int, BeamPart>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_damageBeamsVerticals)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe Vector2i checkDamageBeamByStartPointMapPointHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_checkDamageBeamByStartPointMapPointHelper);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_checkDamageBeamByStartPointMapPointHelper)) = vector2i;
		}
	}

	static World()
	{
		Il2CppClassPointerStore<World>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "World");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<World>.NativeClassPtr);
		NativeFieldInfoPtr_worldLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldLock");
		NativeFieldInfoPtr_battleScoreLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "battleScoreLock");
		NativeFieldInfoPtr_factionBattleScoreLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "factionBattleScoreLock");
		NativeFieldInfoPtr_worldBackground = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldBackground");
		NativeFieldInfoPtr_worldWeatherType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldWeatherType");
		NativeFieldInfoPtr_worldLightingType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldLightingType");
		NativeFieldInfoPtr_worldBlockBackgroundLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldBlockBackgroundLayer");
		NativeFieldInfoPtr_worldBlockLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldBlockLayer");
		NativeFieldInfoPtr_worldBlockWaterLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldBlockWaterLayer");
		NativeFieldInfoPtr_worldBlockWiringLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldBlockWiringLayer");
		NativeFieldInfoPtr_proximitySensorsHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "proximitySensorsHelper");
		NativeFieldInfoPtr_worldItemsData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldItemsData");
		NativeFieldInfoPtr_lockWorldDataHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "lockWorldDataHelper");
		NativeFieldInfoPtr_lockSmallDataHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "lockSmallDataHelper");
		NativeFieldInfoPtr_canBattleBeOnBySmallLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "canBattleBeOnBySmallLock");
		NativeFieldInfoPtr_canBattleBeOnByWorldLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "canBattleBeOnByWorldLock");
		NativeFieldInfoPtr_ruleDataHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "ruleDataHelper");
		NativeFieldInfoPtr_ruleWeaponDataHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "ruleWeaponDataHelper");
		NativeFieldInfoPtr_rulePotionDataHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "rulePotionDataHelper");
		NativeFieldInfoPtr_ruleMountDataHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "ruleMountDataHelper");
		NativeFieldInfoPtr_ruleWeaponAllowedRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "ruleWeaponAllowedRange");
		NativeFieldInfoPtr_wiringItemsData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "wiringItemsData");
		NativeFieldInfoPtr_wiringTimersHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "wiringTimersHelper");
		NativeFieldInfoPtr_wiringConnectionCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "wiringConnectionCount");
		NativeFieldInfoPtr_wiringTimerCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "wiringTimerCount");
		NativeFieldInfoPtr_deflectorMapPointsHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "deflectorMapPointsHelper");
		NativeFieldInfoPtr_plantedSeeds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "plantedSeeds");
		NativeFieldInfoPtr_worldID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldID");
		NativeFieldInfoPtr_worldName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldName");
		NativeFieldInfoPtr_worldSizeX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldSizeX");
		NativeFieldInfoPtr_worldSizeY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldSizeY");
		NativeFieldInfoPtr_bedrockRows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "bedrockRows");
		NativeFieldInfoPtr_isBlockBackgroundAndCollectableInsideBedrockCheckDone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "isBlockBackgroundAndCollectableInsideBedrockCheckDone");
		NativeFieldInfoPtr_isBlockWaterCleanupDone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "isBlockWaterCleanupDone");
		NativeFieldInfoPtr_playerStartPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "playerStartPosition");
		NativeFieldInfoPtr_playerSpawnPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "playerSpawnPoint");
		NativeFieldInfoPtr_musicIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "musicIndex");
		NativeFieldInfoPtr_ambientIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "ambientIndex");
		NativeFieldInfoPtr_worldLayoutType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldLayoutType");
		NativeFieldInfoPtr_worldType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldType");
		NativeFieldInfoPtr_backgroundPositionX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "backgroundPositionX");
		NativeFieldInfoPtr_backgroundPositionY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "backgroundPositionY");
		NativeFieldInfoPtr_worldBoundsTopX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldBoundsTopX");
		NativeFieldInfoPtr_worldBoundsTopY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldBoundsTopY");
		NativeFieldInfoPtr_worldBoundsRightX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldBoundsRightX");
		NativeFieldInfoPtr_worldBoundsRightY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldBoundsRightY");
		NativeFieldInfoPtr_worldBoundsBottomX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldBoundsBottomX");
		NativeFieldInfoPtr_worldBoundsBottomY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldBoundsBottomY");
		NativeFieldInfoPtr_worldBoundsLeftX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldBoundsLeftX");
		NativeFieldInfoPtr_worldBoundsLeftY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldBoundsLeftY");
		NativeFieldInfoPtr_performanceTestCollectableOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "performanceTestCollectableOffset");
		NativeFieldInfoPtr_currentActiveEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "currentActiveEvent");
		NativeFieldInfoPtr_inventoryId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "inventoryId");
		NativeFieldInfoPtr_worldItemId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldItemId");
		NativeFieldInfoPtr_WorldKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldKey");
		NativeFieldInfoPtr_WorldLayoutTypeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldLayoutTypeKey");
		NativeFieldInfoPtr_WorldBackgroundTypeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldBackgroundTypeKey");
		NativeFieldInfoPtr_WorldWeatherTypeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldWeatherTypeKey");
		NativeFieldInfoPtr_WorldLightingTypeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldLightingTypeKey");
		NativeFieldInfoPtr_WorldMusicIndexKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldMusicIndexKey");
		NativeFieldInfoPtr_WorldGravityModeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldGravityModeKey");
		NativeFieldInfoPtr_WorldStartPointKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldStartPointKey");
		NativeFieldInfoPtr_WorldSizeSettingsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldSizeSettingsKey");
		NativeFieldInfoPtr_WorldSizeXKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldSizeXKey");
		NativeFieldInfoPtr_WorldSizeYKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldSizeYKey");
		NativeFieldInfoPtr_WorldBackgroundPositionXKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldBackgroundPositionXKey");
		NativeFieldInfoPtr_WorldBackgroundPositionYKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldBackgroundPositionYKey");
		NativeFieldInfoPtr_WorldBoundsTopXKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldBoundsTopXKey");
		NativeFieldInfoPtr_WorldBoundsTopYKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldBoundsTopYKey");
		NativeFieldInfoPtr_WorldBoundsRightXKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldBoundsRightXKey");
		NativeFieldInfoPtr_WorldBoundsRightYKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldBoundsRightYKey");
		NativeFieldInfoPtr_WorldBoundsBottomXKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldBoundsBottomXKey");
		NativeFieldInfoPtr_WorldBoundsBottomYKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldBoundsBottomYKey");
		NativeFieldInfoPtr_WorldBoundsLeftXKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldBoundsLeftXKey");
		NativeFieldInfoPtr_WorldBoundsLeftYKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldBoundsLeftYKey");
		NativeFieldInfoPtr_BlockLayerKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "BlockLayerKey");
		NativeFieldInfoPtr_BackgroundLayerKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "BackgroundLayerKey");
		NativeFieldInfoPtr_WaterLayerKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WaterLayerKey");
		NativeFieldInfoPtr_WiringLayerKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WiringLayerKey");
		NativeFieldInfoPtr_BlockLayerHitsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "BlockLayerHitsKey");
		NativeFieldInfoPtr_BackgroundLayerHitsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "BackgroundLayerHitsKey");
		NativeFieldInfoPtr_WaterLayerHitsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WaterLayerHitsKey");
		NativeFieldInfoPtr_WiringLayerHitsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WiringLayerHitsKey");
		NativeFieldInfoPtr_BlockLayerHitBuffersKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "BlockLayerHitBuffersKey");
		NativeFieldInfoPtr_BackgroundLayerHitBuffersKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "BackgroundLayerHitBuffersKey");
		NativeFieldInfoPtr_WaterLayerHitBuffersKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WaterLayerHitBuffersKey");
		NativeFieldInfoPtr_WiringLayerHitBuffersKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WiringLayerHitBuffersKey");
		NativeFieldInfoPtr_CollectablesKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "CollectablesKey");
		NativeFieldInfoPtr_PlantedSeedsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "PlantedSeedsKey");
		NativeFieldInfoPtr_WorldItemsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldItemsKey");
		NativeFieldInfoPtr_WiringItemsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WiringItemsKey");
		NativeFieldInfoPtr_WiringTimerUpdateRequiredKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WiringTimerUpdateRequiredKey");
		NativeFieldInfoPtr_WorldRandomEventsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldRandomEventsKey");
		NativeFieldInfoPtr_InventoryIdKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "InventoryIdKey");
		NativeFieldInfoPtr_WorldItemIdKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldItemIdKey");
		NativeFieldInfoPtr_WorldRatingsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldRatingsKey");
		NativeFieldInfoPtr_WorldRaceScoresKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldRaceScoresKey");
		NativeFieldInfoPtr_RatingBoardCountKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "RatingBoardCountKey");
		NativeFieldInfoPtr_RatingBoardDateTimeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "RatingBoardDateTimeKey");
		NativeFieldInfoPtr_PlayerMaxDeathsCountKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "PlayerMaxDeathsCountKey");
		NativeFieldInfoPtr_WorldTagKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "WorldTagKey");
		NativeFieldInfoPtr_ClanIDKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "ClanIDKey");
		NativeFieldInfoPtr_QuestStarterItemSummerCountKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "QuestStarterItemSummerCountKey");
		NativeFieldInfoPtr_BlockBackgroundAndCollectableInsideBedrockCheckKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "BlockBackgroundAndCollectableInsideBedrockCheckKey");
		NativeFieldInfoPtr_BlockWaterCleanupKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "BlockWaterCleanupKey");
		NativeFieldInfoPtr_ModuleWidthKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "ModuleWidthKey");
		NativeFieldInfoPtr_ModuleHeightKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "ModuleHeightKey");
		NativeFieldInfoPtr_BlockTypeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "BlockTypeKey");
		NativeFieldInfoPtr_collectables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "collectables");
		NativeFieldInfoPtr_worldRandomEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldRandomEventData");
		NativeFieldInfoPtr_worldRatings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldRatings");
		NativeFieldInfoPtr_ratingBoardPlacementTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "ratingBoardPlacementTime");
		NativeFieldInfoPtr_amountOfRatingBoardsInWorld = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "amountOfRatingBoardsInWorld");
		NativeFieldInfoPtr_amountOfQuestStarterItemSummersInWorld = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "amountOfQuestStarterItemSummersInWorld");
		NativeFieldInfoPtr_wiringTimerUpdateRequired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "wiringTimerUpdateRequired");
		NativeFieldInfoPtr_worldRaceScores = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "worldRaceScores");
		NativeFieldInfoPtr_puzzleSolver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "puzzleSolver");
		NativeFieldInfoPtr_currentWorldTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "currentWorldTag");
		NativeFieldInfoPtr_clanID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "clanID");
		NativeFieldInfoPtr_reviveList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "reviveList");
		NativeFieldInfoPtr_nearestLockMapPointsHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "nearestLockMapPointsHelper");
		NativeFieldInfoPtr_nearestMapPointHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "nearestMapPointHelper");
		NativeFieldInfoPtr_tempCanPlayerChangeBackgroundILockSmallInPlayerMapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "tempCanPlayerChangeBackgroundILockSmallInPlayerMapPoint");
		NativeFieldInfoPtr_tempCanPlayerChangeBackgroundAccessFlagForPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "tempCanPlayerChangeBackgroundAccessFlagForPlayer");
		NativeFieldInfoPtr_tempCanPlayerChangeBackgroundAccessFlagForWorldLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "tempCanPlayerChangeBackgroundAccessFlagForWorldLock");
		NativeFieldInfoPtr_tempILockSmallForIsBattleOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "tempILockSmallForIsBattleOn");
		NativeFieldInfoPtr_collectableAmountInMapPointCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "collectableAmountInMapPointCounter");
		NativeFieldInfoPtr_toRemove = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "toRemove");
		NativeFieldInfoPtr_tempCanPlayerSetILockSmallInPlayerMapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "tempCanPlayerSetILockSmallInPlayerMapPoint");
		NativeFieldInfoPtr_tempCanPlayerSetILockSmallInTargetMapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "tempCanPlayerSetILockSmallInTargetMapPoint");
		NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "tempCanPlayerSetAccessFlagForPlayer");
		NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "tempCanPlayerSetAccessFlagForTarget");
		NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForWorldLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "tempCanPlayerSetAccessFlagForWorldLock");
		NativeFieldInfoPtr_tempCanPlayerSetCurrentEntrancePortalMapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "tempCanPlayerSetCurrentEntrancePortalMapPoint");
		NativeFieldInfoPtr_tempCanPlayerSetILockSmallCurrentEntrancePortal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "tempCanPlayerSetILockSmallCurrentEntrancePortal");
		NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForCurrentEntrancePortalSmalLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "tempCanPlayerSetAccessFlagForCurrentEntrancePortalSmalLock");
		NativeFieldInfoPtr_tempCanPlayerSetAccessFlagForCurrentEntrancePortalWorldLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "tempCanPlayerSetAccessFlagForCurrentEntrancePortalWorldLock");
		NativeFieldInfoPtr_tempGetSeedMapPositionVector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "tempGetSeedMapPositionVector");
		NativeFieldInfoPtr_aiEnemyState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "aiEnemyState");
		NativeFieldInfoPtr_aiPetState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "aiPetState");
		NativeFieldInfoPtr_playerMaxDeathsCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "playerMaxDeathsCount");
		NativeFieldInfoPtr_gravityMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "gravityMode");
		NativeFieldInfoPtr_damageBeamsHorizontals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "damageBeamsHorizontals");
		NativeFieldInfoPtr_damageBeamsVerticals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "damageBeamsVerticals");
		NativeFieldInfoPtr_checkDamageBeamByStartPointMapPointHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<World>.NativeClassPtr, "checkDamageBeamByStartPointMapPointHelper");
		NativeMethodInfoPtr_GetLockSmallDataHelper_Public_List_1_ILockSmall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674756);
		NativeMethodInfoPtr_GetRuleDataHelper_Public_IRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674757);
		NativeMethodInfoPtr_GetRuleWeaponDataHelper_Public_IRuleWeapon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674758);
		NativeMethodInfoPtr_GetRulePotionDataHelper_Public_IRulePotion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674759);
		NativeMethodInfoPtr_GetRuleMountDataHelper_Public_IRuleMount_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674760);
		NativeMethodInfoPtr_IsFlyingMountAllowed_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674761);
		NativeMethodInfoPtr_GetNewInventoryId_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674762);
		NativeMethodInfoPtr_GetNewWorldItemId_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674763);
		NativeMethodInfoPtr_InitWorld_Public_Void_String_WorldLayoutType_String_BasicWorldBiome_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674764);
		NativeMethodInfoPtr_DoPerformanceTestCollectables_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674765);
		NativeMethodInfoPtr_SetDefaultWorldSize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674766);
		NativeMethodInfoPtr_SetDefaultBedrockRows_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674767);
		NativeMethodInfoPtr_SetDefaultBackgroundPosition_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674768);
		NativeMethodInfoPtr_SetWorldBounds_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674769);
		NativeMethodInfoPtr_GetWorldOriginalStartPosition_Public_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674770);
		NativeMethodInfoPtr_DoesWorldContainsOtherMusicPlayers_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674771);
		NativeMethodInfoPtr_SetRuleHelper_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674772);
		NativeMethodInfoPtr_SetRuleHelper_Public_Void_IRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674773);
		NativeMethodInfoPtr_SetRuleWeaponHelper_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674774);
		NativeMethodInfoPtr_SetRuleWeaponHelper_Public_Void_IRuleWeapon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674775);
		NativeMethodInfoPtr_SetRulePotionHelper_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674776);
		NativeMethodInfoPtr_SetRulePotionHelper_Public_Void_IRulePotion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674777);
		NativeMethodInfoPtr_SetRuleMountHelper_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674778);
		NativeMethodInfoPtr_SetRuleMountHelper_Public_Void_IRuleMount_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674779);
		NativeMethodInfoPtr_GetRulesStringForSign_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674780);
		NativeMethodInfoPtr_GetRuleWeaponsStringForSign_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674781);
		NativeMethodInfoPtr_GetRulePotionsStringForSign_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674782);
		NativeMethodInfoPtr_GetRuleMountsStringForSign_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674783);
		NativeMethodInfoPtr_SetLockWorldHelper_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674784);
		NativeMethodInfoPtr_GetLockWorldHelper_Public_ILockWorld_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674785);
		NativeMethodInfoPtr_DoesWorldHaveSmallLocks_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674786);
		NativeMethodInfoPtr_DoesWorldLockHaveRights_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674787);
		NativeMethodInfoPtr_SetLockSmallHelper_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674788);
		NativeMethodInfoPtr_GetLockSmallHelper_Public_ILockSmall_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674789);
		NativeMethodInfoPtr_IsMapPointFreeFromLockSmallMapPoints_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674790);
		NativeMethodInfoPtr_IsMapPointSuitableForIgnoreEmptyAreaLock_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674791);
		NativeMethodInfoPtr_GetLockSmallWhichLockAreaContainsMapPoint_Public_ILockSmall_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674792);
		NativeMethodInfoPtr_SetNearestLockMapPointHelpers_Private_List_1_Vector2i_Vector2i_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674793);
		NativeMethodInfoPtr_GetNewLockMapPoints_Public_List_1_Vector2i_BlockType_Vector2i_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674794);
		NativeMethodInfoPtr_CanPlayerChangeBackgroundLockCheck_Public_Boolean_Vector2i_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674795);
		NativeMethodInfoPtr_DoesPlayerHaveRightToGoPortal_Public_Boolean_PlayerData_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674796);
		NativeMethodInfoPtr_CheckCanPlayerUsePortal_Public_Boolean_PlayerData_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674797);
		NativeMethodInfoPtr_ValidatePortalEntry_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674798);
		NativeMethodInfoPtr_IsLockDecayedWhenPlayerHitsIt_Public_Boolean_WorldItemBase_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674799);
		NativeMethodInfoPtr_IsBattleOn_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674800);
		NativeMethodInfoPtr_IsBattleOn_Public_Boolean_Vector2i_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674801);
		NativeMethodInfoPtr_GetBattleState_Public_BattleState_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674802);
		NativeMethodInfoPtr_GetBattleState_Public_BattleState_Vector2i_byref_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674803);
		NativeMethodInfoPtr_ToggleAllPlayerBattleLockBattles_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674804);
		NativeMethodInfoPtr_GetGravityModifierMapPoints_Public_List_1_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674805);
		NativeMethodInfoPtr_CanPlayerEditGuestBookEntry_Public_Boolean_PlayerData_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674806);
		NativeMethodInfoPtr_CanPlayerAddGuestBookEntry_Public_Boolean_PlayerData_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674807);
		NativeMethodInfoPtr_CanPlayerTakeDonationBoxItems_Public_Boolean_PlayerData_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674808);
		NativeMethodInfoPtr_CanPlayerAddDonationBoxItems_Public_Boolean_PlayerData_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674809);
		NativeMethodInfoPtr_GetPortalByEntryPointID_Public_WorldItemBase_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674810);
		NativeMethodInfoPtr_InitWorldAfterLoad_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674811);
		NativeMethodInfoPtr_InitWorldHelper_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674812);
		NativeMethodInfoPtr_ReInitWorldHelper_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674813);
		NativeMethodInfoPtr_ModifyLayerBlockBackgroundArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppStructArray_1_LayerBlockBackground_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674814);
		NativeMethodInfoPtr_ModifyLayerBlockArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppStructArray_1_LayerBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674815);
		NativeMethodInfoPtr_ModifyLayerBlockArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppStructArray_1_LayerWiring_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674816);
		NativeMethodInfoPtr_ModifyWorldItemBaseArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppReferenceArray_1_WorldItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674817);
		NativeMethodInfoPtr_ModifyWiringItemBaseArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppReferenceArray_1_WiringItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674818);
		NativeMethodInfoPtr_ModifySeedDataArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppReferenceArray_1_SeedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674819);
		NativeMethodInfoPtr_ModifyProximitySensorsDataArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppReferenceArray_1_ProximitySensorHelper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674820);
		NativeMethodInfoPtr_GetBackgroundType_Public_LayerBackgroundType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674821);
		NativeMethodInfoPtr_GetWeatherType_Public_WeatherType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674822);
		NativeMethodInfoPtr_GetLightingType_Public_LightingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674823);
		NativeMethodInfoPtr_GetBlockBackgroundType_Public_BlockType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674824);
		NativeMethodInfoPtr_GetBlockBackgroundType_Public_BlockType_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674825);
		NativeMethodInfoPtr_GetBlockBackgroundHitsLeft_Public_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674826);
		NativeMethodInfoPtr_GetBlockBackgroundHitBuffersLeft_Public_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674827);
		NativeMethodInfoPtr_GetFirstMapPointOfBlockType_Public_Vector2i_BlockType_LayerType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674828);
		NativeMethodInfoPtr_GetBlockTypeForWiring_Public_BlockType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674829);
		NativeMethodInfoPtr_GetBlockTypeForWiring_Public_BlockType_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674830);
		NativeMethodInfoPtr_GetBlockType_Public_BlockType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674831);
		NativeMethodInfoPtr_GetBlockType_Public_BlockType_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674832);
		NativeMethodInfoPtr_GetBlockHitsLeft_Public_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674833);
		NativeMethodInfoPtr_GetBlockHitBuffersLeft_Public_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674834);
		NativeMethodInfoPtr_GetBlockWaterType_Public_BlockType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674835);
		NativeMethodInfoPtr_GetBlockWaterType_Public_BlockType_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674836);
		NativeMethodInfoPtr_GetBlockWaterHitsLeft_Public_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674837);
		NativeMethodInfoPtr_GetBlockWaterHitBuffersLeft_Public_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674838);
		NativeMethodInfoPtr_GetBlockWiringType_Public_BlockType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674839);
		NativeMethodInfoPtr_GetBlockWiringType_Public_BlockType_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674840);
		NativeMethodInfoPtr_GetBlockWiringHitsLeft_Public_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674841);
		NativeMethodInfoPtr_GetBlockWiringHitBuffersLeft_Public_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674842);
		NativeMethodInfoPtr_GetPlayerStartPosition_Public_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674843);
		NativeMethodInfoPtr_GetPlayerSpawnPosition_Public_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674844);
		NativeMethodInfoPtr_SetPlayerSpawnPosition_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674845);
		NativeMethodInfoPtr_ResetSpawnPositionToStartPoint_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674846);
		NativeMethodInfoPtr_GetWorldItemData_Public_WorldItemBase_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674847);
		NativeMethodInfoPtr_GetWorldItemData_Public_WorldItemBase_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674848);
		NativeMethodInfoPtr_GetWorldItemData_Public_WorldItemBase_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674849);
		NativeMethodInfoPtr_GetWorldItemDataMapPoint_Public_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674850);
		NativeMethodInfoPtr_GetWiringItemData_Public_WiringItemBase_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674851);
		NativeMethodInfoPtr_GetWiringItemData_Public_WiringItemBase_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674852);
		NativeMethodInfoPtr_GetWiringItemDataMapPoint_Public_Vector2i_WiringItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674853);
		NativeMethodInfoPtr_ContainsBlock_Public_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674854);
		NativeMethodInfoPtr_GetBlockCountInWorld_Public_Int32_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674855);
		NativeMethodInfoPtr_GetBlockBackgroundCountInWorld_Public_Int32_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674856);
		NativeMethodInfoPtr_GetBlockWaterCountInWorld_Public_Int32_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674857);
		NativeMethodInfoPtr_GetBlockWiringCountInWorld_Public_Int32_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674858);
		NativeMethodInfoPtr_GetBlockCountInWorldFromAnyLayer_Public_Int32_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674859);
		NativeMethodInfoPtr_GetAIPetsCountInWorld_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674860);
		NativeMethodInfoPtr_IsWaitingForBlock_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674861);
		NativeMethodInfoPtr_SetIsWaitingForBlock_Public_Void_Boolean_Vector2i_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674862);
		NativeMethodInfoPtr_IsWaitingForBackground_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674863);
		NativeMethodInfoPtr_SetIsWaitingForBackground_Public_Void_Boolean_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674864);
		NativeMethodInfoPtr_IsWaitingForWater_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674865);
		NativeMethodInfoPtr_SetIsWaitingWater_Public_Void_Boolean_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674866);
		NativeMethodInfoPtr_IsWaitingForWiring_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674867);
		NativeMethodInfoPtr_SetIsWaitingWiring_Public_Void_Boolean_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674868);
		NativeMethodInfoPtr_ResetAllWaitingBlocks_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674869);
		NativeMethodInfoPtr_SetBackgroundType_Public_Void_LayerBackgroundType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674870);
		NativeMethodInfoPtr_SetWeatherType_Public_Void_WeatherType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674871);
		NativeMethodInfoPtr_SetLightingType_Public_Void_LightingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674872);
		NativeMethodInfoPtr_SetBlockBackground_Public_Boolean_BlockType_Vector2i_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674873);
		NativeMethodInfoPtr_SetBlockBackground_Public_Boolean_BlockType_Int32_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674874);
		NativeMethodInfoPtr_SetBlock_Public_Boolean_BlockType_Vector2i_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674875);
		NativeMethodInfoPtr_SetBlock_Public_Boolean_BlockType_Int32_Int32_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674876);
		NativeMethodInfoPtr_CheckShouldTrapBeOn_Public_Boolean_Vector2i_Boolean_List_1_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674877);
		NativeMethodInfoPtr_CheckShouldTrapBeOnByWiring_Public_Boolean_Vector2i_List_1_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674878);
		NativeMethodInfoPtr_SetBlockWater_Public_Boolean_BlockType_Vector2i_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674879);
		NativeMethodInfoPtr_SetBlockWater_Public_Boolean_BlockType_Int32_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674880);
		NativeMethodInfoPtr_SetBlockWiring_Public_Boolean_BlockType_Vector2i_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674881);
		NativeMethodInfoPtr_SetBlockWiring_Public_Boolean_BlockType_Int32_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674882);
		NativeMethodInfoPtr_IsCollectableAmountFull_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674883);
		NativeMethodInfoPtr_GetCollectablesCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674884);
		NativeMethodInfoPtr_IsCollectableAmountFullInMapPoint_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674885);
		NativeMethodInfoPtr_IsValidItemDropPoint_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674886);
		NativeMethodInfoPtr_IsMapPointInWorld_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674887);
		NativeMethodInfoPtr_IsMapPointInWorld_Public_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674888);
		NativeMethodInfoPtr_IsBlockBackgroundMapPointInSuitableArea_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674889);
		NativeMethodInfoPtr_IsBlockBackgroundMapPointInSuitableArea_Public_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674890);
		NativeMethodInfoPtr_IsBlockWiringMapPointInSuitableArea_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674891);
		NativeMethodInfoPtr_IsBlockWiringMapPointInSuitableArea_Public_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674892);
		NativeMethodInfoPtr_IsMapPointNearEnough_Public_Boolean_Vector2i_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674893);
		NativeMethodInfoPtr_IsWorldScreenshotAllowed_Public_Boolean_Vector2i_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674894);
		NativeMethodInfoPtr_CanHitBlockBackground_Public_Boolean_Vector2i_String_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674895);
		NativeMethodInfoPtr_HitBlockBackground_Public_Boolean_Vector2i_BlockType_String_Boolean_PlayerData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674896);
		NativeMethodInfoPtr_CanHitBLock_Public_Boolean_Vector2i_String_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674897);
		NativeMethodInfoPtr_HitBlock_Public_Boolean_Vector2i_BlockType_String_Boolean_PlayerData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674898);
		NativeMethodInfoPtr_CanHitBlockWater_Public_Boolean_Vector2i_String_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674899);
		NativeMethodInfoPtr_HitBlockWater_Public_Boolean_Vector2i_BlockType_String_Boolean_PlayerData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674900);
		NativeMethodInfoPtr_CanHitBlockWiring_Public_Boolean_Vector2i_String_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674901);
		NativeMethodInfoPtr_HitBlockWiring_Public_Boolean_Vector2i_BlockType_String_Boolean_PlayerData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674902);
		NativeMethodInfoPtr_ReviveObjects_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674903);
		NativeMethodInfoPtr_IsBlockReviving_Public_Boolean_ReviveKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674904);
		NativeMethodInfoPtr_AddCollectable_Public_CollectableData_BlockType_Int16_InventoryItemType_Vector2i_InventoryItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674905);
		NativeMethodInfoPtr_AddCollectableGems_Public_Il2CppReferenceArray_1_CollectableData_Int16_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674906);
		NativeMethodInfoPtr_RemoveCollectableIfPossible_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674907);
		NativeMethodInfoPtr_AreCollectablesBlockedByColliderBlocks_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674908);
		NativeMethodInfoPtr_AreGiftBoxesEmpty_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674909);
		NativeMethodInfoPtr_DoesWorldContainUntradeableBlocks_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674910);
		NativeMethodInfoPtr_DoesMapPointSupportTool_Public_Boolean_Vector2i_PlayerTool_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674911);
		NativeMethodInfoPtr_DoesWiringMapPointSupportTool_Public_Boolean_Vector2i_PlayerTool_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674912);
		NativeMethodInfoPtr_DoesPlayerHaveRightToSetPet_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674913);
		NativeMethodInfoPtr_DoesPlayerHaveRightInteractPet_Public_Boolean_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674914);
		NativeMethodInfoPtr_DoesWorldHaveSpaceForBlocks_Public_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674915);
		NativeMethodInfoPtr_DoesPlayerHaveRightToModifyMapPoint_Public_Boolean_Vector2i_String_Boolean_BlockType_PlayerData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674916);
		NativeMethodInfoPtr_DoesPlayerHaveRightToModifyItemData_Public_Boolean_Vector2i_PlayerData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674917);
		NativeMethodInfoPtr_DoesPlayerHaveRightToModifyItemDataByMinorRightsLockSmall_Public_Boolean_ILockSmall_Vector2i_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674918);
		NativeMethodInfoPtr_DoesPlayerHaveRightToModifyItemDataByMinorRightsLockWorld_Public_Boolean_Vector2i_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674919);
		NativeMethodInfoPtr_CanNotModifyItemDataByMinorRightsHelper_Private_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674920);
		NativeMethodInfoPtr_DoesPlayerHaveRightToAccessDoor_Public_Boolean_Vector2i_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674921);
		NativeMethodInfoPtr_CanSetBlockByClanRights_Public_Boolean_Int32_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674922);
		NativeMethodInfoPtr_CanPlayerSetBlockByPlayerPointAndTargetPoint_Public_Boolean_Vector2i_Vector2i_BlockType_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674923);
		NativeMethodInfoPtr_CanPlayerSetBlockByPlayerPointAndTargetPointEntrancePortalHelper_Private_Boolean_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674924);
		NativeMethodInfoPtr_GetOwnerOfTheMapPoint_Public_String_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674925);
		NativeMethodInfoPtr_GetOwnerOfTheMapPointPlayerID_Public_String_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674926);
		NativeMethodInfoPtr_GetMapPointAccessToLock_Public_List_1_String_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674927);
		NativeMethodInfoPtr_PutOrCrossbreedSeedTo_Public_SeedData_Vector2i_BlockType_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674928);
		NativeMethodInfoPtr_GetSeedDataAt_Public_SeedData_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674929);
		NativeMethodInfoPtr_GetSeedDataAt_Public_SeedData_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674930);
		NativeMethodInfoPtr_GetSeedMapPosition_Public_Vector2i_SeedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674931);
		NativeMethodInfoPtr_AddPlantedSeed_Private_SeedData_Vector2i_SeedData_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674932);
		NativeMethodInfoPtr_FertilizeTree_Private_SeedData_Vector2i_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674933);
		NativeMethodInfoPtr_ForceSetPlantedSeed_Public_Void_Vector2i_SeedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674934);
		NativeMethodInfoPtr_RemovePlantedSeed_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674935);
		NativeMethodInfoPtr_GetBlocksByteArray_Public_Il2CppStructArray_1_Byte_LayerType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674936);
		NativeMethodInfoPtr_GetBlocksHitsLeftByteArray_Public_List_1_Int32_LayerType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674937);
		NativeMethodInfoPtr_GetBlocksHitBuffersLeftByteArray_Public_List_1_Int32_LayerType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674938);
		NativeMethodInfoPtr_GenerateWorldSizeSettingsFromBSON_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674939);
		NativeMethodInfoPtr_GenerateLayersFromBSON_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674940);
		NativeMethodInfoPtr_GenerateLayerFromByteArray_Private_Void_LayerType_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674941);
		NativeMethodInfoPtr_GenerateLayerHitsFromBSON_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674942);
		NativeMethodInfoPtr_GenerateLayerHitsFromByteIntList_Private_Void_LayerType_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674943);
		NativeMethodInfoPtr_GenerateLayerHitBuffersFromBSON_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674944);
		NativeMethodInfoPtr_GenerateLayerHitBuffersFromByteIntList_Private_Void_LayerType_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674945);
		NativeMethodInfoPtr_GetItemsOfTypeInArea_Public_Il2CppArrayBase_1_T_Int32_Int32_Int32_Int32_byref_Il2CppStructArray_1_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674946);
		NativeMethodInfoPtr_GenerateCollectablesBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674947);
		NativeMethodInfoPtr_GenerateWorldRandomEventsBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674948);
		NativeMethodInfoPtr_GeneratePlantedSeedsBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674949);
		NativeMethodInfoPtr_GenerateWorldItemsDataBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674950);
		NativeMethodInfoPtr_GenerateWiringItemsDataBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674951);
		NativeMethodInfoPtr_GenerateWorldLayoutTypeBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674952);
		NativeMethodInfoPtr_GenerateWorldBackgroundTypeBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674953);
		NativeMethodInfoPtr_GenerateWorldWeatherTypeBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674954);
		NativeMethodInfoPtr_GenerateWorldLightingTypeBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674955);
		NativeMethodInfoPtr_GenerateWorldMusicIndexBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674956);
		NativeMethodInfoPtr_GenerateWorldGravityModeBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674957);
		NativeMethodInfoPtr_GenerateWorldStartPointBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674958);
		NativeMethodInfoPtr_GenerateWorldSizeSettingsTypeBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674959);
		NativeMethodInfoPtr_GenerateWorldRatingsBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674960);
		NativeMethodInfoPtr_GenerateWorldRaceScoresBson_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674961);
		NativeMethodInfoPtr_GetEverythingAsBSON_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674962);
		NativeMethodInfoPtr_ReInitFromBSON_Public_IEnumerator_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674963);
		NativeMethodInfoPtr_SetAIEnemyActionState_Public_Void_AIEnemyActionState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674964);
		NativeMethodInfoPtr_GetAIEnemyActionState_Public_AIEnemyActionState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674965);
		NativeMethodInfoPtr_SetAIPetActionState_Public_Void_AIPetActionState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674966);
		NativeMethodInfoPtr_GetAIPetActionState_Public_AIPetActionState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674967);
		NativeMethodInfoPtr_ShouldBLockBackgroundUseAlternativeSprite_Public_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674968);
		NativeMethodInfoPtr_ShouldBLockUseAlternativeSprite_Public_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674969);
		NativeMethodInfoPtr_ShouldBLockWaterUseAlternativeSprite_Public_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674970);
		NativeMethodInfoPtr_GetWaterFallAnimation_Public_WaterFallAnimationType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674971);
		NativeMethodInfoPtr_GetWaterFallAnimation_Public_WaterFallAnimationType_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674972);
		NativeMethodInfoPtr_CheckShouldSetTrapActivatedTicks_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674973);
		NativeMethodInfoPtr_IsReservedBlockFree_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674974);
		NativeMethodInfoPtr_WorldItemUpdate_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674975);
		NativeMethodInfoPtr_PetDataUpdate_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674976);
		NativeMethodInfoPtr_ProcessWorldItemBaseItem_Private_Void_byref_WorldItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674977);
		NativeMethodInfoPtr_UpdatePortalWOTWData_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674978);
		NativeMethodInfoPtr_ShowRadioSignMessages_Public_Void_ChatMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674979);
		NativeMethodInfoPtr_GetWorldRatingsAverage_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674980);
		NativeMethodInfoPtr_GetWorldRatingsCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674981);
		NativeMethodInfoPtr_GenerateRatingListFromBson_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674982);
		NativeMethodInfoPtr_GenerateWorldRaceScoresFromBson_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674983);
		NativeMethodInfoPtr_SetWorldRandomEventRunning_Public_Void_WorldRandomEventType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674984);
		NativeMethodInfoPtr_GetRunningWorldRandomEventType_Public_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674985);
		NativeMethodInfoPtr_ShouldPlayMusicByRandomEventStatus_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674986);
		NativeMethodInfoPtr_GetPlayerMaxDeathsCount_Public_Int32_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674987);
		NativeMethodInfoPtr_SetPlayerMaxDeathsCount_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674988);
		NativeMethodInfoPtr_IsDeathCounterActive_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674989);
		NativeMethodInfoPtr_GetRaceScores_Public_List_1_ScorePair_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674990);
		NativeMethodInfoPtr_DoesBreakingDestroyPuzzle_Public_Boolean_Vector2i_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674991);
		NativeMethodInfoPtr_DoesBreakingDestroyPuzzle_Public_Boolean_Int32_Int32_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674992);
		NativeMethodInfoPtr_SetDeflectorMapPointsHelper_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674993);
		NativeMethodInfoPtr_GetGravityMode_Public_GravityMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674994);
		NativeMethodInfoPtr_SetGravityMode_Public_Void_GravityMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674995);
		NativeMethodInfoPtr_IsDamageBeamActiveInMapPoint_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674996);
		NativeMethodInfoPtr_GetActiveDamageBeamBlockType_Public_BlockType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674997);
		NativeMethodInfoPtr_GetDamageBeamHorizontalMapPointsByItemID_Public_List_1_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674998);
		NativeMethodInfoPtr_GetDamageBeamVerticalMapPointsByItemID_Public_List_1_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100674999);
		NativeMethodInfoPtr_ActivateDamageBeamHorizontalInMapPoint_Public_Void_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675000);
		NativeMethodInfoPtr_ActivateDamageBeamVerticalInMapPoint_Public_Void_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675001);
		NativeMethodInfoPtr_DeactivateDamageBeamHorizontalInMapPoint_Public_Void_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675002);
		NativeMethodInfoPtr_DeactivateDamageBeamVerticalInMapPoint_Public_Void_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675003);
		NativeMethodInfoPtr_AddDamageBeamHorizontalInMapPoint_Public_Void_Vector2i_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675004);
		NativeMethodInfoPtr_AddDamageBeamVerticalInMapPoint_Public_Void_Vector2i_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675005);
		NativeMethodInfoPtr_RemoveDamageBeamHorizontalInMapPoint_Public_Boolean_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675006);
		NativeMethodInfoPtr_RemoveDamageBeamVerticalInMapPoint_Public_Boolean_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675007);
		NativeMethodInfoPtr_RemoveHorizontalDamageBeamByItemID_Public_List_1_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675008);
		NativeMethodInfoPtr_RemoveVerticalDamageBeamByItemID_Public_List_1_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675009);
		NativeMethodInfoPtr_CheckDamageBeamByStartPoint_Public_List_1_Vector2i_Vector2i_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675010);
		NativeMethodInfoPtr_GenerateBasicWorld_Private_Void_BasicWorldBiome_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675011);
		NativeMethodInfoPtr_GetRandomTopRowXPosition_Private_Int32_Random_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675012);
		NativeMethodInfoPtr_CreateLargeTree_Private_Void_Vector2i_Int32_BlockType_BlockType_Random_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675013);
		NativeMethodInfoPtr_CreateSmallTree_Private_Void_Vector2i_Int32_BlockType_BlockType_Random_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675014);
		NativeMethodInfoPtr_TreeTrunkHelper_Private_Void_Vector2i_Int32_BlockType_Random_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675015);
		NativeMethodInfoPtr_GenerateHomeWorld_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675016);
		NativeMethodInfoPtr_IsPlayerBelowMapPointValidForFishingStart_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675017);
		NativeMethodInfoPtr_AreMapPointsValidForFishing_Public_Boolean_Vector2i_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675018);
		NativeMethodInfoPtr_AreMapPointsValidForFishing_Public_Boolean_Vector2i_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675019);
		NativeMethodInfoPtr_WiringItemBaseUpdate_Public_Void_Vector2i_WiringItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675020);
		NativeMethodInfoPtr_WiringItemClientUpdate_Public_Void_WorldItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675021);
		NativeMethodInfoPtr_EvaluateWiringWire_Public_Void_Vector2i_Vector2i_SignalState_HashSet_1_Vector2i_Dictionary_2_Vector2i_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675022);
		NativeMethodInfoPtr_EvaluateWiringItemEffect_Public_Void_Vector2i_Vector2i_SignalState_EvaluationType_HashSet_1_Vector2i_Dictionary_2_Vector2i_SignalState_byref_List_1_Vector2i_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675023);
		NativeMethodInfoPtr_EvaluateWiringItemEffectForConstantWiringWireableItems_Public_Void_Vector2i_Vector2i_SignalState_EvaluationType_HashSet_1_Vector2i_Dictionary_2_Vector2i_SignalState_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675024);
		NativeMethodInfoPtr_GetWiringOutputState_Public_SignalState_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675025);
		NativeMethodInfoPtr_IsWiringItemBaseConnectedToAnyTrigger_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675026);
		NativeMethodInfoPtr_GetWiringLogicGateOutputState_Private_SignalState_Vector2i_HashSet_1_Vector2i_byref_Dictionary_2_Vector2i_SignalState_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675027);
		NativeMethodInfoPtr_SetWiringWireableItemState_Private_Void_WorldItemBase_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675028);
		NativeMethodInfoPtr_ConnectWiringItemsLocally_Public_Void_Vector2i_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675029);
		NativeMethodInfoPtr_DisconnectWiringItemsLocally_Public_Void_Vector2i_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675030);
		NativeMethodInfoPtr_ConnectWiringItems_Private_Vector2i_Vector2i_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675031);
		NativeMethodInfoPtr_DisconnectWiringItems_Private_Vector2i_Vector2i_Vector2i_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675032);
		NativeMethodInfoPtr_GetWiringRootItemMapPointsForWiringItemBase_Public_Void_Vector2i_HashSet_1_Vector2i_byref_List_1_Vector2i_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675033);
		NativeMethodInfoPtr_HasAnyWiringTriggerAsAnyRootItem_Public_Boolean_Vector2i_HashSet_1_Vector2i_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675034);
		NativeMethodInfoPtr_ValidateWiringData_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675035);
		NativeMethodInfoPtr_ForceRemoveWiringData_Private_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675036);
		NativeMethodInfoPtr_RemoveWiringDataIfRequired_Private_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675037);
		NativeMethodInfoPtr_ClearWiringItemData_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675038);
		NativeMethodInfoPtr_SetProximitySensorsHelper_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675039);
		NativeMethodInfoPtr_AddProximitySensorToHelper_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675040);
		NativeMethodInfoPtr_RemoveProximitySensorFromHelper_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675041);
		NativeMethodInfoPtr_IsProximitySensorNearEnough_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675042);
		NativeMethodInfoPtr_IsProximitySensorNearEnough_Public_Boolean_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675043);
		NativeMethodInfoPtr_GetProximitySensorIDs_Public_List_1_Int32_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675044);
		NativeMethodInfoPtr_EnableWiringTimerUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675045);
		NativeMethodInfoPtr_DisableWiringTimerUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675046);
		NativeMethodInfoPtr_SetClanID_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675047);
		NativeMethodInfoPtr_GetClanID_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675048);
		NativeMethodInfoPtr_DoesWorldHaveClanTotems_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675049);
		NativeMethodInfoPtr_DoesWorldHaveClanQuestBots_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675050);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<World>.NativeClassPtr, 100675051);
	}

	[CallerCount(0)]
	public unsafe List<ILockSmall> GetLockSmallDataHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLockSmallDataHelper_Public_List_1_ILockSmall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<ILockSmall>>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe IRule GetRuleDataHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRuleDataHelper_Public_IRule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IRule>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe IRuleWeapon GetRuleWeaponDataHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRuleWeaponDataHelper_Public_IRuleWeapon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IRuleWeapon>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe IRulePotion GetRulePotionDataHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRulePotionDataHelper_Public_IRulePotion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IRulePotion>(intPtr) : null;
	}

	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 157908, RefRangeEnd = 157921, XrefRangeStart = 157908, XrefRangeEnd = 157908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IRuleMount GetRuleMountDataHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRuleMountDataHelper_Public_IRuleMount_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IRuleMount>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 157924, RefRangeEnd = 157925, XrefRangeStart = 157921, XrefRangeEnd = 157924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsFlyingMountAllowed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsFlyingMountAllowed_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 157929, RefRangeEnd = 157931, XrefRangeStart = 157925, XrefRangeEnd = 157929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetNewInventoryId()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNewInventoryId_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 157935, RefRangeEnd = 157936, XrefRangeStart = 157931, XrefRangeEnd = 157935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetNewWorldItemId()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNewWorldItemId_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 158321, RefRangeEnd = 158323, XrefRangeStart = 157936, XrefRangeEnd = 158321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitWorld(string worldId, WorldLayoutType worldLayoutType, string name, BasicWorldBiome biome = BasicWorldBiome.Forest)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(worldId);
		*(WorldLayoutType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &worldLayoutType;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(name);
		*(BasicWorldBiome**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &biome;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitWorld_Public_Void_String_WorldLayoutType_String_BasicWorldBiome_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 158361, RefRangeEnd = 158364, XrefRangeStart = 158323, XrefRangeEnd = 158361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoPerformanceTestCollectables(int amount, int gemAmount, int seedAmount)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&amount);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &gemAmount;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &seedAmount;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoPerformanceTestCollectables_Private_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 158364, RefRangeEnd = 158375, XrefRangeStart = 158364, XrefRangeEnd = 158364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetDefaultWorldSize()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDefaultWorldSize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetDefaultBedrockRows()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDefaultBedrockRows_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 158382, RefRangeEnd = 158394, XrefRangeStart = 158375, XrefRangeEnd = 158382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetDefaultBackgroundPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDefaultBackgroundPosition_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 158401, RefRangeEnd = 158413, XrefRangeStart = 158394, XrefRangeEnd = 158401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetWorldBounds()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetWorldBounds_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 158413, RefRangeEnd = 158422, XrefRangeStart = 158413, XrefRangeEnd = 158413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2i GetWorldOriginalStartPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWorldOriginalStartPosition_Public_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 158422, XrefRangeEnd = 158426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesWorldContainsOtherMusicPlayers(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesWorldContainsOtherMusicPlayers_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 158429, RefRangeEnd = 158433, XrefRangeStart = 158426, XrefRangeEnd = 158429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetRuleHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetRuleHelper_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 6014, RefRangeEnd = 6021, XrefRangeStart = 6014, XrefRangeEnd = 6021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetRuleHelper(IRule rule)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rule);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetRuleHelper_Public_Void_IRule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 158440, RefRangeEnd = 158445, XrefRangeStart = 158433, XrefRangeEnd = 158440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetRuleWeaponHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetRuleWeaponHelper_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 158445, XrefRangeEnd = 158448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetRuleWeaponHelper(IRuleWeapon rule)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rule);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetRuleWeaponHelper_Public_Void_IRuleWeapon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 158451, RefRangeEnd = 158455, XrefRangeStart = 158448, XrefRangeEnd = 158451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetRulePotionHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetRulePotionHelper_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 158455, RefRangeEnd = 158457, XrefRangeStart = 158455, XrefRangeEnd = 158455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetRulePotionHelper(IRulePotion rule)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rule);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetRulePotionHelper_Public_Void_IRulePotion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 158460, RefRangeEnd = 158464, XrefRangeStart = 158457, XrefRangeEnd = 158460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetRuleMountHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetRuleMountHelper_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 158464, RefRangeEnd = 158466, XrefRangeStart = 158464, XrefRangeEnd = 158464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetRuleMountHelper(IRuleMount rule)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rule);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetRuleMountHelper_Public_Void_IRuleMount_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 158466, XrefRangeEnd = 158541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetRulesStringForSign()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRulesStringForSign_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 158541, XrefRangeEnd = 158585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetRuleWeaponsStringForSign()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRuleWeaponsStringForSign_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 158585, XrefRangeEnd = 158616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetRulePotionsStringForSign()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRulePotionsStringForSign_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 158616, XrefRangeEnd = 158666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetRuleMountsStringForSign()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRuleMountsStringForSign_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 158671, RefRangeEnd = 158676, XrefRangeStart = 158666, XrefRangeEnd = 158671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetLockWorldHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetLockWorldHelper_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 158676, RefRangeEnd = 158680, XrefRangeStart = 158676, XrefRangeEnd = 158676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ILockWorld GetLockWorldHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLockWorldHelper_Public_ILockWorld_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ILockWorld>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 158681, RefRangeEnd = 158682, XrefRangeStart = 158680, XrefRangeEnd = 158681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesWorldHaveSmallLocks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesWorldHaveSmallLocks_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 158682, XrefRangeEnd = 158688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesWorldLockHaveRights()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesWorldLockHaveRights_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 158712, RefRangeEnd = 158717, XrefRangeStart = 158688, XrefRangeEnd = 158712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetLockSmallHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetLockSmallHelper_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 158717, XrefRangeEnd = 158729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ILockSmall GetLockSmallHelper(int itemId)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&itemId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLockSmallHelper_Public_ILockSmall_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ILockSmall>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 158746, RefRangeEnd = 158750, XrefRangeStart = 158729, XrefRangeEnd = 158746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsMapPointFreeFromLockSmallMapPoints(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsMapPointFreeFromLockSmallMapPoints_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 158764, RefRangeEnd = 158768, XrefRangeStart = 158750, XrefRangeEnd = 158764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsMapPointSuitableForIgnoreEmptyAreaLock(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsMapPointSuitableForIgnoreEmptyAreaLock_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 158786, RefRangeEnd = 158805, XrefRangeStart = 158768, XrefRangeEnd = 158786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ILockSmall GetLockSmallWhichLockAreaContainsMapPoint(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLockSmallWhichLockAreaContainsMapPoint_Public_ILockSmall_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ILockSmall>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 158830, RefRangeEnd = 158831, XrefRangeStart = 158805, XrefRangeEnd = 158830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<Vector2i> SetNearestLockMapPointHelpers(Vector2i currentMapPoint, bool ignoreEmptyArea)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&currentMapPoint);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &ignoreEmptyArea;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetNearestLockMapPointHelpers_Private_List_1_Vector2i_Vector2i_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 158875, RefRangeEnd = 158877, XrefRangeStart = 158831, XrefRangeEnd = 158875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<Vector2i> GetNewLockMapPoints(BlockType blockType, Vector2i currentMapPoint, bool ignoreEmptyArea)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &currentMapPoint;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &ignoreEmptyArea;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNewLockMapPoints_Public_List_1_Vector2i_BlockType_Vector2i_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 158877, XrefRangeEnd = 158903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanPlayerChangeBackgroundLockCheck(Vector2i playerMapPoint, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&playerMapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanPlayerChangeBackgroundLockCheck_Public_Boolean_Vector2i_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 158945, RefRangeEnd = 158947, XrefRangeStart = 158903, XrefRangeEnd = 158945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesPlayerHaveRightToGoPortal(PlayerData playerData, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesPlayerHaveRightToGoPortal_Public_Boolean_PlayerData_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 158963, RefRangeEnd = 158967, XrefRangeStart = 158947, XrefRangeEnd = 158963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckCanPlayerUsePortal(PlayerData playerData, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckCanPlayerUsePortal_Public_Boolean_PlayerData_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 158967, XrefRangeEnd = 158999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool ValidatePortalEntry(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ValidatePortalEntry_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 159059, RefRangeEnd = 159063, XrefRangeStart = 158999, XrefRangeEnd = 159059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsLockDecayedWhenPlayerHitsIt(WorldItemBase worldItemBase, string playerId)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)worldItemBase);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(playerId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsLockDecayedWhenPlayerHitsIt_Public_Boolean_WorldItemBase_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 159063, XrefRangeEnd = 159064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsBattleOn(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBattleOn_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 159091, RefRangeEnd = 159099, XrefRangeStart = 159064, XrefRangeEnd = 159091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsBattleOn(Vector2i mapPoint, ref bool useBattleHitMode)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(void**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref useBattleHitMode);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBattleOn_Public_Boolean_Vector2i_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(14)]
	[CachedScanResults(RefRangeStart = 159113, RefRangeEnd = 159127, XrefRangeStart = 159099, XrefRangeEnd = 159113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BattleState GetBattleState(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBattleState_Public_BattleState_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(BattleState*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 159139, RefRangeEnd = 159143, XrefRangeStart = 159127, XrefRangeEnd = 159139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BattleState GetBattleState(Vector2i mapPoint, out BlockType lockBlockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(void**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref lockBlockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBattleState_Public_BattleState_Vector2i_byref_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(BattleState*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 159242, RefRangeEnd = 159243, XrefRangeStart = 159143, XrefRangeEnd = 159242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ToggleAllPlayerBattleLockBattles(string playerId)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(playerId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ToggleAllPlayerBattleLockBattles_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 159261, RefRangeEnd = 159262, XrefRangeStart = 159243, XrefRangeEnd = 159261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<Vector2i> GetGravityModifierMapPoints()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGravityModifierMapPoints_Public_List_1_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 159263, RefRangeEnd = 159265, XrefRangeStart = 159262, XrefRangeEnd = 159263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanPlayerEditGuestBookEntry(PlayerData playerData, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanPlayerEditGuestBookEntry_Public_Boolean_PlayerData_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 159265, XrefRangeEnd = 159266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanPlayerAddGuestBookEntry(PlayerData playerData, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanPlayerAddGuestBookEntry_Public_Boolean_PlayerData_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 159263, RefRangeEnd = 159265, XrefRangeStart = 159263, XrefRangeEnd = 159265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanPlayerTakeDonationBoxItems(PlayerData playerData, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanPlayerTakeDonationBoxItems_Public_Boolean_PlayerData_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanPlayerAddDonationBoxItems(PlayerData playerData, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanPlayerAddDonationBoxItems_Public_Boolean_PlayerData_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 159276, RefRangeEnd = 159279, XrefRangeStart = 159266, XrefRangeEnd = 159276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WorldItemBase GetPortalByEntryPointID(string entryPointID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(entryPointID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPortalByEntryPointID_Public_WorldItemBase_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<WorldItemBase>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 159279, XrefRangeEnd = 159292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitWorldAfterLoad()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitWorldAfterLoad_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 159370, RefRangeEnd = 159381, XrefRangeStart = 159292, XrefRangeEnd = 159370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitWorldHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitWorldHelper_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 159381, XrefRangeEnd = 159389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ReInitWorldHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReInitWorldHelper_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 159406, RefRangeEnd = 159408, XrefRangeStart = 159389, XrefRangeEnd = 159406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ModifyLayerBlockBackgroundArraySize(ref Il2CppReferenceArray<Il2CppStructArray<LayerBlockBackground>> array)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)array);
		*ptr = (nint)(&intPtr);
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ModifyLayerBlockBackgroundArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppStructArray_1_LayerBlockBackground_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		System.IntPtr intPtr4 = intPtr;
		array = ((intPtr4 == (System.IntPtr)0) ? null : new Il2CppReferenceArray<Il2CppStructArray<LayerBlockBackground>>(intPtr4));
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 159425, RefRangeEnd = 159429, XrefRangeStart = 159408, XrefRangeEnd = 159425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ModifyLayerBlockArraySize(ref Il2CppReferenceArray<Il2CppStructArray<LayerBlock>> array)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)array);
		*ptr = (nint)(&intPtr);
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ModifyLayerBlockArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppStructArray_1_LayerBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		System.IntPtr intPtr4 = intPtr;
		array = ((intPtr4 == (System.IntPtr)0) ? null : new Il2CppReferenceArray<Il2CppStructArray<LayerBlock>>(intPtr4));
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 159446, RefRangeEnd = 159448, XrefRangeStart = 159429, XrefRangeEnd = 159446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ModifyLayerBlockArraySize(ref Il2CppReferenceArray<Il2CppStructArray<LayerWiring>> array)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)array);
		*ptr = (nint)(&intPtr);
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ModifyLayerBlockArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppStructArray_1_LayerWiring_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		System.IntPtr intPtr4 = intPtr;
		array = ((intPtr4 == (System.IntPtr)0) ? null : new Il2CppReferenceArray<Il2CppStructArray<LayerWiring>>(intPtr4));
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 159470, RefRangeEnd = 159472, XrefRangeStart = 159448, XrefRangeEnd = 159470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ModifyWorldItemBaseArraySize(ref Il2CppReferenceArray<Il2CppReferenceArray<WorldItemBase>> array)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)array);
		*ptr = (nint)(&intPtr);
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ModifyWorldItemBaseArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppReferenceArray_1_WorldItemBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		System.IntPtr intPtr4 = intPtr;
		array = ((intPtr4 == (System.IntPtr)0) ? null : new Il2CppReferenceArray<Il2CppReferenceArray<WorldItemBase>>(intPtr4));
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 159494, RefRangeEnd = 159496, XrefRangeStart = 159472, XrefRangeEnd = 159494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ModifyWiringItemBaseArraySize(ref Il2CppReferenceArray<Il2CppReferenceArray<WiringItemBase>> array)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)array);
		*ptr = (nint)(&intPtr);
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ModifyWiringItemBaseArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppReferenceArray_1_WiringItemBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		System.IntPtr intPtr4 = intPtr;
		array = ((intPtr4 == (System.IntPtr)0) ? null : new Il2CppReferenceArray<Il2CppReferenceArray<WiringItemBase>>(intPtr4));
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 159518, RefRangeEnd = 159520, XrefRangeStart = 159496, XrefRangeEnd = 159518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ModifySeedDataArraySize(ref Il2CppReferenceArray<Il2CppReferenceArray<SeedData>> array)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)array);
		*ptr = (nint)(&intPtr);
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ModifySeedDataArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppReferenceArray_1_SeedData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		System.IntPtr intPtr4 = intPtr;
		array = ((intPtr4 == (System.IntPtr)0) ? null : new Il2CppReferenceArray<Il2CppReferenceArray<SeedData>>(intPtr4));
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 159538, RefRangeEnd = 159540, XrefRangeStart = 159520, XrefRangeEnd = 159538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ModifyProximitySensorsDataArraySize(ref Il2CppReferenceArray<Il2CppReferenceArray<ProximitySensorHelper>> array)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)array);
		*ptr = (nint)(&intPtr);
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ModifyProximitySensorsDataArraySize_Private_Void_byref_Il2CppReferenceArray_1_Il2CppReferenceArray_1_ProximitySensorHelper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		System.IntPtr intPtr4 = intPtr;
		array = ((intPtr4 == (System.IntPtr)0) ? null : new Il2CppReferenceArray<Il2CppReferenceArray<ProximitySensorHelper>>(intPtr4));
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 3, RefRangeEnd = 12, XrefRangeStart = 3, XrefRangeEnd = 12, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe LayerBackgroundType GetBackgroundType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBackgroundType_Public_LayerBackgroundType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(LayerBackgroundType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 12, RefRangeEnd = 13, XrefRangeStart = 12, XrefRangeEnd = 13, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WeatherType GetWeatherType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWeatherType_Public_WeatherType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(WeatherType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 13, RefRangeEnd = 14, XrefRangeStart = 13, XrefRangeEnd = 14, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe LightingType GetLightingType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLightingType_Public_LightingType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(LightingType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 159540, RefRangeEnd = 159548, XrefRangeStart = 159540, XrefRangeEnd = 159540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BlockType GetBlockBackgroundType(Vector2i position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockBackgroundType_Public_BlockType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(15)]
	[CachedScanResults(RefRangeStart = 159548, RefRangeEnd = 159563, XrefRangeStart = 159548, XrefRangeEnd = 159548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BlockType GetBlockBackgroundType(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockBackgroundType_Public_BlockType_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 159563, RefRangeEnd = 159564, XrefRangeStart = 159563, XrefRangeEnd = 159563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetBlockBackgroundHitsLeft(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockBackgroundHitsLeft_Public_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 159564, RefRangeEnd = 159565, XrefRangeStart = 159564, XrefRangeEnd = 159564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetBlockBackgroundHitBuffersLeft(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockBackgroundHitBuffersLeft_Public_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 159571, RefRangeEnd = 159578, XrefRangeStart = 159565, XrefRangeEnd = 159571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2i GetFirstMapPointOfBlockType(BlockType blockType, LayerType layerType = LayerType.Block)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(LayerType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &layerType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFirstMapPointOfBlockType_Public_Vector2i_BlockType_LayerType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 159578, XrefRangeEnd = 159580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BlockType GetBlockTypeForWiring(Vector2i position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockTypeForWiring_Public_BlockType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 159580, RefRangeEnd = 159586, XrefRangeStart = 159580, XrefRangeEnd = 159580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BlockType GetBlockTypeForWiring(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockTypeForWiring_Public_BlockType_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(388)]
	[CachedScanResults(RefRangeStart = 159586, RefRangeEnd = 159974, XrefRangeStart = 159586, XrefRangeEnd = 159586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BlockType GetBlockType(Vector2i position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockType_Public_BlockType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(120)]
	[CachedScanResults(RefRangeStart = 159974, RefRangeEnd = 160094, XrefRangeStart = 159974, XrefRangeEnd = 159974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BlockType GetBlockType(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockType_Public_BlockType_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 160094, RefRangeEnd = 160096, XrefRangeStart = 160094, XrefRangeEnd = 160094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetBlockHitsLeft(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockHitsLeft_Public_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 160096, RefRangeEnd = 160098, XrefRangeStart = 160096, XrefRangeEnd = 160096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetBlockHitBuffersLeft(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockHitBuffersLeft_Public_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(30)]
	[CachedScanResults(RefRangeStart = 160098, RefRangeEnd = 160128, XrefRangeStart = 160098, XrefRangeEnd = 160098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BlockType GetBlockWaterType(Vector2i position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockWaterType_Public_BlockType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(84)]
	[CachedScanResults(RefRangeStart = 160128, RefRangeEnd = 160212, XrefRangeStart = 160128, XrefRangeEnd = 160128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BlockType GetBlockWaterType(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockWaterType_Public_BlockType_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 160212, RefRangeEnd = 160213, XrefRangeStart = 160212, XrefRangeEnd = 160212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetBlockWaterHitsLeft(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockWaterHitsLeft_Public_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 160213, RefRangeEnd = 160214, XrefRangeStart = 160213, XrefRangeEnd = 160213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetBlockWaterHitBuffersLeft(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockWaterHitBuffersLeft_Public_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(42)]
	[CachedScanResults(RefRangeStart = 160214, RefRangeEnd = 160256, XrefRangeStart = 160214, XrefRangeEnd = 160214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BlockType GetBlockWiringType(Vector2i position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockWiringType_Public_BlockType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(23)]
	[CachedScanResults(RefRangeStart = 160256, RefRangeEnd = 160279, XrefRangeStart = 160256, XrefRangeEnd = 160256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BlockType GetBlockWiringType(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockWiringType_Public_BlockType_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 160279, RefRangeEnd = 160280, XrefRangeStart = 160279, XrefRangeEnd = 160279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetBlockWiringHitsLeft(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockWiringHitsLeft_Public_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 160280, RefRangeEnd = 160281, XrefRangeStart = 160280, XrefRangeEnd = 160280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetBlockWiringHitBuffersLeft(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockWiringHitBuffersLeft_Public_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 160281, RefRangeEnd = 160283, XrefRangeStart = 160281, XrefRangeEnd = 160281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2i GetPlayerStartPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerStartPosition_Public_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe Vector2i GetPlayerSpawnPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerSpawnPosition_Public_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 160283, RefRangeEnd = 160284, XrefRangeStart = 160283, XrefRangeEnd = 160283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerSpawnPosition(Vector2i spawnPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&spawnPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerSpawnPosition_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 160289, RefRangeEnd = 160300, XrefRangeStart = 160284, XrefRangeEnd = 160289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ResetSpawnPositionToStartPoint()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetSpawnPositionToStartPoint_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(275)]
	[CachedScanResults(RefRangeStart = 160300, RefRangeEnd = 160575, XrefRangeStart = 160300, XrefRangeEnd = 160300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WorldItemBase GetWorldItemData(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWorldItemData_Public_WorldItemBase_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<WorldItemBase>(intPtr) : null;
	}

	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 160575, RefRangeEnd = 160596, XrefRangeStart = 160575, XrefRangeEnd = 160575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WorldItemBase GetWorldItemData(int x, int y)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWorldItemData_Public_WorldItemBase_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<WorldItemBase>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe WorldItemBase GetWorldItemData(int id)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&id);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWorldItemData_Public_WorldItemBase_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<WorldItemBase>(intPtr) : null;
	}

	[CallerCount(17)]
	[CachedScanResults(RefRangeStart = 160598, RefRangeEnd = 160615, XrefRangeStart = 160596, XrefRangeEnd = 160598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2i GetWorldItemDataMapPoint(int id)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&id);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWorldItemDataMapPoint_Public_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(61)]
	[CachedScanResults(RefRangeStart = 160615, RefRangeEnd = 160676, XrefRangeStart = 160615, XrefRangeEnd = 160615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WiringItemBase GetWiringItemData(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWiringItemData_Public_WiringItemBase_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<WiringItemBase>(intPtr) : null;
	}

	[CallerCount(14)]
	[CachedScanResults(RefRangeStart = 160676, RefRangeEnd = 160690, XrefRangeStart = 160676, XrefRangeEnd = 160676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WiringItemBase GetWiringItemData(int x, int y)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWiringItemData_Public_WiringItemBase_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<WiringItemBase>(intPtr) : null;
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 160694, RefRangeEnd = 160701, XrefRangeStart = 160690, XrefRangeEnd = 160694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2i GetWiringItemDataMapPoint(WiringItemBase wiringItemBase)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)wiringItemBase);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWiringItemDataMapPoint_Public_Vector2i_WiringItemBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 160705, RefRangeEnd = 160710, XrefRangeStart = 160701, XrefRangeEnd = 160705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool ContainsBlock(BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ContainsBlock_Public_Boolean_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 160717, RefRangeEnd = 160728, XrefRangeStart = 160710, XrefRangeEnd = 160717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetBlockCountInWorld(BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockCountInWorld_Public_Int32_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 160728, XrefRangeEnd = 160735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetBlockBackgroundCountInWorld(BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockBackgroundCountInWorld_Public_Int32_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 160742, RefRangeEnd = 160743, XrefRangeStart = 160735, XrefRangeEnd = 160742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetBlockWaterCountInWorld(BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockWaterCountInWorld_Public_Int32_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 160750, RefRangeEnd = 160751, XrefRangeStart = 160743, XrefRangeEnd = 160750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetBlockWiringCountInWorld(BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockWiringCountInWorld_Public_Int32_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 160751, XrefRangeEnd = 160757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetBlockCountInWorldFromAnyLayer(BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockCountInWorldFromAnyLayer_Public_Int32_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 160768, RefRangeEnd = 160769, XrefRangeStart = 160757, XrefRangeEnd = 160768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetAIPetsCountInWorld()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIPetsCountInWorld_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 160769, RefRangeEnd = 160773, XrefRangeStart = 160769, XrefRangeEnd = 160769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsWaitingForBlock(Vector2i position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsWaitingForBlock_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 160773, RefRangeEnd = 160775, XrefRangeStart = 160773, XrefRangeEnd = 160773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetIsWaitingForBlock(bool value, Vector2i position, int waitingBlockIndex, bool isWaitingBlockTree)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&value);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &position;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &waitingBlockIndex;
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &isWaitingBlockTree;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetIsWaitingForBlock_Public_Void_Boolean_Vector2i_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 160775, RefRangeEnd = 160777, XrefRangeStart = 160775, XrefRangeEnd = 160775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsWaitingForBackground(Vector2i position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsWaitingForBackground_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetIsWaitingForBackground(bool value, Vector2i position, int waitingBlockIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&value);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &position;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &waitingBlockIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetIsWaitingForBackground_Public_Void_Boolean_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 160777, RefRangeEnd = 160779, XrefRangeStart = 160777, XrefRangeEnd = 160777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsWaitingForWater(Vector2i position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsWaitingForWater_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetIsWaitingWater(bool value, Vector2i position, int waitingBlockIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&value);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &position;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &waitingBlockIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetIsWaitingWater_Public_Void_Boolean_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 160779, RefRangeEnd = 160781, XrefRangeStart = 160779, XrefRangeEnd = 160779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsWaitingForWiring(Vector2i position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsWaitingForWiring_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetIsWaitingWiring(bool value, Vector2i position, int waitingBlockIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&value);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &position;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &waitingBlockIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetIsWaitingWiring_Public_Void_Boolean_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 160781, RefRangeEnd = 160782, XrefRangeStart = 160781, XrefRangeEnd = 160781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ResetAllWaitingBlocks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetAllWaitingBlocks_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetBackgroundType(LayerBackgroundType backgroundType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&backgroundType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBackgroundType_Public_Void_LayerBackgroundType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetWeatherType(WeatherType weatherType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&weatherType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetWeatherType_Public_Void_WeatherType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetLightingType(LightingType lightingType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&lightingType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetLightingType_Public_Void_LightingType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 160782, XrefRangeEnd = 160783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool SetBlockBackground(BlockType blockBackgroundType, Vector2i position, string ownerId = "", string ownerName = "", bool checkValidityInServer = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&blockBackgroundType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &position;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(ownerId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(ownerName);
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &checkValidityInServer;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBlockBackground_Public_Boolean_BlockType_Vector2i_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(22)]
	[CachedScanResults(RefRangeStart = 160818, RefRangeEnd = 160840, XrefRangeStart = 160783, XrefRangeEnd = 160818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool SetBlockBackground(BlockType blockBackgroundType, int positionX, int positionY, string ownerId = "", bool checkValidityInServer = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&blockBackgroundType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionX;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(ownerId);
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &checkValidityInServer;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBlockBackground_Public_Boolean_BlockType_Int32_Int32_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 160841, RefRangeEnd = 160847, XrefRangeStart = 160840, XrefRangeEnd = 160841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool SetBlock(BlockType blockType, Vector2i position, string ownerId = "", string ownerName = "", bool checkValidityInServer = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&blockType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &position;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(ownerId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(ownerName);
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &checkValidityInServer;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBlock_Public_Boolean_BlockType_Vector2i_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(67)]
	[CachedScanResults(RefRangeStart = 161338, RefRangeEnd = 161405, XrefRangeStart = 160847, XrefRangeEnd = 161338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool SetBlock(BlockType blockType, int positionX, int positionY, string ownerId = "", string ownerName = "", bool checkValidityInServer = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionX;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(ownerId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(ownerName);
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &checkValidityInServer;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBlock_Public_Boolean_BlockType_Int32_Int32_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 161446, RefRangeEnd = 161450, XrefRangeStart = 161405, XrefRangeEnd = 161446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckShouldTrapBeOn(Vector2i mapPoint, bool doNotSendAnything = false, List<Vector2i> beamMapPoints = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &doNotSendAnything;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)beamMapPoints);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckShouldTrapBeOn_Public_Boolean_Vector2i_Boolean_List_1_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161450, XrefRangeEnd = 161489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckShouldTrapBeOnByWiring(Vector2i mapPoint, List<Vector2i> beamMapPoints = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)beamMapPoints);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckShouldTrapBeOnByWiring_Public_Boolean_Vector2i_List_1_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161489, XrefRangeEnd = 161490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool SetBlockWater(BlockType blockType, Vector2i position, string ownerId = "", string ownerName = "", bool checkValidityInServer = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&blockType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &position;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(ownerId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(ownerName);
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &checkValidityInServer;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBlockWater_Public_Boolean_BlockType_Vector2i_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 161510, RefRangeEnd = 161516, XrefRangeStart = 161490, XrefRangeEnd = 161510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool SetBlockWater(BlockType blockType, int positionX, int positionY, string ownerId = "", bool checkValidityInServer = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionX;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(ownerId);
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &checkValidityInServer;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBlockWater_Public_Boolean_BlockType_Int32_Int32_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161516, XrefRangeEnd = 161517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool SetBlockWiring(BlockType blockType, Vector2i position, string ownerId = "", string ownerName = "", bool checkValidityInServer = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&blockType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &position;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(ownerId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(ownerName);
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &checkValidityInServer;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBlockWiring_Public_Boolean_BlockType_Vector2i_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 161617, RefRangeEnd = 161620, XrefRangeStart = 161517, XrefRangeEnd = 161617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool SetBlockWiring(BlockType blockType, int positionX, int positionY, string ownerId = "", bool checkValidityInServer = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionX;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(ownerId);
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &checkValidityInServer;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBlockWiring_Public_Boolean_BlockType_Int32_Int32_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 161631, RefRangeEnd = 161633, XrefRangeStart = 161620, XrefRangeEnd = 161631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsCollectableAmountFull()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsCollectableAmountFull_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161633, XrefRangeEnd = 161634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetCollectablesCount()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCollectablesCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 161646, RefRangeEnd = 161648, XrefRangeStart = 161634, XrefRangeEnd = 161646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsCollectableAmountFullInMapPoint(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsCollectableAmountFullInMapPoint_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 161670, RefRangeEnd = 161672, XrefRangeStart = 161648, XrefRangeEnd = 161670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsValidItemDropPoint(Vector2i possibleDropPosition)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&possibleDropPosition);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsValidItemDropPoint_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 161672, RefRangeEnd = 161682, XrefRangeStart = 161672, XrefRangeEnd = 161672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsMapPointInWorld(Vector2i position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsMapPointInWorld_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 161682, RefRangeEnd = 161683, XrefRangeStart = 161682, XrefRangeEnd = 161682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsMapPointInWorld(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsMapPointInWorld_Public_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 161683, RefRangeEnd = 161684, XrefRangeStart = 161683, XrefRangeEnd = 161683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsBlockBackgroundMapPointInSuitableArea(Vector2i position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBlockBackgroundMapPointInSuitableArea_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool IsBlockBackgroundMapPointInSuitableArea(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBlockBackgroundMapPointInSuitableArea_Public_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 161684, RefRangeEnd = 161685, XrefRangeStart = 161684, XrefRangeEnd = 161684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsBlockWiringMapPointInSuitableArea(Vector2i position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBlockWiringMapPointInSuitableArea_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool IsBlockWiringMapPointInSuitableArea(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBlockWiringMapPointInSuitableArea_Public_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(32)]
	[CachedScanResults(RefRangeStart = 161688, RefRangeEnd = 161720, XrefRangeStart = 161685, XrefRangeEnd = 161688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsMapPointNearEnough(Vector2i mapPoint, Vector2i playerMapPoint, int range)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerMapPoint;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &range;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsMapPointNearEnough_Public_Boolean_Vector2i_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161720, XrefRangeEnd = 161737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsWorldScreenshotAllowed(Vector2i playerMapPoint, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&playerMapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsWorldScreenshotAllowed_Public_Boolean_Vector2i_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 161745, RefRangeEnd = 161747, XrefRangeStart = 161737, XrefRangeEnd = 161745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanHitBlockBackground(Vector2i mapPoint, string playerId, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(playerId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanHitBlockBackground_Public_Boolean_Vector2i_String_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161747, XrefRangeEnd = 161840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool HitBlockBackground(Vector2i mapPoint, BlockType topArmBlockType, string playerId, bool isTouchingBlock, PlayerData playerData, bool doNotDestroy = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&mapPoint);
		*(BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &topArmBlockType;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(playerId);
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &isTouchingBlock;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &doNotDestroy;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HitBlockBackground_Public_Boolean_Vector2i_BlockType_String_Boolean_PlayerData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 161854, RefRangeEnd = 161858, XrefRangeStart = 161840, XrefRangeEnd = 161854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanHitBLock(Vector2i mapPoint, string playerId, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(playerId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanHitBLock_Public_Boolean_Vector2i_String_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161858, XrefRangeEnd = 161917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool HitBlock(Vector2i mapPoint, BlockType topArmBlockType, string playerId, bool isTouchingBlock, PlayerData playerData, bool doNotDestroy = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&mapPoint);
		*(BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &topArmBlockType;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(playerId);
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &isTouchingBlock;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &doNotDestroy;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HitBlock_Public_Boolean_Vector2i_BlockType_String_Boolean_PlayerData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 161931, RefRangeEnd = 161933, XrefRangeStart = 161917, XrefRangeEnd = 161931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanHitBlockWater(Vector2i mapPoint, string playerId, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(playerId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanHitBlockWater_Public_Boolean_Vector2i_String_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 161933, XrefRangeEnd = 162026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool HitBlockWater(Vector2i mapPoint, BlockType topArmBlockType, string playerId, bool isTouchingBlock, PlayerData playerData, bool doNotDestroy = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&mapPoint);
		*(BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &topArmBlockType;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(playerId);
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &isTouchingBlock;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &doNotDestroy;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HitBlockWater_Public_Boolean_Vector2i_BlockType_String_Boolean_PlayerData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 162038, RefRangeEnd = 162040, XrefRangeStart = 162026, XrefRangeEnd = 162038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanHitBlockWiring(Vector2i mapPoint, string playerId, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(playerId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanHitBlockWiring_Public_Boolean_Vector2i_String_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162040, XrefRangeEnd = 162135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool HitBlockWiring(Vector2i mapPoint, BlockType topArmBlockType, string playerId, bool isTouchingBlock, PlayerData playerData, bool doNotDestroy = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&mapPoint);
		*(BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &topArmBlockType;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(playerId);
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &isTouchingBlock;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &doNotDestroy;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HitBlockWiring_Public_Boolean_Vector2i_BlockType_String_Boolean_PlayerData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162220, RefRangeEnd = 162221, XrefRangeStart = 162135, XrefRangeEnd = 162220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ReviveObjects()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReviveObjects_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162221, XrefRangeEnd = 162224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsBlockReviving(ReviveKey reviveKey)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&reviveKey);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBlockReviving_Public_Boolean_ReviveKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 162242, RefRangeEnd = 162244, XrefRangeStart = 162224, XrefRangeEnd = 162242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CollectableData AddCollectable(BlockType blockType, short amount, PlayerData.InventoryItemType inventoryItemType, Vector2i mapPoint, InventoryItemBase inventoryData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&blockType);
		*(short**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
		*(PlayerData.InventoryItemType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &inventoryItemType;
		*(Vector2i**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inventoryData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddCollectable_Public_CollectableData_BlockType_Int16_InventoryItemType_Vector2i_InventoryItemBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CollectableData>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162284, RefRangeEnd = 162285, XrefRangeStart = 162244, XrefRangeEnd = 162284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<CollectableData> AddCollectableGems(short gemAmount, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&gemAmount);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddCollectableGems_Public_Il2CppReferenceArray_1_CollectableData_Int16_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CollectableData>>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 162297, RefRangeEnd = 162300, XrefRangeStart = 162285, XrefRangeEnd = 162297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RemoveCollectableIfPossible(int id)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&id);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveCollectableIfPossible_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162313, RefRangeEnd = 162314, XrefRangeStart = 162300, XrefRangeEnd = 162313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool AreCollectablesBlockedByColliderBlocks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AreCollectablesBlockedByColliderBlocks_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162331, RefRangeEnd = 162332, XrefRangeStart = 162314, XrefRangeEnd = 162331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool AreGiftBoxesEmpty()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AreGiftBoxesEmpty_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 162349, RefRangeEnd = 162351, XrefRangeStart = 162332, XrefRangeEnd = 162349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesWorldContainUntradeableBlocks(string playerUserID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(playerUserID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesWorldContainUntradeableBlocks_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162352, RefRangeEnd = 162353, XrefRangeStart = 162351, XrefRangeEnd = 162352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesMapPointSupportTool(Vector2i mapPoint, PlayerTool chosenTool)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(PlayerTool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &chosenTool;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesMapPointSupportTool_Public_Boolean_Vector2i_PlayerTool_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 162363, RefRangeEnd = 162366, XrefRangeStart = 162353, XrefRangeEnd = 162363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesWiringMapPointSupportTool(Vector2i mapPoint, PlayerTool chosenTool)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(PlayerTool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &chosenTool;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesWiringMapPointSupportTool_Public_Boolean_Vector2i_PlayerTool_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162366, XrefRangeEnd = 162370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesPlayerHaveRightToSetPet(string playerId)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(playerId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesPlayerHaveRightToSetPet_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 162374, RefRangeEnd = 162376, XrefRangeStart = 162370, XrefRangeEnd = 162374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesPlayerHaveRightInteractPet(PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesPlayerHaveRightInteractPet_Public_Boolean_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 162387, RefRangeEnd = 162393, XrefRangeStart = 162376, XrefRangeEnd = 162387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesWorldHaveSpaceForBlocks(BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesWorldHaveSpaceForBlocks_Public_Boolean_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(26)]
	[CachedScanResults(RefRangeStart = 162453, RefRangeEnd = 162479, XrefRangeStart = 162393, XrefRangeEnd = 162453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesPlayerHaveRightToModifyMapPoint(Vector2i mapPoint, string playerId, bool isBlockLayerCheck, BlockType newBlockType, PlayerData playerData, bool checkLimit = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&mapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(playerId);
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &isBlockLayerCheck;
		*(BlockType**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &newBlockType;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &checkLimit;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesPlayerHaveRightToModifyMapPoint_Public_Boolean_Vector2i_String_Boolean_BlockType_PlayerData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(48)]
	[CachedScanResults(RefRangeStart = 162523, RefRangeEnd = 162571, XrefRangeStart = 162479, XrefRangeEnd = 162523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesPlayerHaveRightToModifyItemData(Vector2i mapPoint, PlayerData playerData, bool doNotCareShouldSkipDoesPlayerHaveRightToModifyItemData = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &doNotCareShouldSkipDoesPlayerHaveRightToModifyItemData;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesPlayerHaveRightToModifyItemData_Public_Boolean_Vector2i_PlayerData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 162574, RefRangeEnd = 162577, XrefRangeStart = 162571, XrefRangeEnd = 162574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesPlayerHaveRightToModifyItemDataByMinorRightsLockSmall(ILockSmall tempLockSmall, Vector2i mapPoint, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tempLockSmall);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesPlayerHaveRightToModifyItemDataByMinorRightsLockSmall_Public_Boolean_ILockSmall_Vector2i_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 162580, RefRangeEnd = 162582, XrefRangeStart = 162577, XrefRangeEnd = 162580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesPlayerHaveRightToModifyItemDataByMinorRightsLockWorld(Vector2i mapPoint, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesPlayerHaveRightToModifyItemDataByMinorRightsLockWorld_Public_Boolean_Vector2i_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162582, XrefRangeEnd = 162587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanNotModifyItemDataByMinorRightsHelper(BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanNotModifyItemDataByMinorRightsHelper_Private_Boolean_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162587, XrefRangeEnd = 162621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesPlayerHaveRightToAccessDoor(Vector2i mapPoint, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesPlayerHaveRightToAccessDoor_Public_Boolean_Vector2i_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162621, RefRangeEnd = 162622, XrefRangeStart = 162621, XrefRangeEnd = 162621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanSetBlockByClanRights(int playerClanID, BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&playerClanID);
		*(BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanSetBlockByClanRights_Public_Boolean_Int32_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 162657, RefRangeEnd = 162661, XrefRangeStart = 162622, XrefRangeEnd = 162657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanPlayerSetBlockByPlayerPointAndTargetPoint(Vector2i playerMapPoint, Vector2i targetMapPoint, BlockType blockType, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&playerMapPoint);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &targetMapPoint;
		*(BlockType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanPlayerSetBlockByPlayerPointAndTargetPoint_Public_Boolean_Vector2i_Vector2i_BlockType_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162676, RefRangeEnd = 162677, XrefRangeStart = 162661, XrefRangeEnd = 162676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanPlayerSetBlockByPlayerPointAndTargetPointEntrancePortalHelper(PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanPlayerSetBlockByPlayerPointAndTargetPointEntrancePortalHelper_Private_Boolean_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162696, RefRangeEnd = 162697, XrefRangeStart = 162677, XrefRangeEnd = 162696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetOwnerOfTheMapPoint(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOwnerOfTheMapPoint_Public_String_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 162706, RefRangeEnd = 162709, XrefRangeStart = 162697, XrefRangeEnd = 162706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetOwnerOfTheMapPointPlayerID(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOwnerOfTheMapPointPlayerID_Public_String_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162709, XrefRangeEnd = 162716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<string> GetMapPointAccessToLock(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMapPointAccessToLock_Public_List_1_String_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 162730, RefRangeEnd = 162732, XrefRangeStart = 162716, XrefRangeEnd = 162730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SeedData PutOrCrossbreedSeedTo(Vector2i mapPoint, BlockType treeBlockType, float blockExtraDropMultiplier, float treeGrowthTimeMultiplier)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&mapPoint);
		*(BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &treeBlockType;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockExtraDropMultiplier;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &treeGrowthTimeMultiplier;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PutOrCrossbreedSeedTo_Public_SeedData_Vector2i_BlockType_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SeedData>(intPtr) : null;
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 162732, RefRangeEnd = 162742, XrefRangeStart = 162732, XrefRangeEnd = 162732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SeedData GetSeedDataAt(Vector2i pos)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&pos);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSeedDataAt_Public_SeedData_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SeedData>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 162742, RefRangeEnd = 162744, XrefRangeStart = 162742, XrefRangeEnd = 162742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SeedData GetSeedDataAt(int x, int y)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSeedDataAt_Public_SeedData_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SeedData>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 162744, RefRangeEnd = 162748, XrefRangeStart = 162744, XrefRangeEnd = 162744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2i GetSeedMapPosition(SeedData seedData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)seedData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSeedMapPosition_Public_Vector2i_SeedData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162777, RefRangeEnd = 162778, XrefRangeStart = 162748, XrefRangeEnd = 162777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SeedData AddPlantedSeed(Vector2i pos, SeedData newSeedData, float blockExtraDropMultiplier, float treeGrowthTimeMultiplier)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&pos);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)newSeedData);
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockExtraDropMultiplier;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &treeGrowthTimeMultiplier;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddPlantedSeed_Private_SeedData_Vector2i_SeedData_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SeedData>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162817, RefRangeEnd = 162818, XrefRangeStart = 162778, XrefRangeEnd = 162817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SeedData FertilizeTree(Vector2i pos, BlockType fertilizerType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&pos);
		*(BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &fertilizerType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FertilizeTree_Private_SeedData_Vector2i_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SeedData>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 162824, RefRangeEnd = 162827, XrefRangeStart = 162818, XrefRangeEnd = 162824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ForceSetPlantedSeed(Vector2i pos, SeedData sd)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&pos);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sd);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ForceSetPlantedSeed_Public_Void_Vector2i_SeedData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 162832, RefRangeEnd = 162834, XrefRangeStart = 162827, XrefRangeEnd = 162832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RemovePlantedSeed(Vector2i pos)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&pos);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemovePlantedSeed_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162849, RefRangeEnd = 162850, XrefRangeStart = 162834, XrefRangeEnd = 162849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<byte> GetBlocksByteArray(LayerType layer)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&layer);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlocksByteArray_Public_Il2CppStructArray_1_Byte_LayerType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162850, XrefRangeEnd = 162862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<int> GetBlocksHitsLeftByteArray(LayerType layer)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&layer);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlocksHitsLeftByteArray_Public_List_1_Int32_LayerType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<int>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 162874, RefRangeEnd = 162876, XrefRangeStart = 162862, XrefRangeEnd = 162874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<int> GetBlocksHitBuffersLeftByteArray(LayerType layer)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&layer);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlocksHitBuffersLeftByteArray_Public_List_1_Int32_LayerType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<int>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162893, RefRangeEnd = 162894, XrefRangeStart = 162876, XrefRangeEnd = 162893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GenerateWorldSizeSettingsFromBSON(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWorldSizeSettingsFromBSON_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162930, RefRangeEnd = 162931, XrefRangeStart = 162894, XrefRangeEnd = 162930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GenerateLayersFromBSON(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateLayersFromBSON_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162946, RefRangeEnd = 162947, XrefRangeStart = 162931, XrefRangeEnd = 162946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GenerateLayerFromByteArray(LayerType layer, Il2CppStructArray<byte> byteArray)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&layer);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)byteArray);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateLayerFromByteArray_Private_Void_LayerType_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162969, RefRangeEnd = 162970, XrefRangeStart = 162947, XrefRangeEnd = 162969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GenerateLayerHitsFromBSON(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateLayerHitsFromBSON_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162970, XrefRangeEnd = 162976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GenerateLayerHitsFromByteIntList(LayerType layer, List<int> intList)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&layer);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)intList);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateLayerHitsFromByteIntList_Private_Void_LayerType_List_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 162998, RefRangeEnd = 162999, XrefRangeStart = 162976, XrefRangeEnd = 162998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GenerateLayerHitBuffersFromBSON(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateLayerHitBuffersFromBSON_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 162999, XrefRangeEnd = 163005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GenerateLayerHitBuffersFromByteIntList(LayerType layer, List<int> intList)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&layer);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)intList);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateLayerHitBuffersFromByteIntList_Private_Void_LayerType_List_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 163035, RefRangeEnd = 163037, XrefRangeStart = 163005, XrefRangeEnd = 163035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppArrayBase<T> GetItemsOfTypeInArea<T>(int x, int y, int w, int h, out Il2CppStructArray<Vector2i> mapPoints) where T : class
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&x);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &w;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &h;
		byte* num = (byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)));
		nint num2 = 0;
		*(nint**)num = &num2;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodInfoStoreGeneric_GetItemsOfTypeInArea_Public_Il2CppArrayBase_1_T_Int32_Int32_Int32_Int32_byref_Il2CppStructArray_1_Vector2i_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		nint num3 = num2;
		mapPoints = ((num3 == 0) ? null : new Il2CppStructArray<Vector2i>((System.IntPtr)num3));
		return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163064, RefRangeEnd = 163065, XrefRangeStart = 163037, XrefRangeEnd = 163064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GenerateCollectablesBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateCollectablesBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163092, RefRangeEnd = 163093, XrefRangeStart = 163065, XrefRangeEnd = 163092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GenerateWorldRandomEventsBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWorldRandomEventsBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163111, RefRangeEnd = 163112, XrefRangeStart = 163093, XrefRangeEnd = 163111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GeneratePlantedSeedsBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GeneratePlantedSeedsBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163129, RefRangeEnd = 163130, XrefRangeStart = 163112, XrefRangeEnd = 163129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GenerateWorldItemsDataBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWorldItemsDataBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163147, RefRangeEnd = 163148, XrefRangeStart = 163130, XrefRangeEnd = 163147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GenerateWiringItemsDataBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWiringItemsDataBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163148, XrefRangeEnd = 163157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GenerateWorldLayoutTypeBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWorldLayoutTypeBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163157, XrefRangeEnd = 163166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GenerateWorldBackgroundTypeBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWorldBackgroundTypeBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163166, XrefRangeEnd = 163175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GenerateWorldWeatherTypeBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWorldWeatherTypeBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163175, XrefRangeEnd = 163184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GenerateWorldLightingTypeBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWorldLightingTypeBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163184, XrefRangeEnd = 163193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GenerateWorldMusicIndexBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWorldMusicIndexBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163193, XrefRangeEnd = 163202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GenerateWorldGravityModeBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWorldGravityModeBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163202, XrefRangeEnd = 163210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GenerateWorldStartPointBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWorldStartPointBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163210, XrefRangeEnd = 163225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GenerateWorldSizeSettingsTypeBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWorldSizeSettingsTypeBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163264, RefRangeEnd = 163265, XrefRangeStart = 163225, XrefRangeEnd = 163264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GenerateWorldRatingsBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWorldRatingsBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163308, RefRangeEnd = 163309, XrefRangeStart = 163265, XrefRangeEnd = 163308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GenerateWorldRaceScoresBson()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWorldRaceScoresBson_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163576, RefRangeEnd = 163577, XrefRangeStart = 163309, XrefRangeEnd = 163576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BSONObject GetEverythingAsBSON()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEverythingAsBSON_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 163580, RefRangeEnd = 163582, XrefRangeStart = 163577, XrefRangeEnd = 163580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator ReInitFromBSON(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReInitFromBSON_Public_IEnumerator_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163582, RefRangeEnd = 163583, XrefRangeStart = 163582, XrefRangeEnd = 163582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetAIEnemyActionState(AIEnemyActionState newState)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&newState);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetAIEnemyActionState_Public_Void_AIEnemyActionState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe AIEnemyActionState GetAIEnemyActionState()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyActionState_Public_AIEnemyActionState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIEnemyActionState*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163583, RefRangeEnd = 163584, XrefRangeStart = 163583, XrefRangeEnd = 163583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetAIPetActionState(AIPetActionState newState)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&newState);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetAIPetActionState_Public_Void_AIPetActionState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe AIPetActionState GetAIPetActionState()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIPetActionState_Public_AIPetActionState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIPetActionState*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 163588, RefRangeEnd = 163590, XrefRangeStart = 163584, XrefRangeEnd = 163588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool ShouldBLockBackgroundUseAlternativeSprite(int x, int y)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldBLockBackgroundUseAlternativeSprite_Public_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 163598, RefRangeEnd = 163601, XrefRangeStart = 163590, XrefRangeEnd = 163598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool ShouldBLockUseAlternativeSprite(int x, int y)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldBLockUseAlternativeSprite_Public_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 163615, RefRangeEnd = 163619, XrefRangeStart = 163601, XrefRangeEnd = 163615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool ShouldBLockWaterUseAlternativeSprite(int x, int y)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldBLockWaterUseAlternativeSprite_Public_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 163619, XrefRangeEnd = 163620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WaterFallAnimation.WaterFallAnimationType GetWaterFallAnimation(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWaterFallAnimation_Public_WaterFallAnimationType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(WaterFallAnimation.WaterFallAnimationType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(15)]
	[CachedScanResults(RefRangeStart = 163621, RefRangeEnd = 163636, XrefRangeStart = 163620, XrefRangeEnd = 163621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WaterFallAnimation.WaterFallAnimationType GetWaterFallAnimation(int x, int y)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWaterFallAnimation_Public_WaterFallAnimationType_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(WaterFallAnimation.WaterFallAnimationType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163655, RefRangeEnd = 163656, XrefRangeStart = 163636, XrefRangeEnd = 163655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CheckShouldSetTrapActivatedTicks(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckShouldSetTrapActivatedTicks_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 163682, RefRangeEnd = 163683, XrefRangeStart = 163656, XrefRangeEnd = 163682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsReservedBlockFree(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsReservedBlockFree_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 164096, RefRangeEnd = 164102, XrefRangeStart = 163683, XrefRangeEnd = 164096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void WorldItemUpdate(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WorldItemUpdate_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 164146, RefRangeEnd = 164148, XrefRangeStart = 164102, XrefRangeEnd = 164146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PetDataUpdate(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PetDataUpdate_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 164231, RefRangeEnd = 164234, XrefRangeStart = 164148, XrefRangeEnd = 164231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ProcessWorldItemBaseItem(ref WorldItemBase item)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)item);
		*ptr = (nint)(&intPtr);
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ProcessWorldItemBaseItem_Private_Void_byref_WorldItemBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		System.IntPtr intPtr4 = intPtr;
		item = ((intPtr4 == (System.IntPtr)0) ? null : new WorldItemBase(intPtr4));
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 164248, RefRangeEnd = 164249, XrefRangeStart = 164234, XrefRangeEnd = 164248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdatePortalWOTWData(string targetWorldID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(targetWorldID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdatePortalWOTWData_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164249, XrefRangeEnd = 164269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowRadioSignMessages(ChatMessage message)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)message);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowRadioSignMessages_Public_Void_ChatMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 164280, RefRangeEnd = 164284, XrefRangeStart = 164269, XrefRangeEnd = 164280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetWorldRatingsAverage()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWorldRatingsAverage_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 164289, RefRangeEnd = 164292, XrefRangeStart = 164284, XrefRangeEnd = 164289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetWorldRatingsCount()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWorldRatingsCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 164324, RefRangeEnd = 164325, XrefRangeStart = 164292, XrefRangeEnd = 164324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GenerateRatingListFromBson(BSONObject worldRatingsBson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)worldRatingsBson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateRatingListFromBson_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 164357, RefRangeEnd = 164358, XrefRangeStart = 164325, XrefRangeEnd = 164357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GenerateWorldRaceScoresFromBson(BSONObject worldRaceScoresBson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)worldRaceScoresBson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateWorldRaceScoresFromBson_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164358, XrefRangeEnd = 164379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetWorldRandomEventRunning(WorldRandomEventType evt, bool run)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&evt);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &run;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetWorldRandomEventRunning_Public_Void_WorldRandomEventType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 164394, RefRangeEnd = 164404, XrefRangeStart = 164379, XrefRangeEnd = 164394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WorldRandomEventType GetRunningWorldRandomEventType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRunningWorldRandomEventType_Public_WorldRandomEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(WorldRandomEventType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 164411, RefRangeEnd = 164419, XrefRangeStart = 164404, XrefRangeEnd = 164411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool ShouldPlayMusicByRandomEventStatus()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldPlayMusicByRandomEventStatus_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 164424, RefRangeEnd = 164427, XrefRangeStart = 164419, XrefRangeEnd = 164424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetPlayerMaxDeathsCount(PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerMaxDeathsCount_Public_Int32_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 164440, RefRangeEnd = 164443, XrefRangeStart = 164427, XrefRangeEnd = 164440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerMaxDeathsCount(int deaths)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&deaths);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerMaxDeathsCount_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164443, XrefRangeEnd = 164444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsDeathCounterActive()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsDeathCounterActive_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 164448, RefRangeEnd = 164450, XrefRangeStart = 164444, XrefRangeEnd = 164448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<ScorePair> GetRaceScores()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRaceScores_Public_List_1_ScorePair_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<ScorePair>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 164451, RefRangeEnd = 164452, XrefRangeStart = 164450, XrefRangeEnd = 164451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesBreakingDestroyPuzzle(Vector2i mapPoint, BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesBreakingDestroyPuzzle_Public_Boolean_Vector2i_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 164461, RefRangeEnd = 164462, XrefRangeStart = 164452, XrefRangeEnd = 164461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesBreakingDestroyPuzzle(int x, int y, BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&x);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		*(BlockType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesBreakingDestroyPuzzle_Public_Boolean_Int32_Int32_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 164481, RefRangeEnd = 164485, XrefRangeStart = 164462, XrefRangeEnd = 164481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetDeflectorMapPointsHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDeflectorMapPointsHelper_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 164485, RefRangeEnd = 164493, XrefRangeStart = 164485, XrefRangeEnd = 164485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GravityMode GetGravityMode()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGravityMode_Public_GravityMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(GravityMode*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetGravityMode(GravityMode gravityMode)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&gravityMode);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetGravityMode_Public_Void_GravityMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 164505, RefRangeEnd = 164506, XrefRangeStart = 164493, XrefRangeEnd = 164505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsDamageBeamActiveInMapPoint(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsDamageBeamActiveInMapPoint_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 164526, RefRangeEnd = 164527, XrefRangeStart = 164506, XrefRangeEnd = 164526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BlockType GetActiveDamageBeamBlockType(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetActiveDamageBeamBlockType_Public_BlockType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 164548, RefRangeEnd = 164550, XrefRangeStart = 164527, XrefRangeEnd = 164548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<Vector2i> GetDamageBeamHorizontalMapPointsByItemID(int itemID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&itemID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDamageBeamHorizontalMapPointsByItemID_Public_List_1_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 164571, RefRangeEnd = 164573, XrefRangeStart = 164550, XrefRangeEnd = 164571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<Vector2i> GetDamageBeamVerticalMapPointsByItemID(int itemID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&itemID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDamageBeamVerticalMapPointsByItemID_Public_List_1_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164573, XrefRangeEnd = 164587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateDamageBeamHorizontalInMapPoint(Vector2i mapPoint, int itemID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &itemID;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateDamageBeamHorizontalInMapPoint_Public_Void_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164587, XrefRangeEnd = 164601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateDamageBeamVerticalInMapPoint(Vector2i mapPoint, int itemID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &itemID;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateDamageBeamVerticalInMapPoint_Public_Void_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 164615, RefRangeEnd = 164616, XrefRangeStart = 164601, XrefRangeEnd = 164615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateDamageBeamHorizontalInMapPoint(Vector2i mapPoint, int itemID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &itemID;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateDamageBeamHorizontalInMapPoint_Public_Void_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 164630, RefRangeEnd = 164631, XrefRangeStart = 164616, XrefRangeEnd = 164630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateDamageBeamVerticalInMapPoint(Vector2i mapPoint, int itemID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &itemID;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateDamageBeamVerticalInMapPoint_Public_Void_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164631, XrefRangeEnd = 164651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AddDamageBeamHorizontalInMapPoint(Vector2i mapPoint, BlockType blockType, int itemID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &itemID;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddDamageBeamHorizontalInMapPoint_Public_Void_Vector2i_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164651, XrefRangeEnd = 164671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AddDamageBeamVerticalInMapPoint(Vector2i mapPoint, BlockType blockType, int itemID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &itemID;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddDamageBeamVerticalInMapPoint_Public_Void_Vector2i_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 164691, RefRangeEnd = 164693, XrefRangeStart = 164671, XrefRangeEnd = 164691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool RemoveDamageBeamHorizontalInMapPoint(Vector2i mapPoint, int itemID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &itemID;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveDamageBeamHorizontalInMapPoint_Public_Boolean_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 164713, RefRangeEnd = 164715, XrefRangeStart = 164693, XrefRangeEnd = 164713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool RemoveDamageBeamVerticalInMapPoint(Vector2i mapPoint, int itemID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &itemID;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveDamageBeamVerticalInMapPoint_Public_Boolean_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164715, XrefRangeEnd = 164720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<Vector2i> RemoveHorizontalDamageBeamByItemID(int itemID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&itemID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveHorizontalDamageBeamByItemID_Public_List_1_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164720, XrefRangeEnd = 164725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<Vector2i> RemoveVerticalDamageBeamByItemID(int itemID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&itemID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveVerticalDamageBeamByItemID_Public_List_1_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 164783, RefRangeEnd = 164786, XrefRangeStart = 164725, XrefRangeEnd = 164783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<Vector2i> CheckDamageBeamByStartPoint(Vector2i mapPoint, BlockDirection direction, int itemID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &direction;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &itemID;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckDamageBeamByStartPoint_Public_List_1_Vector2i_Vector2i_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 164876, RefRangeEnd = 164877, XrefRangeStart = 164786, XrefRangeEnd = 164876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GenerateBasicWorld(BasicWorldBiome biome = BasicWorldBiome.Forest)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&biome);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateBasicWorld_Private_Void_BasicWorldBiome_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe int GetRandomTopRowXPosition(Il2CppSystem.Random random, Il2CppStructArray<bool> usedTopRowSpots)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)random);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)usedTopRowSpots);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRandomTopRowXPosition_Private_Int32_Random_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164877, XrefRangeEnd = 164889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateLargeTree(Vector2i mapPoint, int height, BlockType treeTrunkType, BlockType treeFoliageType, Il2CppSystem.Random random)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&mapPoint);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &height;
		*(BlockType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &treeTrunkType;
		*(BlockType**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &treeFoliageType;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)random);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CreateLargeTree_Private_Void_Vector2i_Int32_BlockType_BlockType_Random_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164889, XrefRangeEnd = 164897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateSmallTree(Vector2i mapPoint, int height, BlockType treeTrunkType, BlockType treeFoliageType, Il2CppSystem.Random random)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&mapPoint);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &height;
		*(BlockType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &treeTrunkType;
		*(BlockType**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &treeFoliageType;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)random);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CreateSmallTree_Private_Void_Vector2i_Int32_BlockType_BlockType_Random_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 164905, RefRangeEnd = 164907, XrefRangeStart = 164897, XrefRangeEnd = 164905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void TreeTrunkHelper(Vector2i mapPoint, int height, BlockType treeTrunkType, Il2CppSystem.Random random)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&mapPoint);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &height;
		*(BlockType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &treeTrunkType;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)random);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TreeTrunkHelper_Private_Void_Vector2i_Int32_BlockType_Random_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 165046, RefRangeEnd = 165047, XrefRangeStart = 164907, XrefRangeEnd = 165046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GenerateHomeWorld()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenerateHomeWorld_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 165065, RefRangeEnd = 165069, XrefRangeStart = 165047, XrefRangeEnd = 165065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsPlayerBelowMapPointValidForFishingStart(Vector2i currentPlayerMapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&currentPlayerMapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsPlayerBelowMapPointValidForFishingStart_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 165069, XrefRangeEnd = 165070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool AreMapPointsValidForFishing(Vector2i playerMapPoint, Vector2i targetMapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&playerMapPoint);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &targetMapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AreMapPointsValidForFishing_Public_Boolean_Vector2i_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 165090, RefRangeEnd = 165095, XrefRangeStart = 165070, XrefRangeEnd = 165090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool AreMapPointsValidForFishing(Vector2i playerMapPoint, int targetMapPointX, int targetMapPointY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&playerMapPoint);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &targetMapPointX;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &targetMapPointY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AreMapPointsValidForFishing_Public_Boolean_Vector2i_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 165095, XrefRangeEnd = 165112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void WiringItemBaseUpdate(Vector2i mapPoint, WiringItemBase wiringItem)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)wiringItem);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WiringItemBaseUpdate_Public_Void_Vector2i_WiringItemBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 165167, RefRangeEnd = 165168, XrefRangeStart = 165112, XrefRangeEnd = 165167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void WiringItemClientUpdate(WorldItemBase itemBase)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)itemBase);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WiringItemClientUpdate_Public_Void_WorldItemBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 165232, RefRangeEnd = 165240, XrefRangeStart = 165168, XrefRangeEnd = 165232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EvaluateWiringWire(Vector2i wiringItemMapPoint, Vector2i previousMapPoint, WiringConfigData.SignalState previousNodeState, HashSet<Vector2i> traversedItems, Dictionary<Vector2i, int> evaluatedLogicGates, ref int failSafe)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&wiringItemMapPoint);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &previousMapPoint;
		*(WiringConfigData.SignalState**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &previousNodeState;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)traversedItems);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)evaluatedLogicGates);
		*(void**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref failSafe);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EvaluateWiringWire_Public_Void_Vector2i_Vector2i_SignalState_HashSet_1_Vector2i_Dictionary_2_Vector2i_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 165311, RefRangeEnd = 165317, XrefRangeStart = 165240, XrefRangeEnd = 165311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EvaluateWiringItemEffect(Vector2i wiringItemMapPoint, Vector2i previousMapPoint, WiringConfigData.SignalState previousNodeState, WiringConfigData.EvaluationType evaluationType, HashSet<Vector2i> traversedItems, Dictionary<Vector2i, WiringConfigData.SignalState> evaluatedLogicGates, ref List<Vector2i> modifiedItems, ref int failSafe)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[8];
		*ptr = (nint)(&wiringItemMapPoint);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &previousMapPoint;
		*(WiringConfigData.SignalState**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &previousNodeState;
		*(WiringConfigData.EvaluationType**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &evaluationType;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)traversedItems);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)evaluatedLogicGates);
		byte* num = (byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)));
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)modifiedItems);
		*(System.IntPtr**)num = &intPtr;
		*(void**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref failSafe);
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EvaluateWiringItemEffect_Public_Void_Vector2i_Vector2i_SignalState_EvaluationType_HashSet_1_Vector2i_Dictionary_2_Vector2i_SignalState_byref_List_1_Vector2i_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		System.IntPtr intPtr4 = intPtr;
		modifiedItems = ((intPtr4 == (System.IntPtr)0) ? null : new List<Vector2i>(intPtr4));
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 165384, RefRangeEnd = 165386, XrefRangeStart = 165317, XrefRangeEnd = 165384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EvaluateWiringItemEffectForConstantWiringWireableItems(Vector2i wiringItemMapPoint, Vector2i previousMapPoint, WiringConfigData.SignalState previousNodeState, WiringConfigData.EvaluationType evaluationType, HashSet<Vector2i> traversedItems, Dictionary<Vector2i, WiringConfigData.SignalState> evaluatedLogicGates, ref int failSafe)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[7];
		*ptr = (nint)(&wiringItemMapPoint);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &previousMapPoint;
		*(WiringConfigData.SignalState**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &previousNodeState;
		*(WiringConfigData.EvaluationType**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &evaluationType;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)traversedItems);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)evaluatedLogicGates);
		*(void**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref failSafe);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EvaluateWiringItemEffectForConstantWiringWireableItems_Public_Void_Vector2i_Vector2i_SignalState_EvaluationType_HashSet_1_Vector2i_Dictionary_2_Vector2i_SignalState_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 165443, RefRangeEnd = 165444, XrefRangeStart = 165386, XrefRangeEnd = 165443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WiringConfigData.SignalState GetWiringOutputState(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWiringOutputState_Public_SignalState_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(WiringConfigData.SignalState*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 165444, XrefRangeEnd = 165457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsWiringItemBaseConnectedToAnyTrigger(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsWiringItemBaseConnectedToAnyTrigger_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 165577, RefRangeEnd = 165582, XrefRangeStart = 165457, XrefRangeEnd = 165577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WiringConfigData.SignalState GetWiringLogicGateOutputState(Vector2i inputItemMapPoint, HashSet<Vector2i> logicGatesBeingEvaluated, ref Dictionary<Vector2i, WiringConfigData.SignalState> evaluatedLogicGates, ref int failSafe)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&inputItemMapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)logicGatesBeingEvaluated);
		byte* num = (byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)));
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)evaluatedLogicGates);
		*(System.IntPtr**)num = &intPtr;
		*(void**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref failSafe);
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWiringLogicGateOutputState_Private_SignalState_Vector2i_HashSet_1_Vector2i_byref_Dictionary_2_Vector2i_SignalState_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		System.IntPtr intPtr4 = intPtr;
		evaluatedLogicGates = ((intPtr4 == (System.IntPtr)0) ? null : new Dictionary<Vector2i, WiringConfigData.SignalState>(intPtr4));
		return *(WiringConfigData.SignalState*)IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 165603, RefRangeEnd = 165605, XrefRangeStart = 165582, XrefRangeEnd = 165603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetWiringWireableItemState(WorldItemBase itemBase, bool on, bool isConnectionUpdate)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)itemBase);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &on;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &isConnectionUpdate;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetWiringWireableItemState_Private_Void_WorldItemBase_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 165653, RefRangeEnd = 165654, XrefRangeStart = 165605, XrefRangeEnd = 165653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ConnectWiringItemsLocally(Vector2i from, Vector2i to)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&from);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &to;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConnectWiringItemsLocally_Public_Void_Vector2i_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 165654, XrefRangeEnd = 165702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DisconnectWiringItemsLocally(Vector2i from, Vector2i to)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&from);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &to;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DisconnectWiringItemsLocally_Public_Void_Vector2i_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 165866, RefRangeEnd = 165867, XrefRangeStart = 165702, XrefRangeEnd = 165866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2i ConnectWiringItems(Vector2i from, Vector2i to)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&from);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &to;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConnectWiringItems_Private_Vector2i_Vector2i_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 165988, RefRangeEnd = 165989, XrefRangeStart = 165867, XrefRangeEnd = 165988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2i DisconnectWiringItems(Vector2i lhs, Vector2i rhs, out bool success)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&lhs);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &rhs;
		*(void**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref success);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DisconnectWiringItems_Private_Vector2i_Vector2i_Vector2i_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 166056, RefRangeEnd = 166057, XrefRangeStart = 165989, XrefRangeEnd = 166056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GetWiringRootItemMapPointsForWiringItemBase(Vector2i mapPoint, HashSet<Vector2i> traversedMapPoints, ref List<Vector2i> rootItemMapPoints, ref int failSafe)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&mapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)traversedMapPoints);
		byte* num = (byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)));
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rootItemMapPoints);
		*(System.IntPtr**)num = &intPtr;
		*(void**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref failSafe);
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWiringRootItemMapPointsForWiringItemBase_Public_Void_Vector2i_HashSet_1_Vector2i_byref_List_1_Vector2i_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		System.IntPtr intPtr4 = intPtr;
		rootItemMapPoints = ((intPtr4 == (System.IntPtr)0) ? null : new List<Vector2i>(intPtr4));
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 166114, RefRangeEnd = 166116, XrefRangeStart = 166057, XrefRangeEnd = 166114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool HasAnyWiringTriggerAsAnyRootItem(Vector2i mapPoint, HashSet<Vector2i> traversedMapPoints, ref int failSafe)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)traversedMapPoints);
		*(void**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref failSafe);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HasAnyWiringTriggerAsAnyRootItem_Public_Boolean_Vector2i_HashSet_1_Vector2i_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 166247, RefRangeEnd = 166256, XrefRangeStart = 166116, XrefRangeEnd = 166247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool ValidateWiringData(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ValidateWiringData_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 166256, XrefRangeEnd = 166268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ForceRemoveWiringData(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ForceRemoveWiringData_Private_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 166283, RefRangeEnd = 166289, XrefRangeStart = 166268, XrefRangeEnd = 166283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RemoveWiringDataIfRequired(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveWiringDataIfRequired_Private_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 166311, RefRangeEnd = 166317, XrefRangeStart = 166289, XrefRangeEnd = 166311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ClearWiringItemData(int x, int y)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearWiringItemData_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 166321, RefRangeEnd = 166325, XrefRangeStart = 166317, XrefRangeEnd = 166321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetProximitySensorsHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetProximitySensorsHelper_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 166349, RefRangeEnd = 166351, XrefRangeStart = 166325, XrefRangeEnd = 166349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AddProximitySensorToHelper(int mapPointX, int mapPointY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPointX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPointY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddProximitySensorToHelper_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 166368, RefRangeEnd = 166369, XrefRangeStart = 166351, XrefRangeEnd = 166368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RemoveProximitySensorFromHelper(int mapPointX, int mapPointY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPointX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPointY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveProximitySensorFromHelper_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 166369, XrefRangeEnd = 166370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsProximitySensorNearEnough(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsProximitySensorNearEnough_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 166370, XrefRangeEnd = 166373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsProximitySensorNearEnough(Vector2i mapPoint, int id)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &id;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsProximitySensorNearEnough_Public_Boolean_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 166373, XrefRangeEnd = 166374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<int> GetProximitySensorIDs(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetProximitySensorIDs_Public_List_1_Int32_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<int>>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 166380, RefRangeEnd = 166383, XrefRangeStart = 166374, XrefRangeEnd = 166380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EnableWiringTimerUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EnableWiringTimerUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 166383, XrefRangeEnd = 166386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DisableWiringTimerUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DisableWiringTimerUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 166390, RefRangeEnd = 166391, XrefRangeStart = 166386, XrefRangeEnd = 166390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetClanID(int clanID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&clanID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetClanID_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 166391, RefRangeEnd = 166393, XrefRangeStart = 166391, XrefRangeEnd = 166391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetClanID()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetClanID_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 166393, XrefRangeEnd = 166398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesWorldHaveClanTotems()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesWorldHaveClanTotems_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 166403, RefRangeEnd = 166405, XrefRangeStart = 166398, XrefRangeEnd = 166403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesWorldHaveClanQuestBots()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesWorldHaveClanQuestBots_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 166448, RefRangeEnd = 166450, XrefRangeStart = 166405, XrefRangeEnd = 166448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe World()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<World>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public World(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
