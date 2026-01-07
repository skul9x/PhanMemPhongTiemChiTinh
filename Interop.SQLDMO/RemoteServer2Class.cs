using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001DD RID: 477
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("100215C1-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class RemoteServer2Class : _RemoteServer2, RemoteServer2, _RemoteServer
	{
		// Token: 0x06002881 RID: 10369
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern RemoteServer2Class();

		// Token: 0x1700142B RID: 5163
		// (get) Token: 0x06002882 RID: 10370
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700142C RID: 5164
		// (get) Token: 0x06002883 RID: 10371
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700142D RID: 5165
		// (get) Token: 0x06002884 RID: 10372
		// (set) Token: 0x06002885 RID: 10373
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700142E RID: 5166
		// (get) Token: 0x06002886 RID: 10374
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700142F RID: 5167
		// (get) Token: 0x06002887 RID: 10375
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001430 RID: 5168
		// (get) Token: 0x06002888 RID: 10376
		// (set) Token: 0x06002889 RID: 10377
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001431 RID: 5169
		// (get) Token: 0x0600288A RID: 10378
		[DispId(14)]
		public virtual extern int ID { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001432 RID: 5170
		// (get) Token: 0x0600288B RID: 10379
		// (set) Token: 0x0600288C RID: 10380
		[DispId(15)]
		public virtual extern string NetName { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001433 RID: 5171
		// (get) Token: 0x0600288D RID: 10381
		[DispId(17)]
		public virtual extern RemoteLogins RemoteLogins { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001434 RID: 5172
		// (get) Token: 0x0600288E RID: 10382
		[DispId(19)]
		public virtual extern SQLDMO_SRVOPTION_TYPE Options { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001435 RID: 5173
		// (get) Token: 0x0600288F RID: 10383
		[DispId(20)]
		public virtual extern int TopologyX { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x06002890 RID: 10384
		[DispId(21)]
		public virtual extern int TopologyY { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002891 RID: 10385
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002892 RID: 10386
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06002893 RID: 10387
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06002894 RID: 10388
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetOptions([In] SQLDMO_SRVOPTION_TYPE Options, [In] bool Setting);

		// Token: 0x06002895 RID: 10389
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetTopologyXY([In] int X, [In] int Y);

		// Token: 0x06002896 RID: 10390
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x06002897 RID: 10391
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages2([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.BStr)] out string Messages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x06002898 RID: 10392
		public virtual extern Application _RemoteServer_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x06002899 RID: 10393
		public virtual extern _IVSQLDMOStdObject _RemoteServer_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x0600289A RID: 10394
		// (set) Token: 0x0600289B RID: 10395
		public virtual extern int _RemoteServer_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x0600289C RID: 10396
		public virtual extern SQLDMO_OBJECT_TYPE _RemoteServer_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x0600289D RID: 10397
		public virtual extern Properties _RemoteServer_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700143C RID: 5180
		// (get) Token: 0x0600289E RID: 10398
		// (set) Token: 0x0600289F RID: 10399
		public virtual extern string _RemoteServer_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700143D RID: 5181
		// (get) Token: 0x060028A0 RID: 10400
		public virtual extern int _RemoteServer_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700143E RID: 5182
		// (get) Token: 0x060028A1 RID: 10401
		// (set) Token: 0x060028A2 RID: 10402
		public virtual extern string _RemoteServer_NetName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700143F RID: 5183
		// (get) Token: 0x060028A3 RID: 10403
		public virtual extern RemoteLogins _RemoteServer_RemoteLogins { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001440 RID: 5184
		// (get) Token: 0x060028A4 RID: 10404
		public virtual extern SQLDMO_SRVOPTION_TYPE _RemoteServer_Options { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001441 RID: 5185
		// (get) Token: 0x060028A5 RID: 10405
		public virtual extern int _RemoteServer_TopologyX { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001442 RID: 5186
		// (get) Token: 0x060028A6 RID: 10406
		public virtual extern int _RemoteServer_TopologyY { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060028A7 RID: 10407
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _RemoteServer_Remove();

		// Token: 0x060028A8 RID: 10408
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _RemoteServer_ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060028A9 RID: 10409
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _RemoteServer_ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060028AA RID: 10410
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _RemoteServer_SetOptions([In] SQLDMO_SRVOPTION_TYPE Options, [In] bool Setting);

		// Token: 0x060028AB RID: 10411
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _RemoteServer_SetTopologyXY([In] int X, [In] int Y);

		// Token: 0x060028AC RID: 10412
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _RemoteServer_ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);
	}
}
