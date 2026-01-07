using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200029F RID: 671
	[TypeLibType(4288)]
	[Guid("D0A95726-678A-4B9D-8103-1E2B86735AE7")]
	[ComImport]
	public interface OMathScrSup
	{
		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x0600201C RID: 8220
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x0600201D RID: 8221
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x0600201E RID: 8222
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x0600201F RID: 8223
		[DispId(103)]
		OMath E { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x06002020 RID: 8224
		[DispId(104)]
		OMath Sup { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
