using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x02000170 RID: 368
	[TypeLibType(4288)]
	[Guid("000209C5-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CalloutFormat
	{
		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x060010CC RID: 4300
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x060010CD RID: 4301
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x060010CE RID: 4302
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x060010CF RID: 4303
		// (set) Token: 0x060010D0 RID: 4304
		[DispId(100)]
		MsoTriState Accent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x060010D1 RID: 4305
		// (set) Token: 0x060010D2 RID: 4306
		[DispId(101)]
		MsoCalloutAngleType Angle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x060010D3 RID: 4307
		// (set) Token: 0x060010D4 RID: 4308
		[DispId(102)]
		MsoTriState AutoAttach { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x060010D5 RID: 4309
		[DispId(103)]
		MsoTriState AutoLength { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x060010D6 RID: 4310
		// (set) Token: 0x060010D7 RID: 4311
		[DispId(104)]
		MsoTriState Border { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x060010D8 RID: 4312
		[DispId(105)]
		float Drop { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x060010D9 RID: 4313
		[DispId(106)]
		MsoCalloutDropType DropType { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x060010DA RID: 4314
		// (set) Token: 0x060010DB RID: 4315
		[DispId(107)]
		float Gap { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x060010DC RID: 4316
		[DispId(108)]
		float Length { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x060010DD RID: 4317
		// (set) Token: 0x060010DE RID: 4318
		[DispId(109)]
		MsoCalloutType Type { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060010DF RID: 4319
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutomaticLength();

		// Token: 0x060010E0 RID: 4320
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CustomDrop([In] float Drop);

		// Token: 0x060010E1 RID: 4321
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CustomLength([In] float Length);

		// Token: 0x060010E2 RID: 4322
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetDrop([In] MsoCalloutDropType DropType);
	}
}
