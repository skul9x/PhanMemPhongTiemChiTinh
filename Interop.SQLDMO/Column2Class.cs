using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001C9 RID: 457
	[ClassInterface(0)]
	[Guid("100205C1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class Column2Class : _Column2, Column2, _Column
	{
		// Token: 0x060025FA RID: 9722
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern Column2Class();

		// Token: 0x170012E6 RID: 4838
		// (get) Token: 0x060025FB RID: 9723
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012E7 RID: 4839
		// (get) Token: 0x060025FC RID: 9724
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012E8 RID: 4840
		// (get) Token: 0x060025FD RID: 9725
		// (set) Token: 0x060025FE RID: 9726
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012E9 RID: 4841
		// (get) Token: 0x060025FF RID: 9727
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012EA RID: 4842
		// (get) Token: 0x06002600 RID: 9728
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012EB RID: 4843
		// (get) Token: 0x06002601 RID: 9729
		// (set) Token: 0x06002602 RID: 9730
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012EC RID: 4844
		// (get) Token: 0x06002603 RID: 9731
		// (set) Token: 0x06002604 RID: 9732
		[DispId(10)]
		public virtual extern int IdentityIncrement { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012ED RID: 4845
		// (get) Token: 0x06002605 RID: 9733
		// (set) Token: 0x06002606 RID: 9734
		[DispId(11)]
		public virtual extern int IdentitySeed { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012EE RID: 4846
		// (get) Token: 0x06002607 RID: 9735
		[DispId(12)]
		public virtual extern DRIDefault DRIDefault { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012EF RID: 4847
		// (get) Token: 0x06002608 RID: 9736
		[DispId(13)]
		public virtual extern bool InPrimaryKey { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012F0 RID: 4848
		// (get) Token: 0x06002609 RID: 9737
		// (set) Token: 0x0600260A RID: 9738
		[DispId(14)]
		public virtual extern string Datatype { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012F1 RID: 4849
		// (get) Token: 0x0600260B RID: 9739
		[DispId(15)]
		public virtual extern string PhysicalDatatype { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170012F2 RID: 4850
		// (get) Token: 0x0600260C RID: 9740
		// (set) Token: 0x0600260D RID: 9741
		[DispId(16)]
		public virtual extern int Length { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012F3 RID: 4851
		// (get) Token: 0x0600260E RID: 9742
		// (set) Token: 0x0600260F RID: 9743
		[DispId(17)]
		public virtual extern string Default { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012F4 RID: 4852
		// (get) Token: 0x06002610 RID: 9744
		// (set) Token: 0x06002611 RID: 9745
		[DispId(18)]
		public virtual extern string Rule { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012F5 RID: 4853
		// (get) Token: 0x06002612 RID: 9746
		// (set) Token: 0x06002613 RID: 9747
		[DispId(19)]
		public virtual extern bool AllowNulls { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012F6 RID: 4854
		// (get) Token: 0x06002614 RID: 9748
		[DispId(20)]
		public virtual extern int ID { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012F7 RID: 4855
		// (get) Token: 0x06002615 RID: 9749
		// (set) Token: 0x06002616 RID: 9750
		[DispId(21)]
		public virtual extern bool Identity { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012F8 RID: 4856
		// (get) Token: 0x06002617 RID: 9751
		// (set) Token: 0x06002618 RID: 9752
		[DispId(22)]
		public virtual extern int NumericPrecision { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012F9 RID: 4857
		// (get) Token: 0x06002619 RID: 9753
		// (set) Token: 0x0600261A RID: 9754
		[DispId(23)]
		public virtual extern int NumericScale { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600261B RID: 9755
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x0600261C RID: 9756
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListKeys();

		// Token: 0x170012FA RID: 4858
		// (get) Token: 0x0600261D RID: 9757
		// (set) Token: 0x0600261E RID: 9758
		[DispId(24)]
		public virtual extern bool IsRowGuidCol { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012FB RID: 4859
		// (get) Token: 0x0600261F RID: 9759
		// (set) Token: 0x06002620 RID: 9760
		[DispId(25)]
		public virtual extern bool IsComputed { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012FC RID: 4860
		// (get) Token: 0x06002621 RID: 9761
		// (set) Token: 0x06002622 RID: 9762
		[DispId(26)]
		public virtual extern string ComputedText { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170012FD RID: 4861
		// (get) Token: 0x06002623 RID: 9763
		// (set) Token: 0x06002624 RID: 9764
		[DispId(27)]
		public virtual extern bool NotForRepl { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002625 RID: 9765
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateStatisticsWith([In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x170012FE RID: 4862
		// (get) Token: 0x06002626 RID: 9766
		// (set) Token: 0x06002627 RID: 9767
		[DispId(28)]
		public virtual extern bool FullTextIndex { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012FF RID: 4863
		// (get) Token: 0x06002628 RID: 9768
		[DispId(29)]
		public virtual extern bool AnsiPaddingStatus { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001300 RID: 4864
		// (get) Token: 0x06002629 RID: 9769
		[DispId(30)]
		public virtual extern string DefaultOwner { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001301 RID: 4865
		// (get) Token: 0x0600262A RID: 9770
		[DispId(31)]
		public virtual extern string RuleOwner { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600262B RID: 9771
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BindDefault([MarshalAs(UnmanagedType.BStr)] [In] string DefaultOwner, [MarshalAs(UnmanagedType.BStr)] [In] string DefaultName, [In] bool Bind);

		// Token: 0x0600262C RID: 9772
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BindRule([MarshalAs(UnmanagedType.BStr)] [In] string RuleOwner, [MarshalAs(UnmanagedType.BStr)] [In] string RuleName, [In] bool Bind);

		// Token: 0x17001302 RID: 4866
		// (get) Token: 0x0600262D RID: 9773
		// (set) Token: 0x0600262E RID: 9774
		[DispId(32)]
		public virtual extern string Collation { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600262F RID: 9775
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetFullTextIndexWithOptions([In] bool Index, [In] int LanguageID = -1, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnType = "0");

		// Token: 0x17001303 RID: 4867
		// (get) Token: 0x06002630 RID: 9776
		[DispId(33)]
		public virtual extern string FullTextImageColumnType { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001304 RID: 4868
		// (get) Token: 0x06002631 RID: 9777
		[DispId(34)]
		public virtual extern int FullTextColumnLanguageID { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002632 RID: 9778
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AlterDataType([MarshalAs(UnmanagedType.BStr)] [In] string Datatype, [In] int Length = -1, [In] int Precision = -1, [In] int Scale = -1);

		// Token: 0x17001305 RID: 4869
		// (get) Token: 0x06002633 RID: 9779
		public virtual extern Application _Column_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001306 RID: 4870
		// (get) Token: 0x06002634 RID: 9780
		public virtual extern _IVSQLDMOStdObject _Column_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001307 RID: 4871
		// (get) Token: 0x06002635 RID: 9781
		// (set) Token: 0x06002636 RID: 9782
		public virtual extern int _Column_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001308 RID: 4872
		// (get) Token: 0x06002637 RID: 9783
		public virtual extern SQLDMO_OBJECT_TYPE _Column_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001309 RID: 4873
		// (get) Token: 0x06002638 RID: 9784
		public virtual extern Properties _Column_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700130A RID: 4874
		// (get) Token: 0x06002639 RID: 9785
		// (set) Token: 0x0600263A RID: 9786
		public virtual extern string _Column_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700130B RID: 4875
		// (get) Token: 0x0600263B RID: 9787
		// (set) Token: 0x0600263C RID: 9788
		public virtual extern int _Column_IdentityIncrement { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700130C RID: 4876
		// (get) Token: 0x0600263D RID: 9789
		// (set) Token: 0x0600263E RID: 9790
		public virtual extern int _Column_IdentitySeed { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700130D RID: 4877
		// (get) Token: 0x0600263F RID: 9791
		public virtual extern DRIDefault _Column_DRIDefault { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700130E RID: 4878
		// (get) Token: 0x06002640 RID: 9792
		public virtual extern bool _Column_InPrimaryKey { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700130F RID: 4879
		// (get) Token: 0x06002641 RID: 9793
		// (set) Token: 0x06002642 RID: 9794
		public virtual extern string _Column_Datatype { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001310 RID: 4880
		// (get) Token: 0x06002643 RID: 9795
		public virtual extern string _Column_PhysicalDatatype { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x06002644 RID: 9796
		// (set) Token: 0x06002645 RID: 9797
		public virtual extern int _Column_Length { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x06002646 RID: 9798
		// (set) Token: 0x06002647 RID: 9799
		public virtual extern string _Column_Default { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001313 RID: 4883
		// (get) Token: 0x06002648 RID: 9800
		// (set) Token: 0x06002649 RID: 9801
		public virtual extern string _Column_Rule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x0600264A RID: 9802
		// (set) Token: 0x0600264B RID: 9803
		public virtual extern bool _Column_AllowNulls { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x0600264C RID: 9804
		public virtual extern int _Column_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x0600264D RID: 9805
		// (set) Token: 0x0600264E RID: 9806
		public virtual extern bool _Column_Identity { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x0600264F RID: 9807
		// (set) Token: 0x06002650 RID: 9808
		public virtual extern int _Column_NumericPrecision { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001318 RID: 4888
		// (get) Token: 0x06002651 RID: 9809
		// (set) Token: 0x06002652 RID: 9810
		public virtual extern int _Column_NumericScale { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002653 RID: 9811
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Column_Remove();

		// Token: 0x06002654 RID: 9812
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Column_ListKeys();

		// Token: 0x17001319 RID: 4889
		// (get) Token: 0x06002655 RID: 9813
		// (set) Token: 0x06002656 RID: 9814
		public virtual extern bool _Column_IsRowGuidCol { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x06002657 RID: 9815
		// (set) Token: 0x06002658 RID: 9816
		public virtual extern bool _Column_IsComputed { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x06002659 RID: 9817
		// (set) Token: 0x0600265A RID: 9818
		public virtual extern string _Column_ComputedText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x0600265B RID: 9819
		// (set) Token: 0x0600265C RID: 9820
		public virtual extern bool _Column_NotForRepl { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600265D RID: 9821
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Column_UpdateStatisticsWith([In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x1700131D RID: 4893
		// (get) Token: 0x0600265E RID: 9822
		// (set) Token: 0x0600265F RID: 9823
		public virtual extern bool _Column_FullTextIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x06002660 RID: 9824
		public virtual extern bool _Column_AnsiPaddingStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700131F RID: 4895
		// (get) Token: 0x06002661 RID: 9825
		public virtual extern string _Column_DefaultOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001320 RID: 4896
		// (get) Token: 0x06002662 RID: 9826
		public virtual extern string _Column_RuleOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002663 RID: 9827
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Column_BindDefault([MarshalAs(UnmanagedType.BStr)] [In] string DefaultOwner, [MarshalAs(UnmanagedType.BStr)] [In] string DefaultName, [In] bool Bind);

		// Token: 0x06002664 RID: 9828
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Column_BindRule([MarshalAs(UnmanagedType.BStr)] [In] string RuleOwner, [MarshalAs(UnmanagedType.BStr)] [In] string RuleName, [In] bool Bind);
	}
}
