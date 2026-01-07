using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001C5 RID: 453
	[Guid("0002445A-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAutoRecover
	{
		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06001FBA RID: 8122
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06001FBB RID: 8123
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06001FBC RID: 8124
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06001FBD RID: 8125
		// (set) Token: 0x06001FBE RID: 8126
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06001FBF RID: 8127
		// (set) Token: 0x06001FC0 RID: 8128
		[DispId(394)]
		int Time { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06001FC1 RID: 8129
		// (set) Token: 0x06001FC2 RID: 8130
		[DispId(291)]
		string Path { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
