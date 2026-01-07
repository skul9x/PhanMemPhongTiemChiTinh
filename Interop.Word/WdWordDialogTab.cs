using System;

namespace Word
{
	// Token: 0x02000060 RID: 96
	public enum WdWordDialogTab
	{
		// Token: 0x0400048A RID: 1162
		wdDialogToolsOptionsTabView = 204,
		// Token: 0x0400048B RID: 1163
		wdDialogToolsOptionsTabGeneral = 203,
		// Token: 0x0400048C RID: 1164
		wdDialogToolsOptionsTabEdit = 224,
		// Token: 0x0400048D RID: 1165
		wdDialogToolsOptionsTabPrint = 208,
		// Token: 0x0400048E RID: 1166
		wdDialogToolsOptionsTabSave,
		// Token: 0x0400048F RID: 1167
		wdDialogToolsOptionsTabProofread = 211,
		// Token: 0x04000490 RID: 1168
		wdDialogToolsOptionsTabTrackChanges = 386,
		// Token: 0x04000491 RID: 1169
		wdDialogToolsOptionsTabUserInfo = 213,
		// Token: 0x04000492 RID: 1170
		wdDialogToolsOptionsTabCompatibility = 525,
		// Token: 0x04000493 RID: 1171
		wdDialogToolsOptionsTabTypography = 739,
		// Token: 0x04000494 RID: 1172
		wdDialogToolsOptionsTabFileLocations = 225,
		// Token: 0x04000495 RID: 1173
		wdDialogToolsOptionsTabFuzzy = 790,
		// Token: 0x04000496 RID: 1174
		wdDialogToolsOptionsTabHangulHanjaConversion = 786,
		// Token: 0x04000497 RID: 1175
		wdDialogToolsOptionsTabBidi = 1029,
		// Token: 0x04000498 RID: 1176
		wdDialogFilePageSetupTabMargins = 150000,
		// Token: 0x04000499 RID: 1177
		wdDialogFilePageSetupTabPaperSize,
		// Token: 0x0400049A RID: 1178
		wdDialogFilePageSetupTabPaperSource,
		// Token: 0x0400049B RID: 1179
		wdDialogFilePageSetupTabLayout,
		// Token: 0x0400049C RID: 1180
		wdDialogFilePageSetupTabCharsLines,
		// Token: 0x0400049D RID: 1181
		wdDialogInsertSymbolTabSymbols = 200000,
		// Token: 0x0400049E RID: 1182
		wdDialogInsertSymbolTabSpecialCharacters,
		// Token: 0x0400049F RID: 1183
		wdDialogNoteOptionsTabAllFootnotes = 300000,
		// Token: 0x040004A0 RID: 1184
		wdDialogNoteOptionsTabAllEndnotes,
		// Token: 0x040004A1 RID: 1185
		wdDialogInsertIndexAndTablesTabIndex = 400000,
		// Token: 0x040004A2 RID: 1186
		wdDialogInsertIndexAndTablesTabTableOfContents,
		// Token: 0x040004A3 RID: 1187
		wdDialogInsertIndexAndTablesTabTableOfFigures,
		// Token: 0x040004A4 RID: 1188
		wdDialogInsertIndexAndTablesTabTableOfAuthorities,
		// Token: 0x040004A5 RID: 1189
		wdDialogOrganizerTabStyles = 500000,
		// Token: 0x040004A6 RID: 1190
		wdDialogOrganizerTabAutoText,
		// Token: 0x040004A7 RID: 1191
		wdDialogOrganizerTabCommandBars,
		// Token: 0x040004A8 RID: 1192
		wdDialogOrganizerTabMacros,
		// Token: 0x040004A9 RID: 1193
		wdDialogFormatFontTabFont = 600000,
		// Token: 0x040004AA RID: 1194
		wdDialogFormatFontTabCharacterSpacing,
		// Token: 0x040004AB RID: 1195
		wdDialogFormatFontTabAnimation,
		// Token: 0x040004AC RID: 1196
		wdDialogFormatBordersAndShadingTabBorders = 700000,
		// Token: 0x040004AD RID: 1197
		wdDialogFormatBordersAndShadingTabPageBorder,
		// Token: 0x040004AE RID: 1198
		wdDialogFormatBordersAndShadingTabShading,
		// Token: 0x040004AF RID: 1199
		wdDialogToolsEnvelopesAndLabelsTabEnvelopes = 800000,
		// Token: 0x040004B0 RID: 1200
		wdDialogToolsEnvelopesAndLabelsTabLabels,
		// Token: 0x040004B1 RID: 1201
		wdDialogFormatParagraphTabIndentsAndSpacing = 1000000,
		// Token: 0x040004B2 RID: 1202
		wdDialogFormatParagraphTabTextFlow,
		// Token: 0x040004B3 RID: 1203
		wdDialogFormatParagraphTabTeisai,
		// Token: 0x040004B4 RID: 1204
		wdDialogFormatDrawingObjectTabColorsAndLines = 1200000,
		// Token: 0x040004B5 RID: 1205
		wdDialogFormatDrawingObjectTabSize,
		// Token: 0x040004B6 RID: 1206
		wdDialogFormatDrawingObjectTabPosition,
		// Token: 0x040004B7 RID: 1207
		wdDialogFormatDrawingObjectTabWrapping,
		// Token: 0x040004B8 RID: 1208
		wdDialogFormatDrawingObjectTabPicture,
		// Token: 0x040004B9 RID: 1209
		wdDialogFormatDrawingObjectTabTextbox,
		// Token: 0x040004BA RID: 1210
		wdDialogFormatDrawingObjectTabWeb,
		// Token: 0x040004BB RID: 1211
		wdDialogFormatDrawingObjectTabHR,
		// Token: 0x040004BC RID: 1212
		wdDialogToolsAutoCorrectExceptionsTabFirstLetter = 1400000,
		// Token: 0x040004BD RID: 1213
		wdDialogToolsAutoCorrectExceptionsTabInitialCaps,
		// Token: 0x040004BE RID: 1214
		wdDialogToolsAutoCorrectExceptionsTabHangulAndAlphabet,
		// Token: 0x040004BF RID: 1215
		wdDialogToolsAutoCorrectExceptionsTabIac,
		// Token: 0x040004C0 RID: 1216
		wdDialogFormatBulletsAndNumberingTabBulleted = 1500000,
		// Token: 0x040004C1 RID: 1217
		wdDialogFormatBulletsAndNumberingTabNumbered,
		// Token: 0x040004C2 RID: 1218
		wdDialogFormatBulletsAndNumberingTabOutlineNumbered,
		// Token: 0x040004C3 RID: 1219
		wdDialogLetterWizardTabLetterFormat = 1600000,
		// Token: 0x040004C4 RID: 1220
		wdDialogLetterWizardTabRecipientInfo,
		// Token: 0x040004C5 RID: 1221
		wdDialogLetterWizardTabOtherElements,
		// Token: 0x040004C6 RID: 1222
		wdDialogLetterWizardTabSenderInfo,
		// Token: 0x040004C7 RID: 1223
		wdDialogToolsAutoManagerTabAutoCorrect = 1700000,
		// Token: 0x040004C8 RID: 1224
		wdDialogToolsAutoManagerTabAutoFormatAsYouType,
		// Token: 0x040004C9 RID: 1225
		wdDialogToolsAutoManagerTabAutoText,
		// Token: 0x040004CA RID: 1226
		wdDialogToolsAutoManagerTabAutoFormat,
		// Token: 0x040004CB RID: 1227
		wdDialogEmailOptionsTabSignature = 1900000,
		// Token: 0x040004CC RID: 1228
		wdDialogEmailOptionsTabStationary,
		// Token: 0x040004CD RID: 1229
		wdDialogEmailOptionsTabQuoting,
		// Token: 0x040004CE RID: 1230
		wdDialogWebOptionsGeneral = 2000000,
		// Token: 0x040004CF RID: 1231
		wdDialogWebOptionsFiles,
		// Token: 0x040004D0 RID: 1232
		wdDialogWebOptionsPictures,
		// Token: 0x040004D1 RID: 1233
		wdDialogWebOptionsEncoding,
		// Token: 0x040004D2 RID: 1234
		wdDialogWebOptionsFonts
	}
}
