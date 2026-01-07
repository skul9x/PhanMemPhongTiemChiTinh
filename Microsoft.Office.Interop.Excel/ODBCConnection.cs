using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200030E RID: 782
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002448E-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ODBCConnection
	{
		// Token: 0x1700204B RID: 8267
		// (get) Token: 0x06003F87 RID: 16263
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700204C RID: 8268
		// (get) Token: 0x06003F88 RID: 16264
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700204D RID: 8269
		// (get) Token: 0x06003F89 RID: 16265
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700204E RID: 8270
		// (get) Token: 0x06003F8A RID: 16266
		// (set) Token: 0x06003F8B RID: 16267
		[DispId(1427)]
		bool BackgroundQuery { [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003F8C RID: 16268
		[DispId(1589)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CancelRefresh();

		// Token: 0x1700204F RID: 8271
		// (get) Token: 0x06003F8D RID: 16269
		// (set) Token: 0x06003F8E RID: 16270
		[DispId(1829)]
		object CommandText { [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17002050 RID: 8272
		// (get) Token: 0x06003F8F RID: 16271
		// (set) Token: 0x06003F90 RID: 16272
		[DispId(1830)]
		XlCmdType CommandType { [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002051 RID: 8273
		// (get) Token: 0x06003F91 RID: 16273
		// (set) Token: 0x06003F92 RID: 16274
		[DispId(1432)]
		object Connection { [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17002052 RID: 8274
		// (get) Token: 0x06003F93 RID: 16275
		// (set) Token: 0x06003F94 RID: 16276
		[DispId(1477)]
		bool EnableRefresh { [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003F95 RID: 16277
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x17002053 RID: 8275
		// (get) Token: 0x06003F96 RID: 16278
		[DispId(696)]
		DateTime RefreshDate { [DispId(696)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002054 RID: 8276
		// (get) Token: 0x06003F97 RID: 16279
		[DispId(1587)]
		bool Refreshing { [DispId(1587)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002055 RID: 8277
		// (get) Token: 0x06003F98 RID: 16280
		// (set) Token: 0x06003F99 RID: 16281
		[DispId(1479)]
		bool RefreshOnFileOpen { [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002056 RID: 8278
		// (get) Token: 0x06003F9A RID: 16282
		// (set) Token: 0x06003F9B RID: 16283
		[DispId(1833)]
		int RefreshPeriod { [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002057 RID: 8279
		// (get) Token: 0x06003F9C RID: 16284
		// (set) Token: 0x06003F9D RID: 16285
		[DispId(2081)]
		XlRobustConnect RobustConnect { [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003F9E RID: 16286
		[DispId(2082)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SaveAsODC([MarshalAs(UnmanagedType.BStr)] [In] string ODCFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Keywords);

		// Token: 0x17002058 RID: 8280
		// (get) Token: 0x06003F9F RID: 16287
		// (set) Token: 0x06003FA0 RID: 16288
		[DispId(1481)]
		bool SavePassword { [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002059 RID: 8281
		// (get) Token: 0x06003FA1 RID: 16289
		// (set) Token: 0x06003FA2 RID: 16290
		[DispId(2079)]
		string SourceConnectionFile { [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700205A RID: 8282
		// (get) Token: 0x06003FA3 RID: 16291
		// (set) Token: 0x06003FA4 RID: 16292
		[DispId(686)]
		object SourceData { [DispId(686)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(686)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700205B RID: 8283
		// (get) Token: 0x06003FA5 RID: 16293
		// (set) Token: 0x06003FA6 RID: 16294
		[DispId(2080)]
		string SourceDataFile { [DispId(2080)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2080)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700205C RID: 8284
		// (get) Token: 0x06003FA7 RID: 16295
		// (set) Token: 0x06003FA8 RID: 16296
		[DispId(2704)]
		XlCredentialsMethod ServerCredentialsMethod { [DispId(2704)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2704)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700205D RID: 8285
		// (get) Token: 0x06003FA9 RID: 16297
		// (set) Token: 0x06003FAA RID: 16298
		[DispId(2705)]
		string ServerSSOApplicationID { [DispId(2705)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2705)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700205E RID: 8286
		// (get) Token: 0x06003FAB RID: 16299
		// (set) Token: 0x06003FAC RID: 16300
		[DispId(2706)]
		bool AlwaysUseConnectionFile { [DispId(2706)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2706)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
