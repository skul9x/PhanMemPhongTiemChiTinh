using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000119 RID: 281
	[Guid("0002091C-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface MailMergeFieldNames : IEnumerable
	{
		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x060009C3 RID: 2499
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x060009C4 RID: 2500
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x060009C5 RID: 2501
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060009C6 RID: 2502
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x060009C7 RID: 2503
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060009C8 RID: 2504
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MailMergeFieldName Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);
	}
}
