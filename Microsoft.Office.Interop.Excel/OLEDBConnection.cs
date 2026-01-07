using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200030D RID: 781
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002448D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface OLEDBConnection
	{
		// Token: 0x1700202C RID: 8236
		// (get) Token: 0x06003F4D RID: 16205
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700202D RID: 8237
		// (get) Token: 0x06003F4E RID: 16206
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700202E RID: 8238
		// (get) Token: 0x06003F4F RID: 16207
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700202F RID: 8239
		// (get) Token: 0x06003F50 RID: 16208
		[DispId(2074)]
		object ADOConnection { [DispId(2074)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002030 RID: 8240
		// (get) Token: 0x06003F51 RID: 16209
		// (set) Token: 0x06003F52 RID: 16210
		[DispId(1427)]
		bool BackgroundQuery { [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003F53 RID: 16211
		[DispId(1589)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CancelRefresh();

		// Token: 0x17002031 RID: 8241
		// (get) Token: 0x06003F54 RID: 16212
		// (set) Token: 0x06003F55 RID: 16213
		[DispId(1829)]
		object CommandText { [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17002032 RID: 8242
		// (get) Token: 0x06003F56 RID: 16214
		// (set) Token: 0x06003F57 RID: 16215
		[DispId(1830)]
		XlCmdType CommandType { [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002033 RID: 8243
		// (get) Token: 0x06003F58 RID: 16216
		// (set) Token: 0x06003F59 RID: 16217
		[DispId(1432)]
		object Connection { [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17002034 RID: 8244
		// (get) Token: 0x06003F5A RID: 16218
		// (set) Token: 0x06003F5B RID: 16219
		[DispId(1477)]
		bool EnableRefresh { [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002035 RID: 8245
		// (get) Token: 0x06003F5C RID: 16220
		// (set) Token: 0x06003F5D RID: 16221
		[DispId(1835)]
		object LocalConnection { [DispId(1835)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1835)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17002036 RID: 8246
		// (get) Token: 0x06003F5E RID: 16222
		// (set) Token: 0x06003F5F RID: 16223
		[DispId(1832)]
		bool MaintainConnection { [DispId(1832)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1832)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003F60 RID: 16224
		[DispId(2076)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MakeConnection();

		// Token: 0x06003F61 RID: 16225
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x17002037 RID: 8247
		// (get) Token: 0x06003F62 RID: 16226
		[DispId(696)]
		DateTime RefreshDate { [DispId(696)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002038 RID: 8248
		// (get) Token: 0x06003F63 RID: 16227
		[DispId(1587)]
		bool Refreshing { [DispId(1587)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002039 RID: 8249
		// (get) Token: 0x06003F64 RID: 16228
		// (set) Token: 0x06003F65 RID: 16229
		[DispId(1479)]
		bool RefreshOnFileOpen { [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700203A RID: 8250
		// (get) Token: 0x06003F66 RID: 16230
		// (set) Token: 0x06003F67 RID: 16231
		[DispId(1833)]
		int RefreshPeriod { [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700203B RID: 8251
		// (get) Token: 0x06003F68 RID: 16232
		// (set) Token: 0x06003F69 RID: 16233
		[DispId(2081)]
		XlRobustConnect RobustConnect { [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003F6A RID: 16234
		[DispId(2082)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SaveAsODC([MarshalAs(UnmanagedType.BStr)] [In] string ODCFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Keywords);

		// Token: 0x1700203C RID: 8252
		// (get) Token: 0x06003F6B RID: 16235
		// (set) Token: 0x06003F6C RID: 16236
		[DispId(1481)]
		bool SavePassword { [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700203D RID: 8253
		// (get) Token: 0x06003F6D RID: 16237
		// (set) Token: 0x06003F6E RID: 16238
		[DispId(2079)]
		string SourceConnectionFile { [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700203E RID: 8254
		// (get) Token: 0x06003F6F RID: 16239
		// (set) Token: 0x06003F70 RID: 16240
		[DispId(2080)]
		string SourceDataFile { [DispId(2080)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2080)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700203F RID: 8255
		// (get) Token: 0x06003F71 RID: 16241
		[DispId(2077)]
		bool OLAP { [DispId(2077)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002040 RID: 8256
		// (get) Token: 0x06003F72 RID: 16242
		// (set) Token: 0x06003F73 RID: 16243
		[DispId(1837)]
		bool UseLocalConnection { [DispId(1837)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1837)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002041 RID: 8257
		// (get) Token: 0x06003F74 RID: 16244
		// (set) Token: 0x06003F75 RID: 16245
		[DispId(2703)]
		int MaxDrillthroughRecords { [DispId(2703)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2703)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002042 RID: 8258
		// (get) Token: 0x06003F76 RID: 16246
		[DispId(2075)]
		bool IsConnected { [DispId(2075)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002043 RID: 8259
		// (get) Token: 0x06003F77 RID: 16247
		// (set) Token: 0x06003F78 RID: 16248
		[DispId(2704)]
		XlCredentialsMethod ServerCredentialsMethod { [DispId(2704)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2704)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002044 RID: 8260
		// (get) Token: 0x06003F79 RID: 16249
		// (set) Token: 0x06003F7A RID: 16250
		[DispId(2705)]
		string ServerSSOApplicationID { [DispId(2705)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2705)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002045 RID: 8261
		// (get) Token: 0x06003F7B RID: 16251
		// (set) Token: 0x06003F7C RID: 16252
		[DispId(2706)]
		bool AlwaysUseConnectionFile { [DispId(2706)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2706)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002046 RID: 8262
		// (get) Token: 0x06003F7D RID: 16253
		// (set) Token: 0x06003F7E RID: 16254
		[DispId(2707)]
		bool ServerFillColor { [DispId(2707)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2707)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002047 RID: 8263
		// (get) Token: 0x06003F7F RID: 16255
		// (set) Token: 0x06003F80 RID: 16256
		[DispId(2708)]
		bool ServerFontStyle { [DispId(2708)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2708)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002048 RID: 8264
		// (get) Token: 0x06003F81 RID: 16257
		// (set) Token: 0x06003F82 RID: 16258
		[DispId(2709)]
		bool ServerNumberFormat { [DispId(2709)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2709)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002049 RID: 8265
		// (get) Token: 0x06003F83 RID: 16259
		// (set) Token: 0x06003F84 RID: 16260
		[DispId(2710)]
		bool ServerTextColor { [DispId(2710)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2710)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700204A RID: 8266
		// (get) Token: 0x06003F85 RID: 16261
		// (set) Token: 0x06003F86 RID: 16262
		[DispId(2711)]
		bool RetrieveInOfficeUILang { [DispId(2711)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2711)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
