using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000018 RID: 24
	[Guid("C94F0AD0-F363-11D2-A327-00C04F8EEC7F")]
	[TypeLibType(4160)]
	[ComImport]
	public interface FolderItems2 : FolderItems
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000099 RID: 153
		[DispId(1610743808)]
		int Count { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600009A RID: 154
		[DispId(1610743809)]
		object Application { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600009B RID: 155
		[DispId(1610743810)]
		object Parent { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600009C RID: 156
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FolderItem Item([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object index);

		// Token: 0x0600009D RID: 157
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600009E RID: 158
		[DispId(1610809344)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InvokeVerbEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vVerb, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object vArgs);
	}
}
