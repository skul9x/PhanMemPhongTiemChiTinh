using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001E2 RID: 482
	[Guid("10021A16-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SystemDatatype2 : SystemDatatype
	{
		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x06002954 RID: 10580
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014A0 RID: 5280
		// (get) Token: 0x06002955 RID: 10581
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014A1 RID: 5281
		// (get) Token: 0x06002956 RID: 10582
		// (set) Token: 0x06002957 RID: 10583
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x06002958 RID: 10584
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x06002959 RID: 10585
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x0600295A RID: 10586
		[DispId(10)]
		string Name { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170014A5 RID: 5285
		// (get) Token: 0x0600295B RID: 10587
		[DispId(11)]
		int MaximumLength { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014A6 RID: 5286
		// (get) Token: 0x0600295C RID: 10588
		[DispId(12)]
		bool AllowNulls { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x0600295D RID: 10589
		[DispId(13)]
		bool IsNumeric { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014A8 RID: 5288
		// (get) Token: 0x0600295E RID: 10590
		[DispId(14)]
		bool AllowIdentity { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014A9 RID: 5289
		// (get) Token: 0x0600295F RID: 10591
		[DispId(15)]
		bool IsVariableLength { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014AA RID: 5290
		// (get) Token: 0x06002960 RID: 10592
		[DispId(16)]
		bool AllowLength { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014AB RID: 5291
		// (get) Token: 0x06002961 RID: 10593
		[DispId(17)]
		int MaximumChar { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014AC RID: 5292
		// (get) Token: 0x06002962 RID: 10594
		[DispId(18)]
		string Collation { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
