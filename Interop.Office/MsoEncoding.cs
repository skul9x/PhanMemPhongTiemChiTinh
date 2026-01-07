using System;

namespace Office
{
	// Token: 0x0200009F RID: 159
	public enum MsoEncoding
	{
		// Token: 0x04000467 RID: 1127
		msoEncodingThai = 874,
		// Token: 0x04000468 RID: 1128
		msoEncodingJapaneseShiftJIS = 932,
		// Token: 0x04000469 RID: 1129
		msoEncodingSimplifiedChineseGBK = 936,
		// Token: 0x0400046A RID: 1130
		msoEncodingKorean = 949,
		// Token: 0x0400046B RID: 1131
		msoEncodingTraditionalChineseBig5,
		// Token: 0x0400046C RID: 1132
		msoEncodingUnicodeLittleEndian = 1200,
		// Token: 0x0400046D RID: 1133
		msoEncodingUnicodeBigEndian,
		// Token: 0x0400046E RID: 1134
		msoEncodingCentralEuropean = 1250,
		// Token: 0x0400046F RID: 1135
		msoEncodingCyrillic,
		// Token: 0x04000470 RID: 1136
		msoEncodingWestern,
		// Token: 0x04000471 RID: 1137
		msoEncodingGreek,
		// Token: 0x04000472 RID: 1138
		msoEncodingTurkish,
		// Token: 0x04000473 RID: 1139
		msoEncodingHebrew,
		// Token: 0x04000474 RID: 1140
		msoEncodingArabic,
		// Token: 0x04000475 RID: 1141
		msoEncodingBaltic,
		// Token: 0x04000476 RID: 1142
		msoEncodingVietnamese,
		// Token: 0x04000477 RID: 1143
		msoEncodingAutoDetect = 50001,
		// Token: 0x04000478 RID: 1144
		msoEncodingJapaneseAutoDetect = 50932,
		// Token: 0x04000479 RID: 1145
		msoEncodingSimplifiedChineseAutoDetect = 50936,
		// Token: 0x0400047A RID: 1146
		msoEncodingKoreanAutoDetect = 50949,
		// Token: 0x0400047B RID: 1147
		msoEncodingTraditionalChineseAutoDetect,
		// Token: 0x0400047C RID: 1148
		msoEncodingCyrillicAutoDetect = 51251,
		// Token: 0x0400047D RID: 1149
		msoEncodingGreekAutoDetect = 51253,
		// Token: 0x0400047E RID: 1150
		msoEncodingArabicAutoDetect = 51256,
		// Token: 0x0400047F RID: 1151
		msoEncodingISO88591Latin1 = 28591,
		// Token: 0x04000480 RID: 1152
		msoEncodingISO88592CentralEurope,
		// Token: 0x04000481 RID: 1153
		msoEncodingISO88593Latin3,
		// Token: 0x04000482 RID: 1154
		msoEncodingISO88594Baltic,
		// Token: 0x04000483 RID: 1155
		msoEncodingISO88595Cyrillic,
		// Token: 0x04000484 RID: 1156
		msoEncodingISO88596Arabic,
		// Token: 0x04000485 RID: 1157
		msoEncodingISO88597Greek,
		// Token: 0x04000486 RID: 1158
		msoEncodingISO88598Hebrew,
		// Token: 0x04000487 RID: 1159
		msoEncodingISO88599Turkish,
		// Token: 0x04000488 RID: 1160
		msoEncodingISO885915Latin9 = 28605,
		// Token: 0x04000489 RID: 1161
		msoEncodingISO2022JPNoHalfwidthKatakana = 50220,
		// Token: 0x0400048A RID: 1162
		msoEncodingISO2022JPJISX02021984,
		// Token: 0x0400048B RID: 1163
		msoEncodingISO2022JPJISX02011989,
		// Token: 0x0400048C RID: 1164
		msoEncodingISO2022KR = 50225,
		// Token: 0x0400048D RID: 1165
		msoEncodingISO2022CNTraditionalChinese = 50227,
		// Token: 0x0400048E RID: 1166
		msoEncodingISO2022CNSimplifiedChinese = 50229,
		// Token: 0x0400048F RID: 1167
		msoEncodingMacRoman = 10000,
		// Token: 0x04000490 RID: 1168
		msoEncodingMacJapanese,
		// Token: 0x04000491 RID: 1169
		msoEncodingMacTraditionalChineseBig5,
		// Token: 0x04000492 RID: 1170
		msoEncodingMacKorean,
		// Token: 0x04000493 RID: 1171
		msoEncodingMacArabic,
		// Token: 0x04000494 RID: 1172
		msoEncodingMacHebrew,
		// Token: 0x04000495 RID: 1173
		msoEncodingMacGreek1,
		// Token: 0x04000496 RID: 1174
		msoEncodingMacCyrillic,
		// Token: 0x04000497 RID: 1175
		msoEncodingMacSimplifiedChineseGB2312,
		// Token: 0x04000498 RID: 1176
		msoEncodingMacRomania = 10010,
		// Token: 0x04000499 RID: 1177
		msoEncodingMacUkraine = 10017,
		// Token: 0x0400049A RID: 1178
		msoEncodingMacLatin2 = 10029,
		// Token: 0x0400049B RID: 1179
		msoEncodingMacIcelandic = 10079,
		// Token: 0x0400049C RID: 1180
		msoEncodingMacTurkish = 10081,
		// Token: 0x0400049D RID: 1181
		msoEncodingMacCroatia,
		// Token: 0x0400049E RID: 1182
		msoEncodingEBCDICUSCanada = 37,
		// Token: 0x0400049F RID: 1183
		msoEncodingEBCDICInternational = 500,
		// Token: 0x040004A0 RID: 1184
		msoEncodingEBCDICMultilingualROECELatin2 = 870,
		// Token: 0x040004A1 RID: 1185
		msoEncodingEBCDICGreekModern = 875,
		// Token: 0x040004A2 RID: 1186
		msoEncodingEBCDICTurkishLatin5 = 1026,
		// Token: 0x040004A3 RID: 1187
		msoEncodingEBCDICGermany = 20273,
		// Token: 0x040004A4 RID: 1188
		msoEncodingEBCDICDenmarkNorway = 20277,
		// Token: 0x040004A5 RID: 1189
		msoEncodingEBCDICFinlandSweden,
		// Token: 0x040004A6 RID: 1190
		msoEncodingEBCDICItaly = 20280,
		// Token: 0x040004A7 RID: 1191
		msoEncodingEBCDICLatinAmericaSpain = 20284,
		// Token: 0x040004A8 RID: 1192
		msoEncodingEBCDICUnitedKingdom,
		// Token: 0x040004A9 RID: 1193
		msoEncodingEBCDICJapaneseKatakanaExtended = 20290,
		// Token: 0x040004AA RID: 1194
		msoEncodingEBCDICFrance = 20297,
		// Token: 0x040004AB RID: 1195
		msoEncodingEBCDICArabic = 20420,
		// Token: 0x040004AC RID: 1196
		msoEncodingEBCDICGreek = 20423,
		// Token: 0x040004AD RID: 1197
		msoEncodingEBCDICHebrew,
		// Token: 0x040004AE RID: 1198
		msoEncodingEBCDICKoreanExtended = 20833,
		// Token: 0x040004AF RID: 1199
		msoEncodingEBCDICThai = 20838,
		// Token: 0x040004B0 RID: 1200
		msoEncodingEBCDICIcelandic = 20871,
		// Token: 0x040004B1 RID: 1201
		msoEncodingEBCDICTurkish = 20905,
		// Token: 0x040004B2 RID: 1202
		msoEncodingEBCDICRussian = 20880,
		// Token: 0x040004B3 RID: 1203
		msoEncodingEBCDICSerbianBulgarian = 21025,
		// Token: 0x040004B4 RID: 1204
		msoEncodingEBCDICJapaneseKatakanaExtendedAndJapanese = 50930,
		// Token: 0x040004B5 RID: 1205
		msoEncodingEBCDICUSCanadaandJapanese,
		// Token: 0x040004B6 RID: 1206
		msoEncodingEBCDICKoreanExtendedAndKorean = 50933,
		// Token: 0x040004B7 RID: 1207
		msoEncodingEBCDICSimplifiedChineseExtendedAndSimplifiedChinese = 50935,
		// Token: 0x040004B8 RID: 1208
		msoEncodingEBCDICUSCanadaAndTraditionalChinese = 50937,
		// Token: 0x040004B9 RID: 1209
		msoEncodingEBCDICJapaneseLatinExtendedAndJapanese = 50939,
		// Token: 0x040004BA RID: 1210
		msoEncodingOEMUnitedStates = 437,
		// Token: 0x040004BB RID: 1211
		msoEncodingOEMGreek437G = 737,
		// Token: 0x040004BC RID: 1212
		msoEncodingOEMBaltic = 775,
		// Token: 0x040004BD RID: 1213
		msoEncodingOEMMultilingualLatinI = 850,
		// Token: 0x040004BE RID: 1214
		msoEncodingOEMMultilingualLatinII = 852,
		// Token: 0x040004BF RID: 1215
		msoEncodingOEMCyrillic = 855,
		// Token: 0x040004C0 RID: 1216
		msoEncodingOEMTurkish = 857,
		// Token: 0x040004C1 RID: 1217
		msoEncodingOEMPortuguese = 860,
		// Token: 0x040004C2 RID: 1218
		msoEncodingOEMIcelandic,
		// Token: 0x040004C3 RID: 1219
		msoEncodingOEMHebrew,
		// Token: 0x040004C4 RID: 1220
		msoEncodingOEMCanadianFrench,
		// Token: 0x040004C5 RID: 1221
		msoEncodingOEMArabic,
		// Token: 0x040004C6 RID: 1222
		msoEncodingOEMNordic,
		// Token: 0x040004C7 RID: 1223
		msoEncodingOEMCyrillicII,
		// Token: 0x040004C8 RID: 1224
		msoEncodingOEMModernGreek = 869,
		// Token: 0x040004C9 RID: 1225
		msoEncodingEUCJapanese = 51932,
		// Token: 0x040004CA RID: 1226
		msoEncodingEUCChineseSimplifiedChinese = 51936,
		// Token: 0x040004CB RID: 1227
		msoEncodingEUCKorean = 51949,
		// Token: 0x040004CC RID: 1228
		msoEncodingEUCTaiwaneseTraditionalChinese,
		// Token: 0x040004CD RID: 1229
		msoEncodingArabicASMO = 708,
		// Token: 0x040004CE RID: 1230
		msoEncodingArabicTransparentASMO = 720,
		// Token: 0x040004CF RID: 1231
		msoEncodingKoreanJohab = 1361,
		// Token: 0x040004D0 RID: 1232
		msoEncodingTaiwanCNS = 20000,
		// Token: 0x040004D1 RID: 1233
		msoEncodingTaiwanTCA,
		// Token: 0x040004D2 RID: 1234
		msoEncodingTaiwanEten,
		// Token: 0x040004D3 RID: 1235
		msoEncodingTaiwanIBM5550,
		// Token: 0x040004D4 RID: 1236
		msoEncodingTaiwanTeleText,
		// Token: 0x040004D5 RID: 1237
		msoEncodingTaiwanWang,
		// Token: 0x040004D6 RID: 1238
		msoEncodingIA5IRV = 20105,
		// Token: 0x040004D7 RID: 1239
		msoEncodingIA5German,
		// Token: 0x040004D8 RID: 1240
		msoEncodingIA5Swedish,
		// Token: 0x040004D9 RID: 1241
		msoEncodingIA5Norwegian,
		// Token: 0x040004DA RID: 1242
		msoEncodingUSASCII = 20127,
		// Token: 0x040004DB RID: 1243
		msoEncodingT61 = 20261,
		// Token: 0x040004DC RID: 1244
		msoEncodingISO6937NonSpacingAccent = 20269,
		// Token: 0x040004DD RID: 1245
		msoEncodingKOI8R = 20866,
		// Token: 0x040004DE RID: 1246
		msoEncodingExtAlphaLowercase = 21027,
		// Token: 0x040004DF RID: 1247
		msoEncodingKOI8U = 21866,
		// Token: 0x040004E0 RID: 1248
		msoEncodingEuropa3 = 29001,
		// Token: 0x040004E1 RID: 1249
		msoEncodingHZGBSimplifiedChinese = 52936,
		// Token: 0x040004E2 RID: 1250
		msoEncodingUTF7 = 65000,
		// Token: 0x040004E3 RID: 1251
		msoEncodingUTF8
	}
}
