using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000FB RID: 251
	[Guid("0002093C-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Borders : IEnumerable
	{
		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000929 RID: 2345
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x0600092A RID: 2346
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x0600092B RID: 2347
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600092C RID: 2348
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x0600092D RID: 2349
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x0600092E RID: 2350
		// (set) Token: 0x0600092F RID: 2351
		[DispId(2)]
		int Enable { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000930 RID: 2352
		// (set) Token: 0x06000931 RID: 2353
		[DispId(4)]
		int DistanceFromTop { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000932 RID: 2354
		// (set) Token: 0x06000933 RID: 2355
		[DispId(5)]
		bool Shadow { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000934 RID: 2356
		// (set) Token: 0x06000935 RID: 2357
		[DispId(6)]
		WdLineStyle InsideLineStyle { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000936 RID: 2358
		// (set) Token: 0x06000937 RID: 2359
		[DispId(7)]
		WdLineStyle OutsideLineStyle { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000938 RID: 2360
		// (set) Token: 0x06000939 RID: 2361
		[DispId(8)]
		WdLineWidth InsideLineWidth { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x0600093A RID: 2362
		// (set) Token: 0x0600093B RID: 2363
		[DispId(9)]
		WdLineWidth OutsideLineWidth { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x0600093C RID: 2364
		// (set) Token: 0x0600093D RID: 2365
		[DispId(10)]
		WdColorIndex InsideColorIndex { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x0600093E RID: 2366
		// (set) Token: 0x0600093F RID: 2367
		[DispId(11)]
		WdColorIndex OutsideColorIndex { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000940 RID: 2368
		// (set) Token: 0x06000941 RID: 2369
		[DispId(20)]
		int DistanceFromLeft { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000942 RID: 2370
		// (set) Token: 0x06000943 RID: 2371
		[DispId(21)]
		int DistanceFromBottom { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000944 RID: 2372
		// (set) Token: 0x06000945 RID: 2373
		[DispId(22)]
		int DistanceFromRight { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000946 RID: 2374
		// (set) Token: 0x06000947 RID: 2375
		[DispId(23)]
		bool AlwaysInFront { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000948 RID: 2376
		// (set) Token: 0x06000949 RID: 2377
		[DispId(24)]
		bool SurroundHeader { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x0600094A RID: 2378
		// (set) Token: 0x0600094B RID: 2379
		[DispId(25)]
		bool SurroundFooter { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x0600094C RID: 2380
		// (set) Token: 0x0600094D RID: 2381
		[DispId(26)]
		bool JoinBorders { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x0600094E RID: 2382
		[DispId(27)]
		bool HasHorizontal { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x0600094F RID: 2383
		[DispId(28)]
		bool HasVertical { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000950 RID: 2384
		// (set) Token: 0x06000951 RID: 2385
		[DispId(29)]
		WdBorderDistanceFrom DistanceFrom { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000952 RID: 2386
		// (set) Token: 0x06000953 RID: 2387
		[DispId(30)]
		bool EnableFirstPageInSection { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000954 RID: 2388
		// (set) Token: 0x06000955 RID: 2389
		[DispId(31)]
		bool EnableOtherPagesInSection { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004EF RID: 1263
		[DispId(0)]
		Border this[[In] WdBorderType Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000957 RID: 2391
		[DispId(2000)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyPageBordersToAllSections();

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000958 RID: 2392
		// (set) Token: 0x06000959 RID: 2393
		[DispId(32)]
		WdColor InsideColor { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x0600095A RID: 2394
		// (set) Token: 0x0600095B RID: 2395
		[DispId(33)]
		WdColor OutsideColor { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
