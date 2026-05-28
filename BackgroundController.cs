using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

public class BackgroundController : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_myTransform;

	private static readonly IntPtr NativeFieldInfoPtr_parallaxLayers;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_destroyThisBackgroundGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_cameraForestBackgroundColor;

	private static readonly IntPtr NativeFieldInfoPtr_cameraNightBackgroundColor;

	private static readonly IntPtr NativeFieldInfoPtr_cameraSpaceBackgroundColor;

	private static readonly IntPtr NativeFieldInfoPtr_cameraDesertBackgroundColor;

	private static readonly IntPtr NativeFieldInfoPtr_cameraIceBackgroundColor;

	private static readonly IntPtr NativeFieldInfoPtr_cameraStarBackgroundColor;

	private static readonly IntPtr NativeFieldInfoPtr_cameraCandyBackgroundColor;

	private static readonly IntPtr NativeFieldInfoPtr_cameraHalloweenTowerBackgroundColor;

	private static readonly IntPtr NativeFieldInfoPtr_cameraCemeteryBackgroundColor;

	private static readonly IntPtr NativeFieldInfoPtr_cameraNetherBackgroundColor;

	private static readonly IntPtr NativeFieldInfoPtr_cameraNetherBackgroundColor1and2;

	private static readonly IntPtr NativeFieldInfoPtr_cameraNetherBackgroundColor3and4;

	private static readonly IntPtr NativeFieldInfoPtr_cameraCityBackgroundColor;

	private static readonly IntPtr NativeFieldInfoPtr_cameraBlueSkyBackgroundColor;

	private static readonly IntPtr NativeFieldInfoPtr_cameraJetRaceBackgroundColor;

	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_MoveParallax_Public_Void_Vector3_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetCameraColor_Public_Color_LayerBackgroundType_0;

	private static readonly IntPtr NativeMethodInfoPtr_ChangeCameraColor_Public_Void_LayerBackgroundType_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetBackgroundPrefab_Public_GameObject_LayerBackgroundType_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateBackground_Public_Void_LayerBackgroundType_0;

	private static readonly IntPtr NativeMethodInfoPtr_ResetBackgroundObject_Private_Void_GameObject_GameObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReInitPosition_Public_Void_Vector3_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Transform myTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe List<ParallaxLayer> parallaxLayers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parallaxLayers);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<List<ParallaxLayer>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parallaxLayers)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe GameObject backgroundGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundGameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject destroyThisBackgroundGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyThisBackgroundGameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyThisBackgroundGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Color cameraForestBackgroundColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraForestBackgroundColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraForestBackgroundColor)) = color;
		}
	}

	public unsafe Color cameraNightBackgroundColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraNightBackgroundColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraNightBackgroundColor)) = color;
		}
	}

	public unsafe Color cameraSpaceBackgroundColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraSpaceBackgroundColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraSpaceBackgroundColor)) = color;
		}
	}

	public unsafe Color cameraDesertBackgroundColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraDesertBackgroundColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraDesertBackgroundColor)) = color;
		}
	}

	public unsafe Color cameraIceBackgroundColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraIceBackgroundColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraIceBackgroundColor)) = color;
		}
	}

	public unsafe Color cameraStarBackgroundColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraStarBackgroundColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraStarBackgroundColor)) = color;
		}
	}

	public unsafe Color cameraCandyBackgroundColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraCandyBackgroundColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraCandyBackgroundColor)) = color;
		}
	}

	public unsafe Color cameraHalloweenTowerBackgroundColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraHalloweenTowerBackgroundColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraHalloweenTowerBackgroundColor)) = color;
		}
	}

	public unsafe Color cameraCemeteryBackgroundColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraCemeteryBackgroundColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraCemeteryBackgroundColor)) = color;
		}
	}

	public unsafe Color cameraNetherBackgroundColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraNetherBackgroundColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraNetherBackgroundColor)) = color;
		}
	}

	public unsafe Color cameraNetherBackgroundColor1and2
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraNetherBackgroundColor1and2);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraNetherBackgroundColor1and2)) = color;
		}
	}

	public unsafe Color cameraNetherBackgroundColor3and4
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraNetherBackgroundColor3and4);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraNetherBackgroundColor3and4)) = color;
		}
	}

	public unsafe Color cameraCityBackgroundColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraCityBackgroundColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraCityBackgroundColor)) = color;
		}
	}

	public unsafe Color cameraBlueSkyBackgroundColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraBlueSkyBackgroundColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraBlueSkyBackgroundColor)) = color;
		}
	}

	public unsafe Color cameraJetRaceBackgroundColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraJetRaceBackgroundColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraJetRaceBackgroundColor)) = color;
		}
	}

	static BackgroundController()
	{
		Il2CppClassPointerStore<BackgroundController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BackgroundController");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr);
		NativeFieldInfoPtr_myTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "myTransform");
		NativeFieldInfoPtr_parallaxLayers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "parallaxLayers");
		NativeFieldInfoPtr_backgroundGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "backgroundGameObject");
		NativeFieldInfoPtr_destroyThisBackgroundGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "destroyThisBackgroundGameObject");
		NativeFieldInfoPtr_cameraForestBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraForestBackgroundColor");
		NativeFieldInfoPtr_cameraNightBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraNightBackgroundColor");
		NativeFieldInfoPtr_cameraSpaceBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraSpaceBackgroundColor");
		NativeFieldInfoPtr_cameraDesertBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraDesertBackgroundColor");
		NativeFieldInfoPtr_cameraIceBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraIceBackgroundColor");
		NativeFieldInfoPtr_cameraStarBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraStarBackgroundColor");
		NativeFieldInfoPtr_cameraCandyBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraCandyBackgroundColor");
		NativeFieldInfoPtr_cameraHalloweenTowerBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraHalloweenTowerBackgroundColor");
		NativeFieldInfoPtr_cameraCemeteryBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraCemeteryBackgroundColor");
		NativeFieldInfoPtr_cameraNetherBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraNetherBackgroundColor");
		NativeFieldInfoPtr_cameraNetherBackgroundColor1and2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraNetherBackgroundColor1and2");
		NativeFieldInfoPtr_cameraNetherBackgroundColor3and4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraNetherBackgroundColor3and4");
		NativeFieldInfoPtr_cameraCityBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraCityBackgroundColor");
		NativeFieldInfoPtr_cameraBlueSkyBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraBlueSkyBackgroundColor");
		NativeFieldInfoPtr_cameraJetRaceBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, "cameraJetRaceBackgroundColor");
		NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, 100666168);
		NativeMethodInfoPtr_MoveParallax_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, 100666169);
		NativeMethodInfoPtr_GetCameraColor_Public_Color_LayerBackgroundType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, 100666170);
		NativeMethodInfoPtr_ChangeCameraColor_Public_Void_LayerBackgroundType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, 100666171);
		NativeMethodInfoPtr_GetBackgroundPrefab_Public_GameObject_LayerBackgroundType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, 100666172);
		NativeMethodInfoPtr_ActivateBackground_Public_Void_LayerBackgroundType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, 100666173);
		NativeMethodInfoPtr_ResetBackgroundObject_Private_Void_GameObject_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, 100666174);
		NativeMethodInfoPtr_ReInitPosition_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, 100666175);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr, 100666176);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 56259, RefRangeEnd = 56263, XrefRangeStart = 56255, XrefRangeEnd = 56259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MoveParallax(Vector3 delta)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&delta);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MoveParallax_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 56263, RefRangeEnd = 56265, XrefRangeStart = 56263, XrefRangeEnd = 56263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color GetCameraColor(World.LayerBackgroundType backgroundType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&backgroundType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCameraColor_Public_Color_LayerBackgroundType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 56314, RefRangeEnd = 56315, XrefRangeStart = 56265, XrefRangeEnd = 56314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ChangeCameraColor(World.LayerBackgroundType backgroundType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&backgroundType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ChangeCameraColor_Public_Void_LayerBackgroundType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 56363, RefRangeEnd = 56365, XrefRangeStart = 56315, XrefRangeEnd = 56363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject GetBackgroundPrefab(World.LayerBackgroundType backgroundType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&backgroundType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBackgroundPrefab_Public_GameObject_LayerBackgroundType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 56385, RefRangeEnd = 56386, XrefRangeStart = 56365, XrefRangeEnd = 56385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateBackground(World.LayerBackgroundType backgroundType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&backgroundType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateBackground_Public_Void_LayerBackgroundType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 56590, RefRangeEnd = 56591, XrefRangeStart = 56386, XrefRangeEnd = 56590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ResetBackgroundObject(GameObject oldBackgroundGameObject, GameObject newBackgroundGameObject)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)oldBackgroundGameObject);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)newBackgroundGameObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetBackgroundObject_Private_Void_GameObject_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 56592, RefRangeEnd = 56593, XrefRangeStart = 56591, XrefRangeEnd = 56592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ReInitPosition(Vector3 translate)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&translate);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReInitPosition_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 56593, XrefRangeEnd = 56596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BackgroundController()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BackgroundController>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public BackgroundController(IntPtr pointer)
		: base(pointer)
	{
	}
}
