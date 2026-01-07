using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200012F RID: 303
	[DefaultMember("Name")]
	[Guid("00020979-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CaptionLabel
	{
		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06000DA7 RID: 3495
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06000DA8 RID: 3496
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06000DA9 RID: 3497
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06000DAA RID: 3498
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06000DAB RID: 3499
		[DispId(1)]
		bool BuiltIn { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06000DAC RID: 3500
		[DispId(2)]
		WdCaptionLabelID ID { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06000DAD RID: 3501
		// (set) Token: 0x06000DAE RID: 3502
		[DispId(3)]
		bool IncludeChapterNumber { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06000DAF RID: 3503
		// (set) Token: 0x06000DB0 RID: 3504
		[DispId(4)]
		WdCaptionNumberStyle NumberStyle { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06000DB1 RID: 3505
		// (set) Token: 0x06000DB2 RID: 3506
		[DispId(5)]
		int ChapterStyleLevel { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06000DB3 RID: 3507
		// (set) Token: 0x06000DB4 RID: 3508
		[DispId(6)]
		WdSeparatorType Separator { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06000DB5 RID: 3509
		// (set) Token: 0x06000DB6 RID: 3510
		[DispId(7)]
		WdCaptionPosition Position { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000DB7 RID: 3511
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
