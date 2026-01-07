using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F4 RID: 244
	[TypeLibType(4288)]
	[Guid("00020943-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TwoInitialCapsException
	{
		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060008CD RID: 2253
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060008CE RID: 2254
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060008CF RID: 2255
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060008D0 RID: 2256
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060008D1 RID: 2257
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060008D2 RID: 2258
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
