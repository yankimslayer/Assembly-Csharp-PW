using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishingTournamentUIFishTypeSlot : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_mainBG;

	private static readonly IntPtr NativeFieldInfoPtr_mainLabel;

	private static readonly IntPtr NativeFieldInfoPtr_itemSlot;

	private static readonly IntPtr NativeFieldInfoPtr_itemImage;

	private static readonly IntPtr NativeFieldInfoPtr_itemShadow;

	private static readonly IntPtr NativeFieldInfoPtr_rankImage;

	private static readonly IntPtr NativeFieldInfoPtr_highlightBorder;

	private static readonly IntPtr NativeFieldInfoPtr_slotWidth;

	private static readonly IntPtr NativeFieldInfoPtr_lightAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_padding;

	private static readonly IntPtr NativeFieldInfoPtr_greenTextColor;

	private static readonly IntPtr NativeFieldInfoPtr_defaultTextColor;

	private static readonly IntPtr NativeFieldInfoPtr_slotHeight;

	private static readonly IntPtr NativeFieldInfoPtr_slotScale;

	private static readonly IntPtr NativeFieldInfoPtr_slotImageScale;

	private static readonly IntPtr NativeFieldInfoPtr_slotOffsetX;

	private static readonly IntPtr NativeFieldInfoPtr_mainLabelOffsetX;

	private static readonly IntPtr NativeFieldInfoPtr_blockSizeMultiplier;

	private static readonly IntPtr NativeFieldInfoPtr_parent;

	private static readonly IntPtr NativeFieldInfoPtr_item;

	private static readonly IntPtr NativeMethodInfoPtr_FindOwnComponents_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetupSlotStaticValues_Public_Static_Single_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetupSlot_Public_Void_FishingTournamentUI_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateSlotAlpha_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateSlotForItem_Public_Void_FishTypes_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateItem_Public_Void_FishTypes_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetFishType_Public_FishTypes_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetTextColors_Private_Void_Color_0;

	private static readonly IntPtr NativeMethodInfoPtr_Highlight_Public_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SlotPressed_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetMyRanking_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Image mainBG
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainBG);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainBG)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe TextMeshProUGUI mainLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe Image itemSlot
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemSlot);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemSlot)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image itemImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image itemShadow
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemShadow);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemShadow)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image rankImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image highlightBorder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_highlightBorder);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_highlightBorder)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe static float slotWidth
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_slotWidth, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_slotWidth, (void*)(&num));
		}
	}

	public unsafe static float lightAlpha
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_lightAlpha, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_lightAlpha, (void*)(&num));
		}
	}

	public unsafe static float padding
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_padding, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_padding, (void*)(&num));
		}
	}

	public unsafe Color greenTextColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_greenTextColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_greenTextColor)) = color;
		}
	}

	public unsafe Color defaultTextColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultTextColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultTextColor)) = color;
		}
	}

	public unsafe static float slotHeight
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_slotHeight, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_slotHeight, (void*)(&num));
		}
	}

	public unsafe static float slotScale
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_slotScale, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_slotScale, (void*)(&num));
		}
	}

	public unsafe static float slotImageScale
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_slotImageScale, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_slotImageScale, (void*)(&num));
		}
	}

	public unsafe static float slotOffsetX
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_slotOffsetX, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_slotOffsetX, (void*)(&num));
		}
	}

	public unsafe static float mainLabelOffsetX
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_mainLabelOffsetX, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_mainLabelOffsetX, (void*)(&num));
		}
	}

	public unsafe static int blockSizeMultiplier
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_blockSizeMultiplier, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_blockSizeMultiplier, (void*)(&num));
		}
	}

	public unsafe FishingTournamentUI parent
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parent);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<FishingTournamentUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parent)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)fishingTournamentUI));
		}
	}

	public unsafe FishingData.FishTypes item
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_item);
			return *(FishingData.FishTypes*)num;
		}
		set
		{
			*(FishingData.FishTypes*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_item)) = fishTypes;
		}
	}

	static FishingTournamentUIFishTypeSlot()
	{
		Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FishingTournamentUIFishTypeSlot");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr);
		NativeFieldInfoPtr_mainBG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "mainBG");
		NativeFieldInfoPtr_mainLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "mainLabel");
		NativeFieldInfoPtr_itemSlot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "itemSlot");
		NativeFieldInfoPtr_itemImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "itemImage");
		NativeFieldInfoPtr_itemShadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "itemShadow");
		NativeFieldInfoPtr_rankImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "rankImage");
		NativeFieldInfoPtr_highlightBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "highlightBorder");
		NativeFieldInfoPtr_slotWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "slotWidth");
		NativeFieldInfoPtr_lightAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "lightAlpha");
		NativeFieldInfoPtr_padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "padding");
		NativeFieldInfoPtr_greenTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "greenTextColor");
		NativeFieldInfoPtr_defaultTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "defaultTextColor");
		NativeFieldInfoPtr_slotHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "slotHeight");
		NativeFieldInfoPtr_slotScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "slotScale");
		NativeFieldInfoPtr_slotImageScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "slotImageScale");
		NativeFieldInfoPtr_slotOffsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "slotOffsetX");
		NativeFieldInfoPtr_mainLabelOffsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "mainLabelOffsetX");
		NativeFieldInfoPtr_blockSizeMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "blockSizeMultiplier");
		NativeFieldInfoPtr_parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "parent");
		NativeFieldInfoPtr_item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, "item");
		NativeMethodInfoPtr_FindOwnComponents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, 100683116);
		NativeMethodInfoPtr_SetupSlotStaticValues_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, 100683117);
		NativeMethodInfoPtr_SetupSlot_Public_Void_FishingTournamentUI_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, 100683118);
		NativeMethodInfoPtr_UpdateSlotAlpha_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, 100683119);
		NativeMethodInfoPtr_UpdateSlotForItem_Public_Void_FishTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, 100683120);
		NativeMethodInfoPtr_UpdateItem_Public_Void_FishTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, 100683121);
		NativeMethodInfoPtr_GetFishType_Public_FishTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, 100683122);
		NativeMethodInfoPtr_SetTextColors_Private_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, 100683123);
		NativeMethodInfoPtr_Highlight_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, 100683124);
		NativeMethodInfoPtr_SlotPressed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, 100683125);
		NativeMethodInfoPtr_SetMyRanking_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, 100683126);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr, 100683127);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 362499, RefRangeEnd = 362500, XrefRangeStart = 362449, XrefRangeEnd = 362499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FindOwnComponents()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FindOwnComponents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 362521, RefRangeEnd = 362522, XrefRangeStart = 362500, XrefRangeEnd = 362521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float SetupSlotStaticValues(float parentScale)
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&parentScale);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetupSlotStaticValues_Public_Static_Single_Single_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 362596, RefRangeEnd = 362597, XrefRangeStart = 362522, XrefRangeEnd = 362596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetupSlot(FishingTournamentUI parentUI)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentUI);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetupSlot_Public_Void_FishingTournamentUI_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(15)]
	[CachedScanResults(RefRangeStart = 287407, RefRangeEnd = 287422, XrefRangeStart = 287407, XrefRangeEnd = 287422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateSlotAlpha(int siblingIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&siblingIndex);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateSlotAlpha_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 362605, RefRangeEnd = 362606, XrefRangeStart = 362597, XrefRangeEnd = 362605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateSlotForItem(FishingData.FishTypes item)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&item);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateSlotForItem_Public_Void_FishTypes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 362646, RefRangeEnd = 362647, XrefRangeStart = 362606, XrefRangeEnd = 362646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateItem(FishingData.FishTypes item)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&item);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateItem_Public_Void_FishTypes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe FishingData.FishTypes GetFishType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishType_Public_FishTypes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FishingData.FishTypes*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetTextColors(Color color)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&color);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetTextColors_Private_Void_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362647, XrefRangeEnd = 362650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Highlight(bool highlight)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&highlight);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Highlight_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362650, XrefRangeEnd = 362656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SlotPressed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SlotPressed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 362673, RefRangeEnd = 362675, XrefRangeStart = 362656, XrefRangeEnd = 362673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetMyRanking(int rank)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&rank);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetMyRanking_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362675, XrefRangeEnd = 362678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FishingTournamentUIFishTypeSlot()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FishingTournamentUIFishTypeSlot>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public FishingTournamentUIFishTypeSlot(IntPtr pointer)
		: base(pointer)
	{
	}
}
