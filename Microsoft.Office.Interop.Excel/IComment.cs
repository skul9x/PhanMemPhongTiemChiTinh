using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000170 RID: 368
	[TypeLibType(4112)]
	[Guid("00024427-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IComment
	{
		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06001852 RID: 6226
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06001853 RID: 6227
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06001854 RID: 6228
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06001855 RID: 6229
		[DispId(574)]
		string Author { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06001856 RID: 6230
		[DispId(1582)]
		Shape Shape { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06001857 RID: 6231
		// (set) Token: 0x06001858 RID: 6232
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001859 RID: 6233
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Text([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x0600185A RID: 6234
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600185B RID: 6235
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment Next();

		// Token: 0x0600185C RID: 6236
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment Previous();
	}
}
