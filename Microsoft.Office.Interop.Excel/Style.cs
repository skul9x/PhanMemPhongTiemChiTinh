using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200022B RID: 555
	[Guid("00020852-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface Style
	{
		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x060026A3 RID: 9891
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700131F RID: 4895
		// (get) Token: 0x060026A4 RID: 9892
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001320 RID: 4896
		// (get) Token: 0x060026A5 RID: 9893
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001321 RID: 4897
		// (get) Token: 0x060026A6 RID: 9894
		// (set) Token: 0x060026A7 RID: 9895
		[DispId(1063)]
		bool AddIndent { [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001322 RID: 4898
		// (get) Token: 0x060026A8 RID: 9896
		[DispId(553)]
		bool BuiltIn { [DispId(553)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001323 RID: 4899
		// (get) Token: 0x060026A9 RID: 9897
		[DispId(435)]
		Borders Borders { [DispId(435)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060026AA RID: 9898
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001324 RID: 4900
		// (get) Token: 0x060026AB RID: 9899
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001325 RID: 4901
		// (get) Token: 0x060026AC RID: 9900
		// (set) Token: 0x060026AD RID: 9901
		[DispId(262)]
		bool FormulaHidden { [DispId(262)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(262)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001326 RID: 4902
		// (get) Token: 0x060026AE RID: 9902
		// (set) Token: 0x060026AF RID: 9903
		[DispId(136)]
		XlHAlign HorizontalAlignment { [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001327 RID: 4903
		// (get) Token: 0x060026B0 RID: 9904
		// (set) Token: 0x060026B1 RID: 9905
		[DispId(413)]
		bool IncludeAlignment { [DispId(413)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(413)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001328 RID: 4904
		// (get) Token: 0x060026B2 RID: 9906
		// (set) Token: 0x060026B3 RID: 9907
		[DispId(414)]
		bool IncludeBorder { [DispId(414)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(414)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x060026B4 RID: 9908
		// (set) Token: 0x060026B5 RID: 9909
		[DispId(415)]
		bool IncludeFont { [DispId(415)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(415)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700132A RID: 4906
		// (get) Token: 0x060026B6 RID: 9910
		// (set) Token: 0x060026B7 RID: 9911
		[DispId(416)]
		bool IncludeNumber { [DispId(416)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(416)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700132B RID: 4907
		// (get) Token: 0x060026B8 RID: 9912
		// (set) Token: 0x060026B9 RID: 9913
		[DispId(417)]
		bool IncludePatterns { [DispId(417)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(417)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700132C RID: 4908
		// (get) Token: 0x060026BA RID: 9914
		// (set) Token: 0x060026BB RID: 9915
		[DispId(418)]
		bool IncludeProtection { [DispId(418)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(418)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700132D RID: 4909
		// (get) Token: 0x060026BC RID: 9916
		// (set) Token: 0x060026BD RID: 9917
		[DispId(201)]
		int IndentLevel { [DispId(201)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(201)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700132E RID: 4910
		// (get) Token: 0x060026BE RID: 9918
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700132F RID: 4911
		// (get) Token: 0x060026BF RID: 9919
		// (set) Token: 0x060026C0 RID: 9920
		[DispId(269)]
		bool Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001330 RID: 4912
		// (get) Token: 0x060026C1 RID: 9921
		// (set) Token: 0x060026C2 RID: 9922
		[DispId(208)]
		object MergeCells { [DispId(208)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(208)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001331 RID: 4913
		// (get) Token: 0x060026C3 RID: 9923
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001332 RID: 4914
		// (get) Token: 0x060026C4 RID: 9924
		[DispId(937)]
		string NameLocal { [DispId(937)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001333 RID: 4915
		// (get) Token: 0x060026C5 RID: 9925
		// (set) Token: 0x060026C6 RID: 9926
		[DispId(193)]
		string NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001334 RID: 4916
		// (get) Token: 0x060026C7 RID: 9927
		// (set) Token: 0x060026C8 RID: 9928
		[DispId(1097)]
		string NumberFormatLocal { [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001335 RID: 4917
		// (get) Token: 0x060026C9 RID: 9929
		// (set) Token: 0x060026CA RID: 9930
		[DispId(134)]
		XlOrientation Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001336 RID: 4918
		// (get) Token: 0x060026CB RID: 9931
		// (set) Token: 0x060026CC RID: 9932
		[DispId(209)]
		bool ShrinkToFit { [DispId(209)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(209)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001337 RID: 4919
		// (get) Token: 0x060026CD RID: 9933
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001338 RID: 4920
		// (get) Token: 0x060026CE RID: 9934
		// (set) Token: 0x060026CF RID: 9935
		[DispId(137)]
		XlVAlign VerticalAlignment { [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001339 RID: 4921
		// (get) Token: 0x060026D0 RID: 9936
		// (set) Token: 0x060026D1 RID: 9937
		[DispId(276)]
		bool WrapText { [DispId(276)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(276)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700133A RID: 4922
		// (get) Token: 0x060026D2 RID: 9938
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700133B RID: 4923
		// (get) Token: 0x060026D3 RID: 9939
		// (set) Token: 0x060026D4 RID: 9940
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
