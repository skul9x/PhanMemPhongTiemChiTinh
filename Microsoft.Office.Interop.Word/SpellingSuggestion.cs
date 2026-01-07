using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000160 RID: 352
	[Guid("000209AB-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[ComImport]
	public interface SpellingSuggestion
	{
		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06001198 RID: 4504
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06001199 RID: 4505
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x0600119A RID: 4506
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x0600119B RID: 4507
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
