using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishingTournamentUIPrizeContainer : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_trophyGroup;

	private static readonly IntPtr NativeFieldInfoPtr_trophyImage;

	private static readonly IntPtr NativeFieldInfoPtr_rankLabel;

	private static readonly IntPtr NativeFieldInfoPtr_prizeLabel;

	private static readonly IntPtr NativeFieldInfoPtr_defaultFirstPlaceText;

	private static readonly IntPtr NativeFieldInfoPtr_defaultSecondPlaceText;

	private static readonly IntPtr NativeFieldInfoPtr_defaultThirdPlaceText;

	private static readonly IntPtr NativeFieldInfoPtr_defaultOtherPlacesText;

	private static readonly IntPtr NativeMethodInfoPtr_FindOwnComponents_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetupSlot_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateSlot_Public_Void_Int32_Int32_Int32_FishingTournamentType_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe RectTransform trophyGroup
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_trophyGroup);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_trophyGroup)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe Image trophyImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_trophyImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_trophyImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe TextMeshProUGUI rankLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rankLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI prizeLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prizeLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prizeLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe string defaultFirstPlaceText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultFirstPlaceText);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultFirstPlaceText)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string defaultSecondPlaceText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultSecondPlaceText);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultSecondPlaceText)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string defaultThirdPlaceText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultThirdPlaceText);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultThirdPlaceText)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string defaultOtherPlacesText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultOtherPlacesText);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultOtherPlacesText)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	static FishingTournamentUIPrizeContainer()
	{
		Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FishingTournamentUIPrizeContainer");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr);
		NativeFieldInfoPtr_trophyGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr, "trophyGroup");
		NativeFieldInfoPtr_trophyImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr, "trophyImage");
		NativeFieldInfoPtr_rankLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr, "rankLabel");
		NativeFieldInfoPtr_prizeLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr, "prizeLabel");
		NativeFieldInfoPtr_defaultFirstPlaceText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr, "defaultFirstPlaceText");
		NativeFieldInfoPtr_defaultSecondPlaceText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr, "defaultSecondPlaceText");
		NativeFieldInfoPtr_defaultThirdPlaceText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr, "defaultThirdPlaceText");
		NativeFieldInfoPtr_defaultOtherPlacesText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr, "defaultOtherPlacesText");
		NativeMethodInfoPtr_FindOwnComponents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr, 100683136);
		NativeMethodInfoPtr_SetupSlot_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr, 100683137);
		NativeMethodInfoPtr_UpdateSlot_Public_Void_Int32_Int32_Int32_FishingTournamentType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr, 100683138);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr, 100683139);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 362915, RefRangeEnd = 362916, XrefRangeStart = 362882, XrefRangeEnd = 362915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FindOwnComponents()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FindOwnComponents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 362955, RefRangeEnd = 362956, XrefRangeStart = 362916, XrefRangeEnd = 362955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetupSlot()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetupSlot_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 362992, RefRangeEnd = 362994, XrefRangeStart = 362956, XrefRangeEnd = 362992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateSlot(int range1, int range2, int prize, FishingTournamentRules.FishingTournamentType cup)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = (nint)(&range1);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &range2;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &prize;
		*(FishingTournamentRules.FishingTournamentType**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &cup;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateSlot_Public_Void_Int32_Int32_Int32_FishingTournamentType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FishingTournamentUIPrizeContainer()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FishingTournamentUIPrizeContainer>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public FishingTournamentUIPrizeContainer(IntPtr pointer)
		: base(pointer)
	{
	}
}
