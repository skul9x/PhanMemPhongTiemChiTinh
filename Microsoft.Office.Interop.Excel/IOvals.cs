using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000152 RID: 338
	[TypeLibType(4112)]
	[Guid("0002089F-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IOvals : IEnumerable
	{
		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06001339 RID: 4921
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x0600133A RID: 4922
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x0600133B RID: 4923
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600133C RID: 4924
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy3();

		// Token: 0x0600133D RID: 4925
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x0600133E RID: 4926
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x0600133F RID: 4927
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x06001340 RID: 4928
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x06001341 RID: 4929
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06001342 RID: 4930
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06001343 RID: 4931
		// (set) Token: 0x06001344 RID: 4932
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06001345 RID: 4933
		// (set) Token: 0x06001346 RID: 4934
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001347 RID: 4935
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy12();

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06001348 RID: 4936
		// (set) Token: 0x06001349 RID: 4937
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x0600134A RID: 4938
		// (set) Token: 0x0600134B RID: 4939
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600134C RID: 4940
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy15();

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x0600134D RID: 4941
		// (set) Token: 0x0600134E RID: 4942
		[DispId(596)]
		string OnAction { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x0600134F RID: 4943
		// (set) Token: 0x06001350 RID: 4944
		[DispId(617)]
		object Placement { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06001351 RID: 4945
		// (set) Token: 0x06001352 RID: 4946
		[DispId(618)]
		bool PrintObject { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001353 RID: 4947
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06001354 RID: 4948
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001355 RID: 4949
		// (set) Token: 0x06001356 RID: 4950
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001357 RID: 4951
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy22();

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001358 RID: 4952
		// (set) Token: 0x06001359 RID: 4953
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x0600135A RID: 4954
		// (set) Token: 0x0600135B RID: 4955
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x0600135C RID: 4956
		[DispId(622)]
		int ZOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x0600135D RID: 4957
		[DispId(1528)]
		ShapeRange ShapeRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x0600135E RID: 4958
		// (set) Token: 0x0600135F RID: 4959
		[DispId(1063)]
		bool AddIndent { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06001360 RID: 4960
		// (set) Token: 0x06001361 RID: 4961
		[DispId(1525)]
		object AutoScaleFont { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06001362 RID: 4962
		// (set) Token: 0x06001363 RID: 4963
		[DispId(614)]
		bool AutoSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001364 RID: 4964
		// (set) Token: 0x06001365 RID: 4965
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001366 RID: 4966
		[DispId(603)]
		Characters Characters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001367 RID: 4967
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06001368 RID: 4968
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06001369 RID: 4969
		// (set) Token: 0x0600136A RID: 4970
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x0600136B RID: 4971
		// (set) Token: 0x0600136C RID: 4972
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x0600136D RID: 4973
		// (set) Token: 0x0600136E RID: 4974
		[DispId(616)]
		bool LockedText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x0600136F RID: 4975
		// (set) Token: 0x06001370 RID: 4976
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06001371 RID: 4977
		// (set) Token: 0x06001372 RID: 4978
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06001373 RID: 4979
		// (set) Token: 0x06001374 RID: 4980
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06001375 RID: 4981
		// (set) Token: 0x06001376 RID: 4982
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06001377 RID: 4983
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06001378 RID: 4984
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06001379 RID: 4985
		// (set) Token: 0x0600137A RID: 4986
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600137B RID: 4987
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Oval Add([In] double Left, [In] double Top, [In] double Width, [In] double Height);

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x0600137C RID: 4988
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600137D RID: 4989
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		GroupObject Group();

		// Token: 0x0600137E RID: 4990
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x0600137F RID: 4991
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
