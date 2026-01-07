using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000339 RID: 825
	[Guid("00024428-0000-0000-C000-000000000046")]
	[CoClass(typeof(QueryTableClass))]
	[ComImport]
	public interface QueryTable : _QueryTable, RefreshEvents_Event
	{
	}
}
