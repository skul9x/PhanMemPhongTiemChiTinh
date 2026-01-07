using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001E0 RID: 480
	[Guid("00024475-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IListRow
	{
		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x060020E9 RID: 8425
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x060020EA RID: 8426
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x060020EB RID: 8427
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060020EC RID: 8428
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x060020ED RID: 8429
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x060020EE RID: 8430
		[DispId(2324)]
		bool InvalidData { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x060020EF RID: 8431
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
