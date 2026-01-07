using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000297 RID: 663
	[TypeLibType(4288)]
	[Guid("5DAA8BB6-054E-48F6-BEAC-EAAD02BE0CC7")]
	[ComImport]
	public interface OMathMatRow
	{
		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x06001FD0 RID: 8144
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x06001FD1 RID: 8145
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x06001FD2 RID: 8146
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x06001FD3 RID: 8147
		[DispId(103)]
		OMathArgs Args { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x06001FD4 RID: 8148
		[DispId(104)]
		int RowIndex { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001FD5 RID: 8149
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
