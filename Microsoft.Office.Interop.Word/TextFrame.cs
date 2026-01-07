using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000158 RID: 344
	[TypeLibType(4288)]
	[Guid("000209B2-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TextFrame
	{
		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06001059 RID: 4185
		[DispId(8000)]
		Application Application { [DispId(8000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x0600105A RID: 4186
		[DispId(8001)]
		int Creator { [DispId(8001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x0600105B RID: 4187
		[DispId(1)]
		Shape Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x0600105C RID: 4188
		// (set) Token: 0x0600105D RID: 4189
		[DispId(100)]
		float MarginBottom { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x0600105E RID: 4190
		// (set) Token: 0x0600105F RID: 4191
		[DispId(101)]
		float MarginLeft { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001060 RID: 4192
		// (set) Token: 0x06001061 RID: 4193
		[DispId(102)]
		float MarginRight { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06001062 RID: 4194
		// (set) Token: 0x06001063 RID: 4195
		[DispId(103)]
		float MarginTop { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06001064 RID: 4196
		// (set) Token: 0x06001065 RID: 4197
		[DispId(104)]
		MsoTextOrientation Orientation { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06001066 RID: 4198
		[DispId(1001)]
		Range TextRange { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06001067 RID: 4199
		[DispId(1002)]
		Range ContainingRange { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06001068 RID: 4200
		// (set) Token: 0x06001069 RID: 4201
		[DispId(5001)]
		TextFrame Next { [DispId(5001)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5001)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x0600106A RID: 4202
		// (set) Token: 0x0600106B RID: 4203
		[DispId(5002)]
		TextFrame Previous { [DispId(5002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5002)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x0600106C RID: 4204
		[DispId(5003)]
		bool Overflowing { [DispId(5003)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x0600106D RID: 4205
		[DispId(5008)]
		int HasText { [DispId(5008)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600106E RID: 4206
		[DispId(5004)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BreakForwardLink();

		// Token: 0x0600106F RID: 4207
		[DispId(5006)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool ValidLinkTarget([MarshalAs(UnmanagedType.Interface)] [In] TextFrame TargetTextFrame);

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06001070 RID: 4208
		// (set) Token: 0x06001071 RID: 4209
		[DispId(5009)]
		int AutoSize { [DispId(5009)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5009)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06001072 RID: 4210
		// (set) Token: 0x06001073 RID: 4211
		[DispId(5010)]
		int WordWrap { [DispId(5010)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5010)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06001074 RID: 4212
		// (set) Token: 0x06001075 RID: 4213
		[DispId(5011)]
		MsoVerticalAnchor VerticalAnchor { [DispId(5011)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5011)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06001076 RID: 4214
		// (set) Token: 0x06001077 RID: 4215
		[DispId(5012)]
		MsoHorizontalAnchor HorizontalAnchor { [DispId(5012)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5012)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06001078 RID: 4216
		// (set) Token: 0x06001079 RID: 4217
		[DispId(5013)]
		MsoPathFormat PathFormat { [DispId(5013)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5013)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x0600107A RID: 4218
		// (set) Token: 0x0600107B RID: 4219
		[DispId(5014)]
		MsoWarpFormat WarpFormat { [DispId(5014)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5014)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x0600107C RID: 4220
		[DispId(5015)]
		TextColumn2 Column { [DispId(5015)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x0600107D RID: 4221
		[DispId(5016)]
		ThreeDFormat ThreeD { [DispId(5016)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x0600107E RID: 4222
		// (set) Token: 0x0600107F RID: 4223
		[DispId(5017)]
		MsoTriState NoTextRotation { [DispId(5017)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5017)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001080 RID: 4224
		[DispId(5018)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteText();
	}
}
