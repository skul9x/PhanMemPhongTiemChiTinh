using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000CA RID: 202
	[Guid("000C036D-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoDiagram : _IMsoDispObj
	{
		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x060006AE RID: 1710
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x060006AF RID: 1711
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x060006B0 RID: 1712
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x060006B1 RID: 1713
		[DispId(101)]
		DiagramNodes Nodes { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x060006B2 RID: 1714
		[DispId(102)]
		MsoDiagramType Type { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x060006B3 RID: 1715
		// (set) Token: 0x060006B4 RID: 1716
		[DispId(103)]
		MsoTriState AutoLayout { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x060006B5 RID: 1717
		// (set) Token: 0x060006B6 RID: 1718
		[DispId(104)]
		MsoTriState Reverse { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x060006B7 RID: 1719
		// (set) Token: 0x060006B8 RID: 1720
		[DispId(105)]
		MsoTriState AutoFormat { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060006B9 RID: 1721
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Convert([In] MsoDiagramType Type);

		// Token: 0x060006BA RID: 1722
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FitText();
	}
}
