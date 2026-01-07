using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000306 RID: 774
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[DefaultMember("_Default")]
	[Guid("00024485-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WorkbookConnection
	{
		// Token: 0x17002002 RID: 8194
		// (get) Token: 0x06003F14 RID: 16148
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002003 RID: 8195
		// (get) Token: 0x06003F15 RID: 16149
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002004 RID: 8196
		// (get) Token: 0x06003F16 RID: 16150
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002005 RID: 8197
		// (get) Token: 0x06003F17 RID: 16151
		// (set) Token: 0x06003F18 RID: 16152
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002006 RID: 8198
		// (get) Token: 0x06003F19 RID: 16153
		// (set) Token: 0x06003F1A RID: 16154
		[DispId(218)]
		string Description { [DispId(218)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(218)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002007 RID: 8199
		// (get) Token: 0x06003F1B RID: 16155
		// (set) Token: 0x06003F1C RID: 16156
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002008 RID: 8200
		// (get) Token: 0x06003F1D RID: 16157
		[DispId(108)]
		XlConnectionType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002009 RID: 8201
		// (get) Token: 0x06003F1E RID: 16158
		[DispId(2697)]
		OLEDBConnection OLEDBConnection { [DispId(2697)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700200A RID: 8202
		// (get) Token: 0x06003F1F RID: 16159
		[DispId(2698)]
		ODBCConnection ODBCConnection { [DispId(2698)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700200B RID: 8203
		// (get) Token: 0x06003F20 RID: 16160
		[DispId(2699)]
		Ranges Ranges { [DispId(2699)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003F21 RID: 16161
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06003F22 RID: 16162
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Refresh();
	}
}
