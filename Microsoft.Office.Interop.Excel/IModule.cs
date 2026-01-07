using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000160 RID: 352
	[Guid("000208AD-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IModule
	{
		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06001619 RID: 5657
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x0600161A RID: 5658
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x0600161B RID: 5659
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600161C RID: 5660
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x0600161D RID: 5661
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x0600161E RID: 5662
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x0600161F RID: 5663
		[DispId(1373)]
		string CodeName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06001620 RID: 5664
		// (set) Token: 0x06001621 RID: 5665
		[DispId(-2147418112)]
		string _CodeName { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06001622 RID: 5666
		[DispId(486)]
		int Index { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001623 RID: 5667
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06001624 RID: 5668
		// (set) Token: 0x06001625 RID: 5669
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06001626 RID: 5670
		[DispId(502)]
		object Next { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06001627 RID: 5671
		// (set) Token: 0x06001628 RID: 5672
		[DispId(628)]
		string OnDoubleClick { [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06001629 RID: 5673
		// (set) Token: 0x0600162A RID: 5674
		[DispId(1031)]
		string OnSheetActivate { [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x0600162B RID: 5675
		// (set) Token: 0x0600162C RID: 5676
		[DispId(1081)]
		string OnSheetDeactivate { [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x0600162D RID: 5677
		[DispId(998)]
		PageSetup PageSetup { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x0600162E RID: 5678
		[DispId(503)]
		object Previous { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600162F RID: 5679
		[TypeLibFunc(1088)]
		[LCIDConversion(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x06001630 RID: 5680
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy18();

		// Token: 0x06001631 RID: 5681
		[TypeLibFunc(1088)]
		[LCIDConversion(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x06001632 RID: 5682
		[DispId(292)]
		bool ProtectContents { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001633 RID: 5683
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy21();

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x06001634 RID: 5684
		[DispId(1159)]
		bool ProtectionMode { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001635 RID: 5685
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy23();

		// Token: 0x06001636 RID: 5686
		[TypeLibFunc(1088)]
		[LCIDConversion(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x06001637 RID: 5687
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06001638 RID: 5688
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06001639 RID: 5689
		// (set) Token: 0x0600163A RID: 5690
		[DispId(558)]
		XlSheetVisibility Visible { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x0600163B RID: 5691
		[DispId(1377)]
		Shapes Shapes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600163C RID: 5692
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object InsertFile([MarshalAs(UnmanagedType.Struct)] [In] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Merge);

		// Token: 0x0600163D RID: 5693
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x0600163E RID: 5694
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x0600163F RID: 5695
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PrintOut_2([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x06001640 RID: 5696
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);
	}
}
