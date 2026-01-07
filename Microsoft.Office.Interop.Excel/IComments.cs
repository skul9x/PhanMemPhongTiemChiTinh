using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200016F RID: 367
	[Guid("00024426-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IComments : IEnumerable
	{
		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x0600184B RID: 6219
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x0600184C RID: 6220
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x0600184D RID: 6221
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x0600184E RID: 6222
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600184F RID: 6223
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment Item([In] int Index);

		// Token: 0x17000B27 RID: 2855
		[DispId(0)]
		[IndexerName("_Default")]
		Comment this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001851 RID: 6225
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
