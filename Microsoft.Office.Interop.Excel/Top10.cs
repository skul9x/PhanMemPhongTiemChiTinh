using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200031D RID: 797
	[InterfaceType(2)]
	[Guid("0002449D-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Top10
	{
		// Token: 0x170020C2 RID: 8386
		// (get) Token: 0x0600403C RID: 16444
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020C3 RID: 8387
		// (get) Token: 0x0600403D RID: 16445
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170020C4 RID: 8388
		// (get) Token: 0x0600403E RID: 16446
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170020C5 RID: 8389
		// (get) Token: 0x0600403F RID: 16447
		// (set) Token: 0x06004040 RID: 16448
		[DispId(985)]
		int Priority { [DispId(985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170020C6 RID: 8390
		// (get) Token: 0x06004041 RID: 16449
		// (set) Token: 0x06004042 RID: 16450
		[DispId(2625)]
		bool StopIfTrue { [DispId(2625)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2625)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170020C7 RID: 8391
		// (get) Token: 0x06004043 RID: 16451
		[DispId(2626)]
		Range AppliesTo { [DispId(2626)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020C8 RID: 8392
		// (get) Token: 0x06004044 RID: 16452
		// (set) Token: 0x06004045 RID: 16453
		[DispId(2728)]
		XlTopBottom TopBottom { [DispId(2728)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2728)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170020C9 RID: 8393
		// (get) Token: 0x06004046 RID: 16454
		// (set) Token: 0x06004047 RID: 16455
		[DispId(1290)]
		int Rank { [DispId(1290)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1290)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170020CA RID: 8394
		// (get) Token: 0x06004048 RID: 16456
		// (set) Token: 0x06004049 RID: 16457
		[DispId(2729)]
		bool Percent { [DispId(2729)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2729)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170020CB RID: 8395
		// (get) Token: 0x0600404A RID: 16458
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020CC RID: 8396
		// (get) Token: 0x0600404B RID: 16459
		[DispId(435)]
		Borders Borders { [DispId(435)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020CD RID: 8397
		// (get) Token: 0x0600404C RID: 16460
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020CE RID: 8398
		// (get) Token: 0x0600404D RID: 16461
		[DispId(108)]
		int Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170020CF RID: 8399
		// (get) Token: 0x0600404E RID: 16462
		// (set) Token: 0x0600404F RID: 16463
		[DispId(193)]
		object NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06004050 RID: 16464
		[DispId(2629)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetFirstPriority();

		// Token: 0x06004051 RID: 16465
		[DispId(2630)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetLastPriority();

		// Token: 0x06004052 RID: 16466
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06004053 RID: 16467
		[DispId(2627)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ModifyAppliesToRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x170020D0 RID: 8400
		// (get) Token: 0x06004054 RID: 16468
		[DispId(2631)]
		bool PTCondition { [DispId(2631)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170020D1 RID: 8401
		// (get) Token: 0x06004055 RID: 16469
		// (set) Token: 0x06004056 RID: 16470
		[DispId(2615)]
		XlPivotConditionScope ScopeType { [DispId(2615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170020D2 RID: 8402
		// (get) Token: 0x06004057 RID: 16471
		// (set) Token: 0x06004058 RID: 16472
		[DispId(2730)]
		XlCalcFor CalcFor { [DispId(2730)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2730)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
