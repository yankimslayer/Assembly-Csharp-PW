using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

public static class PositionConversions : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_ConvertWorldPointToMapPoint_Public_Static_Vector2i_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConvertMapPointToWorldPoint_Public_Static_Void_Vector2i_byref_Single_byref_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConvertPlayersWorldPointToMapPoint_Public_Static_Vector2i_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConvertPlayersWorldPointToMapPointFromFeet_Public_Static_Vector2i_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConvertPlayersWorldPointToAccurateMapPointFromFeetForAI_Public_Static_Void_Single_Single_byref_Single_byref_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConvertAIEnemyWorldPointToMapPoint_Public_Static_Vector2i_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConvertAIPetWorldPointToMapPoint_Public_Static_Vector2i_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConvertCollectablePosToMapPoint_Public_Static_Vector2i_Single_Single_0;

	static PositionConversions()
	{
		Il2CppClassPointerStore<PositionConversions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PositionConversions");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PositionConversions>.NativeClassPtr);
		NativeMethodInfoPtr_ConvertWorldPointToMapPoint_Public_Static_Vector2i_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionConversions>.NativeClassPtr, 100678257);
		NativeMethodInfoPtr_ConvertMapPointToWorldPoint_Public_Static_Void_Vector2i_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionConversions>.NativeClassPtr, 100678258);
		NativeMethodInfoPtr_ConvertPlayersWorldPointToMapPoint_Public_Static_Vector2i_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionConversions>.NativeClassPtr, 100678259);
		NativeMethodInfoPtr_ConvertPlayersWorldPointToMapPointFromFeet_Public_Static_Vector2i_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionConversions>.NativeClassPtr, 100678260);
		NativeMethodInfoPtr_ConvertPlayersWorldPointToAccurateMapPointFromFeetForAI_Public_Static_Void_Single_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionConversions>.NativeClassPtr, 100678261);
		NativeMethodInfoPtr_ConvertAIEnemyWorldPointToMapPoint_Public_Static_Vector2i_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionConversions>.NativeClassPtr, 100678262);
		NativeMethodInfoPtr_ConvertAIPetWorldPointToMapPoint_Public_Static_Vector2i_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionConversions>.NativeClassPtr, 100678263);
		NativeMethodInfoPtr_ConvertCollectablePosToMapPoint_Public_Static_Vector2i_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PositionConversions>.NativeClassPtr, 100678264);
	}

	[CallerCount(60)]
	[CachedScanResults(RefRangeStart = 259164, RefRangeEnd = 259224, XrefRangeStart = 259160, XrefRangeEnd = 259164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector2i ConvertWorldPointToMapPoint(float x, float y)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConvertWorldPointToMapPoint_Public_Static_Vector2i_Single_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 259229, RefRangeEnd = 259230, XrefRangeStart = 259224, XrefRangeEnd = 259229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ConvertMapPointToWorldPoint(Vector2i mapPoint, out float x, out float y)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&mapPoint);
		*(void**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref x);
		*(void**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref y);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConvertMapPointToWorldPoint_Public_Static_Void_Vector2i_byref_Single_byref_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 259235, RefRangeEnd = 259237, XrefRangeStart = 259230, XrefRangeEnd = 259235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector2i ConvertPlayersWorldPointToMapPoint(float x, float y)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConvertPlayersWorldPointToMapPoint_Public_Static_Vector2i_Single_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259237, XrefRangeEnd = 259242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector2i ConvertPlayersWorldPointToMapPointFromFeet(float x, float y)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConvertPlayersWorldPointToMapPointFromFeet_Public_Static_Vector2i_Single_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 259247, RefRangeEnd = 259249, XrefRangeStart = 259242, XrefRangeEnd = 259247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ConvertPlayersWorldPointToAccurateMapPointFromFeetForAI(float x, float y, out float mapPointX, out float mapPointY)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&x);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		*(void**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref mapPointX);
		*(void**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref mapPointY);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConvertPlayersWorldPointToAccurateMapPointFromFeetForAI_Public_Static_Void_Single_Single_byref_Single_byref_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259249, XrefRangeEnd = 259250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector2i ConvertAIEnemyWorldPointToMapPoint(float x, float y)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConvertAIEnemyWorldPointToMapPoint_Public_Static_Vector2i_Single_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector2i ConvertAIPetWorldPointToMapPoint(float x, float y)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConvertAIPetWorldPointToMapPoint_Public_Static_Vector2i_Single_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 259255, RefRangeEnd = 259260, XrefRangeStart = 259250, XrefRangeEnd = 259255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector2i ConvertCollectablePosToMapPoint(float x, float y)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConvertCollectablePosToMapPoint_Public_Static_Vector2i_Single_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public PositionConversions(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
