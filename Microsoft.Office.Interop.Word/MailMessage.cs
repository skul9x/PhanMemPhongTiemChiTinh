using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000169 RID: 361
	[Guid("000209BA-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface MailMessage
	{
		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x060013BE RID: 5054
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x060013BF RID: 5055
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x060013C0 RID: 5056
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060013C1 RID: 5057
		[DispId(334)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckName();

		// Token: 0x060013C2 RID: 5058
		[DispId(335)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060013C3 RID: 5059
		[DispId(336)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisplayMoveDialog();

		// Token: 0x060013C4 RID: 5060
		[DispId(337)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisplayProperties();

		// Token: 0x060013C5 RID: 5061
		[DispId(338)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisplaySelectNamesDialog();

		// Token: 0x060013C6 RID: 5062
		[DispId(339)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Forward();

		// Token: 0x060013C7 RID: 5063
		[DispId(340)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GoToNext();

		// Token: 0x060013C8 RID: 5064
		[DispId(341)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GoToPrevious();

		// Token: 0x060013C9 RID: 5065
		[DispId(342)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reply();

		// Token: 0x060013CA RID: 5066
		[DispId(343)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplyAll();

		// Token: 0x060013CB RID: 5067
		[DispId(344)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleHeader();
	}
}
