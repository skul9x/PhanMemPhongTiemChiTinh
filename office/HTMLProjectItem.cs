using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000A4 RID: 164
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[Guid("000C0358-0000-0000-C000-000000000046")]
	[ComImport]
	public interface HTMLProjectItem : _IMsoDispObj
	{
		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000613 RID: 1555
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000614 RID: 1556
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000615 RID: 1557
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000616 RID: 1558
		[DispId(4)]
		bool IsOpen { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000617 RID: 1559
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LoadFromFile([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06000618 RID: 1560
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open([In] MsoHTMLProjectOpen OpenKind = (MsoHTMLProjectOpen)0);

		// Token: 0x06000619 RID: 1561
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveCopyAs([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x0600061A RID: 1562
		// (set) Token: 0x0600061B RID: 1563
		[DispId(8)]
		string Text { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x0600061C RID: 1564
		[DispId(10)]
		object Parent { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
