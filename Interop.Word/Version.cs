using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000167 RID: 359
	[Guid("000209B4-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Version
	{
		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06000F2A RID: 3882
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06000F2B RID: 3883
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06000F2C RID: 3884
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06000F2D RID: 3885
		[DispId(1003)]
		string SavedBy { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06000F2E RID: 3886
		[DispId(1004)]
		string Comment { [DispId(1004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06000F2F RID: 3887
		[DispId(1005)]
		DateTime Date { [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06000F30 RID: 3888
		[DispId(2)]
		int Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000F31 RID: 3889
		[TypeLibFunc(64)]
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenOld();

		// Token: 0x06000F32 RID: 3890
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000F33 RID: 3891
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open();
	}
}
