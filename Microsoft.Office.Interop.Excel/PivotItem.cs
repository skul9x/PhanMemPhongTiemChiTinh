using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000247 RID: 583
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("00020876-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface PivotItem
	{
		// Token: 0x170014E7 RID: 5351
		// (get) Token: 0x060029F4 RID: 10740
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014E8 RID: 5352
		// (get) Token: 0x060029F5 RID: 10741
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014E9 RID: 5353
		// (get) Token: 0x060029F6 RID: 10742
		[DispId(150)]
		PivotField Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014EA RID: 5354
		// (get) Token: 0x060029F7 RID: 10743
		[DispId(730)]
		object ChildItems { [DispId(730)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170014EB RID: 5355
		// (get) Token: 0x060029F8 RID: 10744
		[DispId(720)]
		Range DataRange { [DispId(720)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014EC RID: 5356
		// (get) Token: 0x060029F9 RID: 10745
		// (set) Token: 0x060029FA RID: 10746
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014ED RID: 5357
		// (get) Token: 0x060029FB RID: 10747
		[DispId(719)]
		Range LabelRange { [DispId(719)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014EE RID: 5358
		// (get) Token: 0x060029FC RID: 10748
		// (set) Token: 0x060029FD RID: 10749
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014EF RID: 5359
		// (get) Token: 0x060029FE RID: 10750
		[DispId(741)]
		PivotItem ParentItem { [DispId(741)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014F0 RID: 5360
		// (get) Token: 0x060029FF RID: 10751
		[DispId(739)]
		bool ParentShowDetail { [DispId(739)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014F1 RID: 5361
		// (get) Token: 0x06002A00 RID: 10752
		// (set) Token: 0x06002A01 RID: 10753
		[DispId(133)]
		int Position { [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014F2 RID: 5362
		// (get) Token: 0x06002A02 RID: 10754
		// (set) Token: 0x06002A03 RID: 10755
		[DispId(585)]
		bool ShowDetail { [DispId(585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(585)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014F3 RID: 5363
		// (get) Token: 0x06002A04 RID: 10756
		[DispId(721)]
		object SourceName { [DispId(721)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170014F4 RID: 5364
		// (get) Token: 0x06002A05 RID: 10757
		// (set) Token: 0x06002A06 RID: 10758
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014F5 RID: 5365
		// (get) Token: 0x06002A07 RID: 10759
		// (set) Token: 0x06002A08 RID: 10760
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002A09 RID: 10761
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170014F6 RID: 5366
		// (get) Token: 0x06002A0A RID: 10762
		[DispId(1512)]
		bool IsCalculated { [DispId(1512)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014F7 RID: 5367
		// (get) Token: 0x06002A0B RID: 10763
		[DispId(1478)]
		int RecordCount { [DispId(1478)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014F8 RID: 5368
		// (get) Token: 0x06002A0C RID: 10764
		// (set) Token: 0x06002A0D RID: 10765
		[DispId(261)]
		string Formula { [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014F9 RID: 5369
		// (get) Token: 0x06002A0E RID: 10766
		// (set) Token: 0x06002A0F RID: 10767
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014FA RID: 5370
		// (get) Token: 0x06002A10 RID: 10768
		// (set) Token: 0x06002A11 RID: 10769
		[DispId(1850)]
		bool DrilledDown { [DispId(1850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014FB RID: 5371
		// (get) Token: 0x06002A12 RID: 10770
		// (set) Token: 0x06002A13 RID: 10771
		[DispId(2084)]
		string StandardFormula { [DispId(2084)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2084)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014FC RID: 5372
		// (get) Token: 0x06002A14 RID: 10772
		[DispId(2148)]
		string SourceNameStandard { [DispId(2148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002A15 RID: 10773
		[DispId(2580)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DrillTo([MarshalAs(UnmanagedType.BStr)] [In] string Field);
	}
}
