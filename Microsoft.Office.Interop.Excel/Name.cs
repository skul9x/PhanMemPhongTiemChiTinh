using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000283 RID: 643
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("000208B9-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Name
	{
		// Token: 0x17001A2E RID: 6702
		// (get) Token: 0x06003592 RID: 13714
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A2F RID: 6703
		// (get) Token: 0x06003593 RID: 13715
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A30 RID: 6704
		// (get) Token: 0x06003594 RID: 13716
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001A31 RID: 6705
		// (get) Token: 0x06003595 RID: 13717
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001A32 RID: 6706
		// (get) Token: 0x06003596 RID: 13718
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A33 RID: 6707
		// (get) Token: 0x06003597 RID: 13719
		// (set) Token: 0x06003598 RID: 13720
		[DispId(934)]
		string Category { [DispId(934)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(934)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A34 RID: 6708
		// (get) Token: 0x06003599 RID: 13721
		// (set) Token: 0x0600359A RID: 13722
		[DispId(935)]
		string CategoryLocal { [DispId(935)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(935)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600359B RID: 13723
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001A35 RID: 6709
		// (get) Token: 0x0600359C RID: 13724
		// (set) Token: 0x0600359D RID: 13725
		[DispId(936)]
		XlXLMMacroType MacroType { [DispId(936)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(936)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A36 RID: 6710
		// (get) Token: 0x0600359E RID: 13726
		// (set) Token: 0x0600359F RID: 13727
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A37 RID: 6711
		// (get) Token: 0x060035A0 RID: 13728
		// (set) Token: 0x060035A1 RID: 13729
		[DispId(938)]
		object RefersTo { [DispId(938)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(938)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001A38 RID: 6712
		// (get) Token: 0x060035A2 RID: 13730
		// (set) Token: 0x060035A3 RID: 13731
		[DispId(597)]
		string ShortcutKey { [DispId(597)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(597)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A39 RID: 6713
		// (get) Token: 0x060035A4 RID: 13732
		// (set) Token: 0x060035A5 RID: 13733
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A3A RID: 6714
		// (get) Token: 0x060035A6 RID: 13734
		// (set) Token: 0x060035A7 RID: 13735
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A3B RID: 6715
		// (get) Token: 0x060035A8 RID: 13736
		// (set) Token: 0x060035A9 RID: 13737
		[DispId(937)]
		string NameLocal { [DispId(937)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(937)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A3C RID: 6716
		// (get) Token: 0x060035AA RID: 13738
		// (set) Token: 0x060035AB RID: 13739
		[DispId(939)]
		object RefersToLocal { [DispId(939)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(939)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001A3D RID: 6717
		// (get) Token: 0x060035AC RID: 13740
		// (set) Token: 0x060035AD RID: 13741
		[DispId(940)]
		object RefersToR1C1 { [DispId(940)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(940)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001A3E RID: 6718
		// (get) Token: 0x060035AE RID: 13742
		// (set) Token: 0x060035AF RID: 13743
		[DispId(941)]
		object RefersToR1C1Local { [DispId(941)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(941)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001A3F RID: 6719
		// (get) Token: 0x060035B0 RID: 13744
		[DispId(1160)]
		Range RefersToRange { [DispId(1160)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A40 RID: 6720
		// (get) Token: 0x060035B1 RID: 13745
		// (set) Token: 0x060035B2 RID: 13746
		[DispId(910)]
		string Comment { [DispId(910)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(910)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A41 RID: 6721
		// (get) Token: 0x060035B3 RID: 13747
		// (set) Token: 0x060035B4 RID: 13748
		[DispId(2607)]
		bool WorkbookParameter { [DispId(2607)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2607)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001A42 RID: 6722
		// (get) Token: 0x060035B5 RID: 13749
		[DispId(2608)]
		bool ValidWorkbookParameter { [DispId(2608)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
