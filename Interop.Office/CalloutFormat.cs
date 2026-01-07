using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000057 RID: 87
	[TypeLibType(4304)]
	[Guid("000C0311-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CalloutFormat : _IMsoDispObj
	{
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000238 RID: 568
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000239 RID: 569
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600023A RID: 570
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600023B RID: 571
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutomaticLength();

		// Token: 0x0600023C RID: 572
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CustomDrop([In] float Drop);

		// Token: 0x0600023D RID: 573
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CustomLength([In] float Length);

		// Token: 0x0600023E RID: 574
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetDrop([In] MsoCalloutDropType DropType);

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600023F RID: 575
		// (set) Token: 0x06000240 RID: 576
		[DispId(100)]
		MsoTriState Accent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000241 RID: 577
		// (set) Token: 0x06000242 RID: 578
		[DispId(101)]
		MsoCalloutAngleType Angle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000243 RID: 579
		// (set) Token: 0x06000244 RID: 580
		[DispId(102)]
		MsoTriState AutoAttach { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000245 RID: 581
		[DispId(103)]
		MsoTriState AutoLength { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000246 RID: 582
		// (set) Token: 0x06000247 RID: 583
		[DispId(104)]
		MsoTriState Border { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000248 RID: 584
		[DispId(105)]
		float Drop { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000249 RID: 585
		[DispId(106)]
		MsoCalloutDropType DropType { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600024A RID: 586
		// (set) Token: 0x0600024B RID: 587
		[DispId(107)]
		float Gap { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600024C RID: 588
		[DispId(108)]
		float Length { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600024D RID: 589
		// (set) Token: 0x0600024E RID: 590
		[DispId(109)]
		MsoCalloutType Type { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
