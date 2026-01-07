using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200020D RID: 525
	[TypeLibType(4112)]
	[Guid("000244A3-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPages : IEnumerable
	{
		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x0600230A RID: 8970
		[DispId(170)]
		Page Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011DB RID: 4571
		[DispId(0)]
		[IndexerName("_Default")]
		Page this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x0600230C RID: 8972
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600230D RID: 8973
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
