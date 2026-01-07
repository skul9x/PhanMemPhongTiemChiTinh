using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000FE RID: 254
	[Guid("10021100-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[ComImport]
	public class BackupDeviceClass : _BackupDevice, BackupDevice
	{
		// Token: 0x06000F9E RID: 3998
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern BackupDeviceClass();

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06000F9F RID: 3999
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06000FA0 RID: 4000
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06000FA1 RID: 4001
		// (set) Token: 0x06000FA2 RID: 4002
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06000FA3 RID: 4003
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06000FA4 RID: 4004
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06000FA5 RID: 4005
		// (set) Token: 0x06000FA6 RID: 4006
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06000FA7 RID: 4007
		[DispId(10)]
		public virtual extern int DeviceNumber { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06000FA8 RID: 4008
		// (set) Token: 0x06000FA9 RID: 4009
		[DispId(12)]
		public virtual extern bool SkipTapeLabel { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06000FAA RID: 4010
		[DispId(13)]
		public virtual extern bool SystemObject { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06000FAB RID: 4011
		// (set) Token: 0x06000FAC RID: 4012
		[DispId(14)]
		public virtual extern string PhysicalLocation { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06000FAD RID: 4013
		// (set) Token: 0x06000FAE RID: 4014
		[DispId(17)]
		public virtual extern SQLDMO_DEVICE_TYPE Type { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06000FAF RID: 4015
		[DispId(18)]
		public virtual extern int Status { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000FB0 RID: 4016
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06000FB1 RID: 4017
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ReadBackupHeader();

		// Token: 0x06000FB2 RID: 4018
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewPhysicalLocation, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000FB3 RID: 4019
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ReadMediaHeader();
	}
}
