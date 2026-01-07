using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000238 RID: 568
	[Guid("5D311669-EA51-11D3-87CC-00105AA31A34")]
	[DefaultMember("Name")]
	[TypeLibType(4288)]
	[ComImport]
	public interface MappedDataField
	{
		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06001CE3 RID: 7395
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06001CE4 RID: 7396
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06001CE5 RID: 7397
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06001CE6 RID: 7398
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06001CE7 RID: 7399
		[DispId(2)]
		string DataFieldName { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06001CE8 RID: 7400
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06001CE9 RID: 7401
		[DispId(4)]
		string Value { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06001CEA RID: 7402
		// (set) Token: 0x06001CEB RID: 7403
		[DispId(5)]
		int DataFieldIndex { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
