using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x02000177 RID: 375
	[Guid("000209CC-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ShadowFormat
	{
		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x0600114F RID: 4431
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06001150 RID: 4432
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06001151 RID: 4433
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06001152 RID: 4434
		[DispId(100)]
		ColorFormat ForeColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06001153 RID: 4435
		// (set) Token: 0x06001154 RID: 4436
		[DispId(101)]
		MsoTriState Obscured { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06001155 RID: 4437
		// (set) Token: 0x06001156 RID: 4438
		[DispId(102)]
		float OffsetX { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06001157 RID: 4439
		// (set) Token: 0x06001158 RID: 4440
		[DispId(103)]
		float OffsetY { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06001159 RID: 4441
		// (set) Token: 0x0600115A RID: 4442
		[DispId(104)]
		float Transparency { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x0600115B RID: 4443
		// (set) Token: 0x0600115C RID: 4444
		[DispId(105)]
		MsoShadowType Type { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x0600115D RID: 4445
		// (set) Token: 0x0600115E RID: 4446
		[DispId(106)]
		MsoTriState Visible { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600115F RID: 4447
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementOffsetX([In] float Increment);

		// Token: 0x06001160 RID: 4448
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementOffsetY([In] float Increment);
	}
}
