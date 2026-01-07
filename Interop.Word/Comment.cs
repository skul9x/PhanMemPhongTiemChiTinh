using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000FA RID: 250
	[Guid("0002093D-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Comment
	{
		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x0600079B RID: 1947
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x0600079C RID: 1948
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x0600079D RID: 1949
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x0600079E RID: 1950
		[DispId(1003)]
		Range Range { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x0600079F RID: 1951
		[DispId(1004)]
		Range Reference { [DispId(1004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x060007A0 RID: 1952
		[DispId(1005)]
		Range Scope { [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x060007A1 RID: 1953
		[DispId(1006)]
		int Index { [DispId(1006)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x060007A2 RID: 1954
		// (set) Token: 0x060007A3 RID: 1955
		[DispId(1007)]
		string Author { [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x060007A4 RID: 1956
		// (set) Token: 0x060007A5 RID: 1957
		[DispId(1008)]
		string Initial { [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x060007A6 RID: 1958
		// (set) Token: 0x060007A7 RID: 1959
		[DispId(1009)]
		bool ShowTip { [DispId(1009)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1009)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060007A8 RID: 1960
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
