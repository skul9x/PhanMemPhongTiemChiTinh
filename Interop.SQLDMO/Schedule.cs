using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200012E RID: 302
	[Guid("10041206-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Schedule : _IVSQLDMOStdObject
	{
		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x060013DB RID: 5083
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x060013DC RID: 5084
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x060013DD RID: 5085
		// (set) Token: 0x060013DE RID: 5086
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x060013DF RID: 5087
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x060013E0 RID: 5088
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x060013E1 RID: 5089
		// (set) Token: 0x060013E2 RID: 5090
		[DispId(9)]
		SQLDMO_FREQUENCY_TYPE FrequencyType { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x060013E3 RID: 5091
		// (set) Token: 0x060013E4 RID: 5092
		[DispId(10)]
		int FrequencyInterval { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x060013E5 RID: 5093
		// (set) Token: 0x060013E6 RID: 5094
		[DispId(11)]
		SQLDMO_FREQSUB_TYPE FrequencySubDay { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x060013E7 RID: 5095
		// (set) Token: 0x060013E8 RID: 5096
		[DispId(12)]
		int FrequencySubDayInterval { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x060013E9 RID: 5097
		// (set) Token: 0x060013EA RID: 5098
		[DispId(13)]
		SQLDMO_FREQRELATIVE_TYPE FrequencyRelativeInterval { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x060013EB RID: 5099
		// (set) Token: 0x060013EC RID: 5100
		[DispId(14)]
		int FrequencyRecurrenceFactor { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x060013ED RID: 5101
		// (set) Token: 0x060013EE RID: 5102
		[DispId(15)]
		int ActiveStartDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x060013EF RID: 5103
		// (set) Token: 0x060013F0 RID: 5104
		[DispId(16)]
		int ActiveEndDate { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x060013F1 RID: 5105
		// (set) Token: 0x060013F2 RID: 5106
		[DispId(17)]
		int ActiveStartTimeOfDay { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x060013F3 RID: 5107
		// (set) Token: 0x060013F4 RID: 5108
		[DispId(18)]
		int ActiveEndTimeOfDay { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060013F5 RID: 5109
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x060013F6 RID: 5110
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x060013F7 RID: 5111
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x060013F8 RID: 5112
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();
	}
}
