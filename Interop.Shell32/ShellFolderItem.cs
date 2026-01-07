using System;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000017 RID: 23
	[Guid("EDC817AA-92B8-11D1-B075-00C04FC33AA5")]
	[CoClass(typeof(ShellFolderItemClass))]
	[ComImport]
	public interface ShellFolderItem : FolderItem2
	{
	}
}
