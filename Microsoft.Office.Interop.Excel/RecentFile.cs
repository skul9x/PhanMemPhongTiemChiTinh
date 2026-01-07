using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000228 RID: 552
	[TypeLibType(4096)]
	[Guid("00024407-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface RecentFile
	{
		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x06002688 RID: 9864
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x06002689 RID: 9865
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001313 RID: 4883
		// (get) Token: 0x0600268A RID: 9866
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x0600268B RID: 9867
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x0600268C RID: 9868
		[DispId(291)]
		string Path { [DispId(291)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x0600268D RID: 9869
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600268E RID: 9870
		[DispId(1923)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Workbook Open();

		// Token: 0x0600268F RID: 9871
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();
	}
}
