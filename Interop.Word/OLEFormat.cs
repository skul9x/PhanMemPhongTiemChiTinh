using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000102 RID: 258
	[TypeLibType(4288)]
	[Guid("00020933-0000-0000-C000-000000000046")]
	[ComImport]
	public interface OLEFormat
	{
		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x0600082F RID: 2095
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000830 RID: 2096
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000831 RID: 2097
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000832 RID: 2098
		// (set) Token: 0x06000833 RID: 2099
		[DispId(2)]
		string ClassType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000834 RID: 2100
		// (set) Token: 0x06000835 RID: 2101
		[DispId(3)]
		bool DisplayAsIcon { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000836 RID: 2102
		// (set) Token: 0x06000837 RID: 2103
		[DispId(7)]
		string IconName { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000838 RID: 2104
		[DispId(8)]
		string IconPath { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000839 RID: 2105
		// (set) Token: 0x0600083A RID: 2106
		[DispId(9)]
		int IconIndex { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x0600083B RID: 2107
		// (set) Token: 0x0600083C RID: 2108
		[DispId(10)]
		string IconLabel { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x0600083D RID: 2109
		[DispId(12)]
		string Label { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x0600083E RID: 2110
		[DispId(14)]
		object Object { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x0600083F RID: 2111
		[DispId(22)]
		string ProgID { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000840 RID: 2112
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x06000841 RID: 2113
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Edit();

		// Token: 0x06000842 RID: 2114
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open();

		// Token: 0x06000843 RID: 2115
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoVerb([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object VerbIndex);

		// Token: 0x06000844 RID: 2116
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertTo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ClassType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IconLabel);

		// Token: 0x06000845 RID: 2117
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ActivateAs([MarshalAs(UnmanagedType.BStr)] [In] string ClassType);
	}
}
