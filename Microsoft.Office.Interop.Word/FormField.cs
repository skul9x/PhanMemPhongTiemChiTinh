using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200010D RID: 269
	[TypeLibType(4288)]
	[DefaultMember("Type")]
	[Guid("00020928-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FormField
	{
		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06000A8A RID: 2698
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06000A8B RID: 2699
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06000A8C RID: 2700
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06000A8D RID: 2701
		[DispId(0)]
		[IndexerName("Type")]
		WdFieldType Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06000A8E RID: 2702
		// (set) Token: 0x06000A8F RID: 2703
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06000A90 RID: 2704
		// (set) Token: 0x06000A91 RID: 2705
		[DispId(3)]
		string EntryMacro { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06000A92 RID: 2706
		// (set) Token: 0x06000A93 RID: 2707
		[DispId(4)]
		string ExitMacro { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06000A94 RID: 2708
		// (set) Token: 0x06000A95 RID: 2709
		[DispId(5)]
		bool OwnHelp { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06000A96 RID: 2710
		// (set) Token: 0x06000A97 RID: 2711
		[DispId(6)]
		bool OwnStatus { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06000A98 RID: 2712
		// (set) Token: 0x06000A99 RID: 2713
		[DispId(7)]
		string HelpText { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06000A9A RID: 2714
		// (set) Token: 0x06000A9B RID: 2715
		[DispId(8)]
		string StatusText { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06000A9C RID: 2716
		// (set) Token: 0x06000A9D RID: 2717
		[DispId(9)]
		bool Enabled { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06000A9E RID: 2718
		// (set) Token: 0x06000A9F RID: 2719
		[DispId(10)]
		string Result { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06000AA0 RID: 2720
		[DispId(11)]
		TextInput TextInput { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06000AA1 RID: 2721
		[DispId(12)]
		CheckBox CheckBox { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06000AA2 RID: 2722
		[DispId(13)]
		DropDown DropDown { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06000AA3 RID: 2723
		[DispId(14)]
		FormField Next { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06000AA4 RID: 2724
		[DispId(15)]
		FormField Previous { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06000AA5 RID: 2725
		// (set) Token: 0x06000AA6 RID: 2726
		[DispId(16)]
		bool CalculateOnExit { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06000AA7 RID: 2727
		[DispId(17)]
		Range Range { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000AA8 RID: 2728
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000AA9 RID: 2729
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000AAA RID: 2730
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000AAB RID: 2731
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
