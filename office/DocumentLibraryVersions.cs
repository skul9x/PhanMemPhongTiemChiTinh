using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000FA RID: 250
	[TypeLibType(4288)]
	[Guid("000C0388-0000-0000-C000-000000000046")]
	[ComImport]
	public interface DocumentLibraryVersions : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000871 RID: 2161
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000872 RID: 2162
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000489 RID: 1161
		[DispId(0)]
		DocumentLibraryVersion this[[In] int lIndex]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000874 RID: 2164
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000875 RID: 2165
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000876 RID: 2166
		[DispId(3)]
		bool IsVersioningEnabled { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000877 RID: 2167
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
