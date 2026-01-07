using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000105 RID: 261
	[TypeLibType(4288)]
	[Guid("10021406-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _Language : _IVSQLDMOStdObject
	{
		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06001000 RID: 4096
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06001001 RID: 4097
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06001002 RID: 4098
		// (set) Token: 0x06001003 RID: 4099
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06001004 RID: 4100
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06001005 RID: 4101
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06001006 RID: 4102
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06001007 RID: 4103
		[DispId(14)]
		int ID { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06001008 RID: 4104
		[DispId(15)]
		int Upgrade { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06001009 RID: 4105
		// (set) Token: 0x0600100A RID: 4106
		[DispId(16)]
		string Alias { [DispId(16)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x0600100B RID: 4107
		[DispId(17)]
		string Months { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x0600100C RID: 4108
		[DispId(18)]
		string ShortMonths { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x0600100D RID: 4109
		[DispId(19)]
		string Days { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x0600100E RID: 4110
		[DispId(20)]
		string LangDateFormat { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x0600100F RID: 4111
		[DispId(21)]
		int FirstDayOfWeek { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06001010 RID: 4112
		[DispId(22)]
		string Month { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06001011 RID: 4113
		[DispId(23)]
		string ShortMonth { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06001012 RID: 4114
		[DispId(24)]
		string Day { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
