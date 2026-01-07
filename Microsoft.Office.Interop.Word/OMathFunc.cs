using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000290 RID: 656
	[Guid("0D951ADF-10A6-4C9B-BCD9-0FB8CBAD9A87")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathFunc
	{
		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x06001F93 RID: 8083
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x06001F94 RID: 8084
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x06001F95 RID: 8085
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x06001F96 RID: 8086
		[DispId(103)]
		OMath FName { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x06001F97 RID: 8087
		[DispId(104)]
		OMath E { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
