using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000139 RID: 313
	[DefaultMember("Item")]
	[Guid("00020983-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Tasks : IEnumerable
	{
		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06000C33 RID: 3123
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06000C34 RID: 3124
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06000C35 RID: 3125
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000C36 RID: 3126
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06000C37 RID: 3127
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000C38 RID: 3128
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Task Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06000C39 RID: 3129
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Exists([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06000C3A RID: 3130
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExitWindows();
	}
}
