using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000BF RID: 191
	[TypeLibType(4160)]
	[Guid("000C036C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FileTypes : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700039E RID: 926
		// (get) Token: 0x0600068C RID: 1676
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x0600068D RID: 1677
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003A0 RID: 928
		[DispId(0)]
		MsoFileType this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x0600068F RID: 1679
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000690 RID: 1680
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([In] MsoFileType FileType);

		// Token: 0x06000691 RID: 1681
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([In] int Index);

		// Token: 0x06000692 RID: 1682
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
