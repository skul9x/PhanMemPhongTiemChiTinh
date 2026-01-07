using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000207 RID: 519
	[TypeLibType(4112)]
	[Guid("0002449D-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ITop10
	{
		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x060022AB RID: 8875
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x060022AC RID: 8876
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x060022AD RID: 8877
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x060022AE RID: 8878
		// (set) Token: 0x060022AF RID: 8879
		[DispId(985)]
		int Priority { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x060022B0 RID: 8880
		// (set) Token: 0x060022B1 RID: 8881
		[DispId(2625)]
		bool StopIfTrue { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x060022B2 RID: 8882
		[DispId(2626)]
		Range AppliesTo { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x060022B3 RID: 8883
		// (set) Token: 0x060022B4 RID: 8884
		[DispId(2728)]
		XlTopBottom TopBottom { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x060022B5 RID: 8885
		// (set) Token: 0x060022B6 RID: 8886
		[DispId(1290)]
		int Rank { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x060022B7 RID: 8887
		// (set) Token: 0x060022B8 RID: 8888
		[DispId(2729)]
		bool Percent { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x060022B9 RID: 8889
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x060022BA RID: 8890
		[DispId(435)]
		Borders Borders { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x060022BB RID: 8891
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x060022BC RID: 8892
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x060022BD RID: 8893
		// (set) Token: 0x060022BE RID: 8894
		[DispId(193)]
		object NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060022BF RID: 8895
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFirstPriority();

		// Token: 0x060022C0 RID: 8896
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLastPriority();

		// Token: 0x060022C1 RID: 8897
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060022C2 RID: 8898
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ModifyAppliesToRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x060022C3 RID: 8899
		[DispId(2631)]
		bool PTCondition { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x060022C4 RID: 8900
		// (set) Token: 0x060022C5 RID: 8901
		[DispId(2615)]
		XlPivotConditionScope ScopeType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x060022C6 RID: 8902
		// (set) Token: 0x060022C7 RID: 8903
		[DispId(2730)]
		XlCalcFor CalcFor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
