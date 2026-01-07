using System;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000060 RID: 96
	public enum WdWordDialogTab
	{
		// Token: 0x04000527 RID: 1319
		wdDialogToolsOptionsTabView = 204,
		// Token: 0x04000528 RID: 1320
		wdDialogToolsOptionsTabGeneral = 203,
		// Token: 0x04000529 RID: 1321
		wdDialogToolsOptionsTabEdit = 224,
		// Token: 0x0400052A RID: 1322
		wdDialogToolsOptionsTabPrint = 208,
		// Token: 0x0400052B RID: 1323
		wdDialogToolsOptionsTabSave,
		// Token: 0x0400052C RID: 1324
		wdDialogToolsOptionsTabProofread = 211,
		// Token: 0x0400052D RID: 1325
		wdDialogToolsOptionsTabTrackChanges = 386,
		// Token: 0x0400052E RID: 1326
		wdDialogToolsOptionsTabUserInfo = 213,
		// Token: 0x0400052F RID: 1327
		wdDialogToolsOptionsTabCompatibility = 525,
		// Token: 0x04000530 RID: 1328
		wdDialogToolsOptionsTabTypography = 739,
		// Token: 0x04000531 RID: 1329
		wdDialogToolsOptionsTabFileLocations = 225,
		// Token: 0x04000532 RID: 1330
		wdDialogToolsOptionsTabFuzzy = 790,
		// Token: 0x04000533 RID: 1331
		wdDialogToolsOptionsTabHangulHanjaConversion = 786,
		// Token: 0x04000534 RID: 1332
		wdDialogToolsOptionsTabBidi = 1029,
		// Token: 0x04000535 RID: 1333
		wdDialogToolsOptionsTabSecurity = 1361,
		// Token: 0x04000536 RID: 1334
		wdDialogFilePageSetupTabMargins = 150000,
		// Token: 0x04000537 RID: 1335
		wdDialogFilePageSetupTabPaper,
		// Token: 0x04000538 RID: 1336
		wdDialogFilePageSetupTabLayout = 150003,
		// Token: 0x04000539 RID: 1337
		wdDialogFilePageSetupTabCharsLines,
		// Token: 0x0400053A RID: 1338
		wdDialogInsertSymbolTabSymbols = 200000,
		// Token: 0x0400053B RID: 1339
		wdDialogInsertSymbolTabSpecialCharacters,
		// Token: 0x0400053C RID: 1340
		wdDialogNoteOptionsTabAllFootnotes = 300000,
		// Token: 0x0400053D RID: 1341
		wdDialogNoteOptionsTabAllEndnotes,
		// Token: 0x0400053E RID: 1342
		wdDialogInsertIndexAndTablesTabIndex = 400000,
		// Token: 0x0400053F RID: 1343
		wdDialogInsertIndexAndTablesTabTableOfContents,
		// Token: 0x04000540 RID: 1344
		wdDialogInsertIndexAndTablesTabTableOfFigures,
		// Token: 0x04000541 RID: 1345
		wdDialogInsertIndexAndTablesTabTableOfAuthorities,
		// Token: 0x04000542 RID: 1346
		wdDialogOrganizerTabStyles = 500000,
		// Token: 0x04000543 RID: 1347
		wdDialogOrganizerTabAutoText,
		// Token: 0x04000544 RID: 1348
		wdDialogOrganizerTabCommandBars,
		// Token: 0x04000545 RID: 1349
		wdDialogOrganizerTabMacros,
		// Token: 0x04000546 RID: 1350
		wdDialogFormatFontTabFont = 600000,
		// Token: 0x04000547 RID: 1351
		wdDialogFormatFontTabCharacterSpacing,
		// Token: 0x04000548 RID: 1352
		wdDialogFormatFontTabAnimation,
		// Token: 0x04000549 RID: 1353
		wdDialogFormatBordersAndShadingTabBorders = 700000,
		// Token: 0x0400054A RID: 1354
		wdDialogFormatBordersAndShadingTabPageBorder,
		// Token: 0x0400054B RID: 1355
		wdDialogFormatBordersAndShadingTabShading,
		// Token: 0x0400054C RID: 1356
		wdDialogToolsEnvelopesAndLabelsTabEnvelopes = 800000,
		// Token: 0x0400054D RID: 1357
		wdDialogToolsEnvelopesAndLabelsTabLabels,
		// Token: 0x0400054E RID: 1358
		wdDialogFormatParagraphTabIndentsAndSpacing = 1000000,
		// Token: 0x0400054F RID: 1359
		wdDialogFormatParagraphTabTextFlow,
		// Token: 0x04000550 RID: 1360
		wdDialogFormatParagraphTabTeisai,
		// Token: 0x04000551 RID: 1361
		wdDialogFormatDrawingObjectTabColorsAndLines = 1200000,
		// Token: 0x04000552 RID: 1362
		wdDialogFormatDrawingObjectTabSize,
		// Token: 0x04000553 RID: 1363
		wdDialogFormatDrawingObjectTabPosition,
		// Token: 0x04000554 RID: 1364
		wdDialogFormatDrawingObjectTabWrapping,
		// Token: 0x04000555 RID: 1365
		wdDialogFormatDrawingObjectTabPicture,
		// Token: 0x04000556 RID: 1366
		wdDialogFormatDrawingObjectTabTextbox,
		// Token: 0x04000557 RID: 1367
		wdDialogFormatDrawingObjectTabWeb,
		// Token: 0x04000558 RID: 1368
		wdDialogFormatDrawingObjectTabHR,
		// Token: 0x04000559 RID: 1369
		wdDialogToolsAutoCorrectExceptionsTabFirstLetter = 1400000,
		// Token: 0x0400055A RID: 1370
		wdDialogToolsAutoCorrectExceptionsTabInitialCaps,
		// Token: 0x0400055B RID: 1371
		wdDialogToolsAutoCorrectExceptionsTabHangulAndAlphabet,
		// Token: 0x0400055C RID: 1372
		wdDialogToolsAutoCorrectExceptionsTabIac,
		// Token: 0x0400055D RID: 1373
		wdDialogFormatBulletsAndNumberingTabBulleted = 1500000,
		// Token: 0x0400055E RID: 1374
		wdDialogFormatBulletsAndNumberingTabNumbered,
		// Token: 0x0400055F RID: 1375
		wdDialogFormatBulletsAndNumberingTabOutlineNumbered,
		// Token: 0x04000560 RID: 1376
		wdDialogLetterWizardTabLetterFormat = 1600000,
		// Token: 0x04000561 RID: 1377
		wdDialogLetterWizardTabRecipientInfo,
		// Token: 0x04000562 RID: 1378
		wdDialogLetterWizardTabOtherElements,
		// Token: 0x04000563 RID: 1379
		wdDialogLetterWizardTabSenderInfo,
		// Token: 0x04000564 RID: 1380
		wdDialogToolsAutoManagerTabAutoCorrect = 1700000,
		// Token: 0x04000565 RID: 1381
		wdDialogToolsAutoManagerTabAutoFormatAsYouType,
		// Token: 0x04000566 RID: 1382
		wdDialogToolsAutoManagerTabAutoText,
		// Token: 0x04000567 RID: 1383
		wdDialogToolsAutoManagerTabAutoFormat,
		// Token: 0x04000568 RID: 1384
		wdDialogToolsAutoManagerTabSmartTags,
		// Token: 0x04000569 RID: 1385
		wdDialogTablePropertiesTabTable = 1800000,
		// Token: 0x0400056A RID: 1386
		wdDialogTablePropertiesTabRow,
		// Token: 0x0400056B RID: 1387
		wdDialogTablePropertiesTabColumn,
		// Token: 0x0400056C RID: 1388
		wdDialogTablePropertiesTabCell,
		// Token: 0x0400056D RID: 1389
		wdDialogEmailOptionsTabSignature = 1900000,
		// Token: 0x0400056E RID: 1390
		wdDialogEmailOptionsTabStationary,
		// Token: 0x0400056F RID: 1391
		wdDialogEmailOptionsTabQuoting,
		// Token: 0x04000570 RID: 1392
		wdDialogWebOptionsBrowsers = 2000000,
		// Token: 0x04000571 RID: 1393
		wdDialogWebOptionsGeneral = 2000000,
		// Token: 0x04000572 RID: 1394
		wdDialogWebOptionsFiles,
		// Token: 0x04000573 RID: 1395
		wdDialogWebOptionsPictures,
		// Token: 0x04000574 RID: 1396
		wdDialogWebOptionsEncoding,
		// Token: 0x04000575 RID: 1397
		wdDialogWebOptionsFonts,
		// Token: 0x04000576 RID: 1398
		wdDialogToolsOptionsTabAcetate = 1266,
		// Token: 0x04000577 RID: 1399
		wdDialogTemplates = 2100000,
		// Token: 0x04000578 RID: 1400
		wdDialogTemplatesXMLSchema,
		// Token: 0x04000579 RID: 1401
		wdDialogTemplatesXMLExpansionPacks,
		// Token: 0x0400057A RID: 1402
		wdDialogTemplatesLinkedCSS,
		// Token: 0x0400057B RID: 1403
		wdDialogStyleManagementTabEdit = 2200000,
		// Token: 0x0400057C RID: 1404
		wdDialogStyleManagementTabRecommend,
		// Token: 0x0400057D RID: 1405
		wdDialogStyleManagementTabRestrict
	}
}
