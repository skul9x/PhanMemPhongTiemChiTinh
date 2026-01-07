using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200003A RID: 58
	[CoClass(typeof(ComponentClass))]
	[Guid("0002E163-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Component : _Component
	{
	}
}
