using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class MainMenuPoolManager : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_prefabStarSM;

	private static readonly IntPtr NativeFieldInfoPtr_prefabStarMD;

	private static readonly IntPtr NativeFieldInfoPtr_prefabStarLG;

	private static readonly IntPtr NativeFieldInfoPtr_prefabStarXL;

	private static readonly IntPtr NativeFieldInfoPtr_prefabRingPart;

	private static readonly IntPtr NativeFieldInfoPtr_poolStarSM;

	private static readonly IntPtr NativeFieldInfoPtr_poolStarMD;

	private static readonly IntPtr NativeFieldInfoPtr_poolStarLG;

	private static readonly IntPtr NativeFieldInfoPtr_poolStarXL;

	private static readonly IntPtr NativeFieldInfoPtr_poolRingPart;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonSmallPlanet;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonMediumPlanet;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonLargePlanet;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonRandomPlanet;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonSmallPlanet;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonMediumPlanet;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonLargePlanet;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonRandomPlanet;

	private static readonly IntPtr NativeFieldInfoPtr_prefabSocialVideoButton;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonShopMainCategory;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonShopItem;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonShopSubItem;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonShopItemHighlighted;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonShopItemGolden;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonBytecoinStoreMain;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonBytecoinStoreItem;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonShopMainCategory;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonShopItem;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonShopSubItem;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonShopItemHighlighted;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonShopItemGolden;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonShopBytecoinStoreMain;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonShopBytecoinStoreItem;

	private static readonly IntPtr NativeFieldInfoPtr_prefabItemPackPlaceholder;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonShopRandomItem;

	private static readonly IntPtr NativeFieldInfoPtr_poolItemPackPlaceholder;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonShopRandomItem;

	private static readonly IntPtr NativeFieldInfoPtr_prefabPopupWithOneButtonAndClose;

	private static readonly IntPtr NativeFieldInfoPtr_prefabPopupWithScrollGroup;

	private static readonly IntPtr NativeFieldInfoPtr_prefabPopupWithRandomBoxes;

	private static readonly IntPtr NativeFieldInfoPtr_prefabPopupWithDescriptionAndClose;

	private static readonly IntPtr NativeFieldInfoPtr_prefabPopupAccount;

	private static readonly IntPtr NativeFieldInfoPtr_poolPopupWithOneButtonAndClose;

	private static readonly IntPtr NativeFieldInfoPtr_poolPopupWithScrollGroup;

	private static readonly IntPtr NativeFieldInfoPtr_poolPopupWithRandomBoxes;

	private static readonly IntPtr NativeFieldInfoPtr_poolPopupWithDescriptionAndClose;

	private static readonly IntPtr NativeFieldInfoPtr_poolPopupAccount;

	private static readonly IntPtr NativeFieldInfoPtr_poolSocialMediaVideoButton;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonNewsItem1x3;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonNewsItem2x3;

	private static readonly IntPtr NativeFieldInfoPtr_prefabButtonNewsItem3x3;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonNewsItem1x3;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonNewsItem2x3;

	private static readonly IntPtr NativeFieldInfoPtr_poolButtonNewsItem3x3;

	private static readonly IntPtr NativeFieldInfoPtr_prefabTopRatedButton;

	private static readonly IntPtr NativeFieldInfoPtr_poolTopRatedButtons;

	private static readonly IntPtr NativeFieldInfoPtr_prefabHelperBubble;

	private static readonly IntPtr NativeFieldInfoPtr_poolHelperBubble;

	private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Static_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetTopRatedButton_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnTopRatedButton_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetStarSM_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnStarSM_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetStarMD_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnStarMD_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetStarLG_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnStarLG_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetStarXL_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnStarXL_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetRingPart_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnRingPart_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetSocialVideoButton_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonSmallPlanet_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonSmallPlanet_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonMediumPlanet_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonMediumPlanet_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonLargePlanet_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonLargePlanet_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonRandomPlanet_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonRandomPlanet_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonPlanetByType_Public_Static_GameObject_MainMenuPlanetButtonType_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonPlanetByType_Public_Static_Void_GameObject_MainMenuPlanetButtonType_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonShopMainCategory_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonShopMainCategory_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonShopItem_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonShopItem_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonShopItemHighlighted_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonShopItemHighlighted_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonShopItemGolden_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonShopItemGolden_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonShopSubItem_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonShopSubItem_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonShopBytecoinStoreMain_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonShopBytecoinStoreMain_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonShopBytecoinStoreItem_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonShopBytecoinStoreItem_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetItemPackPlaceholder_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnItemPackPlaceholder_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonShopRandomItem_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonShopRandomItem_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetPopupAccount_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnPopupAccount_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetPopupWithDescriptionAndClose_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnPopupWithDescriptionAndClose_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetPopupWithOneButtonAndClose_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnPopupWithOneButtonAndClose_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetPopupWithRandomBoxes_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnPopupWithRandomBoxes_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetPopupWithScrollGroup_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnPopupWithScrollGroup_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonNewsItem1x3_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonNewsItem1x3_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonNewsItem2x3_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonNewsItem2x3_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetButtonNewsItem3x3_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnButtonNewsItem3x3_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetHelperBubble_Public_Static_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReturnHelperBubble_Public_Static_Void_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe GameObject prefabStarSM
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabStarSM);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabStarSM)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabStarMD
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabStarMD);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabStarMD)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabStarLG
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabStarLG);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabStarLG)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabStarXL
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabStarXL);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabStarXL)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabRingPart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabRingPart);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabRingPart)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe static IPool<GameObject> poolStarSM
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolStarSM, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolStarSM, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolStarMD
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolStarMD, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolStarMD, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolStarLG
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolStarLG, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolStarLG, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolStarXL
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolStarXL, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolStarXL, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolRingPart
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolRingPart, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolRingPart, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe GameObject prefabButtonSmallPlanet
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonSmallPlanet);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonSmallPlanet)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabButtonMediumPlanet
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonMediumPlanet);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonMediumPlanet)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabButtonLargePlanet
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonLargePlanet);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonLargePlanet)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabButtonRandomPlanet
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonRandomPlanet);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonRandomPlanet)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe static IPool<GameObject> poolButtonSmallPlanet
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonSmallPlanet, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonSmallPlanet, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolButtonMediumPlanet
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonMediumPlanet, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonMediumPlanet, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolButtonLargePlanet
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonLargePlanet, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonLargePlanet, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolButtonRandomPlanet
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonRandomPlanet, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonRandomPlanet, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe GameObject prefabSocialVideoButton
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabSocialVideoButton);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabSocialVideoButton)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabButtonShopMainCategory
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonShopMainCategory);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonShopMainCategory)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabButtonShopItem
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonShopItem);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonShopItem)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabButtonShopSubItem
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonShopSubItem);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonShopSubItem)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabButtonShopItemHighlighted
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonShopItemHighlighted);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonShopItemHighlighted)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabButtonShopItemGolden
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonShopItemGolden);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonShopItemGolden)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabButtonBytecoinStoreMain
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonBytecoinStoreMain);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonBytecoinStoreMain)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabButtonBytecoinStoreItem
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonBytecoinStoreItem);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonBytecoinStoreItem)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe static IPool<GameObject> poolButtonShopMainCategory
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonShopMainCategory, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonShopMainCategory, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolButtonShopItem
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonShopItem, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonShopItem, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolButtonShopSubItem
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonShopSubItem, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonShopSubItem, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolButtonShopItemHighlighted
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonShopItemHighlighted, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonShopItemHighlighted, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolButtonShopItemGolden
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonShopItemGolden, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonShopItemGolden, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolButtonShopBytecoinStoreMain
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonShopBytecoinStoreMain, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonShopBytecoinStoreMain, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolButtonShopBytecoinStoreItem
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonShopBytecoinStoreItem, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonShopBytecoinStoreItem, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe GameObject prefabItemPackPlaceholder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabItemPackPlaceholder);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabItemPackPlaceholder)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabButtonShopRandomItem
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonShopRandomItem);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonShopRandomItem)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe static IPool<GameObject> poolItemPackPlaceholder
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolItemPackPlaceholder, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolItemPackPlaceholder, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolButtonShopRandomItem
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonShopRandomItem, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonShopRandomItem, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe GameObject prefabPopupWithOneButtonAndClose
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabPopupWithOneButtonAndClose);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabPopupWithOneButtonAndClose)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabPopupWithScrollGroup
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabPopupWithScrollGroup);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabPopupWithScrollGroup)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabPopupWithRandomBoxes
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabPopupWithRandomBoxes);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabPopupWithRandomBoxes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabPopupWithDescriptionAndClose
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabPopupWithDescriptionAndClose);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabPopupWithDescriptionAndClose)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabPopupAccount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabPopupAccount);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabPopupAccount)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe static IPool<GameObject> poolPopupWithOneButtonAndClose
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolPopupWithOneButtonAndClose, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolPopupWithOneButtonAndClose, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolPopupWithScrollGroup
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolPopupWithScrollGroup, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolPopupWithScrollGroup, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolPopupWithRandomBoxes
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolPopupWithRandomBoxes, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolPopupWithRandomBoxes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolPopupWithDescriptionAndClose
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolPopupWithDescriptionAndClose, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolPopupWithDescriptionAndClose, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolPopupAccount
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolPopupAccount, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolPopupAccount, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolSocialMediaVideoButton
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolSocialMediaVideoButton, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolSocialMediaVideoButton, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe GameObject prefabButtonNewsItem1x3
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonNewsItem1x3);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonNewsItem1x3)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabButtonNewsItem2x3
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonNewsItem2x3);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonNewsItem2x3)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject prefabButtonNewsItem3x3
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonNewsItem3x3);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabButtonNewsItem3x3)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe static IPool<GameObject> poolButtonNewsItem1x3
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonNewsItem1x3, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonNewsItem1x3, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolButtonNewsItem2x3
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonNewsItem2x3, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonNewsItem2x3, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe static IPool<GameObject> poolButtonNewsItem3x3
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolButtonNewsItem3x3, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolButtonNewsItem3x3, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe GameObject prefabTopRatedButton
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabTopRatedButton);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabTopRatedButton)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe static IPool<GameObject> poolTopRatedButtons
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolTopRatedButtons, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolTopRatedButtons, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	public unsafe GameObject prefabHelperBubble
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabHelperBubble);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prefabHelperBubble)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe static IPool<GameObject> poolHelperBubble
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_poolHelperBubble, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<IPool<GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_poolHelperBubble, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pool));
		}
	}

	static MainMenuPoolManager()
	{
		Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MainMenuPoolManager");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr);
		NativeFieldInfoPtr_prefabStarSM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabStarSM");
		NativeFieldInfoPtr_prefabStarMD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabStarMD");
		NativeFieldInfoPtr_prefabStarLG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabStarLG");
		NativeFieldInfoPtr_prefabStarXL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabStarXL");
		NativeFieldInfoPtr_prefabRingPart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabRingPart");
		NativeFieldInfoPtr_poolStarSM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolStarSM");
		NativeFieldInfoPtr_poolStarMD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolStarMD");
		NativeFieldInfoPtr_poolStarLG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolStarLG");
		NativeFieldInfoPtr_poolStarXL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolStarXL");
		NativeFieldInfoPtr_poolRingPart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolRingPart");
		NativeFieldInfoPtr_prefabButtonSmallPlanet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonSmallPlanet");
		NativeFieldInfoPtr_prefabButtonMediumPlanet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonMediumPlanet");
		NativeFieldInfoPtr_prefabButtonLargePlanet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonLargePlanet");
		NativeFieldInfoPtr_prefabButtonRandomPlanet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonRandomPlanet");
		NativeFieldInfoPtr_poolButtonSmallPlanet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonSmallPlanet");
		NativeFieldInfoPtr_poolButtonMediumPlanet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonMediumPlanet");
		NativeFieldInfoPtr_poolButtonLargePlanet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonLargePlanet");
		NativeFieldInfoPtr_poolButtonRandomPlanet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonRandomPlanet");
		NativeFieldInfoPtr_prefabSocialVideoButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabSocialVideoButton");
		NativeFieldInfoPtr_prefabButtonShopMainCategory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonShopMainCategory");
		NativeFieldInfoPtr_prefabButtonShopItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonShopItem");
		NativeFieldInfoPtr_prefabButtonShopSubItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonShopSubItem");
		NativeFieldInfoPtr_prefabButtonShopItemHighlighted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonShopItemHighlighted");
		NativeFieldInfoPtr_prefabButtonShopItemGolden = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonShopItemGolden");
		NativeFieldInfoPtr_prefabButtonBytecoinStoreMain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonBytecoinStoreMain");
		NativeFieldInfoPtr_prefabButtonBytecoinStoreItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonBytecoinStoreItem");
		NativeFieldInfoPtr_poolButtonShopMainCategory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonShopMainCategory");
		NativeFieldInfoPtr_poolButtonShopItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonShopItem");
		NativeFieldInfoPtr_poolButtonShopSubItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonShopSubItem");
		NativeFieldInfoPtr_poolButtonShopItemHighlighted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonShopItemHighlighted");
		NativeFieldInfoPtr_poolButtonShopItemGolden = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonShopItemGolden");
		NativeFieldInfoPtr_poolButtonShopBytecoinStoreMain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonShopBytecoinStoreMain");
		NativeFieldInfoPtr_poolButtonShopBytecoinStoreItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonShopBytecoinStoreItem");
		NativeFieldInfoPtr_prefabItemPackPlaceholder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabItemPackPlaceholder");
		NativeFieldInfoPtr_prefabButtonShopRandomItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonShopRandomItem");
		NativeFieldInfoPtr_poolItemPackPlaceholder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolItemPackPlaceholder");
		NativeFieldInfoPtr_poolButtonShopRandomItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonShopRandomItem");
		NativeFieldInfoPtr_prefabPopupWithOneButtonAndClose = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabPopupWithOneButtonAndClose");
		NativeFieldInfoPtr_prefabPopupWithScrollGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabPopupWithScrollGroup");
		NativeFieldInfoPtr_prefabPopupWithRandomBoxes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabPopupWithRandomBoxes");
		NativeFieldInfoPtr_prefabPopupWithDescriptionAndClose = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabPopupWithDescriptionAndClose");
		NativeFieldInfoPtr_prefabPopupAccount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabPopupAccount");
		NativeFieldInfoPtr_poolPopupWithOneButtonAndClose = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolPopupWithOneButtonAndClose");
		NativeFieldInfoPtr_poolPopupWithScrollGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolPopupWithScrollGroup");
		NativeFieldInfoPtr_poolPopupWithRandomBoxes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolPopupWithRandomBoxes");
		NativeFieldInfoPtr_poolPopupWithDescriptionAndClose = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolPopupWithDescriptionAndClose");
		NativeFieldInfoPtr_poolPopupAccount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolPopupAccount");
		NativeFieldInfoPtr_poolSocialMediaVideoButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolSocialMediaVideoButton");
		NativeFieldInfoPtr_prefabButtonNewsItem1x3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonNewsItem1x3");
		NativeFieldInfoPtr_prefabButtonNewsItem2x3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonNewsItem2x3");
		NativeFieldInfoPtr_prefabButtonNewsItem3x3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabButtonNewsItem3x3");
		NativeFieldInfoPtr_poolButtonNewsItem1x3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonNewsItem1x3");
		NativeFieldInfoPtr_poolButtonNewsItem2x3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonNewsItem2x3");
		NativeFieldInfoPtr_poolButtonNewsItem3x3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolButtonNewsItem3x3");
		NativeFieldInfoPtr_prefabTopRatedButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabTopRatedButton");
		NativeFieldInfoPtr_poolTopRatedButtons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolTopRatedButtons");
		NativeFieldInfoPtr_prefabHelperBubble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "prefabHelperBubble");
		NativeFieldInfoPtr_poolHelperBubble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, "poolHelperBubble");
		NativeMethodInfoPtr_Init_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687418);
		NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687419);
		NativeMethodInfoPtr_GetTopRatedButton_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687420);
		NativeMethodInfoPtr_ReturnTopRatedButton_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687421);
		NativeMethodInfoPtr_GetStarSM_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687422);
		NativeMethodInfoPtr_ReturnStarSM_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687423);
		NativeMethodInfoPtr_GetStarMD_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687424);
		NativeMethodInfoPtr_ReturnStarMD_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687425);
		NativeMethodInfoPtr_GetStarLG_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687426);
		NativeMethodInfoPtr_ReturnStarLG_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687427);
		NativeMethodInfoPtr_GetStarXL_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687428);
		NativeMethodInfoPtr_ReturnStarXL_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687429);
		NativeMethodInfoPtr_GetRingPart_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687430);
		NativeMethodInfoPtr_ReturnRingPart_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687431);
		NativeMethodInfoPtr_GetSocialVideoButton_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687432);
		NativeMethodInfoPtr_GetButtonSmallPlanet_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687433);
		NativeMethodInfoPtr_ReturnButtonSmallPlanet_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687434);
		NativeMethodInfoPtr_GetButtonMediumPlanet_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687435);
		NativeMethodInfoPtr_ReturnButtonMediumPlanet_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687436);
		NativeMethodInfoPtr_GetButtonLargePlanet_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687437);
		NativeMethodInfoPtr_ReturnButtonLargePlanet_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687438);
		NativeMethodInfoPtr_GetButtonRandomPlanet_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687439);
		NativeMethodInfoPtr_ReturnButtonRandomPlanet_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687440);
		NativeMethodInfoPtr_GetButtonPlanetByType_Public_Static_GameObject_MainMenuPlanetButtonType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687441);
		NativeMethodInfoPtr_ReturnButtonPlanetByType_Public_Static_Void_GameObject_MainMenuPlanetButtonType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687442);
		NativeMethodInfoPtr_GetButtonShopMainCategory_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687443);
		NativeMethodInfoPtr_ReturnButtonShopMainCategory_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687444);
		NativeMethodInfoPtr_GetButtonShopItem_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687445);
		NativeMethodInfoPtr_ReturnButtonShopItem_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687446);
		NativeMethodInfoPtr_GetButtonShopItemHighlighted_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687447);
		NativeMethodInfoPtr_ReturnButtonShopItemHighlighted_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687448);
		NativeMethodInfoPtr_GetButtonShopItemGolden_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687449);
		NativeMethodInfoPtr_ReturnButtonShopItemGolden_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687450);
		NativeMethodInfoPtr_GetButtonShopSubItem_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687451);
		NativeMethodInfoPtr_ReturnButtonShopSubItem_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687452);
		NativeMethodInfoPtr_GetButtonShopBytecoinStoreMain_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687453);
		NativeMethodInfoPtr_ReturnButtonShopBytecoinStoreMain_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687454);
		NativeMethodInfoPtr_GetButtonShopBytecoinStoreItem_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687455);
		NativeMethodInfoPtr_ReturnButtonShopBytecoinStoreItem_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687456);
		NativeMethodInfoPtr_GetItemPackPlaceholder_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687457);
		NativeMethodInfoPtr_ReturnItemPackPlaceholder_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687458);
		NativeMethodInfoPtr_GetButtonShopRandomItem_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687459);
		NativeMethodInfoPtr_ReturnButtonShopRandomItem_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687460);
		NativeMethodInfoPtr_GetPopupAccount_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687461);
		NativeMethodInfoPtr_ReturnPopupAccount_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687462);
		NativeMethodInfoPtr_GetPopupWithDescriptionAndClose_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687463);
		NativeMethodInfoPtr_ReturnPopupWithDescriptionAndClose_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687464);
		NativeMethodInfoPtr_GetPopupWithOneButtonAndClose_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687465);
		NativeMethodInfoPtr_ReturnPopupWithOneButtonAndClose_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687466);
		NativeMethodInfoPtr_GetPopupWithRandomBoxes_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687467);
		NativeMethodInfoPtr_ReturnPopupWithRandomBoxes_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687468);
		NativeMethodInfoPtr_GetPopupWithScrollGroup_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687469);
		NativeMethodInfoPtr_ReturnPopupWithScrollGroup_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687470);
		NativeMethodInfoPtr_GetButtonNewsItem1x3_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687471);
		NativeMethodInfoPtr_ReturnButtonNewsItem1x3_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687472);
		NativeMethodInfoPtr_GetButtonNewsItem2x3_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687473);
		NativeMethodInfoPtr_ReturnButtonNewsItem2x3_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687474);
		NativeMethodInfoPtr_GetButtonNewsItem3x3_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687475);
		NativeMethodInfoPtr_ReturnButtonNewsItem3x3_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687476);
		NativeMethodInfoPtr_GetHelperBubble_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687477);
		NativeMethodInfoPtr_ReturnHelperBubble_Public_Static_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687478);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr, 100687479);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441655, XrefRangeEnd = 441698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Init()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Private_Static_Void_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441698, XrefRangeEnd = 442022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442022, XrefRangeEnd = 442028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetTopRatedButton()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTopRatedButton_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442028, XrefRangeEnd = 442033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnTopRatedButton(GameObject _g)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_g);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnTopRatedButton_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442033, XrefRangeEnd = 442039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetStarSM()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStarSM_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442039, XrefRangeEnd = 442044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnStarSM(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnStarSM_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442044, XrefRangeEnd = 442050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetStarMD()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStarMD_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442050, XrefRangeEnd = 442055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnStarMD(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnStarMD_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442055, XrefRangeEnd = 442061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetStarLG()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStarLG_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442061, XrefRangeEnd = 442066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnStarLG(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnStarLG_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442066, XrefRangeEnd = 442072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetStarXL()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStarXL_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442072, XrefRangeEnd = 442077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnStarXL(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnStarXL_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442077, XrefRangeEnd = 442083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetRingPart()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRingPart_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442083, XrefRangeEnd = 442088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnRingPart(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnRingPart_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442088, XrefRangeEnd = 442094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetSocialVideoButton()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSocialVideoButton_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442094, XrefRangeEnd = 442100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonSmallPlanet()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonSmallPlanet_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442100, XrefRangeEnd = 442105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonSmallPlanet(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonSmallPlanet_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442105, XrefRangeEnd = 442111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonMediumPlanet()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonMediumPlanet_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442111, XrefRangeEnd = 442116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonMediumPlanet(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonMediumPlanet_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 442122, RefRangeEnd = 442123, XrefRangeStart = 442116, XrefRangeEnd = 442122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonLargePlanet()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonLargePlanet_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442123, XrefRangeEnd = 442128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonLargePlanet(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonLargePlanet_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442128, XrefRangeEnd = 442134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonRandomPlanet()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonRandomPlanet_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442134, XrefRangeEnd = 442139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonRandomPlanet(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonRandomPlanet_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442139, XrefRangeEnd = 442141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonPlanetByType(MainMenuPlanetButtonScript.MainMenuPlanetButtonType type)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonPlanetByType_Public_Static_GameObject_MainMenuPlanetButtonType_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442141, XrefRangeEnd = 442151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonPlanetByType(GameObject _gameObject, MainMenuPlanetButtonScript.MainMenuPlanetButtonType type)
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		*(MainMenuPlanetButtonScript.MainMenuPlanetButtonType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &type;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonPlanetByType_Public_Static_Void_GameObject_MainMenuPlanetButtonType_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 442157, RefRangeEnd = 442158, XrefRangeStart = 442151, XrefRangeEnd = 442157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonShopMainCategory()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonShopMainCategory_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442158, XrefRangeEnd = 442163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonShopMainCategory(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonShopMainCategory_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 442169, RefRangeEnd = 442170, XrefRangeStart = 442163, XrefRangeEnd = 442169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonShopItem()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonShopItem_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442170, XrefRangeEnd = 442175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonShopItem(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonShopItem_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442175, XrefRangeEnd = 442181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonShopItemHighlighted()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonShopItemHighlighted_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442181, XrefRangeEnd = 442186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonShopItemHighlighted(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonShopItemHighlighted_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 442192, RefRangeEnd = 442193, XrefRangeStart = 442186, XrefRangeEnd = 442192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonShopItemGolden()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonShopItemGolden_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442193, XrefRangeEnd = 442198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonShopItemGolden(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonShopItemGolden_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 442204, RefRangeEnd = 442206, XrefRangeStart = 442198, XrefRangeEnd = 442204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonShopSubItem()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonShopSubItem_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442206, XrefRangeEnd = 442211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonShopSubItem(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonShopSubItem_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 442217, RefRangeEnd = 442218, XrefRangeStart = 442211, XrefRangeEnd = 442217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonShopBytecoinStoreMain()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonShopBytecoinStoreMain_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442218, XrefRangeEnd = 442223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonShopBytecoinStoreMain(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonShopBytecoinStoreMain_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 442229, RefRangeEnd = 442230, XrefRangeStart = 442223, XrefRangeEnd = 442229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonShopBytecoinStoreItem()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonShopBytecoinStoreItem_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442230, XrefRangeEnd = 442235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonShopBytecoinStoreItem(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonShopBytecoinStoreItem_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442235, XrefRangeEnd = 442241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetItemPackPlaceholder()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemPackPlaceholder_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 442246, RefRangeEnd = 442248, XrefRangeStart = 442241, XrefRangeEnd = 442246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnItemPackPlaceholder(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnItemPackPlaceholder_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 442254, RefRangeEnd = 442255, XrefRangeStart = 442248, XrefRangeEnd = 442254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonShopRandomItem()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonShopRandomItem_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 442260, RefRangeEnd = 442262, XrefRangeStart = 442255, XrefRangeEnd = 442260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonShopRandomItem(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonShopRandomItem_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442262, XrefRangeEnd = 442268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetPopupAccount()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPopupAccount_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 442273, RefRangeEnd = 442276, XrefRangeStart = 442268, XrefRangeEnd = 442273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnPopupAccount(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnPopupAccount_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442276, XrefRangeEnd = 442282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetPopupWithDescriptionAndClose()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPopupWithDescriptionAndClose_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442282, XrefRangeEnd = 442287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnPopupWithDescriptionAndClose(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnPopupWithDescriptionAndClose_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442287, XrefRangeEnd = 442293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetPopupWithOneButtonAndClose()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPopupWithOneButtonAndClose_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442293, XrefRangeEnd = 442298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnPopupWithOneButtonAndClose(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnPopupWithOneButtonAndClose_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442298, XrefRangeEnd = 442304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetPopupWithRandomBoxes()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPopupWithRandomBoxes_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442304, XrefRangeEnd = 442309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnPopupWithRandomBoxes(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnPopupWithRandomBoxes_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442309, XrefRangeEnd = 442315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetPopupWithScrollGroup()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPopupWithScrollGroup_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442315, XrefRangeEnd = 442320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnPopupWithScrollGroup(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnPopupWithScrollGroup_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 442326, RefRangeEnd = 442327, XrefRangeStart = 442320, XrefRangeEnd = 442326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonNewsItem1x3()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonNewsItem1x3_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442327, XrefRangeEnd = 442332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonNewsItem1x3(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonNewsItem1x3_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 442338, RefRangeEnd = 442339, XrefRangeStart = 442332, XrefRangeEnd = 442338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonNewsItem2x3()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonNewsItem2x3_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442339, XrefRangeEnd = 442344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonNewsItem2x3(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonNewsItem2x3_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 442350, RefRangeEnd = 442351, XrefRangeStart = 442344, XrefRangeEnd = 442350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetButtonNewsItem3x3()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButtonNewsItem3x3_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442351, XrefRangeEnd = 442356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnButtonNewsItem3x3(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnButtonNewsItem3x3_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442356, XrefRangeEnd = 442362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetHelperBubble()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHelperBubble_Public_Static_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 442367, RefRangeEnd = 442377, XrefRangeStart = 442362, XrefRangeEnd = 442367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReturnHelperBubble(GameObject _gameObject)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_gameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReturnHelperBubble_Public_Static_Void_GameObject_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MainMenuPoolManager()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MainMenuPoolManager>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public MainMenuPoolManager(IntPtr pointer)
		: base(pointer)
	{
	}
}
