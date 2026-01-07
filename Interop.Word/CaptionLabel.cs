using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200012F RID: 303
	[DefaultMember("Name")]
	[Guid("00020979-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CaptionLabel
	{
		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06000BB3 RID: 2995
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06000BB4 RID: 2996
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06000BB5 RID: 2997
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06000BB6 RID: 2998
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06000BB7 RID: 2999
		[DispId(1)]
		bool BuiltIn { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06000BB8 RID: 3000
		[DispId(2)]
		WdCaptionLabelID ID { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06000BB9 RID: 3001
		// (set) Token: 0x06000BBA RID: 3002
		[DispId(3)]
		bool IncludeChapterNumber { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06000BBB RID: 3003
		// (set) Token: 0x06000BBC RID: 3004
		[DispId(4)]
		WdCaptionNumberStyle NumberStyle { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06000BBD RID: 3005
		// (set) Token: 0x06000BBE RID: 3006
		[DispId(5)]
		int ChapterStyleLevel { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06000BBF RID: 3007
		// (set) Token: 0x06000BC0 RID: 3008
		[DispId(6)]
		WdSeparatorType Separator { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06000BC1 RID: 3009
		// (set) Token: 0x06000BC2 RID: 3010
		[DispId(7)]
		WdCaptionPosition Position { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BC3 RID: 3011
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
