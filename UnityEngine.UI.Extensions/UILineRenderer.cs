using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UI.Extensions;

public class UILineRenderer : UIPrimitiveBase
{
	public enum SegmentType
	{
		Start,
		Middle,
		End,
		Full
	}

	public enum JoinType
	{
		Bevel,
		Miter
	}

	public enum BezierType
	{
		None,
		Quick,
		Basic,
		Improved,
		Catenary
	}

	private static readonly IntPtr NativeFieldInfoPtr_MIN_MITER_JOIN;

	private static readonly IntPtr NativeFieldInfoPtr_MIN_BEVEL_NICE_JOIN;

	private static readonly IntPtr NativeFieldInfoPtr_UV_TOP_LEFT;

	private static readonly IntPtr NativeFieldInfoPtr_UV_BOTTOM_LEFT;

	private static readonly IntPtr NativeFieldInfoPtr_UV_TOP_CENTER_LEFT;

	private static readonly IntPtr NativeFieldInfoPtr_UV_TOP_CENTER_RIGHT;

	private static readonly IntPtr NativeFieldInfoPtr_UV_BOTTOM_CENTER_LEFT;

	private static readonly IntPtr NativeFieldInfoPtr_UV_BOTTOM_CENTER_RIGHT;

	private static readonly IntPtr NativeFieldInfoPtr_UV_TOP_RIGHT;

	private static readonly IntPtr NativeFieldInfoPtr_UV_BOTTOM_RIGHT;

	private static readonly IntPtr NativeFieldInfoPtr_startUvs;

	private static readonly IntPtr NativeFieldInfoPtr_middleUvs;

	private static readonly IntPtr NativeFieldInfoPtr_endUvs;

	private static readonly IntPtr NativeFieldInfoPtr_fullUvs;

	private static readonly IntPtr NativeFieldInfoPtr_m_points;

	private static readonly IntPtr NativeFieldInfoPtr_lineThickness;

	private static readonly IntPtr NativeFieldInfoPtr_relativeSize;

	private static readonly IntPtr NativeFieldInfoPtr_lineList;

	private static readonly IntPtr NativeFieldInfoPtr_lineCaps;

	private static readonly IntPtr NativeFieldInfoPtr_bezierSegmentsPerCurve;

	private static readonly IntPtr NativeFieldInfoPtr_LineJoins;

	private static readonly IntPtr NativeFieldInfoPtr_BezierMode;

	private static readonly IntPtr NativeFieldInfoPtr_drivenExternally;

	private static readonly IntPtr NativeMethodInfoPtr_get_LineThickness_Public_get_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_set_LineThickness_Public_set_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_get_RelativeSize_Public_get_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_set_RelativeSize_Public_set_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_get_LineList_Public_get_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_set_LineList_Public_set_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_get_LineCaps_Public_get_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_set_LineCaps_Public_set_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_get_BezierSegmentsPerCurve_Public_get_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_set_BezierSegmentsPerCurve_Public_set_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_get_Points_Public_get_Il2CppStructArray_1_Vector2_0;

	private static readonly IntPtr NativeMethodInfoPtr_set_Points_Public_set_Void_Il2CppStructArray_1_Vector2_0;

	private static readonly IntPtr NativeMethodInfoPtr_OnPopulateMesh_Protected_Virtual_Void_VertexHelper_0;

	private static readonly IntPtr NativeMethodInfoPtr_CreateLineCap_Private_Il2CppStructArray_1_UIVertex_Vector2_Vector2_SegmentType_0;

	private static readonly IntPtr NativeMethodInfoPtr_CreateLineSegment_Private_Il2CppStructArray_1_UIVertex_Vector2_Vector2_SegmentType_0;

