using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000115 RID: 277
	[Guid("00020920-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface MailMerge
	{
		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06000B07 RID: 2823
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06000B08 RID: 2824
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06000B09 RID: 2825
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06000B0A RID: 2826
		// (set) Token: 0x06000B0B RID: 2827
		[DispId(1)]
		WdMailMergeMainDocType MainDocumentType { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06000B0C RID: 2828
		[DispId(2)]
		WdMailMergeState State { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06000B0D RID: 2829
		// (set) Token: 0x06000B0E RID: 2830
		[DispId(3)]
		WdMailMergeDestination Destination { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06000B0F RID: 2831
		[DispId(4)]
		MailMergeDataSource DataSource { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06000B10 RID: 2832
		[DispId(5)]
		MailMergeFields Fields { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06000B11 RID: 2833
		// (set) Token: 0x06000B12 RID: 2834
		[DispId(6)]
		int ViewMailMergeFieldCodes { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06000B13 RID: 2835
		// (set) Token: 0x06000B14 RID: 2836
		[DispId(7)]
		bool SuppressBlankLines { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06000B15 RID: 2837
		// (set) Token: 0x06000B16 RID: 2838
		[DispId(8)]
		bool MailAsAttachment { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06000B17 RID: 2839
		// (set) Token: 0x06000B18 RID: 2840
		[DispId(9)]
		string MailAddressFieldName { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06000B19 RID: 2841
		// (set) Token: 0x06000B1A RID: 2842
		[DispId(10)]
		string MailSubject { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000B1B RID: 2843
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateDataSource([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeaderRecord, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MSQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Connection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToSource);

		// Token: 0x06000B1C RID: 2844
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateHeaderSource([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeaderRecord);

		// Token: 0x06000B1D RID: 2845
		[TypeLibFunc(64)]
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenDataSource2000([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Connection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement1);

		// Token: 0x06000B1E RID: 2846
		[DispId(104)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenHeaderSource2000([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate);

		// Token: 0x06000B1F RID: 2847
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pause);

		// Token: 0x06000B20 RID: 2848
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Check();

		// Token: 0x06000B21 RID: 2849
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EditDataSource();

		// Token: 0x06000B22 RID: 2850
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EditHeaderSource();

		// Token: 0x06000B23 RID: 2851
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EditMainDocument();

		// Token: 0x06000B24 RID: 2852
		[DispId(111)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UseAddressBook([MarshalAs(UnmanagedType.BStr)] [In] string Type);

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06000B25 RID: 2853
		// (set) Token: 0x06000B26 RID: 2854
		[DispId(11)]
		bool HighlightMergeFields { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06000B27 RID: 2855
		// (set) Token: 0x06000B28 RID: 2856
		[DispId(12)]
		WdMailMergeMailFormat MailFormat { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06000B29 RID: 2857
		// (set) Token: 0x06000B2A RID: 2858
		[DispId(13)]
		string ShowSendToCustom { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06000B2B RID: 2859
		// (set) Token: 0x06000B2C RID: 2860
		[DispId(14)]
		int WizardState { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000B2D RID: 2861
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenDataSource([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Connection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OpenExclusive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubType);

		// Token: 0x06000B2E RID: 2862
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenHeaderSource([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OpenExclusive);

		// Token: 0x06000B2F RID: 2863
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowWizard([MarshalAs(UnmanagedType.Struct)] [In] ref object InitialState, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowDocumentStep, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowTemplateStep, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowDataStep, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowWriteStep, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowPreviewStep, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowMergeStep);
	}
}
