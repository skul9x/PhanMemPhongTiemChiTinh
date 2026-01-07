using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000117 RID: 279
	[Guid("10021B06-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ConfigValue : _IVSQLDMOStdObject
	{
		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06001153 RID: 4435
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06001154 RID: 4436
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06001155 RID: 4437
		// (set) Token: 0x06001156 RID: 4438
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06001157 RID: 4439
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06001158 RID: 4440
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06001159 RID: 4441
		[DispId(10)]
		string Name { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x0600115A RID: 4442
		[DispId(11)]
		int MinimumValue { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x0600115B RID: 4443
		[DispId(12)]
		int MaximumValue { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x0600115C RID: 4444
		[DispId(13)]
		bool DynamicReconfigure { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x0600115D RID: 4445
		// (set) Token: 0x0600115E RID: 4446
		[DispId(14)]
		int CurrentValue { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x0600115F RID: 4447
		[DispId(15)]
		int RunningValue { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06001160 RID: 4448
		[DispId(16)]
		string Description { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001161 RID: 4449
		[DispId(17)]
		SQLDMO_CONFIGVALUE_TYPE ID { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
