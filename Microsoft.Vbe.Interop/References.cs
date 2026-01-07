using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200005A RID: 90
	[Guid("0002E17A-0000-0000-C000-000000000046")]
	[CoClass(typeof(ReferencesClass))]
	[ComImport]
	public interface References : _References, _dispReferences_Events_Event
	{
	}
}
