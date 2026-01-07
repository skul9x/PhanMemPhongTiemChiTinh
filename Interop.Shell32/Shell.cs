using System;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200002A RID: 42
	[CoClass(typeof(ShellClass))]
	[Guid("866738B9-6CF2-4DE8-8767-F794EBE74F4E")]
	[ComImport]
	public interface Shell : IShellDispatch5
	{
	}
}
