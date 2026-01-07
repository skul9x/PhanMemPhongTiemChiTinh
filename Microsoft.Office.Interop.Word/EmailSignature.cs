using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000222 RID: 546
	[Guid("000209DC-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface EmailSignature
	{
		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06001BD0 RID: 7120
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06001BD1 RID: 7121
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x06001BD2 RID: 7122
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06001BD3 RID: 7123
		// (set) Token: 0x06001BD4 RID: 7124
		[DispId(103)]
		string NewMessageSignature { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06001BD5 RID: 7125
		// (set) Token: 0x06001BD6 RID: 7126
		[DispId(104)]
		string ReplyMessageSignature { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06001BD7 RID: 7127
		[DispId(105)]
		EmailSignatureEntries EmailSignatureEntries { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
