using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000208 RID: 520
	[Guid("0002449E-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAboveAverage
	{
		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x060022C8 RID: 8904
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x060022C9 RID: 8905
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x060022CA RID: 8906
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x060022CB RID: 8907
		// (set) Token: 0x060022CC RID: 8908
		[DispId(985)]
		int Priority { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x060022CD RID: 8909
		// (set) Token: 0x060022CE RID: 8910
		[DispId(2625)]
		bool StopIfTrue { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x060022CF RID: 8911
		[DispId(2626)]
		Range AppliesTo { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x060022D0 RID: 8912
		// (set) Token: 0x060022D1 RID: 8913
		[DispId(2731)]
		XlAboveBelow AboveBelow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x060022D2 RID: 8914
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x060022D3 RID: 8915
		[DispId(435)]
		Borders Borders { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x060022D4 RID: 8916
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x060022D5 RID: 8917
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x060022D6 RID: 8918
		// (set) Token: 0x060022D7 RID: 8919
		[DispId(193)]
		object NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060022D8 RID: 8920
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFirstPriority();

		// Token: 0x060022D9 RID: 8921
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLastPriority();

		// Token: 0x060022DA RID: 8922
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060022DB RID: 8923
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ModifyAppliesToRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x060022DC RID: 8924
		[DispId(2631)]
		bool PTCondition { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x060022DD RID: 8925
		// (set) Token: 0x060022DE RID: 8926
		[DispId(2615)]
		XlPivotConditionScope ScopeType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x060022DF RID: 8927
		// (set) Token: 0x060022E0 RID: 8928
		[DispId(2730)]
		XlCalcFor CalcFor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x060022E1 RID: 8929
		// (set) Token: 0x060022E2 RID: 8930
		[DispId(2732)]
		int NumStdDev { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
