using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000338 RID: 824
	[TypeLibType(4288)]
	[Guid("99755F80-FE96-4F7D-B636-B8E800E54F44")]
	[ComImport]
	public interface CoAuthLock
	{
		// Token: 0x170013AD RID: 5037
		// (get) Token: 0x06002578 RID: 9592
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013AE RID: 5038
		// (get) Token: 0x06002579 RID: 9593
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013AF RID: 5039
		// (get) Token: 0x0600257A RID: 9594
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170013B0 RID: 5040
		// (get) Token: 0x0600257B RID: 9595
		[DispId(1)]
		WdLockType Type { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013B1 RID: 5041
		// (get) Token: 0x0600257C RID: 9596
		[DispId(2)]
		CoAuthor Owner { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013B2 RID: 5042
		// (get) Token: 0x0600257D RID: 9597
		[DispId(3)]
		Range Range { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013B3 RID: 5043
		// (get) Token: 0x0600257E RID: 9598
		[DispId(4)]
		bool HeaderFooter { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600257F RID: 9599
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unlock();
	}
}
