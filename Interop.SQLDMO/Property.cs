using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000077 RID: 119
	[TypeLibType(4288)]
	[Guid("10020002-E260-11CF-AE68-00AA004A34D5")]
	[DefaultMember("Value")]
	[ComImport]
	public interface Property : _IVSQLDMOStdObject
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600003C RID: 60
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600003D RID: 61
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600003E RID: 62
		// (set) Token: 0x0600003F RID: 63
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000040 RID: 64
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000041 RID: 65
		// (set) Token: 0x06000042 RID: 66
		[DispId(0)]
		[IndexerName("Value")]
		object Value { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000043 RID: 67
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000044 RID: 68
		[DispId(11)]
		string Name { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000045 RID: 69
		[DispId(12)]
		int Type { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000046 RID: 70
		[DispId(13)]
		bool Get { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000047 RID: 71
		[DispId(14)]
		bool Set { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
