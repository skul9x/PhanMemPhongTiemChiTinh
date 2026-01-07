using System;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200000B RID: 11
	[CoClass(typeof(ShellFolderViewOCClass))]
	[Guid("9BA05970-F6A8-11CF-A442-00A0C90A8F39")]
	[ComImport]
	public interface ShellFolderViewOC : IFolderViewOC, DShellFolderViewEvents_Event
	{
	}
}
