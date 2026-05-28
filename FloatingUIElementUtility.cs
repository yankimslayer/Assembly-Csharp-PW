using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

public static class FloatingUIElementUtility : Il2CppSystem.Object
{
	public sealed class ZoomLevelChanged : Il2CppSystem.MulticastDelegate
	{
		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;

		static ZoomLevelChanged()
		{
			Il2CppClassPointerStore<ZoomLevelChanged>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, "ZoomLevelChanged");
			NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoomLevelChanged>.NativeClassPtr, 100665834);
			NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoomLevelChanged>.NativeClassPtr, 100665835);
		}

		[CallerCount(655)]
		[CachedScanResults(RefRangeStart = 1673, RefRangeEnd = 2328, XrefRangeStart = 1673, XrefRangeEnd = 2328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ZoomLevelChanged(Il2CppSystem.Object @object, System.IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZoomLevelChanged>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)@object);
			*(System.IntPtr**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &method;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 2332, RefRangeEnd = 2333, XrefRangeStart = 2332, XrefRangeEnd = 2333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public ZoomLevelChanged(System.IntPtr pointer)
			: base(pointer)
		{
		}

		public static implicit operator ZoomLevelChanged(System.Action P_0)
		{
			return DelegateSupport.ConvertDelegate<ZoomLevelChanged>((System.Delegate)P_0);
		}

		public static ZoomLevelChanged operator +(ZoomLevelChanged P_0, ZoomLevelChanged P_1)
		{
			return ((Il2CppObjectBase)Il2CppSystem.Delegate.Combine(P_0, P_1)).Cast<ZoomLevelChanged>();
		}

		public static ZoomLevelChanged operator -(ZoomLevelChanged P_0, ZoomLevelChanged P_1)
		{
			object obj = Il2CppSystem.Delegate.Remove(P_0, P_1);
			if (obj != null)
			{
				obj = ((Il2CppObjectBase)obj).Cast<ZoomLevelChanged>();
			}
			return (ZoomLevelChanged)obj;
		}
	}

	public enum FloatTextTypes
	{
		Default,
		Trees,
		SpeechBubbles,
		Buttons,
		PlayerName,
		ShowOver,
		FishStrikes,
		AIEnemySpawnEffectAnimation,
		FloatTextTypes_Count
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_widthInPixels;

	private static readonly System.IntPtr NativeFieldInfoPtr_heightInPixels;

	private static readonly System.IntPtr NativeFieldInfoPtr_halfWidthInPixels;

	private static readonly System.IntPtr NativeFieldInfoPtr_halfHeightInPixels;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_offsetWithZoom;

	private static readonly System.IntPtr NativeFieldInfoPtr_textZoomScale;

	private static readonly System.IntPtr NativeFieldInfoPtr_furthestZoom;

	private static readonly System.IntPtr NativeFieldInfoPtr_normalZoom;

	private static readonly System.IntPtr NativeFieldInfoPtr_nearestZoom;

	private static readonly System.IntPtr NativeFieldInfoPtr_zoomLevelChangedEvent;

	private static readonly System.IntPtr NativeFieldInfoPtr_floatTextFactors;

	private static readonly System.IntPtr NativeMethodInfoPtr_Init_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_add_zoomLevelChangedEvent_Private_Static_add_Void_ZoomLevelChanged_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_remove_zoomLevelChangedEvent_Private_Static_rem_Void_ZoomLevelChanged_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetupForNewResolution_Public_Static_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InvokeZoomChangeEvents_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddZoomLevelChangedEvent_Public_Static_Void_ZoomLevelChanged_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearZoomLevelChangedEvents_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetTextZoomScale_Public_Static_Void_Single_Single_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTextZoomScale_Public_Static_Single_FloatTextTypes_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetZoomOffsetFactor_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFloatingUIAbsoluteLocalPos_Public_Static_Vector3_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFloatingUILocalPos_Public_Static_Vector3_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFloatingUILocalPosFishStrikes_Public_Static_Vector3_Vector3_0;

	public unsafe static int widthInPixels
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_widthInPixels, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_widthInPixels, (void*)(&num));
		}
	}

	public unsafe static int heightInPixels
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_heightInPixels, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_heightInPixels, (void*)(&num));
		}
	}

	public unsafe static int halfWidthInPixels
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_halfWidthInPixels, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_halfWidthInPixels, (void*)(&num));
		}
	}

	public unsafe static int halfHeightInPixels
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_halfHeightInPixels, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_halfHeightInPixels, (void*)(&num));
		}
	}

	public unsafe static Vector3 defaultOffset
	{
		get
		{
			Unsafe.SkipInit(out Vector3 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultOffset, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultOffset, (void*)(&vector));
		}
	}

	public unsafe static float offsetWithZoom
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_offsetWithZoom, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_offsetWithZoom, (void*)(&num));
		}
	}

	public unsafe static float textZoomScale
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_textZoomScale, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_textZoomScale, (void*)(&num));
		}
	}

	public unsafe static float furthestZoom
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_furthestZoom, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_furthestZoom, (void*)(&num));
		}
	}

	public unsafe static float normalZoom
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_normalZoom, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_normalZoom, (void*)(&num));
		}
	}

	public unsafe static float nearestZoom
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_nearestZoom, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_nearestZoom, (void*)(&num));
		}
	}

	public unsafe static ZoomLevelChanged zoomLevelChangedEvent
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_zoomLevelChangedEvent, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<ZoomLevelChanged>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_zoomLevelChangedEvent, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)zoomLevelChanged));
		}
	}

	public unsafe static Il2CppObjectBase floatTextFactors
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_floatTextFactors, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_floatTextFactors, (void*)IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	static FloatingUIElementUtility()
	{
		Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FloatingUIElementUtility");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr);
		NativeFieldInfoPtr_widthInPixels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, "widthInPixels");
		NativeFieldInfoPtr_heightInPixels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, "heightInPixels");
		NativeFieldInfoPtr_halfWidthInPixels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, "halfWidthInPixels");
		NativeFieldInfoPtr_halfHeightInPixels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, "halfHeightInPixels");
		NativeFieldInfoPtr_defaultOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, "defaultOffset");
		NativeFieldInfoPtr_offsetWithZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, "offsetWithZoom");
		NativeFieldInfoPtr_textZoomScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, "textZoomScale");
		NativeFieldInfoPtr_furthestZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, "furthestZoom");
		NativeFieldInfoPtr_normalZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, "normalZoom");
		NativeFieldInfoPtr_nearestZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, "nearestZoom");
		NativeFieldInfoPtr_zoomLevelChangedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, "zoomLevelChangedEvent");
		NativeFieldInfoPtr_floatTextFactors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, "floatTextFactors");
		NativeMethodInfoPtr_Init_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, 100665820);
		NativeMethodInfoPtr_add_zoomLevelChangedEvent_Private_Static_add_Void_ZoomLevelChanged_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, 100665821);
		NativeMethodInfoPtr_remove_zoomLevelChangedEvent_Private_Static_rem_Void_ZoomLevelChanged_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, 100665822);
		NativeMethodInfoPtr_SetupForNewResolution_Public_Static_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, 100665823);
		NativeMethodInfoPtr_InvokeZoomChangeEvents_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, 100665824);
		NativeMethodInfoPtr_AddZoomLevelChangedEvent_Public_Static_Void_ZoomLevelChanged_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, 100665825);
		NativeMethodInfoPtr_ClearZoomLevelChangedEvents_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, 100665826);
		NativeMethodInfoPtr_SetTextZoomScale_Public_Static_Void_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, 100665827);
		NativeMethodInfoPtr_GetTextZoomScale_Public_Static_Single_FloatTextTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, 100665828);
		NativeMethodInfoPtr_SetZoomOffsetFactor_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, 100665829);
		NativeMethodInfoPtr_GetFloatingUIAbsoluteLocalPos_Public_Static_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, 100665830);
		NativeMethodInfoPtr_GetFloatingUILocalPos_Public_Static_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, 100665831);
		NativeMethodInfoPtr_GetFloatingUILocalPosFishStrikes_Public_Static_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatingUIElementUtility>.NativeClassPtr, 100665832);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29430, XrefRangeEnd = 29455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Init()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[SpecialName]
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29455, XrefRangeEnd = 29465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void add_zoomLevelChangedEvent(ZoomLevelChanged value)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_add_zoomLevelChangedEvent_Private_Static_add_Void_ZoomLevelChanged_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[SpecialName]
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 29475, RefRangeEnd = 29476, XrefRangeStart = 29465, XrefRangeEnd = 29475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void remove_zoomLevelChangedEvent(ZoomLevelChanged value)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_remove_zoomLevelChangedEvent_Private_Static_rem_Void_ZoomLevelChanged_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 29483, RefRangeEnd = 29484, XrefRangeStart = 29476, XrefRangeEnd = 29483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetupForNewResolution(int w, int h)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&w);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &h;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetupForNewResolution_Public_Static_Void_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29484, XrefRangeEnd = 29488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InvokeZoomChangeEvents()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InvokeZoomChangeEvents_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 29501, RefRangeEnd = 29504, XrefRangeStart = 29488, XrefRangeEnd = 29501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddZoomLevelChangedEvent(ZoomLevelChanged evt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddZoomLevelChangedEvent_Public_Static_Void_ZoomLevelChanged_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 29518, RefRangeEnd = 29519, XrefRangeStart = 29504, XrefRangeEnd = 29518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearZoomLevelChangedEvents()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearZoomLevelChangedEvents_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 29529, RefRangeEnd = 29532, XrefRangeStart = 29519, XrefRangeEnd = 29529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetTextZoomScale(float furthestZoom, float normalZoom, float nearestZoom, float currentZoom)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&furthestZoom);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &normalZoom;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &nearestZoom;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &currentZoom;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetTextZoomScale_Public_Static_Void_Single_Single_Single_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 29546, RefRangeEnd = 29556, XrefRangeStart = 29532, XrefRangeEnd = 29546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetTextZoomScale(FloatTextTypes type = FloatTextTypes.Default)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTextZoomScale_Public_Static_Single_FloatTextTypes_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 29571, RefRangeEnd = 29572, XrefRangeStart = 29556, XrefRangeEnd = 29571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetZoomOffsetFactor()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetZoomOffsetFactor_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 29585, RefRangeEnd = 29588, XrefRangeStart = 29572, XrefRangeEnd = 29585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector3 GetFloatingUIAbsoluteLocalPos(Vector3 realWorldPosition)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&realWorldPosition);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFloatingUIAbsoluteLocalPos_Public_Static_Vector3_Vector3_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 29601, RefRangeEnd = 29613, XrefRangeStart = 29588, XrefRangeEnd = 29601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector3 GetFloatingUILocalPos(Vector3 realWorldPosition)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&realWorldPosition);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFloatingUILocalPos_Public_Static_Vector3_Vector3_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 29622, RefRangeEnd = 29626, XrefRangeStart = 29613, XrefRangeEnd = 29622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector3 GetFloatingUILocalPosFishStrikes(Vector3 realWorldPosition)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&realWorldPosition);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFloatingUILocalPosFishStrikes_Public_Static_Vector3_Vector3_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public FloatingUIElementUtility(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
