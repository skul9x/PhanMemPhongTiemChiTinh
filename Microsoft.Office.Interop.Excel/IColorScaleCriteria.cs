using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001FE RID: 510
	[Guid("00024494-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IColorScaleCriteria : IEnumerable
	{
		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x0600224F RID: 8783
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001160 RID: 4448
		[DispId(0)]
		[IndexerName("_Default")]
		ColorScaleCriterion this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002251 RID: 8785
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x06002252 RID: 8786
		[DispId(170)]
		ColorScaleCriterion Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
