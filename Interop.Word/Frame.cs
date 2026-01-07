using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200010B RID: 267
	[Guid("0002092A-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Frame
	{
		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060008CB RID: 2251
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060008CC RID: 2252
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060008CD RID: 2253
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060008CE RID: 2254
		// (set) Token: 0x060008CF RID: 2255
		[DispId(1)]
		WdFrameSizeRule HeightRule { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060008D0 RID: 2256
		// (set) Token: 0x060008D1 RID: 2257
		[DispId(2)]
		WdFrameSizeRule WidthRule { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060008D2 RID: 2258
		// (set) Token: 0x060008D3 RID: 2259
		[DispId(3)]
		float HorizontalDistanceFromText { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060008D4 RID: 2260
		// (set) Token: 0x060008D5 RID: 2261
		[DispId(4)]
		float Height { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060008D6 RID: 2262
		// (set) Token: 0x060008D7 RID: 2263
		[DispId(5)]
		float HorizontalPosition { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060008D8 RID: 2264
		// (set) Token: 0x060008D9 RID: 2265
		[DispId(6)]
		bool LockAnchor { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060008DA RID: 2266
		// (set) Token: 0x060008DB RID: 2267
		[DispId(7)]
		WdRelativeHorizontalPosition RelativeHorizontalPosition { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060008DC RID: 2268
		// (set) Token: 0x060008DD RID: 2269
		[DispId(8)]
		WdRelativeVerticalPosition RelativeVerticalPosition { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060008DE RID: 2270
		// (set) Token: 0x060008DF RID: 2271
		[DispId(9)]
		float VerticalDistanceFromText { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060008E0 RID: 2272
		// (set) Token: 0x060008E1 RID: 2273
		[DispId(10)]
		float VerticalPosition { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060008E2 RID: 2274
		// (set) Token: 0x060008E3 RID: 2275
		[DispId(11)]
		float Width { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060008E4 RID: 2276
		// (set) Token: 0x060008E5 RID: 2277
		[DispId(12)]
		bool TextWrap { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060008E6 RID: 2278
		[DispId(13)]
		Shading Shading { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060008E7 RID: 2279
		// (set) Token: 0x060008E8 RID: 2280
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060008E9 RID: 2281
		[DispId(15)]
		Range Range { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060008EA RID: 2282
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060008EB RID: 2283
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060008EC RID: 2284
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x060008ED RID: 2285
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();
	}
}
