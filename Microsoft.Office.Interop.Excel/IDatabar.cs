using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000200 RID: 512
	[TypeLibType(4112)]
	[Guid("00024496-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IDatabar
	{
		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x06002259 RID: 8793
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x0600225A RID: 8794
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x0600225B RID: 8795
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x0600225C RID: 8796
		// (set) Token: 0x0600225D RID: 8797
		[DispId(985)]
		int Priority { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x0600225E RID: 8798
		[DispId(2625)]
		bool StopIfTrue { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x0600225F RID: 8799
		[DispId(2626)]
		Range AppliesTo { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06002260 RID: 8800
		[DispId(2718)]
		ConditionValue MinPoint { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06002261 RID: 8801
		[DispId(2719)]
		ConditionValue MaxPoint { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x06002262 RID: 8802
		// (set) Token: 0x06002263 RID: 8803
		[DispId(2720)]
		int PercentMin { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x06002264 RID: 8804
		// (set) Token: 0x06002265 RID: 8805
		[DispId(2721)]
		int PercentMax { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x06002266 RID: 8806
		[DispId(2722)]
		object BarColor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x06002267 RID: 8807
		// (set) Token: 0x06002268 RID: 8808
		[DispId(2024)]
		bool ShowValue { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x06002269 RID: 8809
		// (set) Token: 0x0600226A RID: 8810
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x0600226B RID: 8811
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600226C RID: 8812
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFirstPriority();

		// Token: 0x0600226D RID: 8813
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLastPriority();

		// Token: 0x0600226E RID: 8814
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600226F RID: 8815
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ModifyAppliesToRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x06002270 RID: 8816
		[DispId(2631)]
		bool PTCondition { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x06002271 RID: 8817
		// (set) Token: 0x06002272 RID: 8818
		[DispId(2615)]
		XlPivotConditionScope ScopeType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
