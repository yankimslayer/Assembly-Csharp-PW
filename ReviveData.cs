using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

public class ReviveData : Il2CppSystem.Object
{
	public enum LayerType
	{
		BlockWater,
		Block,
		BackgroundBlock,
		BlockWiring
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_position;

	private static readonly System.IntPtr NativeFieldInfoPtr_healTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_type;

	private static readonly System.IntPtr NativeFieldInfoPtr_healTimeStr;

	private static readonly System.IntPtr NativeFieldInfoPtr_typeStr;

	private static readonly System.IntPtr NativeFieldInfoPtr_positionXStr;

	private static readonly System.IntPtr NativeFieldInfoPtr_positionYStr;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector2i_DateTime_LayerType_0;

	public unsafe Vector2i position
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_position);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_position)) = vector2i;
		}
	}

	public unsafe Il2CppSystem.DateTime healTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_healTime);
			return *(Il2CppSystem.DateTime*)num;
		}
		set
		{
			*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_healTime)) = dateTime;
		}
	}

	public unsafe LayerType type
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_type);
			return *(LayerType*)num;
		}
		set
		{
			*(LayerType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_type)) = layerType;
		}
	}

	public unsafe static string healTimeStr
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_healTimeStr, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_healTimeStr, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string typeStr
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_typeStr, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_typeStr, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string positionXStr
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_positionXStr, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_positionXStr, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string positionYStr
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_positionYStr, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_positionYStr, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	static ReviveData()
	{
		Il2CppClassPointerStore<ReviveData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ReviveData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReviveData>.NativeClassPtr);
		NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReviveData>.NativeClassPtr, "position");
		NativeFieldInfoPtr_healTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReviveData>.NativeClassPtr, "healTime");
		NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReviveData>.NativeClassPtr, "type");
		NativeFieldInfoPtr_healTimeStr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReviveData>.NativeClassPtr, "healTimeStr");
		NativeFieldInfoPtr_typeStr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReviveData>.NativeClassPtr, "typeStr");
		NativeFieldInfoPtr_positionXStr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReviveData>.NativeClassPtr, "positionXStr");
		NativeFieldInfoPtr_positionYStr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReviveData>.NativeClassPtr, "positionYStr");
		NativeMethodInfoPtr__ctor_Public_Void_Vector2i_DateTime_LayerType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReviveData>.NativeClassPtr, 100670591);
	}

	[CallerCount(0)]
	public unsafe ReviveData(Vector2i pos, Il2CppSystem.DateTime healTime, LayerType type)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReviveData>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&pos);
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &healTime;
		*(LayerType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &type;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Vector2i_DateTime_LayerType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ReviveData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
