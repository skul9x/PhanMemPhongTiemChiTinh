using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000317 RID: 791
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024497-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IconSetCondition
	{
		// Token: 0x1700209B RID: 8347
		// (get) Token: 0x06004004 RID: 16388
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700209C RID: 8348
		// (get) Token: 0x06004005 RID: 16389
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700209D RID: 8349
		// (get) Token: 0x06004006 RID: 16390
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700209E RID: 8350
		// (get) Token: 0x06004007 RID: 16391
		// (set) Token: 0x06004008 RID: 16392
		[DispId(985)]
		int Priority { [DispId(985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700209F RID: 8351
		// (get) Token: 0x06004009 RID: 16393
		[DispId(2625)]
		bool StopIfTrue { [DispId(2625)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170020A0 RID: 8352
		// (get) Token: 0x0600400A RID: 16394
		[DispId(2626)]
		Range AppliesTo { [DispId(2626)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170020A1 RID: 8353
		// (get) Token: 0x0600400B RID: 16395
		[DispId(108)]
		int Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600400C RID: 16396
		[DispId(2627)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ModifyAppliesToRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x170020A2 RID: 8354
		// (get) Token: 0x0600400D RID: 16397
		[DispId(2631)]
		bool PTCondition { [DispId(2631)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170020A3 RID: 8355
		// (get) Token: 0x0600400E RID: 16398
		// (set) Token: 0x0600400F RID: 16399
		[DispId(2615)]
		XlPivotConditionScope ScopeType { [DispId(2615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004010 RID: 16400
		[DispId(2629)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetFirstPriority();

		// Token: 0x06004011 RID: 16401
		[DispId(2630)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetLastPriority();

		// Token: 0x06004012 RID: 16402
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170020A4 RID: 8356
		// (get) Token: 0x06004013 RID: 16403
		// (set) Token: 0x06004014 RID: 16404
		[DispId(2723)]
		bool ReverseOrder { [DispId(2723)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2723)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170020A5 RID: 8357
		// (get) Token: 0x06004015 RID: 16405
		// (set) Token: 0x06004016 RID: 16406
		[DispId(2724)]
		bool PercentileValues { [DispId(2724)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2724)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170020A6 RID: 8358
		// (get) Token: 0x06004017 RID: 16407
		// (set) Token: 0x06004018 RID: 16408
		[DispId(2725)]
		bool ShowIconOnly { [DispId(2725)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2725)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170020A7 RID: 8359
		// (get) Token: 0x06004019 RID: 16409
		// (set) Token: 0x0600401A RID: 16410
		[DispId(261)]
		string Formula { [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170020A8 RID: 8360
		// (get) Token: 0x0600401B RID: 16411
		// (set) Token: 0x0600401C RID: 16412
		[DispId(2726)]
		object IconSet { [DispId(2726)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2726)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170020A9 RID: 8361
		// (get) Token: 0x0600401D RID: 16413
		[DispId(2727)]
		IconCriteria IconCriteria { [DispId(2727)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
