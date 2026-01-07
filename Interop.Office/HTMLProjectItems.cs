using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x020000A5 RID: 165
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("000C0357-0000-0000-C000-000000000046")]
	[ComImport]
	public interface HTMLProjectItems : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060005E5 RID: 1509
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060005E6 RID: 1510
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005E7 RID: 1511
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HTMLProjectItem Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060005E8 RID: 1512
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005E9 RID: 1513
		[DispId(-4)]
		[TypeLibFunc(1025)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060005EA RID: 1514
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
