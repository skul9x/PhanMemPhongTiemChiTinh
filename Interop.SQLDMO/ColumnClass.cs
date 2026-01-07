using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200008B RID: 139
	[Guid("10020500-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class ColumnClass : _Column, Column, _Column2
	{
		// Token: 0x06000460 RID: 1120
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ColumnClass();

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000461 RID: 1121
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000462 RID: 1122
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000463 RID: 1123
		// (set) Token: 0x06000464 RID: 1124
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000465 RID: 1125
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000466 RID: 1126
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000467 RID: 1127
		// (set) Token: 0x06000468 RID: 1128
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000469 RID: 1129
		// (set) Token: 0x0600046A RID: 1130
		[DispId(10)]
		public virtual extern int IdentityIncrement { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600046B RID: 1131
		// (set) Token: 0x0600046C RID: 1132
		[DispId(11)]
		public virtual extern int IdentitySeed { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600046D RID: 1133
		[DispId(12)]
		public virtual extern DRIDefault DRIDefault { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600046E RID: 1134
		[DispId(13)]
		public virtual extern bool InPrimaryKey { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600046F RID: 1135
		// (set) Token: 0x06000470 RID: 1136
		[DispId(14)]
		public virtual extern string Datatype { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000471 RID: 1137
		[DispId(15)]
		public virtual extern string PhysicalDatatype { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000472 RID: 1138
		// (set) Token: 0x06000473 RID: 1139
		[DispId(16)]
		public virtual extern int Length { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000474 RID: 1140
		// (set) Token: 0x06000475 RID: 1141
		[DispId(17)]
		public virtual extern string Default { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000476 RID: 1142
		// (set) Token: 0x06000477 RID: 1143
		[DispId(18)]
		public virtual extern string Rule { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000478 RID: 1144
		// (set) Token: 0x06000479 RID: 1145
		[DispId(19)]
		public virtual extern bool AllowNulls { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600047A RID: 1146
		[DispId(20)]
		public virtual extern int ID { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600047B RID: 1147
		// (set) Token: 0x0600047C RID: 1148
		[DispId(21)]
		public virtual extern bool Identity { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600047D RID: 1149
		// (set) Token: 0x0600047E RID: 1150
		[DispId(22)]
		public virtual extern int NumericPrecision { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600047F RID: 1151
		// (set) Token: 0x06000480 RID: 1152
		[DispId(23)]
		public virtual extern int NumericScale { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000481 RID: 1153
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06000482 RID: 1154
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListKeys();

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000483 RID: 1155
		// (set) Token: 0x06000484 RID: 1156
		[DispId(24)]
		public virtual extern bool IsRowGuidCol { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000485 RID: 1157
		// (set) Token: 0x06000486 RID: 1158
		[DispId(25)]
		public virtual extern bool IsComputed { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000487 RID: 1159
		// (set) Token: 0x06000488 RID: 1160
		[DispId(26)]
		public virtual extern string ComputedText { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000489 RID: 1161
		// (set) Token: 0x0600048A RID: 1162
		[DispId(27)]
		public virtual extern bool NotForRepl { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600048B RID: 1163
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateStatisticsWith([In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600048C RID: 1164
		// (set) Token: 0x0600048D RID: 1165
		[DispId(28)]
		public virtual extern bool FullTextIndex { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600048E RID: 1166
		[DispId(29)]
		public virtual extern bool AnsiPaddingStatus { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600048F RID: 1167
		[DispId(30)]
		public virtual extern string DefaultOwner { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000490 RID: 1168
		[DispId(31)]
		public virtual extern string RuleOwner { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000491 RID: 1169
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BindDefault([MarshalAs(UnmanagedType.BStr)] [In] string DefaultOwner, [MarshalAs(UnmanagedType.BStr)] [In] string DefaultName, [In] bool Bind);

		// Token: 0x06000492 RID: 1170
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BindRule([MarshalAs(UnmanagedType.BStr)] [In] string RuleOwner, [MarshalAs(UnmanagedType.BStr)] [In] string RuleName, [In] bool Bind);

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000493 RID: 1171
		public virtual extern Application _Column2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000494 RID: 1172
		public virtual extern _IVSQLDMOStdObject _Column2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000495 RID: 1173
		// (set) Token: 0x06000496 RID: 1174
		public virtual extern int _Column2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000497 RID: 1175
		public virtual extern SQLDMO_OBJECT_TYPE _Column2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000498 RID: 1176
		public virtual extern Properties _Column2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000499 RID: 1177
		// (set) Token: 0x0600049A RID: 1178
		public virtual extern string _Column2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600049B RID: 1179
		// (set) Token: 0x0600049C RID: 1180
		public virtual extern int _Column2_IdentityIncrement { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600049D RID: 1181
		// (set) Token: 0x0600049E RID: 1182
		public virtual extern int _Column2_IdentitySeed { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600049F RID: 1183
		public virtual extern DRIDefault _Column2_DRIDefault { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060004A0 RID: 1184
		public virtual extern bool _Column2_InPrimaryKey { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060004A1 RID: 1185
		// (set) Token: 0x060004A2 RID: 1186
		public virtual extern string _Column2_Datatype { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060004A3 RID: 1187
		public virtual extern string _Column2_PhysicalDatatype { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060004A4 RID: 1188
		// (set) Token: 0x060004A5 RID: 1189
		public virtual extern int _Column2_Length { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060004A6 RID: 1190
		// (set) Token: 0x060004A7 RID: 1191
		public virtual extern string _Column2_Default { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060004A8 RID: 1192
		// (set) Token: 0x060004A9 RID: 1193
		public virtual extern string _Column2_Rule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060004AA RID: 1194
		// (set) Token: 0x060004AB RID: 1195
		public virtual extern bool _Column2_AllowNulls { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060004AC RID: 1196
		public virtual extern int _Column2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060004AD RID: 1197
		// (set) Token: 0x060004AE RID: 1198
		public virtual extern bool _Column2_Identity { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060004AF RID: 1199
		// (set) Token: 0x060004B0 RID: 1200
		public virtual extern int _Column2_NumericPrecision { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060004B1 RID: 1201
		// (set) Token: 0x060004B2 RID: 1202
		public virtual extern int _Column2_NumericScale { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060004B3 RID: 1203
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Column2_Remove();

		// Token: 0x060004B4 RID: 1204
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Column2_ListKeys();

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060004B5 RID: 1205
		// (set) Token: 0x060004B6 RID: 1206
		public virtual extern bool _Column2_IsRowGuidCol { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060004B7 RID: 1207
		// (set) Token: 0x060004B8 RID: 1208
		public virtual extern bool _Column2_IsComputed { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060004B9 RID: 1209
		// (set) Token: 0x060004BA RID: 1210
		public virtual extern string _Column2_ComputedText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060004BB RID: 1211
		// (set) Token: 0x060004BC RID: 1212
		public virtual extern bool _Column2_NotForRepl { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060004BD RID: 1213
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Column2_UpdateStatisticsWith([In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060004BE RID: 1214
		// (set) Token: 0x060004BF RID: 1215
		public virtual extern bool _Column2_FullTextIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060004C0 RID: 1216
		public virtual extern bool _Column2_AnsiPaddingStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060004C1 RID: 1217
		public virtual extern string _Column2_DefaultOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060004C2 RID: 1218
		public virtual extern string _Column2_RuleOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060004C3 RID: 1219
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Column2_BindDefault([MarshalAs(UnmanagedType.BStr)] [In] string DefaultOwner, [MarshalAs(UnmanagedType.BStr)] [In] string DefaultName, [In] bool Bind);

		// Token: 0x060004C4 RID: 1220
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Column2_BindRule([MarshalAs(UnmanagedType.BStr)] [In] string RuleOwner, [MarshalAs(UnmanagedType.BStr)] [In] string RuleName, [In] bool Bind);

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060004C5 RID: 1221
		// (set) Token: 0x060004C6 RID: 1222
		public virtual extern string Collation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060004C7 RID: 1223
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetFullTextIndexWithOptions([In] bool Index, [In] int LanguageID = -1, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnType = "0");

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060004C8 RID: 1224
		public virtual extern string FullTextImageColumnType { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060004C9 RID: 1225
		public virtual extern int FullTextColumnLanguageID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060004CA RID: 1226
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AlterDataType([MarshalAs(UnmanagedType.BStr)] [In] string Datatype, [In] int Length = -1, [In] int Precision = -1, [In] int Scale = -1);
	}
}
