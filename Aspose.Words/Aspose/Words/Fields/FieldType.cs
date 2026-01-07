using System;

namespace Aspose.Words.Fields
{
	// Token: 0x0200004B RID: 75
	public enum FieldType
	{
		// Token: 0x040002AB RID: 683
		FieldNone,
		// Token: 0x040002AC RID: 684
		FieldCannotParse,
		// Token: 0x040002AD RID: 685
		FieldAddin = 81,
		// Token: 0x040002AE RID: 686
		FieldAddressBlock = 93,
		// Token: 0x040002AF RID: 687
		FieldAdvance = 84,
		// Token: 0x040002B0 RID: 688
		FieldAsk = 38,
		// Token: 0x040002B1 RID: 689
		FieldAuthor = 17,
		// Token: 0x040002B2 RID: 690
		FieldAutoNum = 54,
		// Token: 0x040002B3 RID: 691
		FieldAutoNumLegal = 53,
		// Token: 0x040002B4 RID: 692
		FieldAutoNumOutline = 52,
		// Token: 0x040002B5 RID: 693
		FieldAutoText = 79,
		// Token: 0x040002B6 RID: 694
		FieldAutoTextList = 89,
		// Token: 0x040002B7 RID: 695
		FieldBarCode = 63,
		// Token: 0x040002B8 RID: 696
		FieldBidiOutline = 92,
		// Token: 0x040002B9 RID: 697
		FieldComments = 19,
		// Token: 0x040002BA RID: 698
		FieldCompare = 80,
		// Token: 0x040002BB RID: 699
		FieldCreateDate = 21,
		// Token: 0x040002BC RID: 700
		FieldData = 40,
		// Token: 0x040002BD RID: 701
		FieldDatabase = 78,
		// Token: 0x040002BE RID: 702
		FieldDate = 31,
		// Token: 0x040002BF RID: 703
		FieldDDE = 45,
		// Token: 0x040002C0 RID: 704
		FieldDDEAuto,
		// Token: 0x040002C1 RID: 705
		FieldDocProperty = 85,
		// Token: 0x040002C2 RID: 706
		FieldDocVariable = 64,
		// Token: 0x040002C3 RID: 707
		FieldEditTime = 25,
		// Token: 0x040002C4 RID: 708
		FieldEmbed = 58,
		// Token: 0x040002C5 RID: 709
		FieldEquation = 49,
		// Token: 0x040002C6 RID: 710
		FieldFileName = 29,
		// Token: 0x040002C7 RID: 711
		FieldFileSize = 69,
		// Token: 0x040002C8 RID: 712
		FieldFillIn = 39,
		// Token: 0x040002C9 RID: 713
		FieldFootnoteRef = 5,
		// Token: 0x040002CA RID: 714
		FieldFormCheckBox = 71,
		// Token: 0x040002CB RID: 715
		FieldFormDropDown = 83,
		// Token: 0x040002CC RID: 716
		FieldFormTextInput = 70,
		// Token: 0x040002CD RID: 717
		FieldFormula = 34,
		// Token: 0x040002CE RID: 718
		FieldGreetingLine = 94,
		// Token: 0x040002CF RID: 719
		FieldGlossary = 47,
		// Token: 0x040002D0 RID: 720
		FieldGoToButton = 50,
		// Token: 0x040002D1 RID: 721
		FieldHTMLActiveX = 91,
		// Token: 0x040002D2 RID: 722
		FieldHyperlink = 88,
		// Token: 0x040002D3 RID: 723
		FieldIf = 7,
		// Token: 0x040002D4 RID: 724
		FieldInclude = 36,
		// Token: 0x040002D5 RID: 725
		FieldIncludePicture = 67,
		// Token: 0x040002D6 RID: 726
		FieldIncludeText,
		// Token: 0x040002D7 RID: 727
		FieldIndex = 8,
		// Token: 0x040002D8 RID: 728
		FieldIndexEntry = 4,
		// Token: 0x040002D9 RID: 729
		FieldInfo = 14,
		// Token: 0x040002DA RID: 730
		FieldImport = 55,
		// Token: 0x040002DB RID: 731
		FieldKeyword = 18,
		// Token: 0x040002DC RID: 732
		FieldLastSavedBy = 20,
		// Token: 0x040002DD RID: 733
		FieldLink = 56,
		// Token: 0x040002DE RID: 734
		FieldListNum = 90,
		// Token: 0x040002DF RID: 735
		FieldMacroButton = 51,
		// Token: 0x040002E0 RID: 736
		FieldMergeField = 59,
		// Token: 0x040002E1 RID: 737
		FieldMergeRec = 44,
		// Token: 0x040002E2 RID: 738
		FieldMergeSeq = 75,
		// Token: 0x040002E3 RID: 739
		FieldNext = 41,
		// Token: 0x040002E4 RID: 740
		FieldNextIf,
		// Token: 0x040002E5 RID: 741
		FieldNoteRef = 72,
		// Token: 0x040002E6 RID: 742
		FieldNumChars = 28,
		// Token: 0x040002E7 RID: 743
		FieldNumPages = 26,
		// Token: 0x040002E8 RID: 744
		FieldNumWords,
		// Token: 0x040002E9 RID: 745
		FieldOCX = 87,
		// Token: 0x040002EA RID: 746
		FieldPage = 33,
		// Token: 0x040002EB RID: 747
		FieldPageRef = 37,
		// Token: 0x040002EC RID: 748
		FieldPrint = 48,
		// Token: 0x040002ED RID: 749
		FieldPrintDate = 23,
		// Token: 0x040002EE RID: 750
		FieldPrivate = 77,
		// Token: 0x040002EF RID: 751
		FieldQuote = 35,
		// Token: 0x040002F0 RID: 752
		FieldRef = 3,
		// Token: 0x040002F1 RID: 753
		FieldRefNoKeyword = 2,
		// Token: 0x040002F2 RID: 754
		FieldRefDoc = 11,
		// Token: 0x040002F3 RID: 755
		FieldRevisionNum = 24,
		// Token: 0x040002F4 RID: 756
		FieldSaveDate = 22,
		// Token: 0x040002F5 RID: 757
		FieldSection = 65,
		// Token: 0x040002F6 RID: 758
		FieldSectionPages,
		// Token: 0x040002F7 RID: 759
		FieldSequence = 12,
		// Token: 0x040002F8 RID: 760
		FieldSet = 6,
		// Token: 0x040002F9 RID: 761
		FieldShape = 95,
		// Token: 0x040002FA RID: 762
		FieldSkipIf = 43,
		// Token: 0x040002FB RID: 763
		FieldStyleRef = 10,
		// Token: 0x040002FC RID: 764
		FieldSubject = 16,
		// Token: 0x040002FD RID: 765
		FieldSymbol = 57,
		// Token: 0x040002FE RID: 766
		FieldTemplate = 30,
		// Token: 0x040002FF RID: 767
		FieldTime = 32,
		// Token: 0x04000300 RID: 768
		FieldTitle = 15,
		// Token: 0x04000301 RID: 769
		FieldTOA = 73,
		// Token: 0x04000302 RID: 770
		FieldTOAEntry,
		// Token: 0x04000303 RID: 771
		FieldTOC = 13,
		// Token: 0x04000304 RID: 772
		FieldTOCEntry = 9,
		// Token: 0x04000305 RID: 773
		FieldUserAddress = 62,
		// Token: 0x04000306 RID: 774
		FieldUserInitials = 61,
		// Token: 0x04000307 RID: 775
		FieldUserName = 60
	}
}
