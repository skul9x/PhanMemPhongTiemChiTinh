using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200017C RID: 380
	[TypeLibType(4112)]
	[Guid("00024433-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IFilters : IEnumerable
	{
		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x0600194A RID: 6474
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x0600194B RID: 6475
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x0600194C RID: 6476
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x0600194D RID: 6477
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BBC RID: 3004
		[DispId(0)]
		[IndexerName("_Default")]
		Filter this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x0600194F RID: 6479
		[DispId(170)]
		Filter Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001950 RID: 6480
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
