using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

public class PetColorTest : MonoBehaviour
{
	[System.Serializable]
	[StructLayout(LayoutKind.Explicit)]
	public struct Colors
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_allColor;

		private static readonly System.IntPtr NativeFieldInfoPtr_allMultiplier;

		private static readonly System.IntPtr NativeFieldInfoPtr_baseColor;

		private static readonly System.IntPtr NativeFieldInfoPtr_baseMultiplier;

		private static readonly System.IntPtr NativeFieldInfoPtr_section1Color;

		private static readonly System.IntPtr NativeFieldInfoPtr_section1Multiplier;

		private static readonly System.IntPtr NativeFieldInfoPtr_section2Color;

		private static readonly System.IntPtr NativeFieldInfoPtr_section2Multiplier;

		private static readonly System.IntPtr NativeFieldInfoPtr_section3Color;

		private static readonly System.IntPtr NativeFieldInfoPtr_section3Multiplier;

		private static readonly System.IntPtr NativeFieldInfoPtr_section4Color;

		private static readonly System.IntPtr NativeFieldInfoPtr_section4Multiplier;

		private static readonly System.IntPtr NativeFieldInfoPtr_section5Color;

		private static readonly System.IntPtr NativeFieldInfoPtr_section5Multiplier;

		[FieldOffset(0)]
		public Color allColor;

		[FieldOffset(16)]
		public float allMultiplier;

		[FieldOffset(20)]
		public Color baseColor;

		[FieldOffset(36)]
		public float baseMultiplier;

		[FieldOffset(40)]
		public Color section1Color;

		[FieldOffset(56)]
		public float section1Multiplier;

		[FieldOffset(60)]
		public Color section2Color;

		[FieldOffset(76)]
		public float section2Multiplier;

		[FieldOffset(80)]
		public Color section3Color;

		[FieldOffset(96)]
		public float section3Multiplier;

		[FieldOffset(100)]
		public Color section4Color;

		[FieldOffset(116)]
		public float section4Multiplier;

		[FieldOffset(120)]
		public Color section5Color;

		[FieldOffset(136)]
		public float section5Multiplier;

		static Colors()
		{
			Il2CppClassPointerStore<Colors>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PetColorTest>.NativeClassPtr, "Colors");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Colors>.NativeClassPtr);
			NativeFieldInfoPtr_allColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Colors>.NativeClassPtr, "allColor");
			NativeFieldInfoPtr_allMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Colors>.NativeClassPtr, "allMultiplier");
			NativeFieldInfoPtr_baseColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Colors>.NativeClassPtr, "baseColor");
			NativeFieldInfoPtr_baseMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Colors>.NativeClassPtr, "baseMultiplier");
			NativeFieldInfoPtr_section1Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Colors>.NativeClassPtr, "section1Color");
			NativeFieldInfoPtr_section1Multiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Colors>.NativeClassPtr, "section1Multiplier");
			NativeFieldInfoPtr_section2Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Colors>.NativeClassPtr, "section2Color");
			NativeFieldInfoPtr_section2Multiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Colors>.NativeClassPtr, "section2Multiplier");
			NativeFieldInfoPtr_section3Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Colors>.NativeClassPtr, "section3Color");
			NativeFieldInfoPtr_section3Multiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Colors>.NativeClassPtr, "section3Multiplier");
			NativeFieldInfoPtr_section4Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Colors>.NativeClassPtr, "section4Color");
			NativeFieldInfoPtr_section4Multiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Colors>.NativeClassPtr, "section4Multiplier");
			NativeFieldInfoPtr_section5Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Colors>.NativeClassPtr, "section5Color");
			NativeFieldInfoPtr_section5Multiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Colors>.NativeClassPtr, "section5Multiplier");
		}

		public unsafe Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Colors>.NativeClassPtr, (System.IntPtr)(nint)Unsafe.AsPointer(ref this)));
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_wrappers;

	private static readonly System.IntPtr NativeFieldInfoPtr_petType;

	private static readonly System.IntPtr NativeFieldInfoPtr_petLevel;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastPetType;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastPetLevel;

	private static readonly System.IntPtr NativeFieldInfoPtr_colors;

	private static readonly System.IntPtr NativeMethodInfoPtr_MyUpdate_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ChangePets_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Il2CppReferenceArray<GameObject> wrappers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrappers);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrappers)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe AIPetType petType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petType);
			return *(AIPetType*)num;
		}
		set
		{
			*(AIPetType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petType)) = aIPetType;
		}
	}

	public unsafe int petLevel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petLevel);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petLevel)) = num;
		}
	}

	public unsafe AIPetType lastPetType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastPetType);
			return *(AIPetType*)num;
		}
		set
		{
			*(AIPetType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastPetType)) = aIPetType;
		}
	}

	public unsafe int lastPetLevel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastPetLevel);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastPetLevel)) = num;
		}
	}

	public unsafe Il2CppStructArray<Colors> colors
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colors);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Colors>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colors)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static PetColorTest()
	{
		Il2CppClassPointerStore<PetColorTest>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PetColorTest");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PetColorTest>.NativeClassPtr);
		NativeFieldInfoPtr_wrappers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetColorTest>.NativeClassPtr, "wrappers");
		NativeFieldInfoPtr_petType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetColorTest>.NativeClassPtr, "petType");
		NativeFieldInfoPtr_petLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetColorTest>.NativeClassPtr, "petLevel");
		NativeFieldInfoPtr_lastPetType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetColorTest>.NativeClassPtr, "lastPetType");
		NativeFieldInfoPtr_lastPetLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetColorTest>.NativeClassPtr, "lastPetLevel");
		NativeFieldInfoPtr_colors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetColorTest>.NativeClassPtr, "colors");
		NativeMethodInfoPtr_MyUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetColorTest>.NativeClassPtr, 100677488);
		NativeMethodInfoPtr_ChangePets_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetColorTest>.NativeClassPtr, 100677489);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetColorTest>.NativeClassPtr, 100677490);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 248468, XrefRangeEnd = 248543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 248573, RefRangeEnd = 248574, XrefRangeStart = 248543, XrefRangeEnd = 248573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ChangePets()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ChangePets_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 248574, XrefRangeEnd = 248577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PetColorTest()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PetColorTest>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PetColorTest(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
