using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002DC RID: 732
	[Guid("0002445B-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface ErrorCheckingOptions
	{
		// Token: 0x17001EC1 RID: 7873
		// (get) Token: 0x06003D54 RID: 15700
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EC2 RID: 7874
		// (get) Token: 0x06003D55 RID: 15701
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001EC3 RID: 7875
		// (get) Token: 0x06003D56 RID: 15702
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001EC4 RID: 7876
		// (get) Token: 0x06003D57 RID: 15703
		// (set) Token: 0x06003D58 RID: 15704
		[DispId(2201)]
		bool BackgroundChecking { [DispId(2201)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2201)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EC5 RID: 7877
		// (get) Token: 0x06003D59 RID: 15705
		// (set) Token: 0x06003D5A RID: 15706
		[DispId(2202)]
		XlColorIndex IndicatorColorIndex { [DispId(2202)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2202)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EC6 RID: 7878
		// (get) Token: 0x06003D5B RID: 15707
		// (set) Token: 0x06003D5C RID: 15708
		[DispId(2203)]
		bool EvaluateToError { [DispId(2203)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2203)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EC7 RID: 7879
		// (get) Token: 0x06003D5D RID: 15709
		// (set) Token: 0x06003D5E RID: 15710
		[DispId(2204)]
		bool TextDate { [DispId(2204)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2204)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EC8 RID: 7880
		// (get) Token: 0x06003D5F RID: 15711
		// (set) Token: 0x06003D60 RID: 15712
		[DispId(2205)]
		bool NumberAsText { [DispId(2205)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2205)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EC9 RID: 7881
		// (get) Token: 0x06003D61 RID: 15713
		// (set) Token: 0x06003D62 RID: 15714
		[DispId(2206)]
		bool InconsistentFormula { [DispId(2206)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2206)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ECA RID: 7882
		// (get) Token: 0x06003D63 RID: 15715
		// (set) Token: 0x06003D64 RID: 15716
		[DispId(2207)]
		bool OmittedCells { [DispId(2207)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2207)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ECB RID: 7883
		// (get) Token: 0x06003D65 RID: 15717
		// (set) Token: 0x06003D66 RID: 15718
		[DispId(2208)]
		bool UnlockedFormulaCells { [DispId(2208)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2208)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ECC RID: 7884
		// (get) Token: 0x06003D67 RID: 15719
		// (set) Token: 0x06003D68 RID: 15720
		[DispId(2209)]
		bool EmptyCellReferences { [DispId(2209)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2209)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ECD RID: 7885
		// (get) Token: 0x06003D69 RID: 15721
		// (set) Token: 0x06003D6A RID: 15722
		[DispId(2296)]
		bool ListDataValidation { [DispId(2296)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2296)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001ECE RID: 7886
		// (get) Token: 0x06003D6B RID: 15723
		// (set) Token: 0x06003D6C RID: 15724
		[DispId(2675)]
		bool InconsistentTableFormula { [DispId(2675)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2675)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
