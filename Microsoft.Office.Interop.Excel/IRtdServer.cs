using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000011 RID: 17
	[Guid("EC0E6191-DB51-11D3-8F3E-00C04F3651B8")]
	[TypeLibType(4160)]
	[ComImport]
	public interface IRtdServer
	{
		// Token: 0x0600013A RID: 314
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int ServerStart([MarshalAs(UnmanagedType.Interface)] [In] IRTDUpdateEvent CallbackObject);

		// Token: 0x0600013B RID: 315
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ConnectData([In] int TopicID, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_VARIANT)] [In] ref Array Strings, [In] [Out] ref bool GetNewValues);

		// Token: 0x0600013C RID: 316
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_VARIANT)]
		Array RefreshData([In] [Out] ref int TopicCount);

		// Token: 0x0600013D RID: 317
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisconnectData([In] int TopicID);

		// Token: 0x0600013E RID: 318
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Heartbeat();

		// Token: 0x0600013F RID: 319
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ServerTerminate();
	}
}
