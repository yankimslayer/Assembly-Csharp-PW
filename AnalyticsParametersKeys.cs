using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public class AnalyticsParametersKeys : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_devtodevBlacklistedParameters;

	private static readonly System.IntPtr NativeFieldInfoPtr_firebaseBlacklistedParameters;

	public unsafe static HashSet<string> devtodevBlacklistedParameters
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_devtodevBlacklistedParameters, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_devtodevBlacklistedParameters, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)hashSet));
		}
	}

	public unsafe static HashSet<string> firebaseBlacklistedParameters
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_firebaseBlacklistedParameters, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_firebaseBlacklistedParameters, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)hashSet));
		}
	}

	static AnalyticsParametersKeys()
	{
		Il2CppClassPointerStore<AnalyticsParametersKeys>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AnalyticsParametersKeys");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnalyticsParametersKeys>.NativeClassPtr);
		NativeFieldInfoPtr_devtodevBlacklistedParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsParametersKeys>.NativeClassPtr, "devtodevBlacklistedParameters");
		NativeFieldInfoPtr_firebaseBlacklistedParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsParametersKeys>.NativeClassPtr, "firebaseBlacklistedParameters");
	}

	public AnalyticsParametersKeys(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
