using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000209 RID: 521
	[Guid("0002449F-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IUniqueValues
	{
		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x060022E3 RID: 8931
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x060022E4 RID: 8932
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x060022E5 RID: 8933
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x060022E6 RID: 8934
		// (set) Token: 0x060022E7 RID: 8935
		[DispId(985)]
		int Priority { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x060022E8 RID: 8936
		// (set) Token: 0x060022E9 RID: 8937
		[DispId(2625)]
		bool StopIfTrue { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x060022EA RID: 8938
		[DispId(2626)]
		Range AppliesTo { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x060022EB RID: 8939
		// (set) Token: 0x060022EC RID: 8940
		[DispId(2733)]
		XlDupeUnique DupeUnique { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x060022ED RID: 8941
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x060022EE RID: 8942
		[DispId(435)]
		Borders Borders { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x060022EF RID: 8943
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x060022F0 RID: 8944
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x060022F1 RID: 8945
		// (set) Token: 0x060022F2 RID: 8946
		[DispId(193)]
		object NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060022F3 RID: 8947
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFirstPriority();

		// Token: 0x060022F4 RID: 8948
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLastPriority();

		// Token: 0x060022F5 RID: 8949
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060022F6 RID: 8950
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ModifyAppliesToRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x060022F7 RID: 8951
		[DispId(2631)]
		bool PTCondition { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x060022F8 RID: 8952
		// (set) Token: 0x060022F9 RID: 8953
		[DispId(2615)]
		XlPivotConditionScope ScopeType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
