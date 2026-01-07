using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000298 RID: 664
	[Guid("CAE36175-3818-4C60-BCBF-0645D51EB33B")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathMatCol
	{
		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x06001FD6 RID: 8150
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x06001FD7 RID: 8151
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x06001FD8 RID: 8152
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x06001FD9 RID: 8153
		[DispId(103)]
		OMathArgs Args { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x06001FDA RID: 8154
		[DispId(104)]
		int ColIndex { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x06001FDB RID: 8155
		// (set) Token: 0x06001FDC RID: 8156
		[DispId(105)]
		WdOMathHorizAlignType Align { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001FDD RID: 8157
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
