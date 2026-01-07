using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000187 RID: 391
	[TypeLibType(4112)]
	[Guid("0002085A-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IChartGroups : IEnumerable
	{
		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06001A88 RID: 6792
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06001A89 RID: 6793
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06001A8A RID: 6794
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06001A8B RID: 6795
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001A8C RID: 6796
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ChartGroup Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001A8D RID: 6797
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
