using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200013C RID: 316
	[Guid("10041512-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Category : _IVSQLDMOStdObject
	{
		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x060014AB RID: 5291
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x060014AC RID: 5292
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x060014AD RID: 5293
		// (set) Token: 0x060014AE RID: 5294
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x060014AF RID: 5295
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x060014B0 RID: 5296
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x060014B1 RID: 5297
		// (set) Token: 0x060014B2 RID: 5298
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x060014B3 RID: 5299
		[DispId(10)]
		int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x060014B4 RID: 5300
		// (set) Token: 0x060014B5 RID: 5301
		[DispId(11)]
		SQLDMO_CATEGORYTYPE_TYPE Type { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060014B6 RID: 5302
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x060014B7 RID: 5303
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x060014B8 RID: 5304
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x060014B9 RID: 5305
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x060014BA RID: 5306
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();
	}
}
