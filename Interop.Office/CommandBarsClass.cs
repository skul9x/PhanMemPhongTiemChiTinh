using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x0200008D RID: 141
	[Guid("55F88893-7708-11D1-ACEB-006008961DA5")]
	[ComSourceInterfaces("Office._CommandBarsEvents\0\0")]
	[ClassInterface(0)]
	[ComImport]
	public class CommandBarsClass : _CommandBars, CommandBars, _CommandBarsEvents_Event, IEnumerable
	{
		// Token: 0x060004E0 RID: 1248
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern CommandBarsClass();

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060004E1 RID: 1249
		[DispId(1610743808)]
		public virtual extern object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060004E2 RID: 1250
		[DispId(1610743809)]
		public virtual extern int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060004E3 RID: 1251
		[DispId(1610809344)]
		public virtual extern CommandBarControl ActionControl { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060004E4 RID: 1252
		[DispId(1610809345)]
		public virtual extern CommandBar ActiveMenuBar { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004E5 RID: 1253
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBar Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MenuBar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary);

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060004E6 RID: 1254
		[DispId(1610809347)]
		public virtual extern int Count { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060004E7 RID: 1255
		// (set) Token: 0x060004E8 RID: 1256
		[DispId(1610809348)]
		public virtual extern bool DisplayTooltips { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060004E9 RID: 1257
		// (set) Token: 0x060004EA RID: 1258
		[DispId(1610809350)]
		public virtual extern bool DisplayKeysInTooltips { [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060004EB RID: 1259
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBarControl FindControl([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Id, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tag, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Visible);

		// Token: 0x170002C4 RID: 708
		[DispId(0)]
		public virtual extern CommandBar this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060004ED RID: 1261
		// (set) Token: 0x060004EE RID: 1262
		[DispId(1610809354)]
		public virtual extern bool LargeButtons { [DispId(1610809354)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809354)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060004EF RID: 1263
		// (set) Token: 0x060004F0 RID: 1264
		[DispId(1610809356)]
		public virtual extern MsoMenuAnimation MenuAnimationStyle { [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060004F1 RID: 1265
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		public virtual extern IEnumerator GetEnumerator();

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060004F2 RID: 1266
		[DispId(1610809359)]
		public virtual extern object Parent { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060004F3 RID: 1267
		[DispId(1610809360)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReleaseFocus();

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060004F4 RID: 1268
		[DispId(1610809361)]
		public virtual extern int IdsString { [TypeLibFunc(64)] [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060004F5 RID: 1269
		[DispId(1610809362)]
		public virtual extern int TmcGetName { [DispId(1610809362)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060004F6 RID: 1270
		// (set) Token: 0x060004F7 RID: 1271
		[DispId(1610809363)]
		public virtual extern bool AdaptiveMenus { [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060004F8 RID: 1272
		[DispId(1610809365)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBarControls FindControls([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Id, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tag, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Visible);

		// Token: 0x060004F9 RID: 1273
		[TypeLibFunc(64)]
		[DispId(1610809366)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBar AddEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TbidOrName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MenuBar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TbtrProtection);

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060004FA RID: 1274
		// (set) Token: 0x060004FB RID: 1275
		[DispId(1610809367)]
		public virtual extern bool DisplayFonts { [DispId(1610809367)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809367)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060004FC RID: 1276
		// (remove) Token: 0x060004FD RID: 1277
		public virtual extern event _CommandBarsEvents_OnUpdateEventHandler OnUpdate;
	}
}
