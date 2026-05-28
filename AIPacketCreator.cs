using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Kernys.Bson;

public static class AIPacketCreator : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_LoadAIPacketBSON_Public_Static_AIPacketBase_BSONObject_byref_AICommand_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FixedIntToFloat_Public_Static_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ByteArrayToShort_Public_Static_Int16_Il2CppStructArray_1_Byte_byref_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ByteArrayToInt_Public_Static_Int32_Il2CppStructArray_1_Byte_byref_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ByteArrayToLong_Public_Static_Int64_Il2CppStructArray_1_Byte_byref_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ByteArrayToFloat_Public_Static_Single_Il2CppStructArray_1_Byte_byref_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ByteArrayToString_Public_Static_String_Il2CppStructArray_1_Byte_Int32_byref_Int32_0;

	static AIPacketCreator()
	{
		Il2CppClassPointerStore<AIPacketCreator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIPacketCreator");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIPacketCreator>.NativeClassPtr);
		NativeMethodInfoPtr_LoadAIPacketBSON_Public_Static_AIPacketBase_BSONObject_byref_AICommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketCreator>.NativeClassPtr, 100664538);
		NativeMethodInfoPtr_FixedIntToFloat_Public_Static_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketCreator>.NativeClassPtr, 100664539);
		NativeMethodInfoPtr_ByteArrayToShort_Public_Static_Int16_Il2CppStructArray_1_Byte_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketCreator>.NativeClassPtr, 100664540);
		NativeMethodInfoPtr_ByteArrayToInt_Public_Static_Int32_Il2CppStructArray_1_Byte_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketCreator>.NativeClassPtr, 100664541);
		NativeMethodInfoPtr_ByteArrayToLong_Public_Static_Int64_Il2CppStructArray_1_Byte_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketCreator>.NativeClassPtr, 100664542);
		NativeMethodInfoPtr_ByteArrayToFloat_Public_Static_Single_Il2CppStructArray_1_Byte_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketCreator>.NativeClassPtr, 100664543);
		NativeMethodInfoPtr_ByteArrayToString_Public_Static_String_Il2CppStructArray_1_Byte_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketCreator>.NativeClassPtr, 100664544);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 11617, RefRangeEnd = 11618, XrefRangeStart = 11558, XrefRangeEnd = 11617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AIPacketBase LoadAIPacketBSON(BSONObject aiPacketBSON, out AICommand commandType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)aiPacketBSON);
		*(void**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref commandType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadAIPacketBSON_Public_Static_AIPacketBase_BSONObject_byref_AICommand_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AIPacketBase>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe static float FixedIntToFloat(int original)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&original);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FixedIntToFloat_Public_Static_Single_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static short ByteArrayToShort(Il2CppStructArray<byte> rawData, ref int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rawData);
		*(void**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ByteArrayToShort_Public_Static_Int16_Il2CppStructArray_1_Byte_byref_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(short*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static int ByteArrayToInt(Il2CppStructArray<byte> rawData, ref int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rawData);
		*(void**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ByteArrayToInt_Public_Static_Int32_Il2CppStructArray_1_Byte_byref_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static long ByteArrayToLong(Il2CppStructArray<byte> rawData, ref int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rawData);
		*(void**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ByteArrayToLong_Public_Static_Int64_Il2CppStructArray_1_Byte_byref_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static float ByteArrayToFloat(Il2CppStructArray<byte> rawData, ref int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rawData);
		*(void**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ByteArrayToFloat_Public_Static_Single_Il2CppStructArray_1_Byte_byref_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 11618, XrefRangeEnd = 11619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string ByteArrayToString(Il2CppStructArray<byte> rawData, int stringLength, ref int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rawData);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &stringLength;
		*(void**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ByteArrayToString_Public_Static_String_Il2CppStructArray_1_Byte_Int32_byref_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public AIPacketCreator(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
