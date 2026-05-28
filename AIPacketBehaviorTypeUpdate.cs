using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class AIPacketBehaviorTypeUpdate : AIPacketBase
{
	private static readonly IntPtr NativeFieldInfoPtr_behaviorTimestampInTicks;

	private static readonly IntPtr NativeFieldInfoPtr_newBehaviorTypeIndex;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_Int16_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetBehaviorStartTimestampInTicks_Public_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetBehaviorTypeIndex_Public_Int16_0;

	public unsafe long behaviorTimestampInTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_behaviorTimestampInTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_behaviorTimestampInTicks)) = num;
		}
	}

	public unsafe short newBehaviorTypeIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newBehaviorTypeIndex);
			return *(short*)num;
		}
		set
		{
			*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newBehaviorTypeIndex)) = num;
		}
	}

	static AIPacketBehaviorTypeUpdate()
	{
		Il2CppClassPointerStore<AIPacketBehaviorTypeUpdate>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIPacketBehaviorTypeUpdate");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIPacketBehaviorTypeUpdate>.NativeClassPtr);
		NativeFieldInfoPtr_behaviorTimestampInTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPacketBehaviorTypeUpdate>.NativeClassPtr, "behaviorTimestampInTicks");
		NativeFieldInfoPtr_newBehaviorTypeIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPacketBehaviorTypeUpdate>.NativeClassPtr, "newBehaviorTypeIndex");
		NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketBehaviorTypeUpdate>.NativeClassPtr, 100664574);
		NativeMethodInfoPtr_GetBehaviorStartTimestampInTicks_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketBehaviorTypeUpdate>.NativeClassPtr, 100664575);
		NativeMethodInfoPtr_GetBehaviorTypeIndex_Public_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketBehaviorTypeUpdate>.NativeClassPtr, 100664576);
	}

	[CallerCount(0)]
	public unsafe AIPacketBehaviorTypeUpdate(int id, long timestamp, short newTypeIndex)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AIPacketBehaviorTypeUpdate>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&id);
		*(long**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &timestamp;
		*(short**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &newTypeIndex;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(732)]
	[CachedScanResults(RefRangeStart = 6355, RefRangeEnd = 7087, XrefRangeStart = 6355, XrefRangeEnd = 7087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe long GetBehaviorStartTimestampInTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBehaviorStartTimestampInTicks_Public_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe short GetBehaviorTypeIndex()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBehaviorTypeIndex_Public_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(short*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public AIPacketBehaviorTypeUpdate(IntPtr pointer)
		: base(pointer)
	{
	}
}
