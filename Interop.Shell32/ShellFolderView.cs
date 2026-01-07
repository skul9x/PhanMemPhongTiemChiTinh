using System;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000022 RID: 34
	[CoClass(typeof(ShellFolderViewClass))]
	[Guid("29EC8E6C-46D3-411F-BAAA-611A6C9CAC66")]
	[ComImport]
	public interface ShellFolderView : IShellFolderViewDual3, DShellFolderViewEvents_Event
	{
	}
}
