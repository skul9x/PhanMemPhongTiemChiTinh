using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000202 RID: 514
	[Guid("00024498-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IIconCriteria : IEnumerable
	{
		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x0600228D RID: 8845
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001186 RID: 4486
		[DispId(0)]
		[IndexerName("_Default")]
		IconCriterion this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600228F RID: 8847
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06002290 RID: 8848
		[DispId(170)]
		IconCriterion Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
