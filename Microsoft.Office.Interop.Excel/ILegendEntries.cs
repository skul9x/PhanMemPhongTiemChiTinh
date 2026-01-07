using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000190 RID: 400
	[Guid("000208BB-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface ILegendEntries : IEnumerable
	{
		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06001BB4 RID: 7092
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06001BB5 RID: 7093
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06001BB6 RID: 7094
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06001BB7 RID: 7095
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001BB8 RID: 7096
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		LegendEntry Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001BB9 RID: 7097
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001BBA RID: 7098
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		LegendEntry _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);
	}
}
