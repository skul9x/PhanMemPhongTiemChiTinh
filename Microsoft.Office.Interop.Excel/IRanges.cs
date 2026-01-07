using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200020A RID: 522
	[Guid("000244A0-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IRanges : IEnumerable
	{
		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x060022FA RID: 8954
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x060022FB RID: 8955
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x060022FC RID: 8956
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011CF RID: 4559
		[DispId(0)]
		[IndexerName("_Default")]
		Range this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060022FE RID: 8958
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x060022FF RID: 8959
		[DispId(170)]
		Range Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x06002300 RID: 8960
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
