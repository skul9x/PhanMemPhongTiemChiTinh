using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002D9 RID: 729
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024458-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PivotCell
	{
		// Token: 0x17001E9E RID: 7838
		// (get) Token: 0x06003D23 RID: 15651
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E9F RID: 7839
		// (get) Token: 0x06003D24 RID: 15652
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001EA0 RID: 7840
		// (get) Token: 0x06003D25 RID: 15653
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001EA1 RID: 7841
		// (get) Token: 0x06003D26 RID: 15654
		[DispId(2189)]
		XlPivotCellType PivotCellType { [DispId(2189)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001EA2 RID: 7842
		// (get) Token: 0x06003D27 RID: 15655
		[DispId(716)]
		PivotTable PivotTable { [DispId(716)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EA3 RID: 7843
		// (get) Token: 0x06003D28 RID: 15656
		[DispId(2091)]
		PivotField DataField { [DispId(2091)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EA4 RID: 7844
		// (get) Token: 0x06003D29 RID: 15657
		[DispId(731)]
		PivotField PivotField { [DispId(731)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EA5 RID: 7845
		// (get) Token: 0x06003D2A RID: 15658
		[DispId(740)]
		PivotItem PivotItem { [DispId(740)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EA6 RID: 7846
		// (get) Token: 0x06003D2B RID: 15659
		[DispId(2190)]
		PivotItemList RowItems { [DispId(2190)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EA7 RID: 7847
		// (get) Token: 0x06003D2C RID: 15660
		[DispId(2191)]
		PivotItemList ColumnItems { [DispId(2191)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EA8 RID: 7848
		// (get) Token: 0x06003D2D RID: 15661
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EA9 RID: 7849
		// (get) Token: 0x06003D2E RID: 15662
		[DispId(2295)]
		string Dummy18 { [DispId(2295)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001EAA RID: 7850
		// (get) Token: 0x06003D2F RID: 15663
		[DispId(2193)]
		XlConsolidationFunction CustomSubtotalFunction { [DispId(2193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001EAB RID: 7851
		// (get) Token: 0x06003D30 RID: 15664
		[DispId(2673)]
		PivotLine PivotRowLine { [DispId(2673)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EAC RID: 7852
		// (get) Token: 0x06003D31 RID: 15665
		[DispId(2674)]
		PivotLine PivotColumnLine { [DispId(2674)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
