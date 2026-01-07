using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000377 RID: 887
	[Guid("000208D8-0000-0000-C000-000000000046")]
	[CoClass(typeof(WorksheetClass))]
	[ComImport]
	public interface Worksheet : _Worksheet, DocEvents_Event
	{
	}
}
