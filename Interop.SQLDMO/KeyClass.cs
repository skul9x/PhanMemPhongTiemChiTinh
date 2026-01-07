using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000092 RID: 146
	[ClassInterface(0)]
	[Guid("10020F00-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class KeyClass : _Key, Key
	{
		// Token: 0x06000555 RID: 1365
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern KeyClass();

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000556 RID: 1366
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000557 RID: 1367
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000558 RID: 1368
		// (set) Token: 0x06000559 RID: 1369
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x0600055A RID: 1370
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x0600055B RID: 1371
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x0600055C RID: 1372
		// (set) Token: 0x0600055D RID: 1373
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x0600055E RID: 1374
		// (set) Token: 0x0600055F RID: 1375
		[DispId(10)]
		public virtual extern bool Clustered { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000560 RID: 1376
		// (set) Token: 0x06000561 RID: 1377
		[DispId(11)]
		public virtual extern int FillFactor { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000562 RID: 1378
		[DispId(12)]
		public virtual extern Names KeyColumns { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000563 RID: 1379
		// (set) Token: 0x06000564 RID: 1380
		[DispId(13)]
		public virtual extern string ReferencedTable { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000565 RID: 1381
		[DispId(14)]
		public virtual extern Names ReferencedColumns { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000566 RID: 1382
		// (set) Token: 0x06000567 RID: 1383
		[DispId(15)]
		public virtual extern SQLDMO_KEY_TYPE Type { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000568 RID: 1384
		[DispId(16)]
		public virtual extern string ReferencedKey { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000569 RID: 1385
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x0600056A RID: 1386
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x0600056B RID: 1387
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RebuildIndex();

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x0600056C RID: 1388
		// (set) Token: 0x0600056D RID: 1389
		[DispId(17)]
		public virtual extern bool ExcludeReplication { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x0600056E RID: 1390
		// (set) Token: 0x0600056F RID: 1391
		[DispId(18)]
		public virtual extern string FileGroup { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000570 RID: 1392
		// (set) Token: 0x06000571 RID: 1393
		[DispId(19)]
		public virtual extern bool Checked { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
