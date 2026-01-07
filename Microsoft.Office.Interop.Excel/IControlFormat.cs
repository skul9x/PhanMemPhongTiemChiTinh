using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001AC RID: 428
	[DefaultMember("_Default")]
	[Guid("00024440-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IControlFormat
	{
		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06001E11 RID: 7697
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06001E12 RID: 7698
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06001E13 RID: 7699
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001E14 RID: 7700
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddItem([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001E15 RID: 7701
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveAllItems();

		// Token: 0x06001E16 RID: 7702
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveItem([In] int Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Count);

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06001E17 RID: 7703
		// (set) Token: 0x06001E18 RID: 7704
		[DispId(848)]
		int DropDownLines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06001E19 RID: 7705
		// (set) Token: 0x06001E1A RID: 7706
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06001E1B RID: 7707
		// (set) Token: 0x06001E1C RID: 7708
		[DispId(845)]
		int LargeChange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06001E1D RID: 7709
		// (set) Token: 0x06001E1E RID: 7710
		[DispId(1058)]
		string LinkedCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06001E1F RID: 7711
		[DispId(861)]
		object List { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06001E20 RID: 7712
		// (set) Token: 0x06001E21 RID: 7713
		[DispId(849)]
		int ListCount { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x06001E22 RID: 7714
		// (set) Token: 0x06001E23 RID: 7715
		[DispId(847)]
		string ListFillRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06001E24 RID: 7716
		// (set) Token: 0x06001E25 RID: 7717
		[DispId(850)]
		int ListIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06001E26 RID: 7718
		// (set) Token: 0x06001E27 RID: 7719
		[DispId(616)]
		bool LockedText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06001E28 RID: 7720
		// (set) Token: 0x06001E29 RID: 7721
		[DispId(842)]
		int Max { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06001E2A RID: 7722
		// (set) Token: 0x06001E2B RID: 7723
		[DispId(843)]
		int Min { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06001E2C RID: 7724
		// (set) Token: 0x06001E2D RID: 7725
		[DispId(32)]
		int MultiSelect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06001E2E RID: 7726
		// (set) Token: 0x06001E2F RID: 7727
		[DispId(618)]
		bool PrintObject { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06001E30 RID: 7728
		// (set) Token: 0x06001E31 RID: 7729
		[DispId(844)]
		int SmallChange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06001E32 RID: 7730
		// (set) Token: 0x06001E33 RID: 7731
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06001E34 RID: 7732
		// (set) Token: 0x06001E35 RID: 7733
		[DispId(6)]
		int Value { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
