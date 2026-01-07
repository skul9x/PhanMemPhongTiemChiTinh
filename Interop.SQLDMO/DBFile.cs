using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000EB RID: 235
	[Guid("10022D06-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(DBFileClass))]
	[ComImport]
	public interface DBFile : _DBFile
	{
	}
}
