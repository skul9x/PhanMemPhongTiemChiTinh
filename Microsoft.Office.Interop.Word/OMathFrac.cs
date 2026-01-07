using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200028F RID: 655
	[Guid("50209974-BA32-4A03-8FA6-BAC56CC056FD")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathFrac
	{
		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x06001F8C RID: 8076
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x06001F8D RID: 8077
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x06001F8E RID: 8078
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x06001F8F RID: 8079
		[DispId(103)]
		OMath Num { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x06001F90 RID: 8080
		[DispId(104)]
		OMath Den { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x06001F91 RID: 8081
		// (set) Token: 0x06001F92 RID: 8082
		[DispId(105)]
		WdOMathFracType Type { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
