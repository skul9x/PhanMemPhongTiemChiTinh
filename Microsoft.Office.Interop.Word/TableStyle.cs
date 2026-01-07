using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200023B RID: 571
	[TypeLibType(4288)]
	[Guid("B7564E97-0519-4C68-B400-3803E7C63242")]
	[ComImport]
	public interface TableStyle
	{
		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06001D05 RID: 7429
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06001D06 RID: 7430
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06001D07 RID: 7431
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06001D08 RID: 7432
		// (set) Token: 0x06001D09 RID: 7433
		[DispId(2)]
		bool AllowPageBreaks { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06001D0A RID: 7434
		// (set) Token: 0x06001D0B RID: 7435
		[DispId(3)]
		Borders Borders { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06001D0C RID: 7436
		// (set) Token: 0x06001D0D RID: 7437
		[DispId(4)]
		float BottomPadding { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06001D0E RID: 7438
		// (set) Token: 0x06001D0F RID: 7439
		[DispId(5)]
		float LeftPadding { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06001D10 RID: 7440
		// (set) Token: 0x06001D11 RID: 7441
		[DispId(6)]
		float TopPadding { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06001D12 RID: 7442
		// (set) Token: 0x06001D13 RID: 7443
		[DispId(7)]
		float RightPadding { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06001D14 RID: 7444
		// (set) Token: 0x06001D15 RID: 7445
		[DispId(9)]
		WdRowAlignment Alignment { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06001D16 RID: 7446
		// (set) Token: 0x06001D17 RID: 7447
		[DispId(10)]
		float Spacing { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001D18 RID: 7448
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ConditionalStyle Condition([In] WdConditionCode ConditionCode);

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06001D19 RID: 7449
		// (set) Token: 0x06001D1A RID: 7450
		[DispId(12)]
		WdTableDirection TableDirection { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06001D1B RID: 7451
		// (set) Token: 0x06001D1C RID: 7452
		[DispId(13)]
		int AllowBreakAcrossPage { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06001D1D RID: 7453
		// (set) Token: 0x06001D1E RID: 7454
		[DispId(14)]
		float LeftIndent { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06001D1F RID: 7455
		[DispId(15)]
		Shading Shading { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06001D20 RID: 7456
		// (set) Token: 0x06001D21 RID: 7457
		[DispId(17)]
		int RowStripe { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06001D22 RID: 7458
		// (set) Token: 0x06001D23 RID: 7459
		[DispId(18)]
		int ColumnStripe { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
