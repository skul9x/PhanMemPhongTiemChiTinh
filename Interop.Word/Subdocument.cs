using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200013F RID: 319
	[Guid("00020989-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Subdocument
	{
		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06000C7B RID: 3195
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06000C7C RID: 3196
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06000C7D RID: 3197
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06000C7E RID: 3198
		// (set) Token: 0x06000C7F RID: 3199
		[DispId(1)]
		bool Locked { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06000C80 RID: 3200
		[DispId(2)]
		Range Range { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06000C81 RID: 3201
		[DispId(3)]
		string Name { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06000C82 RID: 3202
		[DispId(4)]
		string Path { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06000C83 RID: 3203
		[DispId(5)]
		bool HasFile { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06000C84 RID: 3204
		[DispId(6)]
		int Level { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000C85 RID: 3205
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000C86 RID: 3206
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Split([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000C87 RID: 3207
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open();
	}
}
