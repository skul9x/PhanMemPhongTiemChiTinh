using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200010F RID: 271
	[Guid("00020926-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Valid")]
	[ComImport]
	public interface CheckBox
	{
		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000925 RID: 2341
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000926 RID: 2342
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000927 RID: 2343
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000928 RID: 2344
		[DispId(0)]
		[IndexerName("Valid")]
		bool Valid { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000929 RID: 2345
		// (set) Token: 0x0600092A RID: 2346
		[DispId(1)]
		bool AutoSize { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x0600092B RID: 2347
		// (set) Token: 0x0600092C RID: 2348
		[DispId(2)]
		float Size { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x0600092D RID: 2349
		// (set) Token: 0x0600092E RID: 2350
		[DispId(3)]
		bool Default { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x0600092F RID: 2351
		// (set) Token: 0x06000930 RID: 2352
		[DispId(4)]
		bool Value { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
