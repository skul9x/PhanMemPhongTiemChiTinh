using System;

namespace Word
{
	// Token: 0x0200005E RID: 94
	public enum WdFieldType
	{
		// Token: 0x040003CA RID: 970
		wdFieldEmpty = -1,
		// Token: 0x040003CB RID: 971
		wdFieldRef = 3,
		// Token: 0x040003CC RID: 972
		wdFieldIndexEntry,
		// Token: 0x040003CD RID: 973
		wdFieldFootnoteRef,
		// Token: 0x040003CE RID: 974
		wdFieldSet,
		// Token: 0x040003CF RID: 975
		wdFieldIf,
		// Token: 0x040003D0 RID: 976
		wdFieldIndex,
		// Token: 0x040003D1 RID: 977
		wdFieldTOCEntry,
		// Token: 0x040003D2 RID: 978
		wdFieldStyleRef,
		// Token: 0x040003D3 RID: 979
		wdFieldRefDoc,
		// Token: 0x040003D4 RID: 980
		wdFieldSequence,
		// Token: 0x040003D5 RID: 981
		wdFieldTOC,
		// Token: 0x040003D6 RID: 982
		wdFieldInfo,
		// Token: 0x040003D7 RID: 983
		wdFieldTitle,
		// Token: 0x040003D8 RID: 984
		wdFieldSubject,
		// Token: 0x040003D9 RID: 985
		wdFieldAuthor,
		// Token: 0x040003DA RID: 986
		wdFieldKeyWord,
		// Token: 0x040003DB RID: 987
		wdFieldComments,
		// Token: 0x040003DC RID: 988
		wdFieldLastSavedBy,
		// Token: 0x040003DD RID: 989
		wdFieldCreateDate,
		// Token: 0x040003DE RID: 990
		wdFieldSaveDate,
		// Token: 0x040003DF RID: 991
		wdFieldPrintDate,
		// Token: 0x040003E0 RID: 992
		wdFieldRevisionNum,
		// Token: 0x040003E1 RID: 993
		wdFieldEditTime,
		// Token: 0x040003E2 RID: 994
		wdFieldNumPages,
		// Token: 0x040003E3 RID: 995
		wdFieldNumWords,
		// Token: 0x040003E4 RID: 996
		wdFieldNumChars,
		// Token: 0x040003E5 RID: 997
		wdFieldFileName,
		// Token: 0x040003E6 RID: 998
		wdFieldTemplate,
		// Token: 0x040003E7 RID: 999
		wdFieldDate,
		// Token: 0x040003E8 RID: 1000
		wdFieldTime,
		// Token: 0x040003E9 RID: 1001
		wdFieldPage,
		// Token: 0x040003EA RID: 1002
		wdFieldExpression,
		// Token: 0x040003EB RID: 1003
		wdFieldQuote,
		// Token: 0x040003EC RID: 1004
		wdFieldInclude,
		// Token: 0x040003ED RID: 1005
		wdFieldPageRef,
		// Token: 0x040003EE RID: 1006
		wdFieldAsk,
		// Token: 0x040003EF RID: 1007
		wdFieldFillIn,
		// Token: 0x040003F0 RID: 1008
		wdFieldData,
		// Token: 0x040003F1 RID: 1009
		wdFieldNext,
		// Token: 0x040003F2 RID: 1010
		wdFieldNextIf,
		// Token: 0x040003F3 RID: 1011
		wdFieldSkipIf,
		// Token: 0x040003F4 RID: 1012
		wdFieldMergeRec,
		// Token: 0x040003F5 RID: 1013
		wdFieldDDE,
		// Token: 0x040003F6 RID: 1014
		wdFieldDDEAuto,
		// Token: 0x040003F7 RID: 1015
		wdFieldGlossary,
		// Token: 0x040003F8 RID: 1016
		wdFieldPrint,
		// Token: 0x040003F9 RID: 1017
		wdFieldFormula,
		// Token: 0x040003FA RID: 1018
		wdFieldGoToButton,
		// Token: 0x040003FB RID: 1019
		wdFieldMacroButton,
		// Token: 0x040003FC RID: 1020
		wdFieldAutoNumOutline,
		// Token: 0x040003FD RID: 1021
		wdFieldAutoNumLegal,
		// Token: 0x040003FE RID: 1022
		wdFieldAutoNum,
		// Token: 0x040003FF RID: 1023
		wdFieldImport,
		// Token: 0x04000400 RID: 1024
		wdFieldLink,
		// Token: 0x04000401 RID: 1025
		wdFieldSymbol,
		// Token: 0x04000402 RID: 1026
		wdFieldEmbed,
		// Token: 0x04000403 RID: 1027
		wdFieldMergeField,
		// Token: 0x04000404 RID: 1028
		wdFieldUserName,
		// Token: 0x04000405 RID: 1029
		wdFieldUserInitials,
		// Token: 0x04000406 RID: 1030
		wdFieldUserAddress,
		// Token: 0x04000407 RID: 1031
		wdFieldBarCode,
		// Token: 0x04000408 RID: 1032
		wdFieldDocVariable,
		// Token: 0x04000409 RID: 1033
		wdFieldSection,
		// Token: 0x0400040A RID: 1034
		wdFieldSectionPages,
		// Token: 0x0400040B RID: 1035
		wdFieldIncludePicture,
		// Token: 0x0400040C RID: 1036
		wdFieldIncludeText,
		// Token: 0x0400040D RID: 1037
		wdFieldFileSize,
		// Token: 0x0400040E RID: 1038
		wdFieldFormTextInput,
		// Token: 0x0400040F RID: 1039
		wdFieldFormCheckBox,
		// Token: 0x04000410 RID: 1040
		wdFieldNoteRef,
		// Token: 0x04000411 RID: 1041
		wdFieldTOA,
		// Token: 0x04000412 RID: 1042
		wdFieldTOAEntry,
		// Token: 0x04000413 RID: 1043
		wdFieldMergeSeq,
		// Token: 0x04000414 RID: 1044
		wdFieldPrivate = 77,
		// Token: 0x04000415 RID: 1045
		wdFieldDatabase,
		// Token: 0x04000416 RID: 1046
		wdFieldAutoText,
		// Token: 0x04000417 RID: 1047
		wdFieldCompare,
		// Token: 0x04000418 RID: 1048
		wdFieldAddin,
		// Token: 0x04000419 RID: 1049
		wdFieldSubscriber,
		// Token: 0x0400041A RID: 1050
		wdFieldFormDropDown,
		// Token: 0x0400041B RID: 1051
		wdFieldAdvance,
		// Token: 0x0400041C RID: 1052
		wdFieldDocProperty,
		// Token: 0x0400041D RID: 1053
		wdFieldOCX = 87,
		// Token: 0x0400041E RID: 1054
		wdFieldHyperlink,
		// Token: 0x0400041F RID: 1055
		wdFieldAutoTextList,
		// Token: 0x04000420 RID: 1056
		wdFieldListNum,
		// Token: 0x04000421 RID: 1057
		wdFieldHTMLActiveX
	}
}
