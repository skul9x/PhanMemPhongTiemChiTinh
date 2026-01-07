using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200005F RID: 95
	[TypeLibType(4304)]
	[DefaultMember("Item")]
	[Guid("000C0319-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ShapeNodes : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060002C2 RID: 706
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060002C3 RID: 707
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060002C4 RID: 708
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060002C5 RID: 709
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060002C6 RID: 710
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeNode Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060002C7 RID: 711
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060002C8 RID: 712
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([In] int Index);

		// Token: 0x060002C9 RID: 713
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Insert([In] int Index, [In] MsoSegmentType SegmentType, [In] MsoEditingType EditingType, [In] float X1, [In] float Y1, [In] float X2 = 0f, [In] float Y2 = 0f, [In] float X3 = 0f, [In] float Y3 = 0f);

		// Token: 0x060002CA RID: 714
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetEditingType([In] int Index, [In] MsoEditingType EditingType);

		// Token: 0x060002CB RID: 715
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPosition([In] int Index, [In] float X1, [In] float Y1);

		// Token: 0x060002CC RID: 716
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSegmentType([In] int Index, [In] MsoSegmentType SegmentType);
	}
}
