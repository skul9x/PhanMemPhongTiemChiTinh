using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002E2 RID: 738
	[TypeLibType(4288)]
	[Guid("B3A1E8C6-E1CE-4A46-8D12-E017157B03D7")]
	[ComImport]
	public interface Legend
	{
		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x06002176 RID: 8566
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001140 RID: 4416
		// (get) Token: 0x06002177 RID: 8567
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002178 RID: 8568
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001141 RID: 4417
		// (get) Token: 0x06002179 RID: 8569
		[DispId(128)]
		ChartBorder Border { [TypeLibFunc(64)] [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600217A RID: 8570
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x0600217B RID: 8571
		[DispId(146)]
		ChartFont Font { [TypeLibFunc(64)] [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600217C RID: 8572
		[DispId(173)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object LegendEntries([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001143 RID: 4419
		// (get) Token: 0x0600217D RID: 8573
		// (set) Token: 0x0600217E RID: 8574
		[DispId(133)]
		XlLegendPosition Position { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x0600217F RID: 8575
		// (set) Token: 0x06002180 RID: 8576
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002181 RID: 8577
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Clear();

		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x06002182 RID: 8578
		// (set) Token: 0x06002183 RID: 8579
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x06002184 RID: 8580
		[DispId(129)]
		Interior Interior { [DispId(129)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x06002185 RID: 8581
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [DispId(1663)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x06002186 RID: 8582
		// (set) Token: 0x06002187 RID: 8583
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x06002188 RID: 8584
		// (set) Token: 0x06002189 RID: 8585
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x0600218A RID: 8586
		// (set) Token: 0x0600218B RID: 8587
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x0600218C RID: 8588
		// (set) Token: 0x0600218D RID: 8589
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [DispId(1525)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1525)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x0600218E RID: 8590
		// (set) Token: 0x0600218F RID: 8591
		[DispId(2418)]
		bool IncludeInLayout { [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2418)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06002190 RID: 8592
		[DispId(1610743834)]
		ChartFormat Format { [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x06002191 RID: 8593
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x06002192 RID: 8594
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
