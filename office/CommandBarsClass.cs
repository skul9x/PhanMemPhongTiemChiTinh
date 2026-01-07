using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200008D RID: 141
	[Guid("55F88893-7708-11D1-ACEB-006008961DA5")]
	[ClassInterface(0)]
	[ComSourceInterfaces("Microsoft.Office.Core._CommandBarsEvents\0\0")]
	[ComImport]
	public class CommandBarsClass : _CommandBars, CommandBars, _CommandBarsEvents_Event, IEnumerable
	{
		// Token: 0x06000510 RID: 1296
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern CommandBarsClass();

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000511 RID: 1297
		[DispId(1610743808)]
		public virtual extern object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000512 RID: 1298
		[DispId(1610743809)]
		public virtual extern int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000513 RID: 1299
		[DispId(1610809344)]
		public virtual extern CommandBarControl ActionControl { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000514 RID: 1300
		[DispId(1610809345)]
		public virtual extern CommandBar ActiveMenuBar { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000515 RID: 1301
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBar Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MenuBar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary);

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000516 RID: 1302
		[DispId(1610809347)]
		public virtual extern int Count { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000517 RID: 1303
		// (set) Token: 0x06000518 RID: 1304
		[DispId(1610809348)]
		public virtual extern bool DisplayTooltips { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000519 RID: 1305
		// (set) Token: 0x0600051A RID: 1306
		[DispId(1610809350)]
		public virtual extern bool DisplayKeysInTooltips { [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600051B RID: 1307
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBarControl FindControl([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Id, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tag, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Visible);

		// Token: 0x170002E1 RID: 737
		[DispId(0)]
		public virtual extern CommandBar this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600051D RID: 1309
		// (set) Token: 0x0600051E RID: 1310
		[DispId(1610809354)]
		public virtual extern bool LargeButtons { [DispId(1610809354)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809354)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x0600051F RID: 1311
		// (set) Token: 0x06000520 RID: 1312
		[DispId(1610809356)]
		public virtual extern MsoMenuAnimation MenuAnimationStyle { [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000521 RID: 1313
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		public virtual extern IEnumerator GetEnumerator();

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000522 RID: 1314
		[DispId(1610809359)]
		public virtual extern object Parent { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000523 RID: 1315
		[DispId(1610809360)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReleaseFocus();

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000524 RID: 1316
		[DispId(1610809361)]
		public virtual extern int IdsString { [DispId(1610809361)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000525 RID: 1317
		[DispId(1610809362)]
		public virtual extern int TmcGetName { [DispId(1610809362)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000526 RID: 1318
		// (set) Token: 0x06000527 RID: 1319
		[DispId(1610809363)]
		public virtual extern bool AdaptiveMenus { [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000528 RID: 1320
		[DispId(1610809365)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBarControls FindControls([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Id, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tag, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Visible);

		// Token: 0x06000529 RID: 1321
		[DispId(1610809366)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern CommandBar AddEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TbidOrName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MenuBar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Temporary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TbtrProtection);

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600052A RID: 1322
		// (set) Token: 0x0600052B RID: 1323
		[DispId(1610809367)]
		public virtual extern bool DisplayFonts { [DispId(1610809367)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809367)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x0600052C RID: 1324
		// (set) Token: 0x0600052D RID: 1325
		[DispId(1610809369)]
		public virtual extern bool DisableCustomize { [DispId(1610809369)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809369)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600052E RID: 1326
		// (set) Token: 0x0600052F RID: 1327
		[DispId(1610809371)]
		public virtual extern bool DisableAskAQuestionDropdown { [DispId(1610809371)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809371)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000530 RID: 1328
		// (remove) Token: 0x06000531 RID: 1329
		public virtual extern event _CommandBarsEvents_OnUpdateEventHandler OnUpdate;
	}
}
