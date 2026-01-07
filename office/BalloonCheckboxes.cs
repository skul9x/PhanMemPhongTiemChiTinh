using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200006E RID: 110
	[Guid("000C0326-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface BalloonCheckboxes : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000420 RID: 1056
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000421 RID: 1057
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000422 RID: 1058
		[DispId(1610809344)]
		string Name { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000423 RID: 1059
		[DispId(1610809345)]
		object Parent { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700024E RID: 590
		[DispId(0)]
		object this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.IDispatch)]
			get;
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000425 RID: 1061
		// (set) Token: 0x06000426 RID: 1062
		[DispId(1610809347)]
		int Count { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000427 RID: 1063
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
