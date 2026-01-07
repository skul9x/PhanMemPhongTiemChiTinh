using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000313 RID: 787
	[InterfaceType(2)]
	[Guid("00024493-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface ColorScale
	{
		// Token: 0x17002079 RID: 8313
		// (get) Token: 0x06003FCE RID: 16334
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700207A RID: 8314
		// (get) Token: 0x06003FCF RID: 16335
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700207B RID: 8315
		// (get) Token: 0x06003FD0 RID: 16336
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700207C RID: 8316
		// (get) Token: 0x06003FD1 RID: 16337
		// (set) Token: 0x06003FD2 RID: 16338
		[DispId(985)]
		int Priority { [DispId(985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700207D RID: 8317
		// (get) Token: 0x06003FD3 RID: 16339
		[DispId(2625)]
		bool StopIfTrue { [DispId(2625)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700207E RID: 8318
		// (get) Token: 0x06003FD4 RID: 16340
		[DispId(2626)]
		Range AppliesTo { [DispId(2626)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700207F RID: 8319
		// (get) Token: 0x06003FD5 RID: 16341
		// (set) Token: 0x06003FD6 RID: 16342
		[DispId(261)]
		string Formula { [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002080 RID: 8320
		// (get) Token: 0x06003FD7 RID: 16343
		[DispId(108)]
		int Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003FD8 RID: 16344
		[DispId(2629)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetFirstPriority();

		// Token: 0x06003FD9 RID: 16345
		[DispId(2630)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetLastPriority();

		// Token: 0x06003FDA RID: 16346
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06003FDB RID: 16347
		[DispId(2627)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ModifyAppliesToRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x17002081 RID: 8321
		// (get) Token: 0x06003FDC RID: 16348
		[DispId(2631)]
		bool PTCondition { [DispId(2631)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002082 RID: 8322
		// (get) Token: 0x06003FDD RID: 16349
		// (set) Token: 0x06003FDE RID: 16350
		[DispId(2615)]
		XlPivotConditionScope ScopeType { [DispId(2615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002083 RID: 8323
		// (get) Token: 0x06003FDF RID: 16351
		[DispId(2716)]
		ColorScaleCriteria ColorScaleCriteria { [DispId(2716)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
