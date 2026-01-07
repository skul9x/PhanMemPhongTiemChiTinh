using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200013B RID: 315
	[DefaultMember("Range")]
	[Guid("00020985-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface HeaderFooter
	{
		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06000C41 RID: 3137
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06000C42 RID: 3138
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06000C43 RID: 3139
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06000C44 RID: 3140
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06000C45 RID: 3141
		[DispId(2)]
		WdHeaderFooterIndex Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06000C46 RID: 3142
		[DispId(3)]
		bool IsHeader { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06000C47 RID: 3143
		// (set) Token: 0x06000C48 RID: 3144
		[DispId(4)]
		bool Exists { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06000C49 RID: 3145
		[DispId(5)]
		PageNumbers PageNumbers { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06000C4A RID: 3146
		// (set) Token: 0x06000C4B RID: 3147
		[DispId(6)]
		bool LinkToPrevious { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06000C4C RID: 3148
		[DispId(7)]
		Shapes Shapes { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