	private static readonly IntPtr NativeMethodInfoPtr_GeneratedUVs_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ResolutionToNativeSize_Protected_Virtual_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe static float MIN_MITER_JOIN
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_MIN_MITER_JOIN, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_MIN_MITER_JOIN, (void*)(&num));
		}
	}

	public unsafe static float MIN_BEVEL_NICE_JOIN
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_MIN_BEVEL_NICE_JOIN, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_MIN_BEVEL_NICE_JOIN, (void*)(&num));
		}
	}

	public unsafe static Vector2 UV_TOP_LEFT
	{
		get
		{
			Unsafe.SkipInit(out Vector2 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_UV_TOP_LEFT, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_UV_TOP_LEFT, (void*)(&vector));
		}
	}

	public unsafe static Vector2 UV_BOTTOM_LEFT
	{
		get
		{
			Unsafe.SkipInit(out Vector2 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_UV_BOTTOM_LEFT, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_UV_BOTTOM_LEFT, (void*)(&vector));
		}
	}

	public unsafe static Vector2 UV_TOP_CENTER_LEFT
	{
		get
		{
			Unsafe.SkipInit(out Vector2 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_UV_TOP_CENTER_LEFT, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_UV_TOP_CENTER_LEFT, (void*)(&vector));
		}
	}

	public unsafe static Vector2 UV_TOP_CENTER_RIGHT
	{
		get
		{
			Unsafe.SkipInit(out Vector2 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_UV_TOP_CENTER_RIGHT, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_UV_TOP_CENTER_RIGHT, (void*)(&vector));
		}
	}

	public unsafe static Vector2 UV_BOTTOM_CENTER_LEFT
	{
		get
		{
			Unsafe.SkipInit(out Vector2 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_UV_BOTTOM_CENTER_LEFT, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_UV_BOTTOM_CENTER_LEFT, (void*)(&vector));
		}
	}

	public unsafe static Vector2 UV_BOTTOM_CENTER_RIGHT
	{
		get
		{
			Unsafe.SkipInit(out Vector2 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_UV_BOTTOM_CENTER_RIGHT, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_UV_BOTTOM_CENTER_RIGHT, (void*)(&vector));
		}
	}

	public unsafe static Vector2 UV_TOP_RIGHT
	{
		get
		{
			Unsafe.SkipInit(out Vector2 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_UV_TOP_RIGHT, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_UV_TOP_RIGHT, (void*)(&vector));
		}
	}

	public unsafe static Vector2 UV_BOTTOM_RIGHT
	{
		get
		{
			Unsafe.SkipInit(out Vector2 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_UV_BOTTOM_RIGHT, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_UV_BOTTOM_RIGHT, (void*)(&vector));
		}
	}

	public unsafe static Il2CppStructArray<Vector2> startUvs
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_startUvs, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_startUvs, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<Vector2> middleUvs
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_middleUvs, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_middleUvs, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<Vector2> endUvs
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_endUvs, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_endUvs, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<Vector2> fullUvs
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fullUvs, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fullUvs, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> m_points
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_m_points);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_m_points)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe float lineThickness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lineThickness);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lineThickness)) = num;
		}
	}

	public unsafe bool relativeSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_relativeSize);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_relativeSize)) = flag;
		}
	}

	public unsafe bool lineList
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lineList);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lineList)) = flag;
		}
	}

	public unsafe bool lineCaps
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lineCaps);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lineCaps)) = flag;
		}
	}

	public unsafe int bezierSegmentsPerCurve
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bezierSegmentsPerCurve);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bezierSegmentsPerCurve)) = num;
		}
	}

	public unsafe JoinType LineJoins
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_LineJoins);
			return *(JoinType*)num;
		}
		set
		{
			*(JoinType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_LineJoins)) = joinType;
		}
	}

	public unsafe BezierType BezierMode
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_BezierMode);
			return *(BezierType*)num;
		}
		set
		{
			*(BezierType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_BezierMode)) = bezierType;
		}
	}

	public unsafe bool drivenExternally
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_drivenExternally);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_drivenExternally)) = flag;
		}
	}

	public unsafe float LineThickness
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IntPtr* ptr = null;
			Unsafe.SkipInit(out IntPtr intPtr2);
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_LineThickness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IntPtr* ptr = stackalloc IntPtr[1];
			*ptr = (nint)(&value);
			Unsafe.SkipInit(out IntPtr intPtr2);
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_LineThickness_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	public unsafe bool RelativeSize
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IntPtr* ptr = null;
			Unsafe.SkipInit(out IntPtr intPtr2);
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_RelativeSize_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IntPtr* ptr = stackalloc IntPtr[1];
			*ptr = (nint)(&value);
			Unsafe.SkipInit(out IntPtr intPtr2);
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_RelativeSize_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	public unsafe bool LineList
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IntPtr* ptr = null;
			Unsafe.SkipInit(out IntPtr intPtr2);
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_LineList_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IntPtr* ptr = stackalloc IntPtr[1];
			*ptr = (nint)(&value);
			Unsafe.SkipInit(out IntPtr intPtr2);
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_LineList_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	public unsafe bool LineCaps
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IntPtr* ptr = null;
			Unsafe.SkipInit(out IntPtr intPtr2);
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_LineCaps_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IntPtr* ptr = stackalloc IntPtr[1];
			*ptr = (nint)(&value);
			Unsafe.SkipInit(out IntPtr intPtr2);
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_LineCaps_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	public unsafe int BezierSegmentsPerCurve
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IntPtr* ptr = null;
			Unsafe.SkipInit(out IntPtr intPtr2);
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_BezierSegmentsPerCurve_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IntPtr* ptr = stackalloc IntPtr[1];
			*ptr = (nint)(&value);
			Unsafe.SkipInit(out IntPtr intPtr2);
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_BezierSegmentsPerCurve_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	public unsafe Il2CppStructArray<Vector2> Points
	{
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 89184, RefRangeEnd = 89186, XrefRangeStart = 89184, XrefRangeEnd = 89186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IntPtr* ptr = null;
			Unsafe.SkipInit(out IntPtr intPtr2);
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_Points_Public_get_Il2CppStructArray_1_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		[CallerCount(0)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IntPtr* ptr = stackalloc IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
			Unsafe.SkipInit(out IntPtr intPtr2);
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_Points_Public_set_Void_Il2CppStructArray_1_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	static UILineRenderer()
	{
		Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "UnityEngine.UI.Extensions", "UILineRenderer");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr);
		NativeFieldInfoPtr_MIN_MITER_JOIN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "MIN_MITER_JOIN");
		NativeFieldInfoPtr_MIN_BEVEL_NICE_JOIN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "MIN_BEVEL_NICE_JOIN");
		NativeFieldInfoPtr_UV_TOP_LEFT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "UV_TOP_LEFT");
		NativeFieldInfoPtr_UV_BOTTOM_LEFT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "UV_BOTTOM_LEFT");
		NativeFieldInfoPtr_UV_TOP_CENTER_LEFT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "UV_TOP_CENTER_LEFT");
		NativeFieldInfoPtr_UV_TOP_CENTER_RIGHT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "UV_TOP_CENTER_RIGHT");
		NativeFieldInfoPtr_UV_BOTTOM_CENTER_LEFT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "UV_BOTTOM_CENTER_LEFT");
		NativeFieldInfoPtr_UV_BOTTOM_CENTER_RIGHT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "UV_BOTTOM_CENTER_RIGHT");
		NativeFieldInfoPtr_UV_TOP_RIGHT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "UV_TOP_RIGHT");
		NativeFieldInfoPtr_UV_BOTTOM_RIGHT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "UV_BOTTOM_RIGHT");
		NativeFieldInfoPtr_startUvs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "startUvs");
		NativeFieldInfoPtr_middleUvs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "middleUvs");
		NativeFieldInfoPtr_endUvs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "endUvs");
		NativeFieldInfoPtr_fullUvs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "fullUvs");
		NativeFieldInfoPtr_m_points = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "m_points");
		NativeFieldInfoPtr_lineThickness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "lineThickness");
		NativeFieldInfoPtr_relativeSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "relativeSize");
		NativeFieldInfoPtr_lineList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "lineList");
		NativeFieldInfoPtr_lineCaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "lineCaps");
		NativeFieldInfoPtr_bezierSegmentsPerCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "bezierSegmentsPerCurve");
		NativeFieldInfoPtr_LineJoins = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "LineJoins");
		NativeFieldInfoPtr_BezierMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "BezierMode");
		NativeFieldInfoPtr_drivenExternally = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, "drivenExternally");
		NativeMethodInfoPtr_get_LineThickness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693593);
		NativeMethodInfoPtr_set_LineThickness_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693594);
		NativeMethodInfoPtr_get_RelativeSize_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693595);
		NativeMethodInfoPtr_set_RelativeSize_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693596);
		NativeMethodInfoPtr_get_LineList_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693597);
		NativeMethodInfoPtr_set_LineList_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693598);
		NativeMethodInfoPtr_get_LineCaps_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693599);
		NativeMethodInfoPtr_set_LineCaps_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693600);
		NativeMethodInfoPtr_get_BezierSegmentsPerCurve_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693601);
		NativeMethodInfoPtr_set_BezierSegmentsPerCurve_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693602);
		NativeMethodInfoPtr_get_Points_Public_get_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693603);
		NativeMethodInfoPtr_set_Points_Public_set_Void_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693604);
		NativeMethodInfoPtr_OnPopulateMesh_Protected_Virtual_Void_VertexHelper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693605);
		NativeMethodInfoPtr_CreateLineCap_Private_Il2CppStructArray_1_UIVertex_Vector2_Vector2_SegmentType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693606);
		NativeMethodInfoPtr_CreateLineSegment_Private_Il2CppStructArray_1_UIVertex_Vector2_Vector2_SegmentType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693607);
		NativeMethodInfoPtr_GeneratedUVs_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693608);
		NativeMethodInfoPtr_ResolutionToNativeSize_Protected_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693609);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr, 100693610);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550473, XrefRangeEnd = 550623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void OnPopulateMesh(VertexHelper vh)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)vh);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_OnPopulateMesh_Protected_Virtual_Void_VertexHelper_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 550640, RefRangeEnd = 550644, XrefRangeStart = 550623, XrefRangeEnd = 550640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<UIVertex> CreateLineCap(Vector2 start, Vector2 end, SegmentType type)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&start);
		*(Vector2**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &end;
		*(SegmentType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &type;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CreateLineCap_Private_Il2CppStructArray_1_UIVertex_Vector2_Vector2_SegmentType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<UIVertex>>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 550668, RefRangeEnd = 550671, XrefRangeStart = 550644, XrefRangeEnd = 550668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<UIVertex> CreateLineSegment(Vector2 start, Vector2 end, SegmentType type)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&start);
		*(Vector2**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &end;
		*(SegmentType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &type;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CreateLineSegment_Private_Il2CppStructArray_1_UIVertex_Vector2_Vector2_SegmentType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<UIVertex>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550671, XrefRangeEnd = 550744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void GeneratedUVs()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GeneratedUVs_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550744, XrefRangeEnd = 550757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ResolutionToNativeSize(float distance)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&distance);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ResolutionToNativeSize_Protected_Virtual_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550757, XrefRangeEnd = 550758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe UILineRenderer()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UILineRenderer>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public UILineRenderer(IntPtr pointer)
		: base(pointer)
	{
	}
}
