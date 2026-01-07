using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001A0 RID: 416
	[Guid("000209A4-0000-0000-C000-000000000046")]
	[CoClass(typeof(OLEControlClass))]
	[ComImport]
	public interface OLEControl : _OLEControl, OCXEvents_Event
	{
	}
}
