using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000169 RID: 361
	[Guid("000209BA-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface MailMessage
	{
		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06001083 RID: 4227
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06001084 RID: 4228
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06001085 RID: 4229
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001086 RID: 4230
		[DispId(334)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckName();

		// Token: 0x06001087 RID: 4231
		[DispId(335)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001088 RID: 4232
		[DispId(336)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisplayMoveDialog();

		// Token: 0x06001089 RID: 4233
		[DispId(337)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisplayProperties();

		// Token: 0x0600108A RID: 4234
		[DispId(338)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisplaySelectNamesDialog();

		// Token: 0x0600108B RID: 4235
		[DispId(339)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Forward();

		// Token: 0x0600108C RID: 4236
		[DispId(340)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GoToNext();

		// Token: 0x0600108D RID: 4237
		[DispId(341)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GoToPrevious();

		// Token: 0x0600108E RID: 4238
		[DispId(342)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reply();

		// Token: 0x0600108F RID: 4239
		[DispId(343)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplyAll();

		// Token: 0x06001090 RID: 4240
		[DispId(344)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleHeader();
	}
}
