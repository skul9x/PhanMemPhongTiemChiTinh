using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200019C RID: 412
	[Guid("10036106-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _MergeDynamicSnapshotJob : _IVSQLDMOStdObject
	{
		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06001F1B RID: 7963
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06001F1C RID: 7964
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06001F1D RID: 7965
		// (set) Token: 0x06001F1E RID: 7966
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06001F1F RID: 7967
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06001F20 RID: 7968
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06001F21 RID: 7969
		// (set) Token: 0x06001F22 RID: 7970
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06001F23 RID: 7971
		[DispId(10)]
		string DynamicSnapshotJobID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06001F24 RID: 7972
		// (set) Token: 0x06001F25 RID: 7973
		[DispId(11)]
		string DynamicFilterLogin { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06001F26 RID: 7974
		// (set) Token: 0x06001F27 RID: 7975
		[DispId(12)]
		string DynamicFilterHostName { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06001F28 RID: 7976
		// (set) Token: 0x06001F29 RID: 7977
		[DispId(13)]
		string DynamicSnapshotLocation { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06001F2A RID: 7978
		[DispId(14)]
		Schedule SnapshotSchedule { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001F2B RID: 7979
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001F2C RID: 7980
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001F2D RID: 7981
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001F2E RID: 7982
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();
	}
}
