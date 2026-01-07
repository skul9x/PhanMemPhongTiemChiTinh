using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002C8 RID: 712
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("00024440-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ControlFormat
	{
		// Token: 0x17001E00 RID: 7680
		// (get) Token: 0x06003C34 RID: 15412
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E01 RID: 7681
		// (get) Token: 0x06003C35 RID: 15413
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E02 RID: 7682
		// (get) Token: 0x06003C36 RID: 15414
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003C37 RID: 15415
		[DispId(851)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AddItem([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06003C38 RID: 15416
		[DispId(853)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RemoveAllItems();

		// Token: 0x06003C39 RID: 15417
		[DispId(852)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RemoveItem([In] int Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Count);

		// Token: 0x17001E03 RID: 7683
		// (get) Token: 0x06003C3A RID: 15418
		// (set) Token: 0x06003C3B RID: 15419
		[DispId(848)]
		int DropDownLines { [DispId(848)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(848)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E04 RID: 7684
		// (get) Token: 0x06003C3C RID: 15420
		// (set) Token: 0x06003C3D RID: 15421
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E05 RID: 7685
		// (get) Token: 0x06003C3E RID: 15422
		// (set) Token: 0x06003C3F RID: 15423
		[DispId(845)]
		int LargeChange { [DispId(845)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(845)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E06 RID: 7686
		// (get) Token: 0x06003C40 RID: 15424
		// (set) Token: 0x06003C41 RID: 15425
		[DispId(1058)]
		string LinkedCell { [DispId(1058)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1058)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E07 RID: 7687
		// (get) Token: 0x06003C42 RID: 15426
		[DispId(861)]
		object List { [DispId(861)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001E08 RID: 7688
		// (get) Token: 0x06003C43 RID: 15427
		// (set) Token: 0x06003C44 RID: 15428
		[DispId(849)]
		int ListCount { [DispId(849)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(849)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E09 RID: 7689
		// (get) Token: 0x06003C45 RID: 15429
		// (set) Token: 0x06003C46 RID: 15430
		[DispId(847)]
		string ListFillRange { [DispId(847)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(847)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E0A RID: 7690
		// (get) Token: 0x06003C47 RID: 15431
		// (set) Token: 0x06003C48 RID: 15432
		[DispId(850)]
		int ListIndex { [DispId(850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E0B RID: 7691
		// (get) Token: 0x06003C49 RID: 15433
		// (set) Token: 0x06003C4A RID: 15434
		[DispId(616)]
		bool LockedText { [DispId(616)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(616)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E0C RID: 7692
		// (get) Token: 0x06003C4B RID: 15435
		// (set) Token: 0x06003C4C RID: 15436
		[DispId(842)]
		int Max { [DispId(842)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(842)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E0D RID: 7693
		// (get) Token: 0x06003C4D RID: 15437
		// (set) Token: 0x06003C4E RID: 15438
		[DispId(843)]
		int Min { [DispId(843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E0E RID: 7694
		// (get) Token: 0x06003C4F RID: 15439
		// (set) Token: 0x06003C50 RID: 15440
		[DispId(32)]
		int MultiSelect { [DispId(32)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E0F RID: 7695
		// (get) Token: 0x06003C51 RID: 15441
		// (set) Token: 0x06003C52 RID: 15442
		[DispId(618)]
		bool PrintObject { [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E10 RID: 7696
		// (get) Token: 0x06003C53 RID: 15443
		// (set) Token: 0x06003C54 RID: 15444
		[DispId(844)]
		int SmallChange { [DispId(844)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(844)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E11 RID: 7697
		// (get) Token: 0x06003C55 RID: 15445
		// (set) Token: 0x06003C56 RID: 15446
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E12 RID: 7698
		// (get) Token: 0x06003C57 RID: 15447
		// (set) Token: 0x06003C58 RID: 15448
		[DispId(6)]
		int Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
