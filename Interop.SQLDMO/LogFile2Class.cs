using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001F5 RID: 501
	[Guid("10022EC1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class LogFile2Class : _LogFile2, LogFile2, _LogFile
	{
		// Token: 0x06002BDA RID: 11226
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern LogFile2Class();

		// Token: 0x170015DC RID: 5596
		// (get) Token: 0x06002BDB RID: 11227
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015DD RID: 5597
		// (get) Token: 0x06002BDC RID: 11228
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015DE RID: 5598
		// (get) Token: 0x06002BDD RID: 11229
		// (set) Token: 0x06002BDE RID: 11230
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015DF RID: 5599
		// (get) Token: 0x06002BDF RID: 11231
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015E0 RID: 5600
		// (get) Token: 0x06002BE0 RID: 11232
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015E1 RID: 5601
		// (get) Token: 0x06002BE1 RID: 11233
		// (set) Token: 0x06002BE2 RID: 11234
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015E2 RID: 5602
		// (get) Token: 0x06002BE3 RID: 11235
		// (set) Token: 0x06002BE4 RID: 11236
		[DispId(10)]
		public virtual extern string PhysicalName { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015E3 RID: 5603
		// (get) Token: 0x06002BE5 RID: 11237
		// (set) Token: 0x06002BE6 RID: 11238
		[DispId(12)]
		public virtual extern int Size { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015E4 RID: 5604
		// (get) Token: 0x06002BE7 RID: 11239
		[DispId(13)]
		public virtual extern int ID { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015E5 RID: 5605
		// (get) Token: 0x06002BE8 RID: 11240
		// (set) Token: 0x06002BE9 RID: 11241
		[DispId(14)]
		public virtual extern int FileGrowth { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015E6 RID: 5606
		// (get) Token: 0x06002BEA RID: 11242
		// (set) Token: 0x06002BEB RID: 11243
		[DispId(15)]
		public virtual extern SQLDMO_GROWTH_TYPE FileGrowthType { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015E7 RID: 5607
		// (get) Token: 0x06002BEC RID: 11244
		[DispId(16)]
		public virtual extern float FileGrowthInKB { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015E8 RID: 5608
		// (get) Token: 0x06002BED RID: 11245
		// (set) Token: 0x06002BEE RID: 11246
		[DispId(17)]
		public virtual extern int MaximumSize { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002BEF RID: 11247
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Shrink([In] int NewSizeInMB, [In] SQLDMO_SHRINK_TYPE Truncate);

		// Token: 0x170015E9 RID: 5609
		// (get) Token: 0x06002BF0 RID: 11248
		[DispId(18)]
		public virtual extern float SizeInKB { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002BF1 RID: 11249
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x170015EA RID: 5610
		// (get) Token: 0x06002BF2 RID: 11250
		public virtual extern Application _LogFile_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015EB RID: 5611
		// (get) Token: 0x06002BF3 RID: 11251
		public virtual extern _IVSQLDMOStdObject _LogFile_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015EC RID: 5612
		// (get) Token: 0x06002BF4 RID: 11252
		// (set) Token: 0x06002BF5 RID: 11253
		public virtual extern int _LogFile_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015ED RID: 5613
		// (get) Token: 0x06002BF6 RID: 11254
		public virtual extern SQLDMO_OBJECT_TYPE _LogFile_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015EE RID: 5614
		// (get) Token: 0x06002BF7 RID: 11255
		public virtual extern Properties _LogFile_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015EF RID: 5615
		// (get) Token: 0x06002BF8 RID: 11256
		// (set) Token: 0x06002BF9 RID: 11257
		public virtual extern string _LogFile_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015F0 RID: 5616
		// (get) Token: 0x06002BFA RID: 11258
		// (set) Token: 0x06002BFB RID: 11259
		public virtual extern string _LogFile_PhysicalName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015F1 RID: 5617
		// (get) Token: 0x06002BFC RID: 11260
		// (set) Token: 0x06002BFD RID: 11261
		public virtual extern int _LogFile_Size { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015F2 RID: 5618
		// (get) Token: 0x06002BFE RID: 11262
		public virtual extern int _LogFile_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015F3 RID: 5619
		// (get) Token: 0x06002BFF RID: 11263
		// (set) Token: 0x06002C00 RID: 11264
		public virtual extern int _LogFile_FileGrowth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015F4 RID: 5620
		// (get) Token: 0x06002C01 RID: 11265
		// (set) Token: 0x06002C02 RID: 11266
		public virtual extern SQLDMO_GROWTH_TYPE _LogFile_FileGrowthType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015F5 RID: 5621
		// (get) Token: 0x06002C03 RID: 11267
		public virtual extern float _LogFile_FileGrowthInKB { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015F6 RID: 5622
		// (get) Token: 0x06002C04 RID: 11268
		// (set) Token: 0x06002C05 RID: 11269
		public virtual extern int _LogFile_MaximumSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002C06 RID: 11270
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _LogFile_Shrink([In] int NewSizeInMB, [In] SQLDMO_SHRINK_TYPE Truncate);

		// Token: 0x170015F7 RID: 5623
		// (get) Token: 0x06002C07 RID: 11271
		public virtual extern float _LogFile_SizeInKB { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
