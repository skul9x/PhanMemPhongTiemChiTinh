using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000103 RID: 259
	[Guid("10021400-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class LanguageClass : _Language, Language
	{
		// Token: 0x06000FEC RID: 4076
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern LanguageClass();

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06000FED RID: 4077
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06000FEE RID: 4078
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06000FEF RID: 4079
		// (set) Token: 0x06000FF0 RID: 4080
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06000FF1 RID: 4081
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06000FF2 RID: 4082
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06000FF3 RID: 4083
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06000FF4 RID: 4084
		[DispId(14)]
		public virtual extern int ID { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06000FF5 RID: 4085
		[DispId(15)]
		public virtual extern int Upgrade { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06000FF6 RID: 4086
		// (set) Token: 0x06000FF7 RID: 4087
		[DispId(16)]
		public virtual extern string Alias { [DispId(16)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06000FF8 RID: 4088
		[DispId(17)]
		public virtual extern string Months { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06000FF9 RID: 4089
		[DispId(18)]
		public virtual extern string ShortMonths { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06000FFA RID: 4090
		[DispId(19)]
		public virtual extern string Days { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06000FFB RID: 4091
		[DispId(20)]
		public virtual extern string LangDateFormat { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06000FFC RID: 4092
		[DispId(21)]
		public virtual extern int FirstDayOfWeek { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06000FFD RID: 4093
		[DispId(22)]
		public virtual extern string Month { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06000FFE RID: 4094
		[DispId(23)]
		public virtual extern string ShortMonth { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06000FFF RID: 4095
		[DispId(24)]
		public virtual extern string Day { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
