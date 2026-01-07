using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200000E RID: 14
	[TypeIdentifier]
	[Guid("000208D7-0000-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[CompilerGenerated]
	[ComImport]
	public interface Sheets : IEnumerable
	{
		// Token: 0x0600006B RID: 107
		void _VtblGap1_8();

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600006C RID: 108
		object Item { [DispId(170)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
