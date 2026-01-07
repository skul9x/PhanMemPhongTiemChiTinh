using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000337 RID: 823
	[Guid("E598E358-2852-42D4-8775-160BD91B7244")]
	[TypeLibType(4288)]
	[ComImport]
	public interface UndoRecord
	{
		// Token: 0x170013A7 RID: 5031
		// (get) Token: 0x06002570 RID: 9584
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013A8 RID: 5032
		// (get) Token: 0x06002571 RID: 9585
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013A9 RID: 5033
		// (get) Token: 0x06002572 RID: 9586
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002573 RID: 9587
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void StartCustomRecord([MarshalAs(UnmanagedType.BStr)] [In] string Name = "");

		// Token: 0x06002574 RID: 9588
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndCustomRecord();

		// Token: 0x170013AA RID: 5034
		// (get) Token: 0x06002575 RID: 9589
		[DispId(3)]
		bool IsRecordingCustomRecord { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013AB RID: 5035
		// (get) Token: 0x06002576 RID: 9590
		[DispId(4)]
		string CustomRecordName { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170013AC RID: 5036
		// (get) Token: 0x06002577 RID: 9591
		[DispId(5)]
		int CustomRecordLevel { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
