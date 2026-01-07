using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000194 RID: 404
	[TypeLibType(4112)]
	[Guid("000208C0-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ICorners
	{
		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06001C0D RID: 7181
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06001C0E RID: 7182
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x06001C0F RID: 7183
		[DispId(150)]
		object Parent { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06001C10 RID: 7184
		[DispId(110)]
		string Name { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001C11 RID: 7185
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();
	}
}
