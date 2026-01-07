using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000109 RID: 265
	[Guid("0002092C-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("NameLocal")]
	[ComImport]
	public interface Style
	{
		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x060008A0 RID: 2208
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060008A1 RID: 2209
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060008A2 RID: 2210
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060008A3 RID: 2211
		// (set) Token: 0x060008A4 RID: 2212
		[DispId(0)]
		[IndexerName("NameLocal")]
		string NameLocal { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060008A5 RID: 2213
		// (set) Token: 0x060008A6 RID: 2214
		[DispId(1)]
		object BaseStyle { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060008A7 RID: 2215
		[DispId(2)]
		string Description { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x060008A8 RID: 2216
		[DispId(3)]
		WdStyleType Type { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x060008A9 RID: 2217
		[DispId(4)]
		bool BuiltIn { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x060008AA RID: 2218
		// (set) Token: 0x060008AB RID: 2219
		[DispId(5)]
		object NextParagraphStyle { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x060008AC RID: 2220
		[DispId(6)]
		bool InUse { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x060008AD RID: 2221
		[DispId(7)]
		Shading Shading { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x060008AE RID: 2222
		// (set) Token: 0x060008AF RID: 2223
		[DispId(8)]
		Borders Borders { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x060008B0 RID: 2224
		// (set) Token: 0x060008B1 RID: 2225
		[DispId(9)]
		ParagraphFormat ParagraphFormat { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060008B2 RID: 2226
		// (set) Token: 0x060008B3 RID: 2227
		[DispId(10)]
		Font Font { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060008B4 RID: 2228
		[DispId(11)]
		Frame Frame { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060008B5 RID: 2229
		// (set) Token: 0x060008B6 RID: 2230
		[DispId(12)]
		WdLanguageID LanguageID { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060008B7 RID: 2231
		// (set) Token: 0x060008B8 RID: 2232
		[DispId(13)]
		bool AutomaticallyUpdate { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060008B9 RID: 2233
		[DispId(14)]
		ListTemplate ListTemplate { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060008BA RID: 2234
		[DispId(15)]
		int ListLevelNumber { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060008BB RID: 2235
		// (set) Token: 0x060008BC RID: 2236
		[DispId(16)]
		WdLanguageID LanguageIDFarEast { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060008BD RID: 2237
		// (set) Token: 0x060008BE RID: 2238
		[DispId(17)]
		bool Hidden { [TypeLibFunc(64)] [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060008BF RID: 2239
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060008C0 RID: 2240
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LinkToListTemplate([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ListLevelNumber);

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060008C1 RID: 2241
		// (set) Token: 0x060008C2 RID: 2242
		[DispId(18)]
		int NoProofing { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
