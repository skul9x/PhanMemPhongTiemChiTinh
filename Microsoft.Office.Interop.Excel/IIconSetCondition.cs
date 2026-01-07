using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000201 RID: 513
	[TypeLibType(4112)]
	[Guid("00024497-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IIconSetCondition
	{
		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x06002273 RID: 8819
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x06002274 RID: 8820
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x06002275 RID: 8821
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x06002276 RID: 8822
		// (set) Token: 0x06002277 RID: 8823
		[DispId(985)]
		int Priority { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x06002278 RID: 8824
		[DispId(2625)]
		bool StopIfTrue { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x06002279 RID: 8825
		[DispId(2626)]
		Range AppliesTo { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x0600227A RID: 8826
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600227B RID: 8827
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ModifyAppliesToRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x0600227C RID: 8828
		[DispId(2631)]
		bool PTCondition { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x0600227D RID: 8829
		// (set) Token: 0x0600227E RID: 8830
		[DispId(2615)]
		XlPivotConditionScope ScopeType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600227F RID: 8831
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFirstPriority();

		// Token: 0x06002280 RID: 8832
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLastPriority();

		// Token: 0x06002281 RID: 8833
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x06002282 RID: 8834
		// (set) Token: 0x06002283 RID: 8835
		[DispId(2723)]
		bool ReverseOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x06002284 RID: 8836
		// (set) Token: 0x06002285 RID: 8837
		[DispId(2724)]
		bool PercentileValues { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x06002286 RID: 8838
		// (set) Token: 0x06002287 RID: 8839
		[DispId(2725)]
		bool ShowIconOnly { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x06002288 RID: 8840
		// (set) Token: 0x06002289 RID: 8841
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x0600228A RID: 8842
		// (set) Token: 0x0600228B RID: 8843
		[DispId(2726)]
		object IconSet { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x0600228C RID: 8844
		[DispId(2727)]
		IconCriteria IconCriteria { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
