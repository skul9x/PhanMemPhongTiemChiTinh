using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000115 RID: 277
	[TypeLibType(4288)]
	[DefaultMember("ConfigValues")]
	[Guid("10022306-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface Configuration : _IVSQLDMOStdObject
	{
		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x0600113D RID: 4413
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x0600113E RID: 4414
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x0600113F RID: 4415
		// (set) Token: 0x06001140 RID: 4416
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06001141 RID: 4417
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06001142 RID: 4418
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06001143 RID: 4419
		[DispId(0)]
		[IndexerName("ConfigValues")]
		ConfigValues ConfigValues { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06001144 RID: 4420
		// (set) Token: 0x06001145 RID: 4421
		[DispId(10)]
		bool ShowAdvancedOptions { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06001146 RID: 4422
		[DispId(11)]
		Names Parameters { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001147 RID: 4423
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReconfigureCurrentValues();

		// Token: 0x06001148 RID: 4424
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReconfigureWithOverride();
	}
}
