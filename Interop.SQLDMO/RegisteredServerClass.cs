using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001BE RID: 446
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("10021900-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class RegisteredServerClass : _RegisteredServer, RegisteredServer
	{
		// Token: 0x060022E7 RID: 8935
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern RegisteredServerClass();

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x060022E8 RID: 8936
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x060022E9 RID: 8937
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x060022EA RID: 8938
		// (set) Token: 0x060022EB RID: 8939
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x060022EC RID: 8940
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x060022ED RID: 8941
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x060022EE RID: 8942
		// (set) Token: 0x060022EF RID: 8943
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x060022F0 RID: 8944
		// (set) Token: 0x060022F1 RID: 8945
		[DispId(10)]
		public virtual extern string Login { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x060022F2 RID: 8946
		// (set) Token: 0x060022F3 RID: 8947
		[DispId(11)]
		public virtual extern string Password { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x060022F4 RID: 8948
		// (set) Token: 0x060022F5 RID: 8949
		[DispId(12)]
		public virtual extern int UseTrustedConnection { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x060022F6 RID: 8950
		[DispId(13)]
		public virtual extern int VersionMajor { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x060022F7 RID: 8951
		[DispId(14)]
		public virtual extern int VersionMinor { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x060022F8 RID: 8952
		[DispId(15)]
		public virtual extern bool SaLogin { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x060022F9 RID: 8953
		// (set) Token: 0x060022FA RID: 8954
		[DispId(16)]
		public virtual extern int PersistFlags { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060022FB RID: 8955
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();
	}
}
