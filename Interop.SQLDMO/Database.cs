using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000084 RID: 132
	[Guid("10020306-E260-11CF-AE68-00AA004A34D5")]
	[CoClass(typeof(DatabaseClass))]
	[ComImport]
	public interface Database : _Database
	{
	}
}
