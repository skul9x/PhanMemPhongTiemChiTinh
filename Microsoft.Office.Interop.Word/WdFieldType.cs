using System;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200005E RID: 94
	public enum WdFieldType
	{
		// Token: 0x04000441 RID: 1089
		wdFieldEmpty = -1,
		// Token: 0x04000442 RID: 1090
		wdFieldRef = 3,
		// Token: 0x04000443 RID: 1091
		wdFieldIndexEntry,
		// Token: 0x04000444 RID: 1092
		wdFieldFootnoteRef,
		// Token: 0x04000445 RID: 1093
		wdFieldSet,
		// Token: 0x04000446 RID: 1094
		wdFieldIf,
		// Token: 0x04000447 RID: 1095
		wdFieldIndex,
		// Token: 0x04000448 RID: 1096
		wdFieldTOCEntry,
		// Token: 0x04000449 RID: 1097
		wdFieldStyleRef,
		// Token: 0x0400044A RID: 1098
		wdFieldRefDoc,
		// Token: 0x0400044B RID: 1099
		wdFieldSequence,
		// Token: 0x0400044C RID: 1100
		wdFieldTOC,
		// Token: 0x0400044D RID: 1101
		wdFieldInfo,
		// Token: 0x0400044E RID: 1102
		wdFieldTitle,
		// Token: 0x0400044F RID: 1103
		wdFieldSubject,
		// Token: 0x04000450 RID: 1104
		wdFieldAuthor,
		// Token: 0x04000451 RID: 1105
		wdFieldKeyWord,
		// Token: 0x04000452 RID: 1106
		wdFieldComments,
		// Token: 0x04000453 RID: 1107
		wdFieldLastSavedBy,
		// Token: 0x04000454 RID: 1108
		wdFieldCreateDate,
		// Token: 0x04000455 RID: 1109
		wdFieldSaveDate,
		// Token: 0x04000456 RID: 1110
		wdFieldPrintDate,
		// Token: 0x04000457 RID: 1111
		wdFieldRevisionNum,
		// Token: 0x04000458 RID: 1112
		wdFieldEditTime,
		// Token: 0x04000459 RID: 1113
		wdFieldNumPages,
		// Token: 0x0400045A RID: 1114
		wdFieldNumWords,
		// Token: 0x0400045B RID: 1115
		wdFieldNumChars,
		// Token: 0x0400045C RID: 1116
		wdFieldFileName,
		// Token: 0x0400045D RID: 1117
		wdFieldTemplate,
		// Token: 0x0400045E RID: 1118
		wdFieldDate,
		// Token: 0x0400045F RID: 1119
		wdFieldTime,
		// Token: 0x04000460 RID: 1120
		wdFieldPage,
		// Token: 0x04000461 RID: 1121
		wdFieldExpression,
		// Token: 0x04000462 RID: 1122
		wdFieldQuote,
		// Token: 0x04000463 RID: 1123
		wdFieldInclude,
		// Token: 0x04000464 RID: 1124
		wdFieldPageRef,
		// Token: 0x04000465 RID: 1125
		wdFieldAsk,
		// Token: 0x04000466 RID: 1126
		wdFieldFillIn,
		// Token: 0x04000467 RID: 1127
		wdFieldData,
		// Token: 0x04000468 RID: 1128
		wdFieldNext,
		// Token: 0x04000469 RID: 1129
		wdFieldNextIf,
		// Token: 0x0400046A RID: 1130
		wdFieldSkipIf,
		// Token: 0x0400046B RID: 1131
		wdFieldMergeRec,
		// Token: 0x0400046C RID: 1132
		wdFieldDDE,
		// Token: 0x0400046D RID: 1133
		wdFieldDDEAuto,
		// Token: 0x0400046E RID: 1134
		wdFieldGlossary,
		// Token: 0x0400046F RID: 1135
		wdFieldPrint,
		// Token: 0x04000470 RID: 1136
		wdFieldFormula,
		// Token: 0x04000471 RID: 1137
		wdFieldGoToButton,
		// Token: 0x04000472 RID: 1138
		wdFieldMacroButton,
		// Token: 0x04000473 RID: 1139
		wdFieldAutoNumOutline,
		// Token: 0x04000474 RID: 1140
		wdFieldAutoNumLegal,
		// Token: 0x04000475 RID: 1141
		wdFieldAutoNum,
		// Token: 0x04000476 RID: 1142
		wdFieldImport,
		// Token: 0x04000477 RID: 1143
		wdFieldLink,
		// Token: 0x04000478 RID: 1144
		wdFieldSymbol,
		// Token: 0x04000479 RID: 1145
		wdFieldEmbed,
		// Token: 0x0400047A RID: 1146
		wdFieldMergeField,
		// Token: 0x0400047B RID: 1147
		wdFieldUserName,
		// Token: 0x0400047C RID: 1148
		wdFieldUserInitials,
		// Token: 0x0400047D RID: 1149
		wdFieldUserAddress,
		// Token: 0x0400047E RID: 1150
		wdFieldBarCode,
		// Token: 0x0400047F RID: 1151
		wdFieldDocVariable,
		// Token: 0x04000480 RID: 1152
		wdFieldSection,
		// Token: 0x04000481 RID: 1153
		wdFieldSectionPages,
		// Token: 0x04000482 RID: 1154
		wdFieldIncludePicture,
		// Token: 0x04000483 RID: 1155
		wdFieldIncludeText,
		// Token: 0x04000484 RID: 1156
		wdFieldFileSize,
		// Token: 0x04000485 RID: 1157
		wdFieldFormTextInput,
		// Token: 0x04000486 RID: 1158
		wdFieldFormCheckBox,
		// Token: 0x04000487 RID: 1159
		wdFieldNoteRef,
		// Token: 0x04000488 RID: 1160
		wdFieldTOA,
		// Token: 0x04000489 RID: 1161
		wdFieldTOAEntry,
		// Token: 0x0400048A RID: 1162
		wdFieldMergeSeq,
		// Token: 0x0400048B RID: 1163
		wdFieldPrivate = 77,
		// Token: 0x0400048C RID: 1164
		wdFieldDatabase,
		// Token: 0x0400048D RID: 1165
		wdFieldAutoText,
		// Token: 0x0400048E RID: 1166
		wdFieldCompare,
		// Token: 0x0400048F RID: 1167
		wdFieldAddin,
		// Token: 0x04000490 RID: 1168
		wdFieldSubscriber,
		// Token: 0x04000491 RID: 1169
		wdFieldFormDropDown,
		// Token: 0x04000492 RID: 1170
		wdFieldAdvance,
		// Token: 0x04000493 RID: 1171
		wdFieldDocProperty,
		// Token: 0x04000494 RID: 1172
		wdFieldOCX = 87,
		// Token: 0x04000495 RID: 1173
		wdFieldHyperlink,
		// Token: 0x04000496 RID: 1174
		wdFieldAutoTextList,
		// Token: 0x04000497 RID: 1175
		wdFieldListNum,
		// Token: 0x04000498 RID: 1176
		wdFieldHTMLActiveX,
		// Token: 0x04000499 RID: 1177
		wdFieldBidiOutline,
		// Token: 0x0400049A RID: 1178
		wdFieldAddressBlock,
		// Token: 0x0400049B RID: 1179
		wdFieldGreetingLine,
		// Token: 0x0400049C RID: 1180
		wdFieldShape,
		// Token: 0x0400049D RID: 1181
		wdFieldCitation,
		// Token: 0x0400049E RID: 1182
		wdFieldBibliography
	}
}
