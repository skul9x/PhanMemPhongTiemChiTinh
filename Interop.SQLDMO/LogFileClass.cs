using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000D5 RID: 213
	[Guid("10022E00-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class LogFileClass : _LogFile, LogFile, _LogFile2
	{
		// Token: 0x06000BA6 RID: 2982
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern LogFileClass();

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06000BA7 RID: 2983
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06000BA8 RID: 2984
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06000BA9 RID: 2985
		// (set) Token: 0x06000BAA RID: 2986
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06000BAB RID: 2987
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06000BAC RID: 2988
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06000BAD RID: 2989
		// (set) Token: 0x06000BAE RID: 2990
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06000BAF RID: 2991
		// (set) Token: 0x06000BB0 RID: 2992
		[DispId(10)]
		public virtual extern string PhysicalName { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06000BB1 RID: 2993
		// (set) Token: 0x06000BB2 RID: 2994
		[DispId(12)]
		public virtual extern int Size { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06000BB3 RID: 2995
		[DispId(13)]
		public virtual extern int ID { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06000BB4 RID: 2996
		// (set) Token: 0x06000BB5 RID: 2997
		[DispId(14)]
		public virtual extern int FileGrowth { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06000BB6 RID: 2998
		// (set) Token: 0x06000BB7 RID: 2999
		[DispId(15)]
		public virtual extern SQLDMO_GROWTH_TYPE FileGrowthType { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06000BB8 RID: 3000
		[DispId(16)]
		public virtual extern float FileGrowthInKB { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06000BB9 RID: 3001
		// (set) Token: 0x06000BBA RID: 3002
		[DispId(17)]
		public virtual extern int MaximumSize { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BBB RID: 3003
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Shrink([In] int NewSizeInMB, [In] SQLDMO_SHRINK_TYPE Truncate);

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06000BBC RID: 3004
		[DispId(18)]
		public virtual extern float SizeInKB { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06000BBD RID: 3005
		public virtual extern Application _LogFile2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06000BBE RID: 3006
		public virtual extern _IVSQLDMOStdObject _LogFile2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06000BBF RID: 3007
		// (set) Token: 0x06000BC0 RID: 3008
		public virtual extern int _LogFile2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06000BC1 RID: 3009
		public virtual extern SQLDMO_OBJECT_TYPE _LogFile2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06000BC2 RID: 3010
		public virtual extern Properties _LogFile2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06000BC3 RID: 3011
		// (set) Token: 0x06000BC4 RID: 3012
		public virtual extern string _LogFile2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06000BC5 RID: 3013
		// (set) Token: 0x06000BC6 RID: 3014
		public virtual extern string _LogFile2_PhysicalName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06000BC7 RID: 3015
		// (set) Token: 0x06000BC8 RID: 3016
		public virtual extern int _LogFile2_Size { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06000BC9 RID: 3017
		public virtual extern int _LogFile2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06000BCA RID: 3018
		// (set) Token: 0x06000BCB RID: 3019
		public virtual extern int _LogFile2_FileGrowth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06000BCC RID: 3020
		// (set) Token: 0x06000BCD RID: 3021
		public virtual extern SQLDMO_GROWTH_TYPE _LogFile2_FileGrowthType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06000BCE RID: 3022
		public virtual extern float _LogFile2_FileGrowthInKB { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06000BCF RID: 3023
		// (set) Token: 0x06000BD0 RID: 3024
		public virtual extern int _LogFile2_MaximumSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BD1 RID: 3025
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _LogFile2_Shrink([In] int NewSizeInMB, [In] SQLDMO_SHRINK_TYPE Truncate);

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06000BD2 RID: 3026
		public virtual extern float _LogFile2_SizeInKB { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000BD3 RID: 3027
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();
	}
}
