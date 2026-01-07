using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D7 RID: 215
	[Guid("000209C0-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ListFormat
	{
		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060004F5 RID: 1269
		// (set) Token: 0x060004F6 RID: 1270
		[DispId(68)]
		int ListLevelNumber { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060004F7 RID: 1271
		[DispId(69)]
		List List { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060004F8 RID: 1272
		[DispId(70)]
		ListTemplate ListTemplate { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060004F9 RID: 1273
		[DispId(71)]
		int ListValue { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060004FA RID: 1274
		[DispId(72)]
		bool SingleList { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060004FB RID: 1275
		[DispId(73)]
		bool SingleListTemplate { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060004FC RID: 1276
		[DispId(74)]
		WdListType ListType { [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060004FD RID: 1277
		[DispId(75)]
		string ListString { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060004FE RID: 1278
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060004FF RID: 1279
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000500 RID: 1280
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000501 RID: 1281
		[DispId(184)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		WdContinue CanContinuePreviousList([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate);

		// Token: 0x06000502 RID: 1282
		[DispId(185)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveNumbers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x06000503 RID: 1283
		[DispId(186)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertNumbersToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x06000504 RID: 1284
		[DispId(187)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int CountNumberedItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x06000505 RID: 1285
		[DispId(188)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyBulletDefaultOld();

		// Token: 0x06000506 RID: 1286
		[TypeLibFunc(64)]
		[DispId(189)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyNumberDefaultOld();

		// Token: 0x06000507 RID: 1287
		[TypeLibFunc(64)]
		[DispId(190)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyOutlineNumberDefaultOld();

		// Token: 0x06000508 RID: 1288
		[DispId(191)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyListTemplateOld([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContinuePreviousList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyTo);

		// Token: 0x06000509 RID: 1289
		[DispId(210)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ListOutdent();

		// Token: 0x0600050A RID: 1290
		[DispId(211)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ListIndent();

		// Token: 0x0600050B RID: 1291
		[DispId(212)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyBulletDefault([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);

		// Token: 0x0600050C RID: 1292
		[DispId(213)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyNumberDefault([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);

		// Token: 0x0600050D RID: 1293
		[DispId(214)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyOutlineNumberDefault([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);

		// Token: 0x0600050E RID: 1294
		[DispId(215)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyListTemplate([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContinuePreviousList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyTo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x0600050F RID: 1295
		[DispId(76)]
		InlineShape ListPictureBullet { [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000510 RID: 1296
		[DispId(216)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyListTemplateWithLevel([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContinuePreviousList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyTo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyLevel);
	}
}
