using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000199 RID: 409
	[Guid("00024437-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ILeaderLines
	{
		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06001C32 RID: 7218
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06001C33 RID: 7219
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06001C34 RID: 7220
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06001C35 RID: 7221
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001C36 RID: 7222
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001C37 RID: 7223
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06001C38 RID: 7224
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
