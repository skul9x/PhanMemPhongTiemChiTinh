using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001DD RID: 477
	[Guid("00024472-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IListColumns : IEnumerable
	{
		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x060020C8 RID: 8392
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x060020C9 RID: 8393
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x060020CA RID: 8394
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060020CB RID: 8395
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListColumn Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position);

		// Token: 0x1700104A RID: 4170
		[DispId(0)]
		[IndexerName("_Default")]
		ListColumn this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060020CD RID: 8397
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x060020CE RID: 8398
		[DispId(170)]
		ListColumn Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x060020CF RID: 8399
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
