using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000114 RID: 276
	[Guid("10022706-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Registry : _IVSQLDMOStdObject
	{
		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06001116 RID: 4374
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06001117 RID: 4375
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06001118 RID: 4376
		// (set) Token: 0x06001119 RID: 4377
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x0600111A RID: 4378
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x0600111B RID: 4379
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x0600111C RID: 4380
		// (set) Token: 0x0600111D RID: 4381
		[DispId(10)]
		bool AutostartMail { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x0600111E RID: 4382
		// (set) Token: 0x0600111F RID: 4383
		[DispId(11)]
		bool AutostartServer { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06001120 RID: 4384
		[DispId(12)]
		bool CaseSensitive { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06001121 RID: 4385
		[DispId(13)]
		string CharacterSet { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06001122 RID: 4386
		// (set) Token: 0x06001123 RID: 4387
		[DispId(15)]
		string ErrorLogPath { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06001124 RID: 4388
		// (set) Token: 0x06001125 RID: 4389
		[DispId(16)]
		string MailAccountName { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06001126 RID: 4390
		// (set) Token: 0x06001127 RID: 4391
		[DispId(17)]
		string MailPassword { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06001128 RID: 4392
		// (set) Token: 0x06001129 RID: 4393
		[DispId(18)]
		string MasterDBPath { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x0600112A RID: 4394
		[DispId(19)]
		bool NTEventLogging { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x0600112B RID: 4395
		[DispId(20)]
		int NumberOfProcessors { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x0600112C RID: 4396
		// (set) Token: 0x0600112D RID: 4397
		[DispId(21)]
		SQLDMO_PERFMON_TYPE PerfMonMode { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x0600112E RID: 4398
		[DispId(22)]
		int PhysicalMemory { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x0600112F RID: 4399
		// (set) Token: 0x06001130 RID: 4400
		[DispId(24)]
		bool AutostartLicensing { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06001131 RID: 4401
		[DispId(25)]
		string RegisteredOrganization { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06001132 RID: 4402
		[DispId(26)]
		string RegisteredOwner { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06001133 RID: 4403
		[DispId(27)]
		string SortOrder { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001134 RID: 4404
		// (set) Token: 0x06001135 RID: 4405
		[DispId(28)]
		string SQLRootPath { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06001136 RID: 4406
		// (set) Token: 0x06001137 RID: 4407
		[DispId(29)]
		string SQLDataRoot { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06001138 RID: 4408
		// (set) Token: 0x06001139 RID: 4409
		[DispId(30)]
		int TapeLoadWaitTime { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x0600113A RID: 4410
		[DispId(31)]
		bool ReplicationInstalled { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x0600113B RID: 4411
		// (set) Token: 0x0600113C RID: 4412
		[DispId(32)]
		bool AutostartDTC { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
