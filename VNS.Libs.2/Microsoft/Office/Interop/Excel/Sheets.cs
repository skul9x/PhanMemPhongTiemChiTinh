using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020000B1 RID: 177
	[TypeIdentifier]
	[Guid("000208D7-0000-0000-C000-000000000046")]
	[CompilerGenerated]
	[ComImport]
	public interface Sheets : IEnumerable
	{
		// Token: 0x0600074A RID: 1866
		void _VtblGap1_18();

		// Token: 0x170001EE RID: 494
		[IndexerName("_Default")]
		object this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[return: MarshalAs(UnmanagedType.IDispatch)]
			get;
		}
	}
}
