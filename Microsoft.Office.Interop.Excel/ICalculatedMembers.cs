using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001BF RID: 447
	[TypeLibType(4112)]
	[Guid("00024454-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ICalculatedMembers : IEnumerable
	{
		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06001F71 RID: 8049
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06001F72 RID: 8050
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06001F73 RID: 8051
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06001F74 RID: 8052
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06001F75 RID: 8053
		[DispId(170)]
		CalculatedMember Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F64 RID: 3940
		[DispId(0)]
		[IndexerName("_Default")]
		CalculatedMember this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001F77 RID: 8055
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001F78 RID: 8056
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CalculatedMember Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string Formula, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SolveOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);
	}
}
