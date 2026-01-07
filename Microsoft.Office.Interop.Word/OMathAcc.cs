using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000289 RID: 649
	[TypeLibType(4288)]
	[Guid("F258DE05-C41B-4C33-A778-F0D3F98CEEB3")]
	[ComImport]
	public interface OMathAcc
	{
		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x06001F42 RID: 8002
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06001F43 RID: 8003
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x06001F44 RID: 8004
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x06001F45 RID: 8005
		[DispId(103)]
		OMath E { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x06001F46 RID: 8006
		// (set) Token: 0x06001F47 RID: 8007
		[DispId(104)]
		short Char { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
