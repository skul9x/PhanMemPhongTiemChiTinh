using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001C2 RID: 450
	[Guid("00024457-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IWatch
	{
		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06001F8D RID: 8077
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x06001F8E RID: 8078
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x06001F8F RID: 8079
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001F90 RID: 8080
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06001F91 RID: 8081
		[DispId(222)]
		object Source { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
