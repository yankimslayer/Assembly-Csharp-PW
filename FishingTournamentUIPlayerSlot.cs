using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishingTournamentUIPlayerSlot : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_mainBG;

	private static readonly IntPtr NativeFieldInfoPtr_rankImage;

	private static readonly IntPtr NativeFieldInfoPtr_catchesIcon;

	private static readonly IntPtr NativeFieldInfoPtr_playerRankAndNameLabel;

	private static readonly IntPtr NativeFieldInfoPtr_caughtTimeLabel;

	private static readonly IntPtr NativeFieldInfoPtr_weightLabel;

	private static readonly IntPtr NativeFieldInfoPtr_slotWidth;

	private static readonly IntPtr NativeFieldInfoPtr_lightAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_padding;

	private static readonly IntPtr NativeFieldInfoPtr_defaultRankAndNameText;

	private static readonly IntPtr NativeFieldInfoPtr_noRankAndNameText;

	private static readonly IntPtr NativeFieldInfoPtr_maxRankAndNameText;

	private static readonly IntPtr NativeFieldInfoPtr_defaultCaughtTimeDaysText;

	private static readonly IntPtr NativeFieldInfoPtr_defaultCaughtTimeHoursText;

	private static readonly IntPtr NativeFieldInfoPtr_defaultCaughtTimeMinutesText;

	private static readonly IntPtr NativeFieldInfoPtr_defaultCatchesText;

	private static readonly IntPtr NativeFieldInfoPtr_defaultScoreText;

	private static readonly IntPtr NativeFieldInfoPtr_defaultWeightText;

	private static readonly IntPtr NativeFieldInfoPtr_greenTextColor;

	private static readonly IntPtr NativeFieldInfoPtr_defaultTextColor;

	private static readonly IntPtr NativeFieldInfoPtr_parent;

	private static readonly IntPtr NativeFieldInfoPtr_record;

	private static readonly IntPtr NativeFieldInfoPtr_entry;

	private static readonly IntPtr NativeMethodInfoPtr_FindOwnComponents_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetupSlot_Public_Void_FishingTournamentUI_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateSlotAlpha_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateSlot_Public_Void_FishRecord_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateSlot_Public_Void_TournamentEntry_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetTextColors_Private_Void_Color_0;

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

	public unsafe Image catchesIcon
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_catchesIcon);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_catchesIcon)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe TextMeshProUGUI playerRankAndNameLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRankAndNameLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRankAndNameLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI caughtTimeLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_caughtTimeLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_caughtTimeLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI weightLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weightLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weightLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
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

	public unsafe static string defaultRankAndNameText
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultRankAndNameText, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultRankAndNameText, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string noRankAndNameText
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_noRankAndNameText, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_noRankAndNameText, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string maxRankAndNameText
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_maxRankAndNameText, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_maxRankAndNameText, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string defaultCaughtTimeDaysText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultCaughtTimeDaysText);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultCaughtTimeDaysText)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string defaultCaughtTimeHoursText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultCaughtTimeHoursText);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultCaughtTimeHoursText)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string defaultCaughtTimeMinutesText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultCaughtTimeMinutesText);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultCaughtTimeMinutesText)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string defaultCatchesText
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCatchesText, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCatchesText, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string defaultScoreText
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultScoreText, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultScoreText, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string defaultWeightText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultWeightText);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultWeightText)), IL2CPP.ManagedStringToIl2Cpp(text));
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

	public unsafe FishingTournamentUI.FishRecord record
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_record);
			return new FishingTournamentUI.FishRecord(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<FishingTournamentUI.FishRecord>.NativeClassPtr, (IntPtr)num));
		}
		set
		{
			// IL cpblk instruction
			Unsafe.CopyBlock((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_record), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)fishRecord)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<FishingTournamentUI.FishRecord>.NativeClassPtr, ref *(uint*)null));
		}
	}

	public unsafe FishingTournamentUI.TournamentEntry entry
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entry);
			return new FishingTournamentUI.TournamentEntry(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<FishingTournamentUI.TournamentEntry>.NativeClassPtr, (IntPtr)num));
		}
		set
		{
			// IL cpblk instruction
			Unsafe.CopyBlock((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entry), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tournamentEntry)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<FishingTournamentUI.TournamentEntry>.NativeClassPtr, ref *(uint*)null));
		}
	}

	static FishingTournamentUIPlayerSlot()
	{
		Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FishingTournamentUIPlayerSlot");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr);
		NativeFieldInfoPtr_mainBG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "mainBG");
		NativeFieldInfoPtr_rankImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "rankImage");
		NativeFieldInfoPtr_catchesIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "catchesIcon");
		NativeFieldInfoPtr_playerRankAndNameLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "playerRankAndNameLabel");
		NativeFieldInfoPtr_caughtTimeLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "caughtTimeLabel");
		NativeFieldInfoPtr_weightLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "weightLabel");
		NativeFieldInfoPtr_slotWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "slotWidth");
		NativeFieldInfoPtr_lightAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "lightAlpha");
		NativeFieldInfoPtr_padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "padding");
		NativeFieldInfoPtr_defaultRankAndNameText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "defaultRankAndNameText");
		NativeFieldInfoPtr_noRankAndNameText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "noRankAndNameText");
		NativeFieldInfoPtr_maxRankAndNameText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "maxRankAndNameText");
		NativeFieldInfoPtr_defaultCaughtTimeDaysText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "defaultCaughtTimeDaysText");
		NativeFieldInfoPtr_defaultCaughtTimeHoursText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "defaultCaughtTimeHoursText");
		NativeFieldInfoPtr_defaultCaughtTimeMinutesText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "defaultCaughtTimeMinutesText");
		NativeFieldInfoPtr_defaultCatchesText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "defaultCatchesText");
		NativeFieldInfoPtr_defaultScoreText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "defaultScoreText");
		NativeFieldInfoPtr_defaultWeightText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "defaultWeightText");
		NativeFieldInfoPtr_greenTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "greenTextColor");
		NativeFieldInfoPtr_defaultTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "defaultTextColor");
		NativeFieldInfoPtr_parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "parent");
		NativeFieldInfoPtr_record = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "record");
		NativeFieldInfoPtr_entry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, "entry");
		NativeMethodInfoPtr_FindOwnComponents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, 100683129);
		NativeMethodInfoPtr_SetupSlot_Public_Void_FishingTournamentUI_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, 100683130);
		NativeMethodInfoPtr_UpdateSlotAlpha_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, 100683131);
		NativeMethodInfoPtr_UpdateSlot_Public_Void_FishRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, 100683132);
		NativeMethodInfoPtr_UpdateSlot_Public_Void_TournamentEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, 100683133);
		NativeMethodInfoPtr_SetTextColors_Private_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, 100683134);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr, 100683135);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 362749, RefRangeEnd = 362751, XrefRangeStart = 362678, XrefRangeEnd = 362749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FindOwnComponents()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FindOwnComponents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 362752, RefRangeEnd = 362754, XrefRangeStart = 362751, XrefRangeEnd = 362752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 362811, RefRangeEnd = 362813, XrefRangeStart = 362754, XrefRangeEnd = 362811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateSlot(FishingTournamentUI.FishRecord record)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)record));
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateSlot_Public_Void_FishRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 362877, RefRangeEnd = 362879, XrefRangeStart = 362813, XrefRangeEnd = 362877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateSlot(FishingTournamentUI.TournamentEntry entry)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)entry));
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateSlot_Public_Void_TournamentEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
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
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 362879, XrefRangeEnd = 362882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FishingTournamentUIPlayerSlot()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FishingTournamentUIPlayerSlot>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public FishingTournamentUIPlayerSlot(IntPtr pointer)
		: base(pointer)
	{
	}
}
