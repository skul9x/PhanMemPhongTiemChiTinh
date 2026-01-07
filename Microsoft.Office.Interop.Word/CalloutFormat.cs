using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000170 RID: 368
	[TypeLibType(4288)]
	[Guid("000209C5-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CalloutFormat
	{
		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06001407 RID: 5127
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06001408 RID: 5128
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06001409 RID: 5129
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x0600140A RID: 5130
		// (set) Token: 0x0600140B RID: 5131
		[DispId(100)]
		MsoTriState Accent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x0600140C RID: 5132
		// (set) Token: 0x0600140D RID: 5133
		[DispId(101)]
		MsoCalloutAngleType Angle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x0600140E RID: 5134
		// (set) Token: 0x0600140F RID: 5135
		[DispId(102)]
		MsoTriState AutoAttach { [DispId(102)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06001410 RID: 5136
		[DispId(103)]
		MsoTriState AutoLength { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06001411 RID: 5137
		// (set) Token: 0x06001412 RID: 5138
		[DispId(104)]
		MsoTriState Border { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06001413 RID: 5139
		[DispId(105)]
		float Drop { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06001414 RID: 5140
		[DispId(106)]
		MsoCalloutDropType DropType { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06001415 RID: 5141
		// (set) Token: 0x06001416 RID: 5142
		[DispId(107)]
		float Gap { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06001417 RID: 5143
		[DispId(108)]
		float Length { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06001418 RID: 5144
		// (set) Token: 0x06001419 RID: 5145
		[DispId(109)]
		MsoCalloutType Type { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600141A RID: 5146
		[DispId(10)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutomaticLength();

		// Token: 0x0600141B RID: 5147
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CustomDrop([In] float Drop);

		// Token: 0x0600141C RID: 5148
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CustomLength([In] float Length);

		// Token: 0x0600141D RID: 5149
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresetDrop([In] MsoCalloutDropType DropType);
	}
}
