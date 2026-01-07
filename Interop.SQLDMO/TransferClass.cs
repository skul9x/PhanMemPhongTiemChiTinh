using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000DB RID: 219
	[TypeLibType(2)]
	[ComSourceInterfaces("SQLDMO.TransferSink\0\0")]
	[ClassInterface(0)]
	[Guid("10021E00-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class TransferClass : _Transfer, Transfer, TransferSink_Event, _Transfer2
	{
		// Token: 0x06000C41 RID: 3137
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern TransferClass();

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06000C42 RID: 3138
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06000C43 RID: 3139
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06000C44 RID: 3140
		// (set) Token: 0x06000C45 RID: 3141
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06000C46 RID: 3142
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06000C47 RID: 3143
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06000C48 RID: 3144
		// (set) Token: 0x06000C49 RID: 3145
		[DispId(10)]
		public virtual extern string DestServer { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06000C4A RID: 3146
		// (set) Token: 0x06000C4B RID: 3147
		[DispId(11)]
		public virtual extern string DestLogin { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06000C4C RID: 3148
		// (set) Token: 0x06000C4D RID: 3149
		[DispId(12)]
		public virtual extern string DestPassword { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06000C4E RID: 3150
		// (set) Token: 0x06000C4F RID: 3151
		[DispId(13)]
		public virtual extern string DestDatabase { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06000C50 RID: 3152
		// (set) Token: 0x06000C51 RID: 3153
		[DispId(14)]
		public virtual extern SQLDMO_COPYDATA_TYPE CopyData { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06000C52 RID: 3154
		// (set) Token: 0x06000C53 RID: 3155
		[DispId(15)]
		public virtual extern bool CopySchema { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06000C54 RID: 3156
		// (set) Token: 0x06000C55 RID: 3157
		[DispId(16)]
		public virtual extern bool CopyAllObjects { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06000C56 RID: 3158
		// (set) Token: 0x06000C57 RID: 3159
		[DispId(17)]
		public virtual extern bool CopyAllTables { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06000C58 RID: 3160
		// (set) Token: 0x06000C59 RID: 3161
		[DispId(18)]
		public virtual extern bool CopyAllViews { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06000C5A RID: 3162
		// (set) Token: 0x06000C5B RID: 3163
		[DispId(19)]
		public virtual extern bool CopyAllStoredProcedures { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06000C5C RID: 3164
		// (set) Token: 0x06000C5D RID: 3165
		[DispId(20)]
		public virtual extern bool CopyAllUserDefinedDatatypes { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06000C5E RID: 3166
		// (set) Token: 0x06000C5F RID: 3167
		[DispId(21)]
		public virtual extern bool CopyAllRules { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06000C60 RID: 3168
		// (set) Token: 0x06000C61 RID: 3169
		[DispId(22)]
		public virtual extern bool CopyAllDefaults { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06000C62 RID: 3170
		// (set) Token: 0x06000C63 RID: 3171
		[DispId(23)]
		public virtual extern bool CopyAllTriggers { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06000C64 RID: 3172
		// (set) Token: 0x06000C65 RID: 3173
		[DispId(24)]
		public virtual extern bool IncludeDependencies { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06000C66 RID: 3174
		// (set) Token: 0x06000C67 RID: 3175
		[DispId(25)]
		public virtual extern bool IncludeUsers { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06000C68 RID: 3176
		// (set) Token: 0x06000C69 RID: 3177
		[DispId(26)]
		public virtual extern bool IncludeGroups { [TypeLibFunc(64)] [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06000C6A RID: 3178
		// (set) Token: 0x06000C6B RID: 3179
		[DispId(27)]
		public virtual extern bool IncludeLogins { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06000C6C RID: 3180
		// (set) Token: 0x06000C6D RID: 3181
		[DispId(28)]
		public virtual extern bool DropDestObjectsFirst { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06000C6E RID: 3182
		// (set) Token: 0x06000C6F RID: 3183
		[DispId(29)]
		public virtual extern SQLDMO_SCRIPT_TYPE ScriptType { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06000C70 RID: 3184
		// (set) Token: 0x06000C71 RID: 3185
		[DispId(30)]
		public virtual extern bool DestUseTrustedConnection { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C72 RID: 3186
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddObjectByName([MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [In] SQLDMO_OBJECT_TYPE ObjectType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x06000C73 RID: 3187
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddObject([MarshalAs(UnmanagedType.Interface)] [In] DBObject DBObject);

		// Token: 0x06000C74 RID: 3188
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListObjectNames([In] SQLDMO_OBJECT_TYPE ObjectType);

		// Token: 0x06000C75 RID: 3189
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Abort();

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06000C76 RID: 3190
		// (set) Token: 0x06000C77 RID: 3191
		[DispId(31)]
		public virtual extern SQLDMO_SCRIPT2_TYPE Script2Type { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C78 RID: 3192
		[DispId(104)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string RetrieveErrors();

		// Token: 0x06000C79 RID: 3193
		[TypeLibFunc(64)]
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string RetrieveWriteFileErrors();

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06000C7A RID: 3194
		public virtual extern Application _Transfer2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06000C7B RID: 3195
		public virtual extern _IVSQLDMOStdObject _Transfer2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06000C7C RID: 3196
		// (set) Token: 0x06000C7D RID: 3197
		public virtual extern int _Transfer2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06000C7E RID: 3198
		public virtual extern SQLDMO_OBJECT_TYPE _Transfer2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06000C7F RID: 3199
		public virtual extern Properties _Transfer2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06000C80 RID: 3200
		// (set) Token: 0x06000C81 RID: 3201
		public virtual extern string _Transfer2_DestServer { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06000C82 RID: 3202
		// (set) Token: 0x06000C83 RID: 3203
		public virtual extern string _Transfer2_DestLogin { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06000C84 RID: 3204
		// (set) Token: 0x06000C85 RID: 3205
		public virtual extern string _Transfer2_DestPassword { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06000C86 RID: 3206
		// (set) Token: 0x06000C87 RID: 3207
		public virtual extern string _Transfer2_DestDatabase { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06000C88 RID: 3208
		// (set) Token: 0x06000C89 RID: 3209
		public virtual extern SQLDMO_COPYDATA_TYPE _Transfer2_CopyData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06000C8A RID: 3210
		// (set) Token: 0x06000C8B RID: 3211
		public virtual extern bool _Transfer2_CopySchema { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06000C8C RID: 3212
		// (set) Token: 0x06000C8D RID: 3213
		public virtual extern bool _Transfer2_CopyAllObjects { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06000C8E RID: 3214
		// (set) Token: 0x06000C8F RID: 3215
		public virtual extern bool _Transfer2_CopyAllTables { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06000C90 RID: 3216
		// (set) Token: 0x06000C91 RID: 3217
		public virtual extern bool _Transfer2_CopyAllViews { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06000C92 RID: 3218
		// (set) Token: 0x06000C93 RID: 3219
		public virtual extern bool _Transfer2_CopyAllStoredProcedures { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06000C94 RID: 3220
		// (set) Token: 0x06000C95 RID: 3221
		public virtual extern bool _Transfer2_CopyAllUserDefinedDatatypes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06000C96 RID: 3222
		// (set) Token: 0x06000C97 RID: 3223
		public virtual extern bool _Transfer2_CopyAllRules { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06000C98 RID: 3224
		// (set) Token: 0x06000C99 RID: 3225
		public virtual extern bool _Transfer2_CopyAllDefaults { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06000C9A RID: 3226
		// (set) Token: 0x06000C9B RID: 3227
		public virtual extern bool _Transfer2_CopyAllTriggers { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06000C9C RID: 3228
		// (set) Token: 0x06000C9D RID: 3229
		public virtual extern bool _Transfer2_IncludeDependencies { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06000C9E RID: 3230
		// (set) Token: 0x06000C9F RID: 3231
		public virtual extern bool _Transfer2_IncludeUsers { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06000CA0 RID: 3232
		// (set) Token: 0x06000CA1 RID: 3233
		public virtual extern bool _Transfer2_IncludeGroups { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06000CA2 RID: 3234
		// (set) Token: 0x06000CA3 RID: 3235
		public virtual extern bool _Transfer2_IncludeLogins { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06000CA4 RID: 3236
		// (set) Token: 0x06000CA5 RID: 3237
		public virtual extern bool _Transfer2_DropDestObjectsFirst { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06000CA6 RID: 3238
		// (set) Token: 0x06000CA7 RID: 3239
		public virtual extern SQLDMO_SCRIPT_TYPE _Transfer2_ScriptType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06000CA8 RID: 3240
		// (set) Token: 0x06000CA9 RID: 3241
		public virtual extern bool _Transfer2_DestUseTrustedConnection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000CAA RID: 3242
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Transfer2_AddObjectByName([MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [In] SQLDMO_OBJECT_TYPE ObjectType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x06000CAB RID: 3243
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Transfer2_AddObject([MarshalAs(UnmanagedType.Interface)] [In] DBObject DBObject);

		// Token: 0x06000CAC RID: 3244
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList _Transfer2_ListObjectNames([In] SQLDMO_OBJECT_TYPE ObjectType);

		// Token: 0x06000CAD RID: 3245
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Transfer2_Abort();

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06000CAE RID: 3246
		// (set) Token: 0x06000CAF RID: 3247
		public virtual extern SQLDMO_SCRIPT2_TYPE _Transfer2_Script2Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000CB0 RID: 3248
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Transfer2_RetrieveErrors();

		// Token: 0x06000CB1 RID: 3249
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Transfer2_RetrieveWriteFileErrors();

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06000CB2 RID: 3250
		// (set) Token: 0x06000CB3 RID: 3251
		public virtual extern bool SourceTranslateChar { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06000CB4 RID: 3252
		// (set) Token: 0x06000CB5 RID: 3253
		public virtual extern bool DestTranslateChar { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06000CB6 RID: 3254
		// (set) Token: 0x06000CB7 RID: 3255
		public virtual extern bool IncludeDB { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06000CB8 RID: 3256
		// (set) Token: 0x06000CB9 RID: 3257
		public virtual extern bool CopyAllFunctions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000CBA RID: 3258
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveAllObjects();

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06000CBB RID: 3259
		// (set) Token: 0x06000CBC RID: 3260
		public virtual extern bool UseCollation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06000CBD RID: 3261
		// (set) Token: 0x06000CBE RID: 3262
		public virtual extern bool UseDestTransaction { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000CBF RID: 3263
		// (remove) Token: 0x06000CC0 RID: 3264
		public virtual extern event TransferSink_StatusMessageEventHandler StatusMessage;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000CC1 RID: 3265
		// (remove) Token: 0x06000CC2 RID: 3266
		public virtual extern event TransferSink_PercentCompleteAtStepEventHandler PercentCompleteAtStep;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000CC3 RID: 3267
		// (remove) Token: 0x06000CC4 RID: 3268
		public virtual extern event TransferSink_ScriptTransferPercentCompleteEventHandler ScriptTransferPercentComplete;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000CC5 RID: 3269
		// (remove) Token: 0x06000CC6 RID: 3270
		public virtual extern event TransferSink_TransferPercentCompleteEventHandler TransferPercentComplete;
	}
}
