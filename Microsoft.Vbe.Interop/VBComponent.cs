using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200003E RID: 62
	[Guid("EEE00921-E393-11D1-BB03-00C04FB6C4A6")]
	[CoClass(typeof(VBComponentClass))]
	[ComImport]
	public interface VBComponent : _VBComponent
	{
	}
}
