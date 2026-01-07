using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000137 RID: 311
	[TypeLibType(4288)]
	[Guid("00020981-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Revision
	{
		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06000C14 RID: 3092
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06000C15 RID: 3093
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06000C16 RID: 3094
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06000C17 RID: 3095
		[DispId(1)]
		string Author { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06000C18 RID: 3096
		[DispId(2)]
		DateTime Date { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06000C19 RID: 3097
		[DispId(3)]
		Range Range { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06000C1A RID: 3098
		[DispId(4)]
		WdRevisionType Type { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06000C1B RID: 3099
		[DispId(5)]
		int Index { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000C1C RID: 3100
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Accept();

		// Token: 0x06000C1D RID: 3101
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reject();
	}
}
