using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.UI;

public class GameplayUISpecialTimer : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_progress;

	private static readonly IntPtr NativeFieldInfoPtr_progressWarning;

	private static readonly IntPtr NativeFieldInfoPtr_effect;

	private static readonly IntPtr NativeFieldInfoPtr_minProgress;

	private static readonly IntPtr NativeFieldInfoPtr_maxProgress;

	private static readonly IntPtr NativeFieldInfoPtr_progressMultiplier;

	private static readonly IntPtr NativeFieldInfoPtr_effectPlayIntervalSeconds;

	private static readonly IntPtr NativeFieldInfoPtr_effectPlayTime;

	private static readonly IntPtr NativeFieldInfoPtr_hidden;

	private static readonly IntPtr NativeFieldInfoPtr_effectTimer;

	private static readonly IntPtr NativeFieldInfoPtr_effectTotalTimer;

	private static readonly IntPtr NativeFieldInfoPtr_minProgressForWarning;

	private static readonly IntPtr NativeFieldInfoPtr_warningTimerIntervalSeconds;

	private static readonly IntPtr NativeFieldInfoPtr_warningTimer;

	private static readonly IntPtr NativeMethodInfoPtr_SetProgress_Public_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_PlayEffect_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetVisible_Public_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Image progress
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_progress);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_progress)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image progressWarning
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_progressWarning);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_progressWarning)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image effect
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effect);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effect)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe static float minProgress
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_minProgress, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_minProgress, (void*)(&num));
		}
	}

	public unsafe static float maxProgress
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_maxProgress, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_maxProgress, (void*)(&num));
		}
	}

	public unsafe static float progressMultiplier
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_progressMultiplier, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_progressMultiplier, (void*)(&num));
		}
	}

	public unsafe static float effectPlayIntervalSeconds
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_effectPlayIntervalSeconds, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_effectPlayIntervalSeconds, (void*)(&num));
		}
	}

	public unsafe static float effectPlayTime
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_effectPlayTime, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_effectPlayTime, (void*)(&num));
		}
	}

	public unsafe bool hidden
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hidden);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hidden)) = flag;
		}
	}

	public unsafe float effectTimer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectTimer);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectTimer)) = num;
		}
	}

	public unsafe float effectTotalTimer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectTotalTimer);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectTotalTimer)) = num;
		}
	}

	public unsafe static float minProgressForWarning
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_minProgressForWarning, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_minProgressForWarning, (void*)(&num));
		}
	}

	public unsafe static float warningTimerIntervalSeconds
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_warningTimerIntervalSeconds, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_warningTimerIntervalSeconds, (void*)(&num));
		}
	}

	public unsafe float warningTimer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_warningTimer);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_warningTimer)) = num;
		}
	}

	static GameplayUISpecialTimer()
	{
		Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GameplayUISpecialTimer");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr);
		NativeFieldInfoPtr_progress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, "progress");
		NativeFieldInfoPtr_progressWarning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, "progressWarning");
		NativeFieldInfoPtr_effect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, "effect");
		NativeFieldInfoPtr_minProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, "minProgress");
		NativeFieldInfoPtr_maxProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, "maxProgress");
		NativeFieldInfoPtr_progressMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, "progressMultiplier");
		NativeFieldInfoPtr_effectPlayIntervalSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, "effectPlayIntervalSeconds");
		NativeFieldInfoPtr_effectPlayTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, "effectPlayTime");
		NativeFieldInfoPtr_hidden = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, "hidden");
		NativeFieldInfoPtr_effectTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, "effectTimer");
		NativeFieldInfoPtr_effectTotalTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, "effectTotalTimer");
		NativeFieldInfoPtr_minProgressForWarning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, "minProgressForWarning");
		NativeFieldInfoPtr_warningTimerIntervalSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, "warningTimerIntervalSeconds");
		NativeFieldInfoPtr_warningTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, "warningTimer");
		NativeMethodInfoPtr_SetProgress_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, 100683474);
		NativeMethodInfoPtr_PlayEffect_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, 100683475);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, 100683476);
		NativeMethodInfoPtr_SetVisible_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, 100683477);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr, 100683478);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 371271, XrefRangeEnd = 371281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetProgress(float progress)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&progress);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetProgress_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void PlayEffect()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayEffect_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 371281, XrefRangeEnd = 371295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 371309, RefRangeEnd = 371311, XrefRangeStart = 371295, XrefRangeEnd = 371309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetVisible(bool visible)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&visible);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetVisible_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameplayUISpecialTimer()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameplayUISpecialTimer>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public GameplayUISpecialTimer(IntPtr pointer)
		: base(pointer)
	{
	}
}
