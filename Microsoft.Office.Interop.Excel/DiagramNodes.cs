using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200000D RID: 13
	[TypeLibType(4304)]
	[Guid("000C036E-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[ComImport]
	public interface DiagramNodes : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000112 RID: 274
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000113 RID: 275
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000114 RID: 276
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000115 RID: 277
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000116 RID: 278
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000117 RID: 279
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000118 RID: 280
		[DispId(101)]
		int Count { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
