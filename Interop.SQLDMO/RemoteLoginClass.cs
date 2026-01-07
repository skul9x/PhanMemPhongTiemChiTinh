using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200010B RID: 267
	[ClassInterface(0)]
	[Guid("10021600-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class RemoteLoginClass : _RemoteLogin, RemoteLogin
	{
		// Token: 0x0600106B RID: 4203
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern RemoteLoginClass();

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x0600106C RID: 4204
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x0600106D RID: 4205
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x0600106E RID: 4206
		// (set) Token: 0x0600106F RID: 4207
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06001070 RID: 4208
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06001071 RID: 4209
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06001072 RID: 4210
		// (set) Token: 0x06001073 RID: 4211
		[DispId(13)]
		public virtual extern string LocalName { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06001074 RID: 4212
		// (set) Token: 0x06001075 RID: 4213
		[DispId(14)]
		public virtual extern string RemoteName { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06001076 RID: 4214
		// (set) Token: 0x06001077 RID: 4215
		[DispId(15)]
		public virtual extern bool Trusted { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001078 RID: 4216
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();
	}
}
