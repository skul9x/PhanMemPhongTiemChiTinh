using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000D3 RID: 211
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[Guid("00020961-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Windows : IEnumerable
	{
		// Token: 0x060002E6 RID: 742
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060002E7 RID: 743
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060002E8 RID: 744
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060002E9 RID: 745
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060002EA RID: 746
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060002EB RID: 747
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x060002EC RID: 748
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Window);

		// Token: 0x060002ED RID: 749
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Arrange([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ArrangeStyle);
	}
}
