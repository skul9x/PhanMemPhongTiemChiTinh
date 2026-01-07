using System;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000062 RID: 98
	public enum WdWordDialog
	{
		// Token: 0x04000582 RID: 1410
		wdDialogHelpAbout = 9,
		// Token: 0x04000583 RID: 1411
		wdDialogHelpWordPerfectHelp,
		// Token: 0x04000584 RID: 1412
		wdDialogDocumentStatistics = 78,
		// Token: 0x04000585 RID: 1413
		wdDialogFileNew,
		// Token: 0x04000586 RID: 1414
		wdDialogFileOpen,
		// Token: 0x04000587 RID: 1415
		wdDialogMailMergeOpenDataSource,
		// Token: 0x04000588 RID: 1416
		wdDialogMailMergeOpenHeaderSource,
		// Token: 0x04000589 RID: 1417
		wdDialogFileSaveAs = 84,
		// Token: 0x0400058A RID: 1418
		wdDialogFileSummaryInfo = 86,
		// Token: 0x0400058B RID: 1419
		wdDialogToolsTemplates,
		// Token: 0x0400058C RID: 1420
		wdDialogFilePrint,
		// Token: 0x0400058D RID: 1421
		wdDialogFilePrintSetup = 97,
		// Token: 0x0400058E RID: 1422
		wdDialogFileFind = 99,
		// Token: 0x0400058F RID: 1423
		wdDialogFormatAddrFonts = 103,
		// Token: 0x04000590 RID: 1424
		wdDialogEditPasteSpecial = 111,
		// Token: 0x04000591 RID: 1425
		wdDialogEditFind,
		// Token: 0x04000592 RID: 1426
		wdDialogEditReplace = 117,
		// Token: 0x04000593 RID: 1427
		wdDialogEditStyle = 120,
		// Token: 0x04000594 RID: 1428
		wdDialogEditLinks = 124,
		// Token: 0x04000595 RID: 1429
		wdDialogEditObject,
		// Token: 0x04000596 RID: 1430
		wdDialogTableToText = 128,
		// Token: 0x04000597 RID: 1431
		wdDialogTextToTable = 127,
		// Token: 0x04000598 RID: 1432
		wdDialogTableInsertTable = 129,
		// Token: 0x04000599 RID: 1433
		wdDialogTableInsertCells,
		// Token: 0x0400059A RID: 1434
		wdDialogTableInsertRow,
		// Token: 0x0400059B RID: 1435
		wdDialogTableDeleteCells = 133,
		// Token: 0x0400059C RID: 1436
		wdDialogTableSplitCells = 137,
		// Token: 0x0400059D RID: 1437
		wdDialogTableRowHeight = 142,
		// Token: 0x0400059E RID: 1438
		wdDialogTableColumnWidth,
		// Token: 0x0400059F RID: 1439
		wdDialogToolsCustomize = 152,
		// Token: 0x040005A0 RID: 1440
		wdDialogInsertBreak = 159,
		// Token: 0x040005A1 RID: 1441
		wdDialogInsertSymbol = 162,
		// Token: 0x040005A2 RID: 1442
		wdDialogInsertPicture,
		// Token: 0x040005A3 RID: 1443
		wdDialogInsertFile,
		// Token: 0x040005A4 RID: 1444
		wdDialogInsertDateTime,
		// Token: 0x040005A5 RID: 1445
		wdDialogInsertField,
		// Token: 0x040005A6 RID: 1446
		wdDialogInsertMergeField,
		// Token: 0x040005A7 RID: 1447
		wdDialogInsertBookmark,
		// Token: 0x040005A8 RID: 1448
		wdDialogMarkIndexEntry,
		// Token: 0x040005A9 RID: 1449
		wdDialogInsertIndex,
		// Token: 0x040005AA RID: 1450
		wdDialogInsertTableOfContents,
		// Token: 0x040005AB RID: 1451
		wdDialogInsertObject,
		// Token: 0x040005AC RID: 1452
		wdDialogToolsCreateEnvelope,
		// Token: 0x040005AD RID: 1453
		wdDialogFormatFont,
		// Token: 0x040005AE RID: 1454
		wdDialogFormatParagraph,
		// Token: 0x040005AF RID: 1455
		wdDialogFormatSectionLayout,
		// Token: 0x040005B0 RID: 1456
		wdDialogFormatColumns,
		// Token: 0x040005B1 RID: 1457
		wdDialogFileDocumentLayout,
		// Token: 0x040005B2 RID: 1458
		wdDialogFilePageSetup = 178,
		// Token: 0x040005B3 RID: 1459
		wdDialogFormatTabs,
		// Token: 0x040005B4 RID: 1460
		wdDialogFormatStyle,
		// Token: 0x040005B5 RID: 1461
		wdDialogFormatDefineStyleFont,
		// Token: 0x040005B6 RID: 1462
		wdDialogFormatDefineStylePara,
		// Token: 0x040005B7 RID: 1463
		wdDialogFormatDefineStyleTabs,
		// Token: 0x040005B8 RID: 1464
		wdDialogFormatDefineStyleFrame,
		// Token: 0x040005B9 RID: 1465
		wdDialogFormatDefineStyleBorders,
		// Token: 0x040005BA RID: 1466
		wdDialogFormatDefineStyleLang,
		// Token: 0x040005BB RID: 1467
		wdDialogFormatPicture,
		// Token: 0x040005BC RID: 1468
		wdDialogToolsLanguage,
		// Token: 0x040005BD RID: 1469
		wdDialogFormatBordersAndShading,
		// Token: 0x040005BE RID: 1470
		wdDialogFormatFrame,
		// Token: 0x040005BF RID: 1471
		wdDialogToolsThesaurus = 194,
		// Token: 0x040005C0 RID: 1472
		wdDialogToolsHyphenation,
		// Token: 0x040005C1 RID: 1473
		wdDialogToolsBulletsNumbers,
		// Token: 0x040005C2 RID: 1474
		wdDialogToolsHighlightChanges,
		// Token: 0x040005C3 RID: 1475
		wdDialogToolsRevisions = 197,
		// Token: 0x040005C4 RID: 1476
		wdDialogToolsCompareDocuments,
		// Token: 0x040005C5 RID: 1477
		wdDialogTableSort,
		// Token: 0x040005C6 RID: 1478
		wdDialogToolsOptionsGeneral = 203,
		// Token: 0x040005C7 RID: 1479
		wdDialogToolsOptionsView,
		// Token: 0x040005C8 RID: 1480
		wdDialogToolsAdvancedSettings = 206,
		// Token: 0x040005C9 RID: 1481
		wdDialogToolsOptionsPrint = 208,
		// Token: 0x040005CA RID: 1482
		wdDialogToolsOptionsSave,
		// Token: 0x040005CB RID: 1483
		wdDialogToolsOptionsSpellingAndGrammar = 211,
		// Token: 0x040005CC RID: 1484
		wdDialogToolsOptionsUserInfo = 213,
		// Token: 0x040005CD RID: 1485
		wdDialogToolsMacroRecord,
		// Token: 0x040005CE RID: 1486
		wdDialogToolsMacro,
		// Token: 0x040005CF RID: 1487
		wdDialogWindowActivate = 220,
		// Token: 0x040005D0 RID: 1488
		wdDialogFormatRetAddrFonts,
		// Token: 0x040005D1 RID: 1489
		wdDialogOrganizer,
		// Token: 0x040005D2 RID: 1490
		wdDialogToolsOptionsEdit = 224,
		// Token: 0x040005D3 RID: 1491
		wdDialogToolsOptionsFileLocations,
		// Token: 0x040005D4 RID: 1492
		wdDialogToolsWordCount = 228,
		// Token: 0x040005D5 RID: 1493
		wdDialogControlRun = 235,
		// Token: 0x040005D6 RID: 1494
		wdDialogInsertPageNumbers = 294,
		// Token: 0x040005D7 RID: 1495
		wdDialogFormatPageNumber = 298,
		// Token: 0x040005D8 RID: 1496
		wdDialogCopyFile = 300,
		// Token: 0x040005D9 RID: 1497
		wdDialogFormatChangeCase = 322,
		// Token: 0x040005DA RID: 1498
		wdDialogUpdateTOC = 331,
		// Token: 0x040005DB RID: 1499
		wdDialogInsertDatabase = 341,
		// Token: 0x040005DC RID: 1500
		wdDialogTableFormula = 348,
		// Token: 0x040005DD RID: 1501
		wdDialogFormFieldOptions = 353,
		// Token: 0x040005DE RID: 1502
		wdDialogInsertCaption = 357,
		// Token: 0x040005DF RID: 1503
		wdDialogInsertCaptionNumbering,
		// Token: 0x040005E0 RID: 1504
		wdDialogInsertAutoCaption,
		// Token: 0x040005E1 RID: 1505
		wdDialogFormFieldHelp = 361,
		// Token: 0x040005E2 RID: 1506
		wdDialogInsertCrossReference = 367,
		// Token: 0x040005E3 RID: 1507
		wdDialogInsertFootnote = 370,
		// Token: 0x040005E4 RID: 1508
		wdDialogNoteOptions = 373,
		// Token: 0x040005E5 RID: 1509
		wdDialogToolsAutoCorrect = 378,
		// Token: 0x040005E6 RID: 1510
		wdDialogToolsOptionsTrackChanges = 386,
		// Token: 0x040005E7 RID: 1511
		wdDialogConvertObject = 392,
		// Token: 0x040005E8 RID: 1512
		wdDialogInsertAddCaption = 402,
		// Token: 0x040005E9 RID: 1513
		wdDialogConnect = 420,
		// Token: 0x040005EA RID: 1514
		wdDialogToolsCustomizeKeyboard = 432,
		// Token: 0x040005EB RID: 1515
		wdDialogToolsCustomizeMenus,
		// Token: 0x040005EC RID: 1516
		wdDialogToolsMergeDocuments = 435,
		// Token: 0x040005ED RID: 1517
		wdDialogMarkTableOfContentsEntry = 442,
		// Token: 0x040005EE RID: 1518
		wdDialogFileMacPageSetupGX = 444,
		// Token: 0x040005EF RID: 1519
		wdDialogFilePrintOneCopy,
		// Token: 0x040005F0 RID: 1520
		wdDialogEditFrame = 458,
		// Token: 0x040005F1 RID: 1521
		wdDialogMarkCitation = 463,
		// Token: 0x040005F2 RID: 1522
		wdDialogTableOfContentsOptions = 470,
		// Token: 0x040005F3 RID: 1523
		wdDialogInsertTableOfAuthorities,
		// Token: 0x040005F4 RID: 1524
		wdDialogInsertTableOfFigures,
		// Token: 0x040005F5 RID: 1525
		wdDialogInsertIndexAndTables,
		// Token: 0x040005F6 RID: 1526
		wdDialogInsertFormField = 483,
		// Token: 0x040005F7 RID: 1527
		wdDialogFormatDropCap = 488,
		// Token: 0x040005F8 RID: 1528
		wdDialogToolsCreateLabels,
		// Token: 0x040005F9 RID: 1529
		wdDialogToolsProtectDocument = 503,
		// Token: 0x040005FA RID: 1530
		wdDialogFormatStyleGallery = 505,
		// Token: 0x040005FB RID: 1531
		wdDialogToolsAcceptRejectChanges,
		// Token: 0x040005FC RID: 1532
		wdDialogHelpWordPerfectHelpOptions = 511,
		// Token: 0x040005FD RID: 1533
		wdDialogToolsUnprotectDocument = 521,
		// Token: 0x040005FE RID: 1534
		wdDialogToolsOptionsCompatibility = 525,
		// Token: 0x040005FF RID: 1535
		wdDialogTableOfCaptionsOptions = 551,
		// Token: 0x04000600 RID: 1536
		wdDialogTableAutoFormat = 563,
		// Token: 0x04000601 RID: 1537
		wdDialogMailMergeFindRecord = 569,
		// Token: 0x04000602 RID: 1538
		wdDialogReviewAfmtRevisions,
		// Token: 0x04000603 RID: 1539
		wdDialogViewZoom = 577,
		// Token: 0x04000604 RID: 1540
		wdDialogToolsProtectSection,
		// Token: 0x04000605 RID: 1541
		wdDialogFontSubstitution = 581,
		// Token: 0x04000606 RID: 1542
		wdDialogInsertSubdocument = 583,
		// Token: 0x04000607 RID: 1543
		wdDialogNewToolbar = 586,
		// Token: 0x04000608 RID: 1544
		wdDialogToolsEnvelopesAndLabels = 607,
		// Token: 0x04000609 RID: 1545
		wdDialogFormatCallout = 610,
		// Token: 0x0400060A RID: 1546
		wdDialogTableFormatCell = 612,
		// Token: 0x0400060B RID: 1547
		wdDialogToolsCustomizeMenuBar = 615,
		// Token: 0x0400060C RID: 1548
		wdDialogFileRoutingSlip = 624,
		// Token: 0x0400060D RID: 1549
		wdDialogEditTOACategory,
		// Token: 0x0400060E RID: 1550
		wdDialogToolsManageFields = 631,
		// Token: 0x0400060F RID: 1551
		wdDialogDrawSnapToGrid = 633,
		// Token: 0x04000610 RID: 1552
		wdDialogDrawAlign,
		// Token: 0x04000611 RID: 1553
		wdDialogMailMergeCreateDataSource = 642,
		// Token: 0x04000612 RID: 1554
		wdDialogMailMergeCreateHeaderSource,
		// Token: 0x04000613 RID: 1555
		wdDialogMailMerge = 676,
		// Token: 0x04000614 RID: 1556
		wdDialogMailMergeCheck,
		// Token: 0x04000615 RID: 1557
		wdDialogMailMergeHelper = 680,
		// Token: 0x04000616 RID: 1558
		wdDialogMailMergeQueryOptions,
		// Token: 0x04000617 RID: 1559
		wdDialogFileMacPageSetup = 685,
		// Token: 0x04000618 RID: 1560
		wdDialogListCommands = 723,
		// Token: 0x04000619 RID: 1561
		wdDialogEditCreatePublisher = 732,
		// Token: 0x0400061A RID: 1562
		wdDialogEditSubscribeTo,
		// Token: 0x0400061B RID: 1563
		wdDialogEditPublishOptions = 735,
		// Token: 0x0400061C RID: 1564
		wdDialogEditSubscribeOptions,
		// Token: 0x0400061D RID: 1565
		wdDialogFileMacCustomPageSetupGX,
		// Token: 0x0400061E RID: 1566
		wdDialogToolsOptionsTypography = 739,
		// Token: 0x0400061F RID: 1567
		wdDialogToolsAutoCorrectExceptions = 762,
		// Token: 0x04000620 RID: 1568
		wdDialogToolsOptionsAutoFormatAsYouType = 778,
		// Token: 0x04000621 RID: 1569
		wdDialogMailMergeUseAddressBook,
		// Token: 0x04000622 RID: 1570
		wdDialogToolsHangulHanjaConversion = 784,
		// Token: 0x04000623 RID: 1571
		wdDialogToolsOptionsFuzzy = 790,
		// Token: 0x04000624 RID: 1572
		wdDialogEditGoToOld = 811,
		// Token: 0x04000625 RID: 1573
		wdDialogInsertNumber,
		// Token: 0x04000626 RID: 1574
		wdDialogLetterWizard = 821,
		// Token: 0x04000627 RID: 1575
		wdDialogFormatBulletsAndNumbering = 824,
		// Token: 0x04000628 RID: 1576
		wdDialogToolsSpellingAndGrammar = 828,
		// Token: 0x04000629 RID: 1577
		wdDialogToolsCreateDirectory = 833,
		// Token: 0x0400062A RID: 1578
		wdDialogTableWrapping = 854,
		// Token: 0x0400062B RID: 1579
		wdDialogFormatTheme,
		// Token: 0x0400062C RID: 1580
		wdDialogTableProperties = 861,
		// Token: 0x0400062D RID: 1581
		wdDialogEmailOptions = 863,
		// Token: 0x0400062E RID: 1582
		wdDialogCreateAutoText = 872,
		// Token: 0x0400062F RID: 1583
		wdDialogToolsAutoSummarize = 874,
		// Token: 0x04000630 RID: 1584
		wdDialogToolsGrammarSettings = 885,
		// Token: 0x04000631 RID: 1585
		wdDialogEditGoTo = 896,
		// Token: 0x04000632 RID: 1586
		wdDialogWebOptions = 898,
		// Token: 0x04000633 RID: 1587
		wdDialogInsertHyperlink = 925,
		// Token: 0x04000634 RID: 1588
		wdDialogToolsAutoManager = 915,
		// Token: 0x04000635 RID: 1589
		wdDialogFileVersions = 945,
		// Token: 0x04000636 RID: 1590
		wdDialogToolsOptionsAutoFormat = 959,
		// Token: 0x04000637 RID: 1591
		wdDialogFormatDrawingObject,
		// Token: 0x04000638 RID: 1592
		wdDialogToolsOptions = 974,
		// Token: 0x04000639 RID: 1593
		wdDialogFitText = 983,
		// Token: 0x0400063A RID: 1594
		wdDialogEditAutoText = 985,
		// Token: 0x0400063B RID: 1595
		wdDialogPhoneticGuide,
		// Token: 0x0400063C RID: 1596
		wdDialogToolsDictionary = 989,
		// Token: 0x0400063D RID: 1597
		wdDialogFileSaveVersion = 1007,
		// Token: 0x0400063E RID: 1598
		wdDialogToolsOptionsBidi = 1029,
		// Token: 0x0400063F RID: 1599
		wdDialogFrameSetProperties = 1074,
		// Token: 0x04000640 RID: 1600
		wdDialogTableTableOptions = 1080,
		// Token: 0x04000641 RID: 1601
		wdDialogTableCellOptions,
		// Token: 0x04000642 RID: 1602
		wdDialogIMESetDefault = 1094,
		// Token: 0x04000643 RID: 1603
		wdDialogTCSCTranslator = 1156,
		// Token: 0x04000644 RID: 1604
		wdDialogHorizontalInVertical = 1160,
		// Token: 0x04000645 RID: 1605
		wdDialogTwoLinesInOne,
		// Token: 0x04000646 RID: 1606
		wdDialogFormatEncloseCharacters,
		// Token: 0x04000647 RID: 1607
		wdDialogConsistencyChecker = 1121,
		// Token: 0x04000648 RID: 1608
		wdDialogToolsOptionsSmartTag = 1395,
		// Token: 0x04000649 RID: 1609
		wdDialogFormatStylesCustom = 1248,
		// Token: 0x0400064A RID: 1610
		wdDialogCSSLinks = 1261,
		// Token: 0x0400064B RID: 1611
		wdDialogInsertWebComponent = 1324,
		// Token: 0x0400064C RID: 1612
		wdDialogToolsOptionsEditCopyPaste = 1356,
		// Token: 0x0400064D RID: 1613
		wdDialogToolsOptionsSecurity = 1361,
		// Token: 0x0400064E RID: 1614
		wdDialogSearch = 1363,
		// Token: 0x0400064F RID: 1615
		wdDialogShowRepairs = 1381,
		// Token: 0x04000650 RID: 1616
		wdDialogMailMergeInsertAsk = 4047,
		// Token: 0x04000651 RID: 1617
		wdDialogMailMergeInsertFillIn,
		// Token: 0x04000652 RID: 1618
		wdDialogMailMergeInsertIf,
		// Token: 0x04000653 RID: 1619
		wdDialogMailMergeInsertNextIf = 4053,
		// Token: 0x04000654 RID: 1620
		wdDialogMailMergeInsertSet,
		// Token: 0x04000655 RID: 1621
		wdDialogMailMergeInsertSkipIf,
		// Token: 0x04000656 RID: 1622
		wdDialogMailMergeFieldMapping = 1304,
		// Token: 0x04000657 RID: 1623
		wdDialogMailMergeInsertAddressBlock,
		// Token: 0x04000658 RID: 1624
		wdDialogMailMergeInsertGreetingLine,
		// Token: 0x04000659 RID: 1625
		wdDialogMailMergeInsertFields,
		// Token: 0x0400065A RID: 1626
		wdDialogMailMergeRecipients,
		// Token: 0x0400065B RID: 1627
		wdDialogMailMergeFindRecipient = 1326,
		// Token: 0x0400065C RID: 1628
		wdDialogMailMergeSetDocumentType = 1339,
		// Token: 0x0400065D RID: 1629
		wdDialogLabelOptions = 1367,
		// Token: 0x0400065E RID: 1630
		wdDialogXMLElementAttributes = 1460,
		// Token: 0x0400065F RID: 1631
		wdDialogSchemaLibrary = 1417,
		// Token: 0x04000660 RID: 1632
		wdDialogPermission = 1469,
		// Token: 0x04000661 RID: 1633
		wdDialogMyPermission = 1437,
		// Token: 0x04000662 RID: 1634
		wdDialogXMLOptions = 1425,
		// Token: 0x04000663 RID: 1635
		wdDialogFormattingRestrictions = 1427,
		// Token: 0x04000664 RID: 1636
		wdDialogSourceManager = 1920,
		// Token: 0x04000665 RID: 1637
		wdDialogCreateSource = 1922,
		// Token: 0x04000666 RID: 1638
		wdDialogDocumentInspector = 1482,
		// Token: 0x04000667 RID: 1639
		wdDialogStyleManagement = 1948,
		// Token: 0x04000668 RID: 1640
		wdDialogInsertSource = 2120,
		// Token: 0x04000669 RID: 1641
		wdDialogOMathRecognizedFunctions = 2165,
		// Token: 0x0400066A RID: 1642
		wdDialogInsertPlaceholder = 2348,
		// Token: 0x0400066B RID: 1643
		wdDialogBuildingBlockOrganizer = 2067,
		// Token: 0x0400066C RID: 1644
		wdDialogContentControlProperties = 2394,
		// Token: 0x0400066D RID: 1645
		wdDialogCompatibilityChecker = 2439,
		// Token: 0x0400066E RID: 1646
		wdDialogExportAsFixedFormat = 2349,
		// Token: 0x0400066F RID: 1647
		wdDialogFileNew2007 = 1116
	}
}
