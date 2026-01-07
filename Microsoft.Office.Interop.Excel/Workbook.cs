using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000399 RID: 921
	[CoClass(typeof(WorkbookClass))]
	[Guid("000208DA-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Workbook : _Workbook, WorkbookEvents_Event
	{
	}
}
