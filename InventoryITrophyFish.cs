using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class InventoryITrophyFish : Il2CppObjectBase
{
	private static readonly IntPtr NativeMethodInfoPtr_GetFormattedPlayerName_Public_Abstract_Virtual_New_String_0;

	static InventoryITrophyFish()
	{
		Il2CppClassPointerStore<InventoryITrophyFish>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "InventoryITrophyFish");
		NativeMethodInfoPtr_GetFormattedPlayerName_Public_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventoryITrophyFish>.NativeClassPtr, 100673274);
	}

	[CallerCount(0)]
	public unsafe virtual string GetFormattedPlayerName()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetFormattedPlayerName_Public_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public InventoryITrophyFish(IntPtr pointer)
		: base(pointer)
	{
	}
}
