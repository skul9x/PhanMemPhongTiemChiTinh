using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000A5 RID: 165
	[DefaultMember("Item")]
	[Guid("000C0357-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface HTMLProjectItems : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700035D RID: 861
		// (get) Token: 0x0600061D RID: 1565
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x0600061E RID: 1566
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600061F RID: 1567
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HTMLProjectItem Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000620 RID: 1568
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000621 RID: 1569
		[DispId(-4)]
		[TypeLibFunc(1025)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000622 RID: 1570
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
