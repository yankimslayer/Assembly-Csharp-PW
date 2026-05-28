using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

public sealed class InventoryItemAddedOrRemoved : Il2CppSystem.MulticastDelegate
{
	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_InventoryKey_0;

	static InventoryItemAddedOrRemoved()
	{
		Il2CppClassPointerStore<InventoryItemAddedOrRemoved>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "InventoryItemAddedOrRemoved");
		NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventoryItemAddedOrRemoved>.NativeClassPtr, 100669923);
		NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventoryItemAddedOrRemoved>.NativeClassPtr, 100669924);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 85799, RefRangeEnd = 85805, XrefRangeStart = 85799, XrefRangeEnd = 85799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe InventoryItemAddedOrRemoved(Il2CppSystem.Object @object, System.IntPtr method)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InventoryItemAddedOrRemoved>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)@object);
		*(System.IntPtr**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &method;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Invoke(PlayerData.InventoryKey ik)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&ik);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public InventoryItemAddedOrRemoved(System.IntPtr pointer)
		: base(pointer)
	{
	}

	public static implicit operator InventoryItemAddedOrRemoved(System.Action<PlayerData.InventoryKey> P_0)
	{
		return DelegateSupport.ConvertDelegate<InventoryItemAddedOrRemoved>((System.Delegate)P_0);
	}

	public static InventoryItemAddedOrRemoved operator +(InventoryItemAddedOrRemoved P_0, InventoryItemAddedOrRemoved P_1)
	{
		return ((Il2CppObjectBase)Il2CppSystem.Delegate.Combine(P_0, P_1)).Cast<InventoryItemAddedOrRemoved>();
	}

	public static InventoryItemAddedOrRemoved operator -(InventoryItemAddedOrRemoved P_0, InventoryItemAddedOrRemoved P_1)
	{
		object obj = Il2CppSystem.Delegate.Remove(P_0, P_1);
		if (obj != null)
		{
			obj = ((Il2CppObjectBase)obj).Cast<InventoryItemAddedOrRemoved>();
		}
		return (InventoryItemAddedOrRemoved)obj;
	}
}
