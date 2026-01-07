using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000002 RID: 2
	[TypeLibType(4176)]
	[Guid("9BA05970-F6A8-11CF-A442-00A0C90A8F39")]
	[ComImport]
	public interface IFolderViewOC
	{
		// Token: 0x06000001 RID: 1
		[DispId(1610743808)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFolderView([MarshalAs(UnmanagedType.IDispatch)] [In] object pdisp);
	}
}
