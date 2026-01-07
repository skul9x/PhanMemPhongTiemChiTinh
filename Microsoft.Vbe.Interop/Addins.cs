using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000045 RID: 69
	[Guid("DA936B62-AC8B-11D1-B6E5-00A0C90F2744")]
	[CoClass(typeof(AddinsClass))]
	[ComImport]
	public interface Addins : _AddIns
	{
	}
}
