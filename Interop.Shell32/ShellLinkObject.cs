using System;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200001D RID: 29
	[CoClass(typeof(ShellLinkObjectClass))]
	[Guid("317EE249-F12E-11D2-B1E4-00C04F8EEB3E")]
	[ComImport]
	public interface ShellLinkObject : IShellLinkDual2
	{
	}
}
