using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200031F RID: 799
	[Guid("0002449F-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface UniqueValues
	{
		// Token: 0x170020E3 RID: 8419
		// (get) Token: 0x06004074 RID: 16500
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020E4 RID: 8420
		// (get) Token: 0x06004075 RID: 16501
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170020E5 RID: 8421
		// (get) Token: 0x06004076 RID: 16502
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170020E6 RID: 8422
		// (get) Token: 0x06004077 RID: 16503
		// (set) Token: 0x06004078 RID: 16504
		[DispId(985)]
		int Priority { [DispId(985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170020E7 RID: 8423
		// (get) Token: 0x06004079 RID: 16505
		// (set) Token: 0x0600407A RID: 16506
		[DispId(2625)]
		bool StopIfTrue { [DispId(2625)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2625)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170020E8 RID: 8424
		// (get) Token: 0x0600407B RID: 16507
		[DispId(2626)]
		Range AppliesTo { [DispId(2626)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020E9 RID: 8425
		// (get) Token: 0x0600407C RID: 16508
		// (set) Token: 0x0600407D RID: 16509
		[DispId(2733)]
		XlDupeUnique DupeUnique { [DispId(2733)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2733)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170020EA RID: 8426
		// (get) Token: 0x0600407E RID: 16510
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020EB RID: 8427
		// (get) Token: 0x0600407F RID: 16511
		[DispId(435)]
		Borders Borders { [DispId(435)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020EC RID: 8428
		// (get) Token: 0x06004080 RID: 16512
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020ED RID: 8429
		// (get) Token: 0x06004081 RID: 16513
		[DispId(108)]
		int Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170020EE RID: 8430
		// (get) Token: 0x06004082 RID: 16514
		// (set) Token: 0x06004083 RID: 16515
		[DispId(193)]
		object NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06004084 RID: 16516
		[DispId(2629)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetFirstPriority();

		// Token: 0x06004085 RID: 16517
		[DispId(2630)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetLastPriority();

		// Token: 0x06004086 RID: 16518
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06004087 RID: 16519
		[DispId(2627)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ModifyAppliesToRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x170020EF RID: 8431
		// (get) Token: 0x06004088 RID: 16520
		[DispId(2631)]
		bool PTCondition { [DispId(2631)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170020F0 RID: 8432
		// (get) Token: 0x06004089 RID: 16521
		// (set) Token: 0x0600408A RID: 16522
		[DispId(2615)]
		XlPivotConditionScope ScopeType { [DispId(2615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
