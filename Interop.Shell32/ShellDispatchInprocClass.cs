using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200002B RID: 43
	[ClassInterface(0)]
	[Guid("0A89A860-D7B1-11CE-8350-444553540000")]
	[TypeLibType(18)]
	[ComImport]
	public class ShellDispatchInprocClass : ShellDispatchInproc
	{
		// Token: 0x060001EE RID: 494
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ShellDispatchInprocClass();
	}
}
