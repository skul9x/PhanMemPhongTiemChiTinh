using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200029D RID: 669
	[TypeLibType(4288)]
	[Guid("98DFBD12-96CB-4F07-90EA-749FF1D6B89D")]
	[ComImport]
	public interface OMathScrSub
	{
		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x0600200C RID: 8204
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x0600200D RID: 8205
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x0600200E RID: 8206
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x0600200F RID: 8207
		[DispId(103)]
		OMath E { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x06002010 RID: 8208
		[DispId(104)]
		OMath Sub { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
