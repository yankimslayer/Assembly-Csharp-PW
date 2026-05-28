using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

public sealed class InventoryItemAmountChanged : Il2CppSystem.MulticastDelegate
{
	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_InventoryKey_Int16_Int32_0;

	static InventoryItemAmountChanged()
	{
		Il2CppClassPointerStore<InventoryItemAmountChanged>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "InventoryItemAmountChanged");
		NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventoryItemAmountChanged>.NativeClassPtr, 100669921);
		NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_InventoryKey_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventoryItemAmountChanged>.NativeClassPtr, 100669922);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 85789, RefRangeEnd = 85798, XrefRangeStart = 85789, XrefRangeEnd = 85789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe InventoryItemAmountChanged(Il2CppSystem.Object @object, System.IntPtr method)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InventoryItemAmountChanged>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)@object);
		*(System.IntPtr**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &method;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 85798, RefRangeEnd = 85799, XrefRangeStart = 85798, XrefRangeEnd = 85798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Invoke(PlayerData.InventoryKey ik, short newAmount, int difference)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&ik);
		*(short**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &newAmount;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &difference;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_InventoryKey_Int16_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public InventoryItemAmountChanged(System.IntPtr pointer)
		: base(pointer)
	{
	}

	public static implicit operator InventoryItemAmountChanged(System.Action<PlayerData.InventoryKey, short, int> P_0)
	{
		return DelegateSupport.ConvertDelegate<InventoryItemAmountChanged>((System.Delegate)P_0);
	}

	public static InventoryItemAmountChanged operator +(InventoryItemAmountChanged P_0, InventoryItemAmountChanged P_1)
	{
		return ((Il2CppObjectBase)Il2CppSystem.Delegate.Combine(P_0, P_1)).Cast<InventoryItemAmountChanged>();
	}

	public static InventoryItemAmountChanged operator -(InventoryItemAmountChanged P_0, InventoryItemAmountChanged P_1)
	{
		object obj = Il2CppSystem.Delegate.Remove(P_0, P_1);
		if (obj != null)
		{
			obj = ((Il2CppObjectBase)obj).Cast<InventoryItemAmountChanged>();
		}
		return (InventoryItemAmountChanged)obj;
	}
}
