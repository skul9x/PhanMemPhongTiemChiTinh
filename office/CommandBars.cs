using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000090 RID: 144
	[Guid("000C0302-0000-0000-C000-000000000046")]
	[CoClass(typeof(CommandBarsClass))]
	[ComImport]
	public interface CommandBars : _CommandBars, _CommandBarsEvents_Event
	{
	}
}
