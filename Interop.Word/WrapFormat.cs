using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200016C RID: 364
	[TypeLibType(4288)]
	[Guid("000209C3-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WrapFormat
	{
		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x060010A8 RID: 4264
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x060010A9 RID: 4265
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x060010AA RID: 4266
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x060010AB RID: 4267
		// (set) Token: 0x060010AC RID: 4268
		[DispId(100)]
		WdWrapType Type { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x060010AD RID: 4269
		// (set) Token: 0x060010AE RID: 4270
		[DispId(101)]
		WdWrapSideType Side { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x060010AF RID: 4271
		// (set) Token: 0x060010B0 RID: 4272
		[DispId(102)]
		float DistanceTop { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x060010B1 RID: 4273
		// (set) Token: 0x060010B2 RID: 4274
		[DispId(103)]
		float DistanceBottom { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x060010B3 RID: 4275
		// (set) Token: 0x060010B4 RID: 4276
		[DispId(104)]
		float DistanceLeft { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x060010B5 RID: 4277
		// (set) Token: 0x060010B6 RID: 4278
		[DispId(105)]
		float DistanceRight { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x060010B7 RID: 4279
		// (set) Token: 0x060010B8 RID: 4280
		[DispId(106)]
		int AllowOverlap { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
