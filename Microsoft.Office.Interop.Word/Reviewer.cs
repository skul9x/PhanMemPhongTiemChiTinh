using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000240 RID: 576
	[DefaultMember("Visible")]
	[Guid("47CEF4AE-DC32-4220-8AA5-19CCC0E6633A")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Reviewer
	{
		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06001D52 RID: 7506
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06001D53 RID: 7507
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x06001D54 RID: 7508
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x06001D55 RID: 7509
		// (set) Token: 0x06001D56 RID: 7510
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
