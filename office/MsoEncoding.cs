using System;

namespace Microsoft.Office.Core
{
	// Token: 0x0200009F RID: 159
	public enum MsoEncoding
	{
		// Token: 0x040004CA RID: 1226
		msoEncodingThai = 874,
		// Token: 0x040004CB RID: 1227
		msoEncodingJapaneseShiftJIS = 932,
		// Token: 0x040004CC RID: 1228
		msoEncodingSimplifiedChineseGBK = 936,
		// Token: 0x040004CD RID: 1229
		msoEncodingKorean = 949,
		// Token: 0x040004CE RID: 1230
		msoEncodingTraditionalChineseBig5,
		// Token: 0x040004CF RID: 1231
		msoEncodingUnicodeLittleEndian = 1200,
		// Token: 0x040004D0 RID: 1232
		msoEncodingUnicodeBigEndian,
		// Token: 0x040004D1 RID: 1233
		msoEncodingCentralEuropean = 1250,
		// Token: 0x040004D2 RID: 1234
		msoEncodingCyrillic,
		// Token: 0x040004D3 RID: 1235
		msoEncodingWestern,
		// Token: 0x040004D4 RID: 1236
		msoEncodingGreek,
		// Token: 0x040004D5 RID: 1237
		msoEncodingTurkish,
		// Token: 0x040004D6 RID: 1238
		msoEncodingHebrew,
		// Token: 0x040004D7 RID: 1239
		msoEncodingArabic,
		// Token: 0x040004D8 RID: 1240
		msoEncodingBaltic,
		// Token: 0x040004D9 RID: 1241
		msoEncodingVietnamese,
		// Token: 0x040004DA RID: 1242
		msoEncodingAutoDetect = 50001,
		// Token: 0x040004DB RID: 1243
		msoEncodingJapaneseAutoDetect = 50932,
		// Token: 0x040004DC RID: 1244
		msoEncodingSimplifiedChineseAutoDetect = 50936,
		// Token: 0x040004DD RID: 1245
		msoEncodingKoreanAutoDetect = 50949,
		// Token: 0x040004DE RID: 1246
		msoEncodingTraditionalChineseAutoDetect,
		// Token: 0x040004DF RID: 1247
		msoEncodingCyrillicAutoDetect = 51251,
		// Token: 0x040004E0 RID: 1248
		msoEncodingGreekAutoDetect = 51253,
		// Token: 0x040004E1 RID: 1249
		msoEncodingArabicAutoDetect = 51256,
		// Token: 0x040004E2 RID: 1250
		msoEncodingISO88591Latin1 = 28591,
		// Token: 0x040004E3 RID: 1251
		msoEncodingISO88592CentralEurope,
		// Token: 0x040004E4 RID: 1252
		msoEncodingISO88593Latin3,
		// Token: 0x040004E5 RID: 1253
		msoEncodingISO88594Baltic,
		// Token: 0x040004E6 RID: 1254
		msoEncodingISO88595Cyrillic,
		// Token: 0x040004E7 RID: 1255
		msoEncodingISO88596Arabic,
		// Token: 0x040004E8 RID: 1256
		msoEncodingISO88597Greek,
		// Token: 0x040004E9 RID: 1257
		msoEncodingISO88598Hebrew,
		// Token: 0x040004EA RID: 1258
		msoEncodingISO88599Turkish,
		// Token: 0x040004EB RID: 1259
		msoEncodingISO885915Latin9 = 28605,
		// Token: 0x040004EC RID: 1260
		msoEncodingISO88598HebrewLogical = 38598,
		// Token: 0x040004ED RID: 1261
		msoEncodingISO2022JPNoHalfwidthKatakana = 50220,
		// Token: 0x040004EE RID: 1262
		msoEncodingISO2022JPJISX02021984,
		// Token: 0x040004EF RID: 1263
		msoEncodingISO2022JPJISX02011989,
		// Token: 0x040004F0 RID: 1264
		msoEncodingISO2022KR = 50225,
		// Token: 0x040004F1 RID: 1265
		msoEncodingISO2022CNTraditionalChinese = 50227,
		// Token: 0x040004F2 RID: 1266
		msoEncodingISO2022CNSimplifiedChinese = 50229,
		// Token: 0x040004F3 RID: 1267
		msoEncodingMacRoman = 10000,
		// Token: 0x040004F4 RID: 1268
		msoEncodingMacJapanese,
		// Token: 0x040004F5 RID: 1269
		msoEncodingMacTraditionalChineseBig5,
		// Token: 0x040004F6 RID: 1270
		msoEncodingMacKorean,
		// Token: 0x040004F7 RID: 1271
		msoEncodingMacArabic,
		// Token: 0x040004F8 RID: 1272
		msoEncodingMacHebrew,
		// Token: 0x040004F9 RID: 1273
		msoEncodingMacGreek1,
		// Token: 0x040004FA RID: 1274
		msoEncodingMacCyrillic,
		// Token: 0x040004FB RID: 1275
		msoEncodingMacSimplifiedChineseGB2312,
		// Token: 0x040004FC RID: 1276
		msoEncodingMacRomania = 10010,
		// Token: 0x040004FD RID: 1277
		msoEncodingMacUkraine = 10017,
		// Token: 0x040004FE RID: 1278
		msoEncodingMacLatin2 = 10029,
		// Token: 0x040004FF RID: 1279
		msoEncodingMacIcelandic = 10079,
		// Token: 0x04000500 RID: 1280
		msoEncodingMacTurkish = 10081,
		// Token: 0x04000501 RID: 1281
		msoEncodingMacCroatia,
		// Token: 0x04000502 RID: 1282
		msoEncodingEBCDICUSCanada = 37,
		// Token: 0x04000503 RID: 1283
		msoEncodingEBCDICInternational = 500,
		// Token: 0x04000504 RID: 1284
		msoEncodingEBCDICMultilingualROECELatin2 = 870,
		// Token: 0x04000505 RID: 1285
		msoEncodingEBCDICGreekModern = 875,
		// Token: 0x04000506 RID: 1286
		msoEncodingEBCDICTurkishLatin5 = 1026,
		// Token: 0x04000507 RID: 1287
		msoEncodingEBCDICGermany = 20273,
		// Token: 0x04000508 RID: 1288
		msoEncodingEBCDICDenmarkNorway = 20277,
		// Token: 0x04000509 RID: 1289
		msoEncodingEBCDICFinlandSweden,
		// Token: 0x0400050A RID: 1290
		msoEncodingEBCDICItaly = 20280,
		// Token: 0x0400050B RID: 1291
		msoEncodingEBCDICLatinAmericaSpain = 20284,
		// Token: 0x0400050C RID: 1292
		msoEncodingEBCDICUnitedKingdom,
		// Token: 0x0400050D RID: 1293
		msoEncodingEBCDICJapaneseKatakanaExtended = 20290,
		// Token: 0x0400050E RID: 1294
		msoEncodingEBCDICFrance = 20297,
		// Token: 0x0400050F RID: 1295
		msoEncodingEBCDICArabic = 20420,
		// Token: 0x04000510 RID: 1296
		msoEncodingEBCDICGreek = 20423,
		// Token: 0x04000511 RID: 1297
		msoEncodingEBCDICHebrew,
		// Token: 0x04000512 RID: 1298
		msoEncodingEBCDICKoreanExtended = 20833,
		// Token: 0x04000513 RID: 1299
		msoEncodingEBCDICThai = 20838,
		// Token: 0x04000514 RID: 1300
		msoEncodingEBCDICIcelandic = 20871,
		// Token: 0x04000515 RID: 1301
		msoEncodingEBCDICTurkish = 20905,
		// Token: 0x04000516 RID: 1302
		msoEncodingEBCDICRussian = 20880,
		// Token: 0x04000517 RID: 1303
		msoEncodingEBCDICSerbianBulgarian = 21025,
		// Token: 0x04000518 RID: 1304
		msoEncodingEBCDICJapaneseKatakanaExtendedAndJapanese = 50930,
		// Token: 0x04000519 RID: 1305
		msoEncodingEBCDICUSCanadaAndJapanese,
		// Token: 0x0400051A RID: 1306
		msoEncodingEBCDICKoreanExtendedAndKorean = 50933,
		// Token: 0x0400051B RID: 1307
		msoEncodingEBCDICSimplifiedChineseExtendedAndSimplifiedChinese = 50935,
		// Token: 0x0400051C RID: 1308
		msoEncodingEBCDICUSCanadaAndTraditionalChinese = 50937,
		// Token: 0x0400051D RID: 1309
		msoEncodingEBCDICJapaneseLatinExtendedAndJapanese = 50939,
		// Token: 0x0400051E RID: 1310
		msoEncodingOEMUnitedStates = 437,
		// Token: 0x0400051F RID: 1311
		msoEncodingOEMGreek437G = 737,
		// Token: 0x04000520 RID: 1312
		msoEncodingOEMBaltic = 775,
		// Token: 0x04000521 RID: 1313
		msoEncodingOEMMultilingualLatinI = 850,
		// Token: 0x04000522 RID: 1314
		msoEncodingOEMMultilingualLatinII = 852,
		// Token: 0x04000523 RID: 1315
		msoEncodingOEMCyrillic = 855,
		// Token: 0x04000524 RID: 1316
		msoEncodingOEMTurkish = 857,
		// Token: 0x04000525 RID: 1317
		msoEncodingOEMPortuguese = 860,
		// Token: 0x04000526 RID: 1318
		msoEncodingOEMIcelandic,
		// Token: 0x04000527 RID: 1319
		msoEncodingOEMHebrew,
		// Token: 0x04000528 RID: 1320
		msoEncodingOEMCanadianFrench,
		// Token: 0x04000529 RID: 1321
		msoEncodingOEMArabic,
		// Token: 0x0400052A RID: 1322
		msoEncodingOEMNordic,
		// Token: 0x0400052B RID: 1323
		msoEncodingOEMCyrillicII,
		// Token: 0x0400052C RID: 1324
		msoEncodingOEMModernGreek = 869,
		// Token: 0x0400052D RID: 1325
		msoEncodingEUCJapanese = 51932,
		// Token: 0x0400052E RID: 1326
		msoEncodingEUCChineseSimplifiedChinese = 51936,
		// Token: 0x0400052F RID: 1327
		msoEncodingEUCKorean = 51949,
		// Token: 0x04000530 RID: 1328
		msoEncodingEUCTaiwaneseTraditionalChinese,
		// Token: 0x04000531 RID: 1329
		msoEncodingISCIIDevanagari = 57002,
		// Token: 0x04000532 RID: 1330
		msoEncodingISCIIBengali,
		// Token: 0x04000533 RID: 1331
		msoEncodingISCIITamil,
		// Token: 0x04000534 RID: 1332
		msoEncodingISCIITelugu,
		// Token: 0x04000535 RID: 1333
		msoEncodingISCIIAssamese,
		// Token: 0x04000536 RID: 1334
		msoEncodingISCIIOriya,
		// Token: 0x04000537 RID: 1335
		msoEncodingISCIIKannada,
		// Token: 0x04000538 RID: 1336
		msoEncodingISCIIMalayalam,
		// Token: 0x04000539 RID: 1337
		msoEncodingISCIIGujarati,
		// Token: 0x0400053A RID: 1338
		msoEncodingISCIIPunjabi,
		// Token: 0x0400053B RID: 1339
		msoEncodingArabicASMO = 708,
		// Token: 0x0400053C RID: 1340
		msoEncodingArabicTransparentASMO = 720,
		// Token: 0x0400053D RID: 1341
		msoEncodingKoreanJohab = 1361,
		// Token: 0x0400053E RID: 1342
		msoEncodingTaiwanCNS = 20000,
		// Token: 0x0400053F RID: 1343
		msoEncodingTaiwanTCA,
		// Token: 0x04000540 RID: 1344
		msoEncodingTaiwanEten,
		// Token: 0x04000541 RID: 1345
		msoEncodingTaiwanIBM5550,
		// Token: 0x04000542 RID: 1346
		msoEncodingTaiwanTeleText,
		// Token: 0x04000543 RID: 1347
		msoEncodingTaiwanWang,
		// Token: 0x04000544 RID: 1348
		msoEncodingIA5IRV = 20105,
		// Token: 0x04000545 RID: 1349
		msoEncodingIA5German,
		// Token: 0x04000546 RID: 1350
		msoEncodingIA5Swedish,
		// Token: 0x04000547 RID: 1351
		msoEncodingIA5Norwegian,
		// Token: 0x04000548 RID: 1352
		msoEncodingUSASCII = 20127,
		// Token: 0x04000549 RID: 1353
		msoEncodingT61 = 20261,
		// Token: 0x0400054A RID: 1354
		msoEncodingISO6937NonSpacingAccent = 20269,
		// Token: 0x0400054B RID: 1355
		msoEncodingKOI8R = 20866,
		// Token: 0x0400054C RID: 1356
		msoEncodingExtAlphaLowercase = 21027,
		// Token: 0x0400054D RID: 1357
		msoEncodingKOI8U = 21866,
		// Token: 0x0400054E RID: 1358
		msoEncodingEuropa3 = 29001,
		// Token: 0x0400054F RID: 1359
		msoEncodingHZGBSimplifiedChinese = 52936,
		// Token: 0x04000550 RID: 1360
		msoEncodingSimplifiedChineseGB18030 = 54936,
		// Token: 0x04000551 RID: 1361
		msoEncodingUTF7 = 65000,
		// Token: 0x04000552 RID: 1362
		msoEncodingUTF8
	}
}
