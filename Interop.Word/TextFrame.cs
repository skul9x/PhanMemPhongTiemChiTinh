using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x02000158 RID: 344
	[Guid("000209B2-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TextFrame
	{
		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06000E08 RID: 3592
		[DispId(8000)]
		Application Application { [DispId(8000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06000E09 RID: 3593
		[DispId(8001)]
		int Creator { [DispId(8001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06000E0A RID: 3594
		[DispId(1)]
		Shape Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06000E0B RID: 3595
		// (set) Token: 0x06000E0C RID: 3596
		[DispId(100)]
		float MarginBottom { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06000E0D RID: 3597
		// (set) Token: 0x06000E0E RID: 3598
		[DispId(101)]
		float MarginLeft { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06000E0F RID: 3599
		// (set) Token: 0x06000E10 RID: 3600
		[DispId(102)]
		float MarginRight { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06000E11 RID: 3601
		// (set) Token: 0x06000E12 RID: 3602
		[DispId(103)]
		float MarginTop { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06000E13 RID: 3603
		// (set) Token: 0x06000E14 RID: 3604
		[DispId(104)]
		MsoTextOrientation Orientation { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06000E15 RID: 3605
		[DispId(1001)]
		Range TextRange { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06000E16 RID: 3606
		[DispId(1002)]
		Range ContainingRange { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06000E17 RID: 3607
		// (set) Token: 0x06000E18 RID: 3608
		[DispId(5001)]
		TextFrame Next { [DispId(5001)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5001)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06000E19 RID: 3609
		// (set) Token: 0x06000E1A RID: 3610
		[DispId(5002)]
		TextFrame Previous { [DispId(5002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5002)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06000E1B RID: 3611
		[DispId(5003)]
		bool Overflowing { [DispId(5003)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06000E1C RID: 3612
		[DispId(5008)]
		int HasText { [DispId(5008)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000E1D RID: 3613
		[DispId(5004)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BreakForwardLink();

		// Token: 0x06000E1E RID: 3614
		[DispId(5006)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool ValidLinkTarget([MarshalAs(UnmanagedType.Interface)] [In] TextFrame TargetTextFrame);
	}
}
