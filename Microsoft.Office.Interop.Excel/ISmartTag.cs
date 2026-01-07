using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001CB RID: 459
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[Guid("00024460-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ISmartTag
	{
		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x06002001 RID: 8193
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x06002002 RID: 8194
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x06002003 RID: 8195
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x06002004 RID: 8196
		[DispId(2212)]
		string DownloadURL { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x06002005 RID: 8197
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x06002006 RID: 8198
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x06002007 RID: 8199
		[DispId(2213)]
		string XML { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x06002008 RID: 8200
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002009 RID: 8201
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x0600200A RID: 8202
		[DispId(2214)]
		SmartTagActions SmartTagActions { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x0600200B RID: 8203
		[DispId(2135)]
		CustomProperties Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
