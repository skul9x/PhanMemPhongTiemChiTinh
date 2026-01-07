using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS028;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x02000304 RID: 772
	internal class c0000e2
	{
		// Token: 0x06001B46 RID: 6982 RVA: 0x00084D24 File Offset: 0x00082F24
		private c0000e2()
		{
		}

		// Token: 0x06001B47 RID: 6983 RVA: 0x00084D2C File Offset: 0x00082F2C
		internal static void m00001a(c0000ef p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			DocumentBase p00001f = p0.p00001f;
			c0001d1 p = p00001f.p000619;
			ViewOptions f0009f = p.f0009f3;
			CompatibilityOptions f0009f2 = p.f0009f2;
			p.f0009a3 = false;
			f0009f2.DoNotBreakWrappedTables = true;
			f0009f2.DoNotSnapToGridInCell = true;
			f0009f2.DoNotWrapTextWithPunct = true;
			f0009f2.DoNotUseEastAsianBreakRules = true;
			f0009f2.GrowAutofit = true;
			while (p0000a.m000238("docPr"))
			{
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "alwaysMergeEmptyNamespace":
					p.f0009ed = p0000a.m000c94();
					continue;
				case "alwaysShowPlaceholderText":
					p.f0009e9 = p0000a.m000c94();
					continue;
				case "autoFormatOverride":
					p.f0009be.p000155 = p0000a.m000c94();
					continue;
				case "bookFoldPrinting":
					p.f0009cc = p0000a.m000c94();
					continue;
				case "bookFoldRevPrinting":
					p.f0009cb = p0000a.m000c94();
					continue;
				case "bookFoldPrintingSheets":
					p.f0009cd = p0000a.m000c93();
					continue;
				case "doNotEmbedSystemFonts":
					p.f0009a3 = p0000a.m000c94();
					continue;
				case "printFractionalCharacterWidth":
					p.f0009a0 = p0000a.m000c94();
					continue;
				case "printPostScriptOverText":
					p.f00099f = p0000a.m000c94();
					continue;
				case "removePersonalInformation":
					p.f00099e = p0000a.m000c94();
					continue;
				case "showEnvelope":
					p.f0009c5 = p0000a.m000c94();
					continue;
				case "validateAgainstSchema":
					p.f0009e6 = p0000a.m000c94();
					continue;
				case "saveInvalidXML":
					p.f0009e7 = p0000a.m000c94();
					continue;
				case "ignoreMixedContent":
					p.f0009e8 = p0000a.m000c94();
					continue;
				case "saveThroughXSLT":
					p.f0009ec = p0000a.m000c94();
					continue;
				case "view":
					f0009f.ViewType = c0000e0.m00026f(p0000a.m000c92());
					continue;
				case "zoom":
					c0000e2.m00027b(f0009f, p0000a);
					continue;
				case "dontDisplayPageBoundaries":
					f0009f.DoNotDisplayPageBoundaries = p0000a.m000c94();
					continue;
				case "displayBackgroundShape":
					f0009f.DisplayBackgroundShape = p0000a.m000c94();
					continue;
				case "printFormsData":
					p.f0009a1 = p0000a.m000c94();
					continue;
				case "embedTrueTypeFonts":
					p.f0009a2 = p0000a.m000c94();
					continue;
				case "saveSubsetFonts":
					p.f0009a4 = p0000a.m000c94();
					continue;
				case "saveFormsData":
					p.f0009a5 = p0000a.m000c94();
					continue;
				case "mirrorMargins":
					p.f0009a6 = p0000a.m000c94();
					continue;
				case "alignBordersAndEdges":
					p.f0009a7 = p0000a.m000c94();
					continue;
				case "bordersDontSurroundHeader":
					p.f0009a8 = p0000a.m000c94();
					continue;
				case "bordersDontSurroundFooter":
					p.f0009a9 = p0000a.m000c94();
					continue;
				case "doNotUnderlineInvalidXML":
					p.f0009ea = p0000a.m000c94();
					continue;
				case "gutterAtTop":
					p.f0009aa = p0000a.m000c94();
					continue;
				case "proofState":
					c0000e2.m00027c(p, p0000a);
					continue;
				case "formsDesign":
					f0009f.FormsDesign = p0000a.m000c94();
					continue;
				case "attachedTemplate":
					p.f0009ae = p0000a.m000c92();
					continue;
				case "linkStyles":
					p.f0009af = p0000a.m000c94();
					continue;
				case "documentType":
					p.f0009b6 = c0000e0.m000273(p0000a.m000c92());
					continue;
				case "mailMerge":
					c0000e2.m00027d(p.f0009b7, p0000a);
					continue;
				case "stylePaneFormatFilter":
					p.f0009b2 = c0001b6.m0005f6(p0000a.m000c92());
					continue;
				case "trackRevisions":
					p.f0009b8 = p0000a.m000c94();
					continue;
				case "documentProtection":
					c0000e2.m00027e(p.f0009be, p0000a);
					continue;
				case "defaultTabStop":
					p.f0009c0 = p0000a.m000c93();
					continue;
				case "autoHyphenation":
					p.f0009c1 = p0000a.m000c94();
					continue;
				case "consecutiveHyphenLimit":
					p.f0009c2 = p0000a.m000c93();
					continue;
				case "hyphenationZone":
					p.f0009c3 = p0000a.m000c93();
					continue;
				case "doNotHyphenateCaps":
					p.f0009c4 = p0000a.m000c94();
					continue;
				case "evenAndOddHeaders":
					p.f0009ca = p0000a.m000c94();
					continue;
				case "drawingGridHorizontalSpacing":
					p.f0009ce = p0000a.m000c93();
					continue;
				case "drawingGridVerticalSpacing":
					p.f0009cf = p0000a.m000c93();
					continue;
				case "displayHorizontalDrawingGridEvery":
					p.f0009d0 = p0000a.m000c93();
					continue;
				case "displayVerticalDrawingGridEvery":
					p.f0009d1 = p0000a.m000c93();
					continue;
				case "useMarginsForDrawingGridOrigin":
					p.f0009d2 = !p0000a.m000c94();
					continue;
				case "drawingGridHorizontalOrigin":
					p.f0009d3 = p0000a.m000c93();
					continue;
				case "drawingGridVerticalOrigin":
					p.f0009d4 = p0000a.m000c93();
					continue;
				case "doNotShadeFormData":
					p.f0009d5 = p0000a.m000c94();
					continue;
				case "punctuationKerning":
					p.f0009d6 = p0000a.m000c94();
					continue;
				case "characterSpacingControl":
					p.f0009d7 = c0000e0.m00026b(p0000a.m000c92());
					continue;
				case "printTwoOnOne":
					p.f0009d8 = p0000a.m000c94();
					continue;
				case "strictFirstAndLastChars":
					p.f0009d9 = p0000a.m000c94();
					continue;
				case "noLineBreaksAfter":
					p.f0009da = p0000a.m000c92();
					continue;
				case "noLineBreaksBefore":
					p.f0009db = p0000a.m000c92();
					continue;
				case "footnotePr":
				case "endnotePr":
					c0000e2.m000281(p0, p0000a.p0001e3, p00001f.p000619.f0009f1);
					continue;
				case "compat":
					c0000e2.m00027f(f0009f2, p0000a);
					continue;
				case "docVars":
					c0000e2.m000280(p00001f.p00061b, p0000a);
					continue;
				case "optimizeForBrowser":
					p.f0009dd = p0000a.m000c94();
					continue;
				case "relyOnVML":
					p.f0009de = p0000a.m000c94();
					continue;
				case "allowPNG":
					p.f0009df = p0000a.m000c94();
					continue;
				case "doNotRelyOnCSS":
					p.f0009e0 = p0000a.m000c94();
					continue;
				case "doNotSaveWebPagesAsSingleFile":
					p.f0009e1 = p0000a.m000c94();
					continue;
				case "doNotOrganizeInFolder":
					p.f0009e2 = p0000a.m000c94();
					continue;
				case "doNotUseLongFileNames":
					p.f0009e3 = p0000a.m000c94();
					continue;
				case "pixelsPerInch":
					p.f0009e4 = p0000a.m000c93();
					continue;
				case "targetScreenSz":
					p.f0009e5 = c0001b3.m0005e6(p0000a.m000c92());
					continue;
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001B48 RID: 6984 RVA: 0x00085750 File Offset: 0x00083950
		private static void m00027b(ViewOptions p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "val"))
					{
						if (p0001e == "percent")
						{
							p0.ZoomPercent = c000239.m00076c(p1.p000158);
						}
					}
					else
					{
						p0.ZoomType = c0000e0.m000271(p1.p000158);
					}
				}
			}
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x000857B4 File Offset: 0x000839B4
		private static void m00027c(c0001d1 p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "spelling"))
					{
						if (p0001e == "grammar")
						{
							p0.f0009ad = c0000e0.m00026d(p1.p000158);
						}
					}
					else
					{
						p0.f0009ac = c0000e0.m00026d(p1.p000158);
					}
				}
			}
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x00085818 File Offset: 0x00083A18
		private static void m00027d(c0001ef p0, c0004c6 p1)
		{
			while (p1.m000238("mailMerge"))
			{
				string p0001e;
				switch (p0001e = p1.p0001e3)
				{
				case "mainDocumentType":
					p0.f000a91 = c0000e0.m000275(p1.m000c92());
					continue;
				case "linkToQuery":
					p0.f000a92 = p1.m000c94();
					continue;
				case "dataType":
					p0.f000a93 = c0000e0.m000279(p1.m000c92());
					continue;
				case "defaultSQL":
					p0.f000a94 = p1.m000c94();
					continue;
				case "connectString":
					p0.f000a95 = p1.m000c92();
					continue;
				case "query":
					p0.f000a96 = p1.m000c92();
					continue;
				case "dataSource":
					p0.f000a97 = p1.m000c92();
					continue;
				case "headerSource":
					p0.f000a98 = p1.m000c92();
					continue;
				case "doNotSuppressBlankLines":
					p0.f000a99 = p1.m000c94();
					continue;
				case "destination":
					p0.f000a9a = c0000e0.m000277(p1.m000c92());
					continue;
				case "addressFieldName":
					p0.f000a9b = p1.m000c92();
					continue;
				case "mailSubject":
					p0.f000a9c = p1.m000c92();
					continue;
				case "mailAsAttachment":
					p0.f000a9d = p1.m000c94();
					continue;
				case "viewMergedData":
					p0.f000a9e = p1.m000c94();
					continue;
				case "activeRecord":
					p0.f000a9f = p1.m000c93();
					continue;
				case "checkErrors":
					p0.f000aa0 = p1.m000c93();
					continue;
				case "odso":
					p1.m00087d();
					continue;
				}
				p1.m00087d();
			}
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x00085AB0 File Offset: 0x00083CB0
		private static void m00027e(c0001e4 p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "edit"))
					{
						if (!(p0001e == "formatting"))
						{
							if (!(p0001e == "enforcement"))
							{
								if (p0001e == "unprotectPassword")
								{
									p0.p000156 = c0001b6.m0005f6(p1.p000158);
								}
							}
							else
							{
								p0.p000151 = c0001b6.m0005f1(p1.p000158);
							}
						}
						else
						{
							p0.p000153 = c0001b6.m0005f1(p1.p000158);
						}
					}
					else
					{
						p0.p000150 = c0000e0.m000269(p1.p000158);
					}
				}
			}
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x00085B5C File Offset: 0x00083D5C
		private static void m00027f(CompatibilityOptions p0, c0004c6 p1)
		{
			while (p1.m000238("compat"))
			{
				string p0001e;
				switch (p0001e = p1.p0001e3)
				{
				case "origWordTableRules":
					p0.UseSingleBorderforContiguousCells = p1.m000c94();
					continue;
				case "wpJustification":
					p0.WPJustification = p1.m000c94();
					continue;
				case "noTabHangInd":
					p0.NoTabHangInd = p1.m000c94();
					continue;
				case "noLeading":
					p0.NoLeading = p1.m000c94();
					continue;
				case "spaceForUL":
					p0.SpaceForUL = p1.m000c94();
					continue;
				case "noColumnBalance":
					p0.NoColumnBalance = p1.m000c94();
					continue;
				case "balanceSingleByteDoubleByteWidth":
					p0.BalanceSingleByteDoubleByteWidth = p1.m000c94();
					continue;
				case "transparentMetafiles":
					p0.TransparentMetafiles = p1.m000c94();
					continue;
				case "noExtraLineSpacing":
					p0.NoExtraLineSpacing = p1.m000c94();
					continue;
				case "doNotLeaveBackslashAlone":
					p0.DoNotLeaveBackslashAlone = p1.m000c94();
					continue;
				case "ulTrailSpace":
					p0.UlTrailSpace = p1.m000c94();
					continue;
				case "doNotExpandShiftReturn":
					p0.DoNotExpandShiftReturn = p1.m000c94();
					continue;
				case "spacingInWholePoints":
					p0.SpacingInWholePoints = p1.m000c94();
					continue;
				case "lineWrapLikeWord6":
					p0.p0002d0 = p1.m000c94();
					continue;
				case "printBodyTextBeforeHeader":
					p0.BrintBodyTextBeforeHeader = p1.m000c94();
					continue;
				case "printColBlack":
					p0.PrintColBlack = p1.m000c94();
					continue;
				case "wpSpaceWidth":
					p0.WPSpaceWidth = p1.m000c94();
					continue;
				case "showBreaksInFrames":
					p0.ShowBreaksInFrames = p1.m000c94();
					continue;
				case "subFontBySize":
					p0.SubFontBySize = p1.m000c94();
					continue;
				case "suppressBottomSpacing":
					p0.SuppressBottomSpacing = p1.m000c94();
					continue;
				case "suppressTopSpacing":
					p0.SuppressTopSpacing = p1.m000c94();
					continue;
				case "suppressTopSpacingMac5":
					p0.SuppressSpacingAtTopOfPage = p1.m000c94();
					continue;
				case "suppressTopSpacingWP":
					p0.SuppressTopSpacingWP = p1.m000c94();
					continue;
				case "suppressSpBfAfterPgBrk":
					p0.SuppressSpBfAfterPgBrk = p1.m000c94();
					continue;
				case "swapBordersFacingPages":
					p0.SwapBordersFacingPgs = p1.m000c94();
					continue;
				case "convMailMergeEsc":
					p0.ConvMailMergeEsc = p1.m000c94();
					continue;
				case "truncateFontHeight":
					p0.p0002cf = p1.m000c94();
					continue;
				case "mwSmallCaps":
					p0.MWSmallCaps = p1.m000c94();
					continue;
				case "usePrinterMetrics":
					p0.UsePrinterMetrics = p1.m000c94();
					continue;
				case "ww6BorderRules":
					p0.DoNotSuppressParagraphBorders = p1.m000c94();
					continue;
				case "wrapTrailSpaces":
					p0.WrapTrailSpaces = p1.m000c94();
					continue;
				case "footnoteLayoutLikeWW8":
					p0.p0002d2 = p1.m000c94();
					continue;
				case "shapeLayoutLikeWW8":
					p0.p0002d1 = p1.m000c94();
					continue;
				case "alignTablesRowByRow":
					p0.AlignTablesRowByRow = p1.m000c94();
					continue;
				case "forgetLastTabAlignment":
					p0.ForgetLastTabAlignment = p1.m000c94();
					continue;
				case "adjustLineHeightInTable":
					p0.AdjustLineHeightInTable = p1.m000c94();
					continue;
				case "autoSpaceLikeWord95":
					p0.p0002d3 = p1.m000c94();
					continue;
				case "noSpaceRaiseLower":
					p0.NoSpaceRaiseLower = p1.m000c94();
					continue;
				case "doNotUseHTMLParagraphAutoSpacing":
					p0.DoNotUseHTMLParagraphAutoSpacing = p1.m000c94();
					continue;
				case "layoutRawTableWidth":
					p0.LayoutRawTableWidth = p1.m000c94();
					continue;
				case "layoutTableRowsApart":
					p0.LayoutTableRowsApart = p1.m000c94();
					continue;
				case "useWord97LineBreakingRules":
					p0.p0002d4 = p1.m000c94();
					continue;
				case "breakWrappedTables":
					p0.DoNotBreakWrappedTables = !p1.m000c94();
					continue;
				case "snapToGridInCell":
					p0.DoNotSnapToGridInCell = !p1.m000c94();
					continue;
				case "dontAllowFieldEndSelect":
					p0.SelectFldWithFirstOrLastChar = p1.m000c94();
					continue;
				case "applyBreakingRules":
					p0.ApplyBreakingRules = p1.m000c94();
					continue;
				case "wrapTextWithPunct":
					p0.DoNotWrapTextWithPunct = !p1.m000c94();
					continue;
				case "useAsianBreakRules":
					p0.DoNotUseEastAsianBreakRules = !p1.m000c94();
					continue;
				case "useWord2002TableStyleRules":
					p0.p0002d5 = p1.m000c94();
					continue;
				case "dontGrowAutofit":
					p0.GrowAutofit = !p1.m000c94();
					continue;
				}
				p1.m00087d();
			}
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x00086260 File Offset: 0x00084460
		private static void m000280(VariableCollection p0, c0004c6 p1)
		{
			while (p1.m000238("docVars"))
			{
				if (p1.p0001e3 == "docVar")
				{
					string text = null;
					string value = null;
					while (p1.m000881())
					{
						string p0001e;
						if ((p0001e = p1.p0001e3) != null)
						{
							if (!(p0001e == "name"))
							{
								if (p0001e == "val")
								{
									value = p1.p000158;
								}
							}
							else
							{
								text = p1.p000158;
							}
						}
					}
					if (text != null)
					{
						p0.Add(text, value);
					}
				}
				else
				{
					p1.m00087d();
				}
			}
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x000862EC File Offset: 0x000844EC
		internal static void m000281(c0004c1 p0, string p1, c000212 p2)
		{
			int num = (p1 == "endnotePr") ? 100 : 0;
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238(p1))
			{
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "pos":
					p2.SetAttr(2500 + num, c0000e4.m000292(p0000a.m000c92()));
					continue;
				case "numFmt":
					p2.SetAttr(2530 + num, c0000fe.m00033a(p0000a.m000c92()));
					continue;
				case "numStart":
					p2.SetAttr(2520 + num, p0000a.m000c93());
					continue;
				case "numRestart":
					p2.SetAttr(2510 + num, c0000e4.m000290(p0000a.m000c92()));
					continue;
				case "footnote":
					c0000e2.m000282(p0, FootnoteType.Footnote);
					continue;
				case "endnote":
					c0000e2.m000282(p0, FootnoteType.Endnote);
					continue;
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x00086458 File Offset: 0x00084658
		private static void m000282(c0004c1 p0, FootnoteType p1)
		{
			enum0000ad enum0000ad = enum0000ad.f00035f;
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "type")
				{
					bool p2 = p1 == FootnoteType.Endnote;
					enum0000ad = c0000fe.m000342(p0000a.p000158, p2);
				}
			}
			if (enum0000ad == enum0000ad.f00035f)
			{
				return;
			}
			c0000af p3 = new c0000af(p0.p00001f, enum0000ad);
			c0000d1.m00001a(p0, p3);
			p0.p00001f.p00061c.set_p000013(enum0000ad, p3);
		}
	}
}
