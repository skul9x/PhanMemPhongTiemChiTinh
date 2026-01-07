using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000147 RID: 327
	[Guid("00020894-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPanes
	{
		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x0600110C RID: 4364
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x0600110D RID: 4365
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x0600110E RID: 4366
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x0600110F RID: 4367
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06001110 RID: 4368
		[DispId(170)]
		Pane Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007DF RID: 2015
		[DispId(0)]
		[IndexerName("_Default")]
		Pane this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
