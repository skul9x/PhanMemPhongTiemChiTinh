using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000109 RID: 265
	[TypeLibType(4288)]
	[Guid("10021506-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _RemoteServer : _IVSQLDMOStdObject
	{
		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x0600104B RID: 4171
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x0600104C RID: 4172
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x0600104D RID: 4173
		// (set) Token: 0x0600104E RID: 4174
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x0600104F RID: 4175
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06001050 RID: 4176
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06001051 RID: 4177
		// (set) Token: 0x06001052 RID: 4178
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06001053 RID: 4179
		[DispId(14)]
		int ID { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06001054 RID: 4180
		// (set) Token: 0x06001055 RID: 4181
		[DispId(15)]
		string NetName { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06001056 RID: 4182
		[DispId(17)]
		RemoteLogins RemoteLogins { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06001057 RID: 4183
		[DispId(19)]
		SQLDMO_SRVOPTION_TYPE Options { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06001058 RID: 4184
		[DispId(20)]
		int TopologyX { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06001059 RID: 4185
		[DispId(21)]
		int TopologyY { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600105A RID: 4186
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x0600105B RID: 4187
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x0600105C RID: 4188
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x0600105D RID: 4189
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetOptions([In] SQLDMO_SRVOPTION_TYPE Options, [In] bool Setting);

		// Token: 0x0600105E RID: 4190
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetTopologyXY([In] int X, [In] int Y);

		// Token: 0x0600105F RID: 4191
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);
	}
}
