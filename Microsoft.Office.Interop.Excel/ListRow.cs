using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002F6 RID: 758
	[TypeLibType(4096)]
	[Guid("00024475-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface ListRow
	{
		// Token: 0x17001F85 RID: 8069
		// (get) Token: 0x06003E7A RID: 15994
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F86 RID: 8070
		// (get) Token: 0x06003E7B RID: 15995
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F87 RID: 8071
		// (get) Token: 0x06003E7C RID: 15996
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003E7D RID: 15997
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001F88 RID: 8072
		// (get) Token: 0x06003E7E RID: 15998
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F89 RID: 8073
		// (get) Token: 0x06003E7F RID: 15999
		[DispId(2324)]
		bool InvalidData { [TypeLibFunc(64)] [DispId(2324)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F8A RID: 8074
		// (get) Token: 0x06003E80 RID: 16000
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
