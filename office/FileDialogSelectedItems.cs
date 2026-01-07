using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000AA RID: 170
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("000C0363-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FileDialogSelectedItems : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000635 RID: 1589
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000636 RID: 1590
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000637 RID: 1591
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000638 RID: 1592
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000639 RID: 1593
		[DispId(1610809346)]
		int Count { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600063A RID: 1594
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Item([In] int Index);
	}
}
