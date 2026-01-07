using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200016C RID: 364
	[Guid("00024423-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ICustomView
	{
		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06001814 RID: 6164
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06001815 RID: 6165
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06001816 RID: 6166
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06001817 RID: 6167
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06001818 RID: 6168
		[DispId(1577)]
		bool PrintSettings { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06001819 RID: 6169
		[DispId(1578)]
		bool RowColSettings { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600181A RID: 6170
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Show();

		// Token: 0x0600181B RID: 6171
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
