using System;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x020001EB RID: 491
	[Flags]
	public enum BarcodeSearchTypeFlags : long
	{
		// Token: 0x040004E6 RID: 1254
		CodeOneS30 = 1073807360L,
		// Token: 0x040004E7 RID: 1255
		CodeOneS20 = 1073774592L,
		// Token: 0x040004E8 RID: 1256
		CodeOneS10 = 1073758208L,
		// Token: 0x040004E9 RID: 1257
		CodeOneT48 = 1073750016L,
		// Token: 0x040004EA RID: 1258
		CodeOneT32 = 1073745920L,
		// Token: 0x040004EB RID: 1259
		CodeOneT16 = 1073743872L,
		// Token: 0x040004EC RID: 1260
		CodeOneH = 1073742848L,
		// Token: 0x040004ED RID: 1261
		CodeOneG = 1073742336L,
		// Token: 0x040004EE RID: 1262
		CodeOneF = 1073742080L,
		// Token: 0x040004EF RID: 1263
		CodeOneE = 1073741952L,
		// Token: 0x040004F0 RID: 1264
		CodeOneD = 1073741888L,
		// Token: 0x040004F1 RID: 1265
		CodeOneC = 1073741856L,
		// Token: 0x040004F2 RID: 1266
		CodeOneB = 1073741840L,
		// Token: 0x040004F3 RID: 1267
		CodeOneA = 1073741832L,
		// Token: 0x040004F4 RID: 1268
		CodeOneSDef = 1073741828L,
		// Token: 0x040004F5 RID: 1269
		CodeOneTDef = 1073741826L,
		// Token: 0x040004F6 RID: 1270
		CodeOneDef = 1073741825L,
		// Token: 0x040004F7 RID: 1271
		ReadCodeOneAnyType = 1073745920L,
		// Token: 0x040004F8 RID: 1272
		ReadCodeOneS = 1073743872L,
		// Token: 0x040004F9 RID: 1273
		ReadCodeOneT = 1073742848L,
		// Token: 0x040004FA RID: 1274
		ReadCodeOneAtoH = 1073742336L,
		// Token: 0x040004FB RID: 1275
		DatamatrixReadSmall = 268435460L,
		// Token: 0x040004FC RID: 1276
		DatamatrixReadRectangle = 268435458L,
		// Token: 0x040004FD RID: 1277
		DatamatrixReadSquare = 268435457L,
		// Token: 0x040004FE RID: 1278
		QrCode = 134217729L,
		// Token: 0x040004FF RID: 1279
		QrModel1Default = 134218551L,
		// Token: 0x04000500 RID: 1280
		QrModel1Version14 = 134218550L,
		// Token: 0x04000501 RID: 1281
		QrModel1Version13 = 134218549L,
		// Token: 0x04000502 RID: 1282
		QrModel1Version12 = 134218548L,
		// Token: 0x04000503 RID: 1283
		QrModel1Version11 = 134218547L,
		// Token: 0x04000504 RID: 1284
		QrModel1Version10 = 134218546L,
		// Token: 0x04000505 RID: 1285
		QrModel1Version9 = 134218545L,
		// Token: 0x04000506 RID: 1286
		QrModel1Version8 = 134218544L,
		// Token: 0x04000507 RID: 1287
		QrModel1Version7 = 134218543L,
		// Token: 0x04000508 RID: 1288
		QrModel1Version6 = 134218542L,
		// Token: 0x04000509 RID: 1289
		QrModel1Version5 = 134218541L,
		// Token: 0x0400050A RID: 1290
		QrModel1Version4 = 134218540L,
		// Token: 0x0400050B RID: 1291
		QrModel1Version3 = 134218539L,
		// Token: 0x0400050C RID: 1292
		QrModel1Version2 = 134218538L,
		// Token: 0x0400050D RID: 1293
		QrModel1Version1 = 134218537L,
		// Token: 0x0400050E RID: 1294
		QrModel2Version40 = 134218536L,
		// Token: 0x0400050F RID: 1295
		QrModel2Version39 = 134218535L,
		// Token: 0x04000510 RID: 1296
		QrModel2Version38 = 134218534L,
		// Token: 0x04000511 RID: 1297
		QrModel2Version37 = 134218533L,
		// Token: 0x04000512 RID: 1298
		QrModel2Version36 = 134218532L,
		// Token: 0x04000513 RID: 1299
		QrModel2Version35 = 134218531L,
		// Token: 0x04000514 RID: 1300
		QrModel2Version34 = 134218530L,
		// Token: 0x04000515 RID: 1301
		QrModel2Version33 = 134218529L,
		// Token: 0x04000516 RID: 1302
		QrModel2Version32 = 134218528L,
		// Token: 0x04000517 RID: 1303
		QrModel2Version31 = 134218527L,
		// Token: 0x04000518 RID: 1304
		QrModel2Version30 = 134218526L,
		// Token: 0x04000519 RID: 1305
		QrModel2Version29 = 134218525L,
		// Token: 0x0400051A RID: 1306
		QrModel2Version28 = 134218524L,
		// Token: 0x0400051B RID: 1307
		QrModel2Version27 = 134218523L,
		// Token: 0x0400051C RID: 1308
		QrModel2Version26 = 134218522L,
		// Token: 0x0400051D RID: 1309
		QrModel2Version25 = 134218521L,
		// Token: 0x0400051E RID: 1310
		QrModel2Version24 = 134218520L,
		// Token: 0x0400051F RID: 1311
		QrModel2Version23 = 134218519L,
		// Token: 0x04000520 RID: 1312
		QrModel2Version22 = 134218518L,
		// Token: 0x04000521 RID: 1313
		QrModel2Version21 = 134218517L,
		// Token: 0x04000522 RID: 1314
		QrModel2Version20 = 134218516L,
		// Token: 0x04000523 RID: 1315
		QrModel2Version19 = 134218515L,
		// Token: 0x04000524 RID: 1316
		QrModel2Version18 = 134218514L,
		// Token: 0x04000525 RID: 1317
		QrModel2Version17 = 134218513L,
		// Token: 0x04000526 RID: 1318
		QrModel2Version16 = 134218512L,
		// Token: 0x04000527 RID: 1319
		QrModel2Version15 = 134218511L,
		// Token: 0x04000528 RID: 1320
		QrModel2Version14 = 134218510L,
		// Token: 0x04000529 RID: 1321
		QrModel2Version13 = 134218509L,
		// Token: 0x0400052A RID: 1322
		QrModel2Version12 = 134218508L,
		// Token: 0x0400052B RID: 1323
		QrModel2Version11 = 134218507L,
		// Token: 0x0400052C RID: 1324
		QrModel2Version10 = 134218506L,
		// Token: 0x0400052D RID: 1325
		QrModel2Version9 = 134218505L,
		// Token: 0x0400052E RID: 1326
		QrModel2Version8 = 134218504L,
		// Token: 0x0400052F RID: 1327
		QrModel2Version7 = 134218503L,
		// Token: 0x04000530 RID: 1328
		QrModel2Version6 = 134218502L,
		// Token: 0x04000531 RID: 1329
		QrModel2Version5 = 134218501L,
		// Token: 0x04000532 RID: 1330
		QrModel2Version4 = 134218500L,
		// Token: 0x04000533 RID: 1331
		QrModel2Version3 = 134218499L,
		// Token: 0x04000534 RID: 1332
		QrModel2Version2 = 134218498L,
		// Token: 0x04000535 RID: 1333
		QrModel2Version1 = 134218497L,
		// Token: 0x04000536 RID: 1334
		QrDefault = 134218496L,
		// Token: 0x04000537 RID: 1335
		DatamatrixWriteRectangle = 268435840L,
		// Token: 0x04000538 RID: 1336
		Datamatrix16x48 = 268435743L,
		// Token: 0x04000539 RID: 1337
		Datamatrix16x36 = 268435742L,
		// Token: 0x0400053A RID: 1338
		Datamatrix12x36 = 268435741L,
		// Token: 0x0400053B RID: 1339
		Datamatrix12x26 = 268435740L,
		// Token: 0x0400053C RID: 1340
		Datamatrix8x32 = 268435739L,
		// Token: 0x0400053D RID: 1341
		Datamatrix8x18 = 268435738L,
		// Token: 0x0400053E RID: 1342
		Datamatrix144x144 = 268435737L,
		// Token: 0x0400053F RID: 1343
		Datamatrix132x132 = 268435736L,
		// Token: 0x04000540 RID: 1344
		Datamatrix120x120 = 268435735L,
		// Token: 0x04000541 RID: 1345
		Datamatrix104x104 = 268435734L,
		// Token: 0x04000542 RID: 1346
		Datamatrix96x96 = 268435733L,
		// Token: 0x04000543 RID: 1347
		Datamatrix88x88 = 268435732L,
		// Token: 0x04000544 RID: 1348
		Datamatrix80x80 = 268435731L,
		// Token: 0x04000545 RID: 1349
		Datamatrix72x72 = 268435730L,
		// Token: 0x04000546 RID: 1350
		Datamatrix64x64 = 268435729L,
		// Token: 0x04000547 RID: 1351
		Datamatrix52x52 = 268435728L,
		// Token: 0x04000548 RID: 1352
		Datamatrix48x48 = 268435727L,
		// Token: 0x04000549 RID: 1353
		Datamatrix44x44 = 268435726L,
		// Token: 0x0400054A RID: 1354
		Datamatrix40x40 = 268435725L,
		// Token: 0x0400054B RID: 1355
		Datamatrix36x36 = 268435724L,
		// Token: 0x0400054C RID: 1356
		Datamatrix32x32 = 268435723L,
		// Token: 0x0400054D RID: 1357
		Datamatrix26x26 = 268435722L,
		// Token: 0x0400054E RID: 1358
		Datamatrix24x24 = 268435721L,
		// Token: 0x0400054F RID: 1359
		Datamatrix22x22 = 268435720L,
		// Token: 0x04000550 RID: 1360
		Datamatrix20x20 = 268435719L,
		// Token: 0x04000551 RID: 1361
		Datamatrix18x18 = 268435718L,
		// Token: 0x04000552 RID: 1362
		Datamatrix16x16 = 268435717L,
		// Token: 0x04000553 RID: 1363
		Datamatrix14x14 = 268435716L,
		// Token: 0x04000554 RID: 1364
		Datamatrix12x12 = 268435715L,
		// Token: 0x04000555 RID: 1365
		Datamatrix10x10 = 268435714L,
		// Token: 0x04000556 RID: 1366
		DatamatrixDefault = 268435713L,
		// Token: 0x04000557 RID: 1367
		MicroPdf417 = 536870913L,
		// Token: 0x04000558 RID: 1368
		Pdf417 = 536879104L,
		// Token: 0x04000559 RID: 1369
		Barcode1dUsps4bc = 67108992L,
		// Token: 0x0400055A RID: 1370
		Barcode1dRss14ExpandedStacked = 67108928L,
		// Token: 0x0400055B RID: 1371
		Barcode1dRss14Stacked = 67108896L,
		// Token: 0x0400055C RID: 1372
		Barcode1dRm4scc = 67108880L,
		// Token: 0x0400055D RID: 1373
		Barcode1dAustralianPost = 67108872L,
		// Token: 0x0400055E RID: 1374
		Barcode1dPlanet = 67108868L,
		// Token: 0x0400055F RID: 1375
		Barcode1dPostnet = 67108866L,
		// Token: 0x04000560 RID: 1376
		Barcode1dPatchcode = 67108865L,
		// Token: 0x04000561 RID: 1377
		Barcode1dRss14Expanded = 2147614720L,
		// Token: 0x04000562 RID: 1378
		Barcode1dRss14Limited = 2147549184L,
		// Token: 0x04000563 RID: 1379
		Barcode1dRss14 = 2147516416L,
		// Token: 0x04000564 RID: 1380
		Barcode1dCodeStandard2Of5 = 2147500032L,
		// Token: 0x04000565 RID: 1381
		Barcode1dCode11 = 2147491840L,
		// Token: 0x04000566 RID: 1382
		Barcode1dMsi = 2147487744L,
		// Token: 0x04000567 RID: 1383
		Barcode1dEanext2 = 2147485696L,
		// Token: 0x04000568 RID: 1384
		Barcode1dEanext5 = 2147484672L,
		// Token: 0x04000569 RID: 1385
		Barcode1dCode93 = 2147484160L,
		// Token: 0x0400056A RID: 1386
		Barcode1dUccean128 = 2147483904L,
		// Token: 0x0400056B RID: 1387
		Barcode1dCodabar = 2147483776L,
		// Token: 0x0400056C RID: 1388
		Barcode1dCodeInterleaved2Of5 = 2147483712L,
		// Token: 0x0400056D RID: 1389
		Barcode1dCode128 = 2147483680L,
		// Token: 0x0400056E RID: 1390
		Barcode1dCode3Of9 = 2147483664L,
		// Token: 0x0400056F RID: 1391
		Barcode1dUpcVersionE = 2147483656L,
		// Token: 0x04000570 RID: 1392
		Barcode1dUpcVersionA = 2147483652L,
		// Token: 0x04000571 RID: 1393
		Barcode1dEan8 = 2147483650L,
		// Token: 0x04000572 RID: 1394
		Barcode1dEan13 = 2147483649L,
		// Token: 0x04000573 RID: 1395
		Barcode1dReadAnyTypeNoRss14 = 2147516415L,
		// Token: 0x04000574 RID: 1396
		Barcode1dReadAnyType = 2147745791L,
		// Token: 0x04000575 RID: 1397
		None = 0L
	}
}
