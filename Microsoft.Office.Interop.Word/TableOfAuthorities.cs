using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000124 RID: 292
	[Guid("00020911-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TableOfAuthorities
	{
		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06000C27 RID: 3111
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06000C28 RID: 3112
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06000C29 RID: 3113
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06000C2A RID: 3114
		// (set) Token: 0x06000C2B RID: 3115
		[DispId(1)]
		bool Passim { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06000C2C RID: 3116
		// (set) Token: 0x06000C2D RID: 3117
		[DispId(2)]
		bool KeepEntryFormatting { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06000C2E RID: 3118
		// (set) Token: 0x06000C2F RID: 3119
		[DispId(3)]
		int Category { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06000C30 RID: 3120
		// (set) Token: 0x06000C31 RID: 3121
		[DispId(4)]
		string Bookmark { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06000C32 RID: 3122
		// (set) Token: 0x06000C33 RID: 3123
		[DispId(5)]
		string Separator { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06000C34 RID: 3124
		// (set) Token: 0x06000C35 RID: 3125
		[DispId(6)]
		string IncludeSequenceName { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06000C36 RID: 3126
		// (set) Token: 0x06000C37 RID: 3127
		[DispId(7)]
		string EntrySeparator { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06000C38 RID: 3128
		// (set) Token: 0x06000C39 RID: 3129
		[DispId(8)]
		string PageRangeSeparator { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06000C3A RID: 3130
		// (set) Token: 0x06000C3B RID: 3131
		[DispId(9)]
		bool IncludeCategoryHeader { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06000C3C RID: 3132
		// (set) Token: 0x06000C3D RID: 3133
		[DispId(10)]
		string PageNumberSeparator { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06000C3E RID: 3134
		[DispId(11)]
		Range Range { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06000C3F RID: 3135
		// (set) Token: 0x06000C40 RID: 3136
		[DispId(12)]
		WdTabLeader TabLeader { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C41 RID: 3137
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000C42 RID: 3138
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();
	}
}
