using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001F7 RID: 503
	[Guid("0002448D-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IOLEDBConnection
	{
		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x060021BC RID: 8636
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x060021BD RID: 8637
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x060021BE RID: 8638
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x060021BF RID: 8639
		[DispId(2074)]
		object ADOConnection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x060021C0 RID: 8640
		// (set) Token: 0x060021C1 RID: 8641
		[DispId(1427)]
		bool BackgroundQuery { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060021C2 RID: 8642
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelRefresh();

		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x060021C3 RID: 8643
		// (set) Token: 0x060021C4 RID: 8644
		[DispId(1829)]
		object CommandText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x060021C5 RID: 8645
		// (set) Token: 0x060021C6 RID: 8646
		[DispId(1830)]
		XlCmdType CommandType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x060021C7 RID: 8647
		// (set) Token: 0x060021C8 RID: 8648
		[DispId(1432)]
		object Connection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x060021C9 RID: 8649
		// (set) Token: 0x060021CA RID: 8650
		[DispId(1477)]
		bool EnableRefresh { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x060021CB RID: 8651
		// (set) Token: 0x060021CC RID: 8652
		[DispId(1835)]
		object LocalConnection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x060021CD RID: 8653
		// (set) Token: 0x060021CE RID: 8654
		[DispId(1832)]
		bool MaintainConnection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060021CF RID: 8655
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MakeConnection();

		// Token: 0x060021D0 RID: 8656
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x060021D1 RID: 8657
		[DispId(696)]
		DateTime RefreshDate { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001113 RID: 4371
		// (get) Token: 0x060021D2 RID: 8658
		[DispId(1587)]
		bool Refreshing { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x060021D3 RID: 8659
		// (set) Token: 0x060021D4 RID: 8660
		[DispId(1479)]
		bool RefreshOnFileOpen { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x060021D5 RID: 8661
		// (set) Token: 0x060021D6 RID: 8662
		[DispId(1833)]
		int RefreshPeriod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x060021D7 RID: 8663
		// (set) Token: 0x060021D8 RID: 8664
		[DispId(2081)]
		XlRobustConnect RobustConnect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060021D9 RID: 8665
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAsODC([MarshalAs(UnmanagedType.BStr)] [In] string ODCFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Keywords);

		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x060021DA RID: 8666
		// (set) Token: 0x060021DB RID: 8667
		[DispId(1481)]
		bool SavePassword { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x060021DC RID: 8668
		// (set) Token: 0x060021DD RID: 8669
		[DispId(2079)]
		string SourceConnectionFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x060021DE RID: 8670
		// (set) Token: 0x060021DF RID: 8671
		[DispId(2080)]
		string SourceDataFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x060021E0 RID: 8672
		[DispId(2077)]
		bool OLAP { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x060021E1 RID: 8673
		// (set) Token: 0x060021E2 RID: 8674
		[DispId(1837)]
		bool UseLocalConnection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x060021E3 RID: 8675
		// (set) Token: 0x060021E4 RID: 8676
		[DispId(2703)]
		int MaxDrillthroughRecords { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x060021E5 RID: 8677
		[DispId(2075)]
		bool IsConnected { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x060021E6 RID: 8678
		// (set) Token: 0x060021E7 RID: 8679
		[DispId(2704)]
		XlCredentialsMethod ServerCredentialsMethod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x060021E8 RID: 8680
		// (set) Token: 0x060021E9 RID: 8681
		[DispId(2705)]
		string ServerSSOApplicationID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x060021EA RID: 8682
		// (set) Token: 0x060021EB RID: 8683
		[DispId(2706)]
		bool AlwaysUseConnectionFile { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x060021EC RID: 8684
		// (set) Token: 0x060021ED RID: 8685
		[DispId(2707)]
		bool ServerFillColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001122 RID: 4386
		// (get) Token: 0x060021EE RID: 8686
		// (set) Token: 0x060021EF RID: 8687
		[DispId(2708)]
		bool ServerFontStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001123 RID: 4387
		// (get) Token: 0x060021F0 RID: 8688
		// (set) Token: 0x060021F1 RID: 8689
		[DispId(2709)]
		bool ServerNumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001124 RID: 4388
		// (get) Token: 0x060021F2 RID: 8690
		// (set) Token: 0x060021F3 RID: 8691
		[DispId(2710)]
		bool ServerTextColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001125 RID: 4389
		// (get) Token: 0x060021F4 RID: 8692
		// (set) Token: 0x060021F5 RID: 8693
		[DispId(2711)]
		bool RetrieveInOfficeUILang { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
