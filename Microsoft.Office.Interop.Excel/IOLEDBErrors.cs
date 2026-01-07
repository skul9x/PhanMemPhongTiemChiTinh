using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001B2 RID: 434
	[TypeLibType(4112)]
	[Guid("00024446-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IOLEDBErrors : IEnumerable
	{
		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x06001E68 RID: 7784
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x06001E69 RID: 7785
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x06001E6A RID: 7786
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06001E6B RID: 7787
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001E6C RID: 7788
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OLEDBError Item([In] int Index);

		// Token: 0x17000EBE RID: 3774
		[DispId(0)]
		[IndexerName("_Default")]
		OLEDBError this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001E6E RID: 7790
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
