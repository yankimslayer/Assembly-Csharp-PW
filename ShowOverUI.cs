using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using TMPro;
using UnityEngine;

public class ShowOverUI : BaseMenuUI
{
	private static readonly IntPtr NativeFieldInfoPtr_showOverParent;

	private static readonly IntPtr NativeFieldInfoPtr_bg;

	private static readonly IntPtr NativeFieldInfoPtr_inventoryShowOverBigText;

	private static readonly IntPtr NativeFieldInfoPtr_inventoryShowOverSmallText;

	private static readonly IntPtr NativeFieldInfoPtr_minScale;

	private static readonly IntPtr NativeFieldInfoPtr_maxScale;

	private static readonly IntPtr NativeFieldInfoPtr_tooltipTime;

	private static readonly IntPtr NativeFieldInfoPtr_tooltipTimer;

	private static readonly IntPtr NativeFieldInfoPtr_inventoryShowOverOffset;

	private static readonly IntPtr NativeFieldInfoPtr_scaleFactor;

	private static readonly IntPtr NativeFieldInfoPtr_bgHeightInPixels;

	private static readonly IntPtr NativeFieldInfoPtr_bigTextOrigAnchorPosition;

	private static readonly IntPtr NativeFieldInfoPtr_instance;

	private static readonly IntPtr NativeMethodInfoPtr_FindComponents_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetupItemInfoShowOver_Public_Void_Int32_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShowItemInfoShowOver_Public_Void_Vector3_InventoryKey_String_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_Show_Public_Static_Void_Vector3_InventoryKey_String_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_Show_Public_Static_Void_Vector3_InventoryKey_InventoryItemBase_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerMenuStatusIcon_Public_Virtual_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_IsVisible_Public_Static_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_HideItemInfoShowOver_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_InventoryScrollMoving_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Hide_Public_Static_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_OnMisclick_Public_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Transform showOverParent
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showOverParent);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showOverParent)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe RectTransform bg
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bg);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bg)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe TextMeshProUGUI inventoryShowOverBigText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventoryShowOverBigText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventoryShowOverBigText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI inventoryShowOverSmallText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventoryShowOverSmallText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventoryShowOverSmallText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe static float minScale
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_minScale, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_minScale, (void*)(&num));
		}
	}

	public unsafe static float maxScale
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_maxScale, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_maxScale, (void*)(&num));
		}
	}

	public unsafe static float tooltipTime
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tooltipTime, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tooltipTime, (void*)(&num));
		}
	}

	public unsafe static float tooltipTimer
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tooltipTimer, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tooltipTimer, (void*)(&num));
		}
	}

	public unsafe Vector3 inventoryShowOverOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventoryShowOverOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventoryShowOverOffset)) = vector;
		}
	}

	public unsafe float scaleFactor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleFactor);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleFactor)) = num;
		}
	}

	public unsafe int bgHeightInPixels
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bgHeightInPixels);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bgHeightInPixels)) = num;
		}
	}

	public unsafe Vector3 bigTextOrigAnchorPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bigTextOrigAnchorPosition);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bigTextOrigAnchorPosition)) = vector;
		}
	}

	public unsafe static ShowOverUI instance
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_instance, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<ShowOverUI>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_instance, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)showOverUI));
		}
	}

	static ShowOverUI()
	{
		Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ShowOverUI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr);
		NativeFieldInfoPtr_showOverParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, "showOverParent");
		NativeFieldInfoPtr_bg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, "bg");
		NativeFieldInfoPtr_inventoryShowOverBigText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, "inventoryShowOverBigText");
		NativeFieldInfoPtr_inventoryShowOverSmallText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, "inventoryShowOverSmallText");
		NativeFieldInfoPtr_minScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, "minScale");
		NativeFieldInfoPtr_maxScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, "maxScale");
		NativeFieldInfoPtr_tooltipTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, "tooltipTime");
		NativeFieldInfoPtr_tooltipTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, "tooltipTimer");
		NativeFieldInfoPtr_inventoryShowOverOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, "inventoryShowOverOffset");
		NativeFieldInfoPtr_scaleFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, "scaleFactor");
		NativeFieldInfoPtr_bgHeightInPixels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, "bgHeightInPixels");
		NativeFieldInfoPtr_bigTextOrigAnchorPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, "bigTextOrigAnchorPosition");
		NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, "instance");
		NativeMethodInfoPtr_FindComponents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, 100691438);
		NativeMethodInfoPtr_SetupItemInfoShowOver_Public_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, 100691439);
		NativeMethodInfoPtr_ShowItemInfoShowOver_Public_Void_Vector3_InventoryKey_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, 100691440);
		NativeMethodInfoPtr_Show_Public_Static_Void_Vector3_InventoryKey_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, 100691441);
		NativeMethodInfoPtr_Show_Public_Static_Void_Vector3_InventoryKey_InventoryItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, 100691442);
		NativeMethodInfoPtr_SetPlayerMenuStatusIcon_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, 100691443);
		NativeMethodInfoPtr_IsVisible_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, 100691444);
		NativeMethodInfoPtr_HideItemInfoShowOver_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, 100691445);
		NativeMethodInfoPtr_InventoryScrollMoving_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, 100691446);
		NativeMethodInfoPtr_Hide_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, 100691447);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, 100691448);
		NativeMethodInfoPtr_OnMisclick_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, 100691449);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr, 100691450);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 515162, RefRangeEnd = 515163, XrefRangeStart = 515136, XrefRangeEnd = 515162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FindComponents()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FindComponents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 515182, RefRangeEnd = 515189, XrefRangeStart = 515163, XrefRangeEnd = 515182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetupItemInfoShowOver(int slotSizeInPixels, float scale)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&slotSizeInPixels);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &scale;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetupItemInfoShowOver_Public_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 515298, RefRangeEnd = 515302, XrefRangeStart = 515189, XrefRangeEnd = 515298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowItemInfoShowOver(Vector3 pos, PlayerData.InventoryKey ik, string smallText, string bigText = "")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = (nint)(&pos);
		*(PlayerData.InventoryKey**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &ik;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(smallText);
		*(IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(bigText);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowItemInfoShowOver_Public_Void_Vector3_InventoryKey_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(64)]
	[CachedScanResults(RefRangeStart = 515398, RefRangeEnd = 515462, XrefRangeStart = 515302, XrefRangeEnd = 515398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Show(Vector3 pos, PlayerData.InventoryKey ik, string smallText, string bigText = "")
	{
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = (nint)(&pos);
		*(PlayerData.InventoryKey**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &ik;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(smallText);
		*(IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(bigText);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Show_Public_Static_Void_Vector3_InventoryKey_String_String_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(24)]
	[CachedScanResults(RefRangeStart = 515875, RefRangeEnd = 515899, XrefRangeStart = 515462, XrefRangeEnd = 515875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Show(Vector3 pos, PlayerData.InventoryKey ik, InventoryItemBase dataClass = null)
	{
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&pos);
		*(PlayerData.InventoryKey**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &ik;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dataClass);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Show_Public_Static_Void_Vector3_InventoryKey_InventoryItemBase_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void SetPlayerMenuStatusIcon(bool iconOn)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&iconOn);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_SetPlayerMenuStatusIcon_Public_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 515899, XrefRangeEnd = 515913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsVisible()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsVisible_Public_Static_Boolean_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(17)]
	[CachedScanResults(RefRangeStart = 515935, RefRangeEnd = 515952, XrefRangeStart = 515913, XrefRangeEnd = 515935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HideItemInfoShowOver()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HideItemInfoShowOver_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 515952, XrefRangeEnd = 515953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InventoryScrollMoving()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InventoryScrollMoving_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(137)]
	[CachedScanResults(RefRangeStart = 515966, RefRangeEnd = 516103, XrefRangeStart = 515953, XrefRangeEnd = 515966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Hide()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Hide_Public_Static_Void_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 516103, XrefRangeEnd = 516110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public new unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void OnMisclick()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_OnMisclick_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 516110, XrefRangeEnd = 516120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ShowOverUI()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShowOverUI>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ShowOverUI(IntPtr pointer)
		: base(pointer)
	{
	}
}
