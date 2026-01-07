using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x02000175 RID: 373
	[Guid("000209CA-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface LineFormat
	{
		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x0600111B RID: 4379
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x0600111C RID: 4380
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x0600111D RID: 4381
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x0600111E RID: 4382
		[DispId(100)]
		ColorFormat BackColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x0600111F RID: 4383
		// (set) Token: 0x06001120 RID: 4384
		[DispId(101)]
		MsoArrowheadLength BeginArrowheadLength { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06001121 RID: 4385
		// (set) Token: 0x06001122 RID: 4386
		[DispId(102)]
		MsoArrowheadStyle BeginArrowheadStyle { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06001123 RID: 4387
		// (set) Token: 0x06001124 RID: 4388
		[DispId(103)]
		MsoArrowheadWidth BeginArrowheadWidth { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06001125 RID: 4389
		// (set) Token: 0x06001126 RID: 4390
		[DispId(104)]
		MsoLineDashStyle DashStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06001127 RID: 4391
		// (set) Token: 0x06001128 RID: 4392
		[DispId(105)]
		MsoArrowheadLength EndArrowheadLength { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06001129 RID: 4393
		// (set) Token: 0x0600112A RID: 4394
		[DispId(106)]
		MsoArrowheadStyle EndArrowheadStyle { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x0600112B RID: 4395
		// (set) Token: 0x0600112C RID: 4396
		[DispId(107)]
		MsoArrowheadWidth EndArrowheadWidth { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x0600112D RID: 4397
		[DispId(108)]
		ColorFormat ForeColor { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x0600112E RID: 4398
		// (set) Token: 0x0600112F RID: 4399
		[DispId(109)]
		MsoPatternType Pattern { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06001130 RID: 4400
		// (set) Token: 0x06001131 RID: 4401
		[DispId(110)]
		MsoLineStyle Style { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06001132 RID: 4402
		// (set) Token: 0x06001133 RID: 4403
		[DispId(111)]
		float Transparency { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06001134 RID: 4404
		// (set) Token: 0x06001135 RID: 4405
		[DispId(112)]
		MsoTriState Visible { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06001136 RID: 4406
		// (set) Token: 0x06001137 RID: 4407
		[DispId(113)]
		float Weight { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
