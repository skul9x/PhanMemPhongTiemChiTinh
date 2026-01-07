using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001D7 RID: 471
	[TypeLibType(4288)]
	[Guid("000209DC-0000-0000-C000-000000000046")]
	[ComImport]
	public interface EmailSignature
	{
		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x06001549 RID: 5449
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x0600154A RID: 5450
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x0600154B RID: 5451
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x0600154C RID: 5452
		// (set) Token: 0x0600154D RID: 5453
		[DispId(103)]
		string NewMessageSignature { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x0600154E RID: 5454
		// (set) Token: 0x0600154F RID: 5455
		[DispId(104)]
		string ReplyMessageSignature { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
