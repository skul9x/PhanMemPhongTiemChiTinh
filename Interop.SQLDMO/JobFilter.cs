using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000137 RID: 311
	[TypeLibType(4288)]
	[Guid("10041306-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface JobFilter : _IVSQLDMOStdObject
	{
		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06001458 RID: 5208
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06001459 RID: 5209
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x0600145A RID: 5210
		// (set) Token: 0x0600145B RID: 5211
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x0600145C RID: 5212
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x0600145D RID: 5213
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x0600145E RID: 5214
		// (set) Token: 0x0600145F RID: 5215
		[DispId(10)]
		SQLDMO_JOBEXECUTION_STATUS CurrentExecutionStatus { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06001460 RID: 5216
		// (set) Token: 0x06001461 RID: 5217
		[DispId(11)]
		bool Enabled { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06001462 RID: 5218
		// (set) Token: 0x06001463 RID: 5219
		[DispId(12)]
		string Category { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06001464 RID: 5220
		// (set) Token: 0x06001465 RID: 5221
		[DispId(13)]
		string Owner { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06001466 RID: 5222
		// (set) Token: 0x06001467 RID: 5223
		[DispId(14)]
		string StepSubsystem { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06001468 RID: 5224
		// (set) Token: 0x06001469 RID: 5225
		[DispId(15)]
		string DateJobCreated { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x0600146A RID: 5226
		// (set) Token: 0x0600146B RID: 5227
		[DispId(16)]
		string DateJobLastModified { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x0600146C RID: 5228
		// (set) Token: 0x0600146D RID: 5229
		[DispId(17)]
		SQLDMO_FIND_OPERAND DateFindOperand { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x0600146E RID: 5230
		// (set) Token: 0x0600146F RID: 5231
		[DispId(18)]
		SQLDMO_JOB_TYPE Type { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
