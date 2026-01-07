using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000205 RID: 517
	[Guid("0002449B-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IIconSet : IEnumerable
	{
		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x0600229C RID: 8860
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x0600229D RID: 8861
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x0600229E RID: 8862
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x0600229F RID: 8863
		[DispId(570)]
		XlIconSet ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x060022A0 RID: 8864
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001195 RID: 4501
		[DispId(0)]
		[IndexerName("_Default")]
		Icon this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060022A2 RID: 8866
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x060022A3 RID: 8867
		[DispId(170)]
		Icon Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
