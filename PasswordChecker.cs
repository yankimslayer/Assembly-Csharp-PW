using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class PasswordChecker : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_minPasswordLength;

	private static readonly System.IntPtr NativeFieldInfoPtr_maxPasswordLength;

	private static readonly System.IntPtr NativeFieldInfoPtr_forbiddenPasswords;

	private static readonly System.IntPtr NativeFieldInfoPtr_passwordCantContain;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsPasswordRareEnough_Public_Static_Boolean_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Validate_Public_Static_NameValidity_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetErrorMessage_Public_Static_String_NameValidity_0;

	public unsafe static int minPasswordLength
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_minPasswordLength, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_minPasswordLength, (void*)(&num));
		}
	}

	public unsafe static int maxPasswordLength
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_maxPasswordLength, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_maxPasswordLength, (void*)(&num));
		}
	}

	public unsafe static Il2CppStringArray forbiddenPasswords
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_forbiddenPasswords, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_forbiddenPasswords, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStringArray passwordCantContain
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_passwordCantContain, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_passwordCantContain, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static PasswordChecker()
	{
		Il2CppClassPointerStore<PasswordChecker>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PasswordChecker");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PasswordChecker>.NativeClassPtr);
		NativeFieldInfoPtr_minPasswordLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordChecker>.NativeClassPtr, "minPasswordLength");
		NativeFieldInfoPtr_maxPasswordLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordChecker>.NativeClassPtr, "maxPasswordLength");
		NativeFieldInfoPtr_forbiddenPasswords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordChecker>.NativeClassPtr, "forbiddenPasswords");
		NativeFieldInfoPtr_passwordCantContain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordChecker>.NativeClassPtr, "passwordCantContain");
		NativeMethodInfoPtr_IsPasswordRareEnough_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PasswordChecker>.NativeClassPtr, 100675988);
		NativeMethodInfoPtr_Validate_Public_Static_NameValidity_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PasswordChecker>.NativeClassPtr, 100675989);
		NativeMethodInfoPtr_GetErrorMessage_Public_Static_String_NameValidity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PasswordChecker>.NativeClassPtr, 100675990);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 192071, RefRangeEnd = 192072, XrefRangeStart = 192048, XrefRangeEnd = 192071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsPasswordRareEnough(string password)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(password);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsPasswordRareEnough_Public_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 192094, RefRangeEnd = 192098, XrefRangeStart = 192072, XrefRangeEnd = 192094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NameValidity Validate(string password)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(password);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Validate_Public_Static_NameValidity_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(NameValidity*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 192132, RefRangeEnd = 192135, XrefRangeStart = 192098, XrefRangeEnd = 192132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetErrorMessage(NameValidity nameValidity)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&nameValidity);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetErrorMessage_Public_Static_String_NameValidity_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public PasswordChecker(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
