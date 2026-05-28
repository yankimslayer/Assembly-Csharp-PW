using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.EventSystems;

public static class ControllerHelper : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_mainCamera;

	private static readonly System.IntPtr NativeFieldInfoPtr_kukouriCamera;

	private static readonly System.IntPtr NativeFieldInfoPtr_backgroundCamera;

	private static readonly System.IntPtr NativeFieldInfoPtr_eventSystem;

	private static readonly System.IntPtr NativeFieldInfoPtr_backgroundController;

	private static readonly System.IntPtr NativeFieldInfoPtr_beamController;

	private static readonly System.IntPtr NativeFieldInfoPtr_wiringWireController;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldController;

	private static readonly System.IntPtr NativeFieldInfoPtr_freeSpaceController;

	private static readonly System.IntPtr NativeFieldInfoPtr_damageController;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingBLockController;

	private static readonly System.IntPtr NativeFieldInfoPtr_audioManager;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerPool;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockSpriteStorages;

	private static readonly System.IntPtr NativeFieldInfoPtr_genericStorage;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationStorages;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarStorages;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyStorages;

	private static readonly System.IntPtr NativeFieldInfoPtr_uiSpriteStorage;

	private static readonly System.IntPtr NativeFieldInfoPtr_wearableAnimationStorage;

	private static readonly System.IntPtr NativeFieldInfoPtr_particleManager;

	private static readonly System.IntPtr NativeFieldInfoPtr_showWorldItemTextUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_tutorialBotMenuUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_offsetAnimator;

	private static readonly System.IntPtr NativeFieldInfoPtr_rootUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_gameplayUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_worldButtonsUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_petIconsController;

	private static readonly System.IntPtr NativeFieldInfoPtr_notificationController;

	private static readonly System.IntPtr NativeFieldInfoPtr_networkClient;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerNamesManager;

	private static readonly System.IntPtr NativeFieldInfoPtr_characterRenderOrderController;

	private static readonly System.IntPtr NativeFieldInfoPtr_teleportController;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerRenderingForHeadImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_beltControl;

	private static readonly System.IntPtr NativeFieldInfoPtr_chatUI;

	private static readonly System.IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetPlayerRenderingForHeadImage_Public_Static_Void_PlayerRenderingForHeadImage_0;

	public unsafe static Camera mainCamera
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_mainCamera, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_mainCamera, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)camera));
		}
	}

	public unsafe static KukouriCamera kukouriCamera
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_kukouriCamera, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<KukouriCamera>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_kukouriCamera, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)kukouriCamera));
		}
	}

	public unsafe static Camera backgroundCamera
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_backgroundCamera, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_backgroundCamera, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)camera));
		}
	}

	public unsafe static EventSystem eventSystem
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_eventSystem, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<EventSystem>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_eventSystem, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)eventSystem));
		}
	}

	public unsafe static BackgroundController backgroundController
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_backgroundController, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<BackgroundController>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_backgroundController, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)backgroundController));
		}
	}

	public unsafe static BeamController beamController
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_beamController, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<BeamController>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_beamController, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)beamController));
		}
	}

	public unsafe static WiringWireController wiringWireController
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_wiringWireController, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<WiringWireController>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_wiringWireController, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)wiringWireController));
		}
	}

	public unsafe static WorldController worldController
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_worldController, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<WorldController>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_worldController, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)worldController));
		}
	}

	public unsafe static FreeSpaceController freeSpaceController
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_freeSpaceController, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<FreeSpaceController>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_freeSpaceController, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)freeSpaceController));
		}
	}

	public unsafe static DamageController damageController
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_damageController, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<DamageController>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_damageController, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)damageController));
		}
	}

	public unsafe static WaitingBlockController waitingBLockController
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_waitingBLockController, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<WaitingBlockController>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_waitingBLockController, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)waitingBlockController));
		}
	}

	public unsafe static AudioManager audioManager
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_audioManager, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<AudioManager>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_audioManager, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)audioManager));
		}
	}

	public unsafe static PlayerPool playerPool
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerPool, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<PlayerPool>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerPool, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerPool));
		}
	}

	public unsafe static Il2CppReferenceArray<SpriteStorage> blockSpriteStorages
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_blockSpriteStorages, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SpriteStorage>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_blockSpriteStorages, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static GenericStorage genericStorage
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_genericStorage, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<GenericStorage>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_genericStorage, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)genericStorage));
		}
	}

	public unsafe static Il2CppReferenceArray<AnimationStorage> animationStorages
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_animationStorages, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AnimationStorage>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_animationStorages, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<FamiliarStorage> familiarStorages
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_familiarStorages, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FamiliarStorage>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_familiarStorages, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<AIEnemyStorage> aiEnemyStorages
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyStorages, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AIEnemyStorage>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyStorages, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static UISpriteStorage uiSpriteStorage
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_uiSpriteStorage, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<UISpriteStorage>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_uiSpriteStorage, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)uISpriteStorage));
		}
	}

	public unsafe static WearableAnimationStorage wearableAnimationStorage
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_wearableAnimationStorage, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<WearableAnimationStorage>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_wearableAnimationStorage, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)wearableAnimationStorage));
		}
	}

	public unsafe static ParticleManager particleManager
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_particleManager, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<ParticleManager>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_particleManager, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)particleManager));
		}
	}

	public unsafe static ShowWorldItemTextUI showWorldItemTextUI
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_showWorldItemTextUI, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<ShowWorldItemTextUI>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_showWorldItemTextUI, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)showWorldItemTextUI));
		}
	}

	public unsafe static TutorialBotMenuUI tutorialBotMenuUI
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tutorialBotMenuUI, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<TutorialBotMenuUI>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tutorialBotMenuUI, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tutorialBotMenuUI));
		}
	}

	public unsafe static OffsetAnimator offsetAnimator
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_offsetAnimator, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<OffsetAnimator>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_offsetAnimator, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)offsetAnimator));
		}
	}

	public unsafe static RootUI rootUI
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_rootUI, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<RootUI>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_rootUI, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rootUI));
		}
	}

	public unsafe static GameplayUI gameplayUI
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_gameplayUI, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameplayUI>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_gameplayUI, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameplayUI));
		}
	}

	public unsafe static WorldButtonsUI worldButtonsUI
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_worldButtonsUI, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<WorldButtonsUI>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_worldButtonsUI, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)worldButtonsUI));
		}
	}

	public unsafe static PetIconsController petIconsController
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_petIconsController, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<PetIconsController>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_petIconsController, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)petIconsController));
		}
	}

	public unsafe static NotificationController notificationController
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_notificationController, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<NotificationController>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_notificationController, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)notificationController));
		}
	}

	public unsafe static NetworkClient networkClient
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_networkClient, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<NetworkClient>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_networkClient, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)networkClient));
		}
	}

	public unsafe static PlayerNamesManager playerNamesManager
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerNamesManager, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<PlayerNamesManager>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerNamesManager, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerNamesManager));
		}
	}

	public unsafe static CharacterRenderOrderController characterRenderOrderController
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_characterRenderOrderController, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<CharacterRenderOrderController>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_characterRenderOrderController, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)characterRenderOrderController));
		}
	}

	public unsafe static TeleportController teleportController
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_teleportController, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<TeleportController>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_teleportController, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)teleportController));
		}
	}

	public unsafe static PlayerRenderingForHeadImage playerRenderingForHeadImage
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerRenderingForHeadImage, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<PlayerRenderingForHeadImage>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerRenderingForHeadImage, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerRenderingForHeadImage));
		}
	}

	public unsafe static BeltControl beltControl
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_beltControl, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<BeltControl>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_beltControl, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)beltControl));
		}
	}

	public unsafe static ChatUI chatUI
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_chatUI, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<ChatUI>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_chatUI, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)chatUI));
		}
	}

	static ControllerHelper()
	{
		Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ControllerHelper");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr);
		NativeFieldInfoPtr_mainCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "mainCamera");
		NativeFieldInfoPtr_kukouriCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "kukouriCamera");
		NativeFieldInfoPtr_backgroundCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "backgroundCamera");
		NativeFieldInfoPtr_eventSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "eventSystem");
		NativeFieldInfoPtr_backgroundController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "backgroundController");
		NativeFieldInfoPtr_beamController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "beamController");
		NativeFieldInfoPtr_wiringWireController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "wiringWireController");
		NativeFieldInfoPtr_worldController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "worldController");
		NativeFieldInfoPtr_freeSpaceController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "freeSpaceController");
		NativeFieldInfoPtr_damageController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "damageController");
		NativeFieldInfoPtr_waitingBLockController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "waitingBLockController");
		NativeFieldInfoPtr_audioManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "audioManager");
		NativeFieldInfoPtr_playerPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "playerPool");
		NativeFieldInfoPtr_blockSpriteStorages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "blockSpriteStorages");
		NativeFieldInfoPtr_genericStorage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "genericStorage");
		NativeFieldInfoPtr_animationStorages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "animationStorages");
		NativeFieldInfoPtr_familiarStorages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "familiarStorages");
		NativeFieldInfoPtr_aiEnemyStorages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "aiEnemyStorages");
		NativeFieldInfoPtr_uiSpriteStorage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "uiSpriteStorage");
		NativeFieldInfoPtr_wearableAnimationStorage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "wearableAnimationStorage");
		NativeFieldInfoPtr_particleManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "particleManager");
		NativeFieldInfoPtr_showWorldItemTextUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "showWorldItemTextUI");
		NativeFieldInfoPtr_tutorialBotMenuUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "tutorialBotMenuUI");
		NativeFieldInfoPtr_offsetAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "offsetAnimator");
		NativeFieldInfoPtr_rootUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "rootUI");
		NativeFieldInfoPtr_gameplayUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "gameplayUI");
		NativeFieldInfoPtr_worldButtonsUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "worldButtonsUI");
		NativeFieldInfoPtr_petIconsController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "petIconsController");
		NativeFieldInfoPtr_notificationController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "notificationController");
		NativeFieldInfoPtr_networkClient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "networkClient");
		NativeFieldInfoPtr_playerNamesManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "playerNamesManager");
		NativeFieldInfoPtr_characterRenderOrderController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "characterRenderOrderController");
		NativeFieldInfoPtr_teleportController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "teleportController");
		NativeFieldInfoPtr_playerRenderingForHeadImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "playerRenderingForHeadImage");
		NativeFieldInfoPtr_beltControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "beltControl");
		NativeFieldInfoPtr_chatUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, "chatUI");
		NativeMethodInfoPtr_Initialize_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, 100675884);
		NativeMethodInfoPtr_SetPlayerRenderingForHeadImage_Public_Static_Void_PlayerRenderingForHeadImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControllerHelper>.NativeClassPtr, 100675885);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 189896, RefRangeEnd = 189907, XrefRangeStart = 189351, XrefRangeEnd = 189896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Initialize()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Initialize_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 189907, XrefRangeEnd = 189910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetPlayerRenderingForHeadImage(PlayerRenderingForHeadImage tempPlayerRenderingForHeadImage)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tempPlayerRenderingForHeadImage);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerRenderingForHeadImage_Public_Static_Void_PlayerRenderingForHeadImage_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ControllerHelper(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
