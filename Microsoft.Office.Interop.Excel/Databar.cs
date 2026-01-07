using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000316 RID: 790
	[Guid("00024496-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface Databar
	{
		// Token: 0x1700208B RID: 8331
		// (get) Token: 0x06003FEA RID: 16362
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700208C RID: 8332
		// (get) Token: 0x06003FEB RID: 16363
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700208D RID: 8333
		// (get) Token: 0x06003FEC RID: 16364
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700208E RID: 8334
		// (get) Token: 0x06003FED RID: 16365
		// (set) Token: 0x06003FEE RID: 16366
		[DispId(985)]
		int Priority { [DispId(985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700208F RID: 8335
		// (get) Token: 0x06003FEF RID: 16367
		[DispId(2625)]
		bool StopIfTrue { [DispId(2625)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002090 RID: 8336
		// (get) Token: 0x06003FF0 RID: 16368
		[DispId(2626)]
		Range AppliesTo { [DispId(2626)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002091 RID: 8337
		// (get) Token: 0x06003FF1 RID: 16369
		[DispId(2718)]
		ConditionValue MinPoint { [DispId(2718)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002092 RID: 8338
		// (get) Token: 0x06003FF2 RID: 16370
		[DispId(2719)]
		ConditionValue MaxPoint { [DispId(2719)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002093 RID: 8339
		// (get) Token: 0x06003FF3 RID: 16371
		// (set) Token: 0x06003FF4 RID: 16372
		[DispId(2720)]
		int PercentMin { [DispId(2720)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2720)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002094 RID: 8340
		// (get) Token: 0x06003FF5 RID: 16373
		// (set) Token: 0x06003FF6 RID: 16374
		[DispId(2721)]
		int PercentMax { [DispId(2721)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2721)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002095 RID: 8341
		// (get) Token: 0x06003FF7 RID: 16375
		[DispId(2722)]
		object BarColor { [DispId(2722)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002096 RID: 8342
		// (get) Token: 0x06003FF8 RID: 16376
		// (set) Token: 0x06003FF9 RID: 16377
		[DispId(2024)]
		bool ShowValue { [DispId(2024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002097 RID: 8343
		// (get) Token: 0x06003FFA RID: 16378
		// (set) Token: 0x06003FFB RID: 16379
		[DispId(261)]
		string Formula { [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002098 RID: 8344
		// (get) Token: 0x06003FFC RID: 16380
		[DispId(108)]
		int Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003FFD RID: 16381
		[DispId(2629)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetFirstPriority();

		// Token: 0x06003FFE RID: 16382
		[DispId(2630)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetLastPriority();

		// Token: 0x06003FFF RID: 16383
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06004000 RID: 16384
		[DispId(2627)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ModifyAppliesToRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x17002099 RID: 8345
		// (get) Token: 0x06004001 RID: 16385
		[DispId(2631)]
		bool PTCondition { [DispId(2631)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700209A RID: 8346
		// (get) Token: 0x06004002 RID: 16386
		// (set) Token: 0x06004003 RID: 16387
		[DispId(2615)]
		XlPivotConditionScope ScopeType { [DispId(2615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
