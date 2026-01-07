using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000DC RID: 220
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("0002095B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Sentences : IEnumerable
	{
		// Token: 0x06000444 RID: 1092
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000445 RID: 1093
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000446 RID: 1094
		[DispId(3)]
		Range First { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000447 RID: 1095
		[DispId(4)]
		Range Last { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000448 RID: 1096
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000449 RID: 1097
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600044A RID: 1098
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600044B RID: 1099
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Item([In] int Index);
	}
}
