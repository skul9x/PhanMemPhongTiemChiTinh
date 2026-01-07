using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000100 RID: 256
	[Guid("10021106-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _BackupDevice : _IVSQLDMOStdObject
	{
		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06000FB4 RID: 4020
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06000FB5 RID: 4021
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06000FB6 RID: 4022
		// (set) Token: 0x06000FB7 RID: 4023
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06000FB8 RID: 4024
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06000FB9 RID: 4025
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06000FBA RID: 4026
		// (set) Token: 0x06000FBB RID: 4027
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06000FBC RID: 4028
		[DispId(10)]
		int DeviceNumber { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06000FBD RID: 4029
		// (set) Token: 0x06000FBE RID: 4030
		[DispId(12)]
		bool SkipTapeLabel { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06000FBF RID: 4031
		[DispId(13)]
		bool SystemObject { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06000FC0 RID: 4032
		// (set) Token: 0x06000FC1 RID: 4033
		[DispId(14)]
		string PhysicalLocation { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06000FC2 RID: 4034
		// (set) Token: 0x06000FC3 RID: 4035
		[DispId(17)]
		SQLDMO_DEVICE_TYPE Type { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06000FC4 RID: 4036
		[DispId(18)]
		int Status { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000FC5 RID: 4037
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000FC6 RID: 4038
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ReadBackupHeader();

		// Token: 0x06000FC7 RID: 4039
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewPhysicalLocation, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000FC8 RID: 4040
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ReadMediaHeader();
	}
}
