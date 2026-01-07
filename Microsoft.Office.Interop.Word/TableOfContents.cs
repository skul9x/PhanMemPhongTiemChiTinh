using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000122 RID: 290
	[Guid("00020913-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TableOfContents
	{
		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06000BFF RID: 3071
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06000C00 RID: 3072
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06000C01 RID: 3073
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06000C02 RID: 3074
		// (set) Token: 0x06000C03 RID: 3075
		[DispId(1)]
		bool UseHeadingStyles { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06000C04 RID: 3076
		// (set) Token: 0x06000C05 RID: 3077
		[DispId(2)]
		bool UseFields { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06000C06 RID: 3078
		// (set) Token: 0x06000C07 RID: 3079
		[DispId(3)]
		int UpperHeadingLevel { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06000C08 RID: 3080
		// (set) Token: 0x06000C09 RID: 3081
		[DispId(4)]
		int LowerHeadingLevel { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06000C0A RID: 3082
		// (set) Token: 0x06000C0B RID: 3083
		[DispId(5)]
		string TableID { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06000C0C RID: 3084
		[DispId(6)]
		HeadingStyles HeadingStyles { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06000C0D RID: 3085
		// (set) Token: 0x06000C0E RID: 3086
		[DispId(7)]
		bool RightAlignPageNumbers { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06000C0F RID: 3087
		// (set) Token: 0x06000C10 RID: 3088
		[DispId(8)]
		bool IncludePageNumbers { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06000C11 RID: 3089
		[DispId(9)]
		Range Range { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06000C12 RID: 3090
		// (set) Token: 0x06000C13 RID: 3091
		[DispId(10)]
		WdTabLeader TabLeader { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C14 RID: 3092
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000C15 RID: 3093
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdatePageNumbers();

		// Token: 0x06000C16 RID: 3094
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06000C17 RID: 3095
		// (set) Token: 0x06000C18 RID: 3096
		[DispId(11)]
		bool UseHyperlinks { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06000C19 RID: 3097
		// (set) Token: 0x06000C1A RID: 3098
		[DispId(12)]
		bool HidePageNumbersInWeb { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
