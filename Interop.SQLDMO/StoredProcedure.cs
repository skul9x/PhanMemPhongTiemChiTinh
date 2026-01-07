using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000B6 RID: 182
	[Guid("10020D06-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(StoredProcedureClass))]
	[ComImport]
	public interface StoredProcedure : _StoredProcedure
	{
	}
}
