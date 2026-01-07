using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200018F RID: 399
	[Guid("00020970-0000-0000-C000-000000000046")]
	[CoClass(typeof(ApplicationClass))]
	[ComImport]
	public interface Application : _Application, ApplicationEvents2_Event
	{
	}
}
