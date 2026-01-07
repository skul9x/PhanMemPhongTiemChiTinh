using System;

namespace Word
{
	// Token: 0x02000062 RID: 98
	public enum WdWordDialog
	{
		// Token: 0x040004D6 RID: 1238
		wdDialogHelpAbout = 9,
		// Token: 0x040004D7 RID: 1239
		wdDialogHelpWordPerfectHelp,
		// Token: 0x040004D8 RID: 1240
		wdDialogHelpWordPerfectHelpOptions = 511,
		// Token: 0x040004D9 RID: 1241
		wdDialogFormatChangeCase = 322,
		// Token: 0x040004DA RID: 1242
		wdDialogToolsOptionsFuzzy = 790,
		// Token: 0x040004DB RID: 1243
		wdDialogToolsWordCount = 228,
		// Token: 0x040004DC RID: 1244
		wdDialogDocumentStatistics = 78,
		// Token: 0x040004DD RID: 1245
		wdDialogFileNew,
		// Token: 0x040004DE RID: 1246
		wdDialogFileOpen,
		// Token: 0x040004DF RID: 1247
		wdDialogMailMergeOpenDataSource,
		// Token: 0x040004E0 RID: 1248
		wdDialogMailMergeOpenHeaderSource,
		// Token: 0x040004E1 RID: 1249
		wdDialogMailMergeUseAddressBook = 779,
		// Token: 0x040004E2 RID: 1250
		wdDialogFileSaveAs = 84,
		// Token: 0x040004E3 RID: 1251
		wdDialogFileSummaryInfo = 86,
		// Token: 0x040004E4 RID: 1252
		wdDialogToolsTemplates,
		// Token: 0x040004E5 RID: 1253
		wdDialogOrganizer = 222,
		// Token: 0x040004E6 RID: 1254
		wdDialogFilePrint = 88,
		// Token: 0x040004E7 RID: 1255
		wdDialogMailMerge = 676,
		// Token: 0x040004E8 RID: 1256
		wdDialogMailMergeCheck,
		// Token: 0x040004E9 RID: 1257
		wdDialogMailMergeQueryOptions = 681,
		// Token: 0x040004EA RID: 1258
		wdDialogMailMergeFindRecord = 569,
		// Token: 0x040004EB RID: 1259
		wdDialogMailMergeInsertIf = 4049,
		// Token: 0x040004EC RID: 1260
		wdDialogMailMergeInsertNextIf = 4053,
		// Token: 0x040004ED RID: 1261
		wdDialogMailMergeInsertSkipIf = 4055,
		// Token: 0x040004EE RID: 1262
		wdDialogMailMergeInsertFillIn = 4048,
		// Token: 0x040004EF RID: 1263
		wdDialogMailMergeInsertAsk = 4047,
		// Token: 0x040004F0 RID: 1264
		wdDialogMailMergeInsertSet = 4054,
		// Token: 0x040004F1 RID: 1265
		wdDialogMailMergeHelper = 680,
		// Token: 0x040004F2 RID: 1266
		wdDialogLetterWizard = 821,
		// Token: 0x040004F3 RID: 1267
		wdDialogFilePrintSetup = 97,
		// Token: 0x040004F4 RID: 1268
		wdDialogFileFind = 99,
		// Token: 0x040004F5 RID: 1269
		wdDialogMailMergeCreateDataSource = 642,
		// Token: 0x040004F6 RID: 1270
		wdDialogMailMergeCreateHeaderSource,
		// Token: 0x040004F7 RID: 1271
		wdDialogEditPasteSpecial = 111,
		// Token: 0x040004F8 RID: 1272
		wdDialogEditFind,
		// Token: 0x040004F9 RID: 1273
		wdDialogEditReplace = 117,
		// Token: 0x040004FA RID: 1274
		wdDialogEditGoToOld = 811,
		// Token: 0x040004FB RID: 1275
		wdDialogEditGoTo = 896,
		// Token: 0x040004FC RID: 1276
		wdDialogCreateAutoText = 872,
		// Token: 0x040004FD RID: 1277
		wdDialogEditAutoText = 985,
		// Token: 0x040004FE RID: 1278
		wdDialogEditLinks = 124,
		// Token: 0x040004FF RID: 1279
		wdDialogEditObject,
		// Token: 0x04000500 RID: 1280
		wdDialogConvertObject = 392,
		// Token: 0x04000501 RID: 1281
		wdDialogTableToText = 128,
		// Token: 0x04000502 RID: 1282
		wdDialogTextToTable = 127,
		// Token: 0x04000503 RID: 1283
		wdDialogTableInsertTable = 129,
		// Token: 0x04000504 RID: 1284
		wdDialogTableInsertCells,
		// Token: 0x04000505 RID: 1285
		wdDialogTableInsertRow,
		// Token: 0x04000506 RID: 1286
		wdDialogTableDeleteCells = 133,
		// Token: 0x04000507 RID: 1287
		wdDialogTableSplitCells = 137,
		// Token: 0x04000508 RID: 1288
		wdDialogTableFormula = 348,
		// Token: 0x04000509 RID: 1289
		wdDialogTableAutoFormat = 563,
		// Token: 0x0400050A RID: 1290
		wdDialogTableFormatCell = 612,
		// Token: 0x0400050B RID: 1291
		wdDialogViewZoom = 577,
		// Token: 0x0400050C RID: 1292
		wdDialogNewToolbar = 586,
		// Token: 0x0400050D RID: 1293
		wdDialogInsertBreak = 159,
		// Token: 0x0400050E RID: 1294
		wdDialogInsertFootnote = 370,
		// Token: 0x0400050F RID: 1295
		wdDialogInsertSymbol = 162,
		// Token: 0x04000510 RID: 1296
		wdDialogInsertPicture,
		// Token: 0x04000511 RID: 1297
		wdDialogInsertFile,
		// Token: 0x04000512 RID: 1298
		wdDialogInsertDateTime,
		// Token: 0x04000513 RID: 1299
		wdDialogInsertNumber = 812,
		// Token: 0x04000514 RID: 1300
		wdDialogInsertField = 166,
		// Token: 0x04000515 RID: 1301
		wdDialogInsertDatabase = 341,
		// Token: 0x04000516 RID: 1302
		wdDialogInsertMergeField = 167,
		// Token: 0x04000517 RID: 1303
		wdDialogInsertBookmark,
		// Token: 0x04000518 RID: 1304
		wdDialogInsertHyperlink = 925,
		// Token: 0x04000519 RID: 1305
		wdDialogMarkIndexEntry = 169,
		// Token: 0x0400051A RID: 1306
		wdDialogMarkCitation = 463,
		// Token: 0x0400051B RID: 1307
		wdDialogEditTOACategory = 625,
		// Token: 0x0400051C RID: 1308
		wdDialogInsertIndexAndTables = 473,
		// Token: 0x0400051D RID: 1309
		wdDialogInsertIndex = 170,
		// Token: 0x0400051E RID: 1310
		wdDialogInsertTableOfContents,
		// Token: 0x0400051F RID: 1311
		wdDialogMarkTableOfContentsEntry = 442,
		// Token: 0x04000520 RID: 1312
		wdDialogInsertTableOfFigures = 472,
		// Token: 0x04000521 RID: 1313
		wdDialogInsertTableOfAuthorities = 471,
		// Token: 0x04000522 RID: 1314
		wdDialogInsertObject = 172,
		// Token: 0x04000523 RID: 1315
		wdDialogFormatCallout = 610,
		// Token: 0x04000524 RID: 1316
		wdDialogDrawSnapToGrid = 633,
		// Token: 0x04000525 RID: 1317
		wdDialogDrawAlign,
		// Token: 0x04000526 RID: 1318
		wdDialogToolsEnvelopesAndLabels = 607,
		// Token: 0x04000527 RID: 1319
		wdDialogToolsCreateEnvelope = 173,
		// Token: 0x04000528 RID: 1320
		wdDialogToolsCreateLabels = 489,
		// Token: 0x04000529 RID: 1321
		wdDialogToolsProtectDocument = 503,
		// Token: 0x0400052A RID: 1322
		wdDialogToolsProtectSection = 578,
		// Token: 0x0400052B RID: 1323
		wdDialogToolsUnprotectDocument = 521,
		// Token: 0x0400052C RID: 1324
		wdDialogFormatFont = 174,
		// Token: 0x0400052D RID: 1325
		wdDialogFormatParagraph,
		// Token: 0x0400052E RID: 1326
		wdDialogFormatSectionLayout,
		// Token: 0x0400052F RID: 1327
		wdDialogFormatColumns,
		// Token: 0x04000530 RID: 1328
		wdDialogFileDocumentLayout,
		// Token: 0x04000531 RID: 1329
		wdDialogFileMacPageSetup = 685,
		// Token: 0x04000532 RID: 1330
		wdDialogFilePrintOneCopy = 445,
		// Token: 0x04000533 RID: 1331
		wdDialogFileMacPageSetupGX = 444,
		// Token: 0x04000534 RID: 1332
		wdDialogFileMacCustomPageSetupGX = 737,
		// Token: 0x04000535 RID: 1333
		wdDialogFilePageSetup = 178,
		// Token: 0x04000536 RID: 1334
		wdDialogFormatTabs,
		// Token: 0x04000537 RID: 1335
		wdDialogFormatStyle,
		// Token: 0x04000538 RID: 1336
		wdDialogFormatStyleGallery = 505,
		// Token: 0x04000539 RID: 1337
		wdDialogFormatDefineStyleFont = 181,
		// Token: 0x0400053A RID: 1338
		wdDialogFormatDefineStylePara,
		// Token: 0x0400053B RID: 1339
		wdDialogFormatDefineStyleTabs,
		// Token: 0x0400053C RID: 1340
		wdDialogFormatDefineStyleFrame,
		// Token: 0x0400053D RID: 1341
		wdDialogFormatDefineStyleBorders,
		// Token: 0x0400053E RID: 1342
		wdDialogFormatDefineStyleLang,
		// Token: 0x0400053F RID: 1343
		wdDialogFormatPicture,
		// Token: 0x04000540 RID: 1344
		wdDialogToolsLanguage,
		// Token: 0x04000541 RID: 1345
		wdDialogFormatBordersAndShading,
		// Token: 0x04000542 RID: 1346
		wdDialogFormatDrawingObject = 960,
		// Token: 0x04000543 RID: 1347
		wdDialogFormatFrame = 190,
		// Token: 0x04000544 RID: 1348
		wdDialogFormatDropCap = 488,
		// Token: 0x04000545 RID: 1349
		wdDialogFormatBulletsAndNumbering = 824,
		// Token: 0x04000546 RID: 1350
		wdDialogToolsHyphenation = 195,
		// Token: 0x04000547 RID: 1351
		wdDialogToolsBulletsNumbers,
		// Token: 0x04000548 RID: 1352
		wdDialogToolsHighlightChanges,
		// Token: 0x04000549 RID: 1353
		wdDialogToolsAcceptRejectChanges = 506,
		// Token: 0x0400054A RID: 1354
		wdDialogToolsMergeDocuments = 435,
		// Token: 0x0400054B RID: 1355
		wdDialogToolsCompareDocuments = 198,
		// Token: 0x0400054C RID: 1356
		wdDialogTableSort,
		// Token: 0x0400054D RID: 1357
		wdDialogToolsCustomizeMenuBar = 615,
		// Token: 0x0400054E RID: 1358
		wdDialogToolsCustomize = 152,
		// Token: 0x0400054F RID: 1359
		wdDialogToolsCustomizeKeyboard = 432,
		// Token: 0x04000550 RID: 1360
		wdDialogToolsCustomizeMenus,
		// Token: 0x04000551 RID: 1361
		wdDialogListCommands = 723,
		// Token: 0x04000552 RID: 1362
		wdDialogToolsOptions = 974,
		// Token: 0x04000553 RID: 1363
		wdDialogToolsOptionsGeneral = 203,
		// Token: 0x04000554 RID: 1364
		wdDialogToolsAdvancedSettings = 206,
		// Token: 0x04000555 RID: 1365
		wdDialogToolsOptionsCompatibility = 525,
		// Token: 0x04000556 RID: 1366
		wdDialogToolsOptionsPrint = 208,
		// Token: 0x04000557 RID: 1367
		wdDialogToolsOptionsSave,
		// Token: 0x04000558 RID: 1368
		wdDialogToolsOptionsSpellingAndGrammar = 211,
		// Token: 0x04000559 RID: 1369
		wdDialogToolsSpellingAndGrammar = 828,
		// Token: 0x0400055A RID: 1370
		wdDialogToolsThesaurus = 194,
		// Token: 0x0400055B RID: 1371
		wdDialogToolsOptionsUserInfo = 213,
		// Token: 0x0400055C RID: 1372
		wdDialogToolsOptionsAutoFormat = 959,
		// Token: 0x0400055D RID: 1373
		wdDialogToolsOptionsTrackChanges = 386,
		// Token: 0x0400055E RID: 1374
		wdDialogToolsOptionsEdit = 224,
		// Token: 0x0400055F RID: 1375
		wdDialogToolsMacro = 215,
		// Token: 0x04000560 RID: 1376
		wdDialogInsertPageNumbers = 294,
		// Token: 0x04000561 RID: 1377
		wdDialogFormatPageNumber = 298,
		// Token: 0x04000562 RID: 1378
		wdDialogNoteOptions = 373,
		// Token: 0x04000563 RID: 1379
		wdDialogCopyFile = 300,
		// Token: 0x04000564 RID: 1380
		wdDialogFormatAddrFonts = 103,
		// Token: 0x04000565 RID: 1381
		wdDialogFormatRetAddrFonts = 221,
		// Token: 0x04000566 RID: 1382
		wdDialogToolsOptionsFileLocations = 225,
		// Token: 0x04000567 RID: 1383
		wdDialogToolsCreateDirectory = 833,
		// Token: 0x04000568 RID: 1384
		wdDialogUpdateTOC = 331,
		// Token: 0x04000569 RID: 1385
		wdDialogInsertFormField = 483,
		// Token: 0x0400056A RID: 1386
		wdDialogFormFieldOptions = 353,
		// Token: 0x0400056B RID: 1387
		wdDialogInsertCaption = 357,
		// Token: 0x0400056C RID: 1388
		wdDialogInsertAutoCaption = 359,
		// Token: 0x0400056D RID: 1389
		wdDialogInsertAddCaption = 402,
		// Token: 0x0400056E RID: 1390
		wdDialogInsertCaptionNumbering = 358,
		// Token: 0x0400056F RID: 1391
		wdDialogInsertCrossReference = 367,
		// Token: 0x04000570 RID: 1392
		wdDialogToolsManageFields = 631,
		// Token: 0x04000571 RID: 1393
		wdDialogToolsAutoManager = 915,
		// Token: 0x04000572 RID: 1394
		wdDialogToolsAutoCorrect = 378,
		// Token: 0x04000573 RID: 1395
		wdDialogToolsAutoCorrectExceptions = 762,
		// Token: 0x04000574 RID: 1396
		wdDialogConnect = 420,
		// Token: 0x04000575 RID: 1397
		wdDialogToolsOptionsBidi = 1029,
		// Token: 0x04000576 RID: 1398
		wdDialogToolsOptionsView = 204,
		// Token: 0x04000577 RID: 1399
		wdDialogInsertSubdocument = 583,
		// Token: 0x04000578 RID: 1400
		wdDialogFileRoutingSlip = 624,
		// Token: 0x04000579 RID: 1401
		wdDialogFontSubstitution = 581,
		// Token: 0x0400057A RID: 1402
		wdDialogEditCreatePublisher = 732,
		// Token: 0x0400057B RID: 1403
		wdDialogEditSubscribeTo,
		// Token: 0x0400057C RID: 1404
		wdDialogEditPublishOptions = 735,
		// Token: 0x0400057D RID: 1405
		wdDialogEditSubscribeOptions,
		// Token: 0x0400057E RID: 1406
		wdDialogToolsOptionsTypography = 739,
		// Token: 0x0400057F RID: 1407
		wdDialogToolsOptionsAutoFormatAsYouType = 778,
		// Token: 0x04000580 RID: 1408
		wdDialogControlRun = 235,
		// Token: 0x04000581 RID: 1409
		wdDialogFileVersions = 945,
		// Token: 0x04000582 RID: 1410
		wdDialogToolsAutoSummarize = 874,
		// Token: 0x04000583 RID: 1411
		wdDialogFileSaveVersion = 1007,
		// Token: 0x04000584 RID: 1412
		wdDialogWindowActivate = 220,
		// Token: 0x04000585 RID: 1413
		wdDialogToolsMacroRecord = 214,
		// Token: 0x04000586 RID: 1414
		wdDialogToolsRevisions = 197,
		// Token: 0x04000587 RID: 1415
		wdDialogEmailOptions = 863,
		// Token: 0x04000588 RID: 1416
		wdDialogWebOptions = 898,
		// Token: 0x04000589 RID: 1417
		wdDialogFitText = 983,
		// Token: 0x0400058A RID: 1418
		wdDialogPhoneticGuide = 986,
		// Token: 0x0400058B RID: 1419
		wdDialogHorizontalInVertical = 1160,
		// Token: 0x0400058C RID: 1420
		wdDialogTwoLinesInOne,
		// Token: 0x0400058D RID: 1421
		wdDialogFormatEncloseCharacters,
		// Token: 0x0400058E RID: 1422
		wdDialogFormatTheme = 855,
		// Token: 0x0400058F RID: 1423
		wdDialogTCSCTranslator = 1156
	}
}
