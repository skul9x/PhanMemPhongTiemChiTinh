using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS030;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000332 RID: 818
	internal class c00010d
	{
		// Token: 0x06001CA1 RID: 7329 RVA: 0x0009422C File Offset: 0x0009242C
		private c00010d()
		{
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x00094234 File Offset: 0x00092434
		internal static void m00001a(c00010b p0)
		{
			c0004c6 c0004c = p0.m001400("http://schemas.openxmlformats.org/officeDocument/2006/relationships/settings");
			if (c0004c == null)
			{
				return;
			}
			DocumentBase p00001f = p0.p00001f;
			c0001d1 p = p00001f.p000619;
			ViewOptions f0009f = p.f0009f3;
			CompatibilityOptions f0009f2 = p.f0009f2;
			p.f0009d6 = true;
			f0009f.ViewType = ViewType.PageLayout;
			while (c0004c.m000238("settings"))
			{
				string p0001e;
				switch (p0001e = c0004c.p0001e3)
				{
				case "writeProtection":
					c00010d.m000365(c0004c, p);
					continue;
				case "alwaysMergeEmptyNamespace":
					p.f0009ed = c0004c.m000c94();
					continue;
				case "alwaysShowPlaceholderText":
					p.f0009e9 = c0004c.m000c94();
					continue;
				case "autoFormatOverride":
					p.f0009be.p000155 = c0004c.m000c94();
					continue;
				case "bookFoldPrinting":
					p.f0009cc = c0004c.m000c94();
					continue;
				case "bookFoldRevPrinting":
					p.f0009cb = c0004c.m000c94();
					continue;
				case "bookFoldPrintingSheets":
					p.f0009cd = c0004c.m000c93();
					continue;
				case "embedSystemFonts":
					p.f0009a3 = !c0004c.m000c94();
					continue;
				case "printFractionalCharacterWidth":
					p.f0009a0 = c0004c.m000c94();
					continue;
				case "printPostScriptOverText":
					p.f00099f = c0004c.m000c94();
					continue;
				case "removePersonalInformation":
					p.f00099e = c0004c.m000c94();
					continue;
				case "showEnvelope":
					p.f0009c5 = c0004c.m000c94();
					continue;
				case "doNotValidateAgainstSchema":
					p.f0009e6 = !c0004c.m000c94();
					continue;
				case "saveInvalidXml":
					p.f0009e7 = c0004c.m000c94();
					continue;
				case "ignoreMixedContent":
					p.f0009e8 = c0004c.m000c94();
					continue;
				case "saveThroughXslt":
					p.f0009ec = c0004c.m000c94();
					continue;
				case "view":
					f0009f.ViewType = c0000ce.m00022c(c0004c.m000c92());
					continue;
				case "zoom":
					c00010d.m00027b(c0004c, f0009f);
					continue;
				case "doNotDisplayPageBoundaries":
					f0009f.DoNotDisplayPageBoundaries = c0004c.m000c94();
					continue;
				case "displayBackgroundShape":
					f0009f.DisplayBackgroundShape = c0004c.m000c94();
					continue;
				case "printFormsData":
					p.f0009a1 = c0004c.m000c94();
					continue;
				case "embedTrueTypeFonts":
					p.f0009a2 = c0004c.m000c94();
					continue;
				case "saveSubsetFonts":
					p.f0009a4 = c0004c.m000c94();
					continue;
				case "saveFormsData":
					p.f0009a5 = c0004c.m000c94();
					continue;
				case "mirrorMargins":
					p.f0009a6 = c0004c.m000c94();
					continue;
				case "alignBordersAndEdges":
					p.f0009a7 = c0004c.m000c94();
					continue;
				case "bordersDoNotSurroundHeader":
					p.f0009a8 = c0004c.m000c94();
					continue;
				case "bordersDoNotSurroundFooter":
					p.f0009a9 = c0004c.m000c94();
					continue;
				case "doNotDemarcateInvalidXml":
					p.f0009ea = c0004c.m000c94();
					continue;
				case "gutterAtTop":
					p.f0009aa = c0004c.m000c94();
					continue;
				case "proofState":
					c00010d.m00027c(c0004c, p);
					continue;
				case "formsDesign":
					f0009f.FormsDesign = c0004c.m000c94();
					continue;
				case "attachedTemplate":
				{
					string p2 = c0004c.m00087e("id", "");
					if (c0001c3.m00064e(p2))
					{
						p.f0009ae = p0.m0004a6(p2);
						continue;
					}
					continue;
				}
				case "linkStyles":
					p.f0009af = c0004c.m000c94();
					continue;
				case "documentType":
					p.f0009b6 = c0000ce.m000230(c0004c.m000c92());
					continue;
				case "mailMerge":
					continue;
				case "styleLockQFSet":
					p.f0009b0 = c0004c.m000c94();
					continue;
				case "styleLockTheme":
					p.f0009b1 = c0004c.m000c94();
					continue;
				case "stylePaneFormatFilter":
					p.f0009b2 = c0001b6.m0005f6(c0004c.m000c92());
					continue;
				case "stylePaneSortMethod":
					p.f0009b3 = c0001b6.m0005f6(c0004c.m000c92());
					continue;
				case "trackRevisions":
					p.f0009b8 = c0004c.m000c94();
					continue;
				case "doNotTrackMoves":
					p.f0009b5 = c0004c.m000c94();
					continue;
				case "documentProtection":
					c00010d.m00027e(c0004c, p.f0009be);
					continue;
				case "defaultTabStop":
					p.f0009c0 = c0004c.m000c93();
					continue;
				case "autoHyphenation":
					p.f0009c1 = c0004c.m000c94();
					continue;
				case "consecutiveHyphenLimit":
					p.f0009c2 = c0004c.m000c93();
					continue;
				case "hyphenationZone":
					p.f0009c3 = c0004c.m000c93();
					continue;
				case "doNotHyphenateCaps":
					p.f0009c4 = c0004c.m000c94();
					continue;
				case "evenAndOddHeaders":
					p.f0009ca = c0004c.m000c94();
					continue;
				case "drawingGridHorizontalSpacing":
					p.f0009ce = c0004c.m000c93();
					continue;
				case "drawingGridVerticalSpacing":
					p.f0009cf = c0004c.m000c93();
					continue;
				case "displayHorizontalDrawingGridEvery":
					p.f0009d0 = c0004c.m000c93();
					continue;
				case "displayVerticalDrawingGridEvery":
					p.f0009d1 = c0004c.m000c93();
					continue;
				case "doNotUseMarginsForDrawingGridOrigin":
					p.f0009d2 = !c0004c.m000c94();
					continue;
				case "drawingGridHorizontalOrigin":
					p.f0009d3 = c0004c.m000c93();
					continue;
				case "drawingGridVerticalOrigin":
					p.f0009d4 = c0004c.m000c93();
					continue;
				case "doNotShadeFormData":
					p.f0009d5 = c0004c.m000c94();
					continue;
				case "noPunctuationKerning":
					p.f0009d6 = !c0004c.m000c94();
					continue;
				case "characterSpacingControl":
					p.f0009d7 = c0000ce.m000228(c0004c.m000c92());
					continue;
				case "printTwoOnOne":
					p.f0009d8 = c0004c.m000c94();
					continue;
				case "strictFirstAndLastChars":
					p.f0009d9 = c0004c.m000c94();
					continue;
				case "noLineBreaksAfter":
					p.f0009da = c0004c.m000c92();
					continue;
				case "noLineBreaksBefore":
					p.f0009db = c0004c.m000c92();
					continue;
				case "footnotePr":
				case "endnotePr":
					c00010d.m000281(c0004c, c0004c.p0001e3, p00001f.p000619.f0009f1);
					continue;
				case "compat":
					c00010d.m00027f(c0004c, f0009f2);
					continue;
				case "docVars":
					c00010d.m000280(c0004c, p00001f.p00061b);
					continue;
				case "uiCompat97To2003":
					f0009f2.p0002d6 = c0004c.m000c94();
					continue;
				case "revisionView":
					c00010d.m000367(c0004c, p);
					continue;
				}
				c0004c.m00087d();
			}
			p0.m0013ac();
		}

		// Token: 0x06001CA3 RID: 7331 RVA: 0x00094C10 File Offset: 0x00092E10
		private static void m00027b(c0004c6 p0, ViewOptions p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "val"))
					{
						if (p0001e == "percent")
						{
							p1.ZoomPercent = c000239.m00076c(p0.p000158);
						}
					}
					else
					{
						p1.ZoomType = c0000ce.m00022e(p0.p000158);
					}
				}
			}
		}

		// Token: 0x06001CA4 RID: 7332 RVA: 0x00094C74 File Offset: 0x00092E74
		private static void m00027c(c0004c6 p0, c0001d1 p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "spelling"))
					{
						if (p0001e == "grammar")
						{
							p1.f0009ad = c0000ce.m00022a(p0.p000158);
						}
					}
					else
					{
						p1.f0009ac = c0000ce.m00022a(p0.p000158);
					}
				}
			}
		}

		// Token: 0x06001CA5 RID: 7333 RVA: 0x00094CD8 File Offset: 0x00092ED8
		private static void m000365(c0004c6 p0, c0001d1 p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null && p0001e == "recommended")
				{
					p1.f0009bf.ReadOnlyRecommended = c0001b6.m0005f1(p0.p000158);
				}
				else
				{
					c00010d.m000366(p0, p1.f0009bf.p000157);
				}
			}
		}

		// Token: 0x06001CA6 RID: 7334 RVA: 0x00094D30 File Offset: 0x00092F30
		private static void m00027e(c0004c6 p0, c0001e4 p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (p0001e == "edit")
					{
						p1.p000150 = c0000ce.m000226(p0.p000158);
						continue;
					}
					if (p0001e == "formatting")
					{
						p1.p000153 = c0001b6.m0005f1(p0.p000158);
						continue;
					}
					if (p0001e == "enforcement")
					{
						p1.p000151 = c0001b6.m0005f1(p0.p000158);
						continue;
					}
				}
				c00010d.m000366(p0, p1.p000157);
			}
		}

		// Token: 0x06001CA7 RID: 7335 RVA: 0x00094DC8 File Offset: 0x00092FC8
		private static void m000366(c0004c6 p0, c00007d p1)
		{
			string p0001e;
			switch (p0001e = p0.p0001e3)
			{
			case "cryptProviderType":
			case "cryptAlgorithmClass":
			case "cryptAlgorithmType":
				break;
			case "cryptAlgorithmSid":
				p1.f00019b = c000239.m00076c(p0.p000158);
				return;
			case "cryptSpinCount":
				p1.f00019c = c000239.m00076c(p0.p000158);
				return;
			case "hash":
				p1.f00019a = Convert.FromBase64String(p0.p000158);
				return;
			case "salt":
				p1.f000016 = Convert.FromBase64String(p0.p000158);
				break;

				return;
			}
		}

		// Token: 0x06001CA8 RID: 7336 RVA: 0x00094EC8 File Offset: 0x000930C8
		private static void m00027f(c0004c6 p0, CompatibilityOptions p1)
		{
			while (p0.m000238("compat"))
			{
				string p0001e;
				switch (p0001e = p0.p0001e3)
				{
				case "adjustLineHeightInTable":
					p1.AdjustLineHeightInTable = p0.m000c94();
					continue;
				case "alignTablesRowByRow":
					p1.AlignTablesRowByRow = p0.m000c94();
					continue;
				case "allowSpaceOfSameStyleInTable":
					p1.AllowSpaceOfSameStyleInTable = p0.m000c94();
					continue;
				case "applyBreakingRules":
					p1.ApplyBreakingRules = p0.m000c94();
					continue;
				case "autofitToFirstFixedWidthCell":
					p1.AutofitToFirstFixedWidthCell = p0.m000c94();
					continue;
				case "autoSpaceLikeWord95":
					p1.p0002d3 = p0.m000c94();
					continue;
				case "balanceSingleByteDoubleByteWidth":
					p1.BalanceSingleByteDoubleByteWidth = p0.m000c94();
					continue;
				case "cachedColBalance":
					p1.CachedColBalance = p0.m000c94();
					continue;
				case "convMailMergeEsc":
					p1.ConvMailMergeEsc = p0.m000c94();
					continue;
				case "displayHangulFixedWidth":
					p1.DisplayHangulFixedWidth = p0.m000c94();
					continue;
				case "doNotAutofitConstrainedTables":
					p1.DoNotAutofitConstrainedTables = p0.m000c94();
					continue;
				case "doNotBreakConstrainedForcedTable":
					p1.DoNotBreakConstrainedForcedTable = p0.m000c94();
					continue;
				case "doNotBreakWrappedTables":
					p1.DoNotBreakWrappedTables = p0.m000c94();
					continue;
				case "doNotExpandShiftReturn":
					p1.DoNotExpandShiftReturn = p0.m000c94();
					continue;
				case "doNotLeaveBackslashAlone":
					p1.DoNotLeaveBackslashAlone = p0.m000c94();
					continue;
				case "doNotSnapToGridInCell":
					p1.DoNotSnapToGridInCell = p0.m000c94();
					continue;
				case "doNotSuppressIndentation":
					p1.DoNotSuppressIndentation = p0.m000c94();
					continue;
				case "doNotSuppressParagraphBorders":
					p1.DoNotSuppressParagraphBorders = p0.m000c94();
					continue;
				case "doNotUseEastAsianBreakRules":
					p1.DoNotUseEastAsianBreakRules = p0.m000c94();
					continue;
				case "doNotUseHTMLParagraphAutoSpacing":
					p1.DoNotUseHTMLParagraphAutoSpacing = p0.m000c94();
					continue;
				case "doNotUseIndentAsNumberingTabStop":
					p1.DoNotUseIndentAsNumberingTabStop = p0.m000c94();
					continue;
				case "doNotVertAlignCellWithSp":
					p1.DoNotVertAlignCellWithSp = p0.m000c94();
					continue;
				case "doNotVertAlignInTxbx":
					p1.DoNotVertAlignInTxbx = p0.m000c94();
					continue;
				case "doNotWrapTextWithPunct":
					p1.DoNotWrapTextWithPunct = p0.m000c94();
					continue;
				case "footnoteLayoutLikeWW8":
					p1.p0002d2 = p0.m000c94();
					continue;
				case "forgetLastTabAlignment":
					p1.ForgetLastTabAlignment = p0.m000c94();
					continue;
				case "growAutofit":
					p1.GrowAutofit = p0.m000c94();
					continue;
				case "layoutRawTableWidth":
					p1.LayoutRawTableWidth = p0.m000c94();
					continue;
				case "layoutTableRowsApart":
					p1.LayoutTableRowsApart = p0.m000c94();
					continue;
				case "lineWrapLikeWord6":
					p1.p0002d0 = p0.m000c94();
					continue;
				case "mwSmallCaps":
					p1.MWSmallCaps = p0.m000c94();
					continue;
				case "noColumnBalance":
					p1.NoColumnBalance = p0.m000c94();
					continue;
				case "noExtraLineSpacing":
					p1.NoExtraLineSpacing = p0.m000c94();
					continue;
				case "noLeading":
					p1.NoLeading = p0.m000c94();
					continue;
				case "noSpaceRaiseLower":
					p1.NoSpaceRaiseLower = p0.m000c94();
					continue;
				case "noTabHangInd":
					p1.NoTabHangInd = p0.m000c94();
					continue;
				case "printBodyTextBeforeHeader":
					p1.BrintBodyTextBeforeHeader = p0.m000c94();
					continue;
				case "printColBlack":
					p1.PrintColBlack = p0.m000c94();
					continue;
				case "selectFldWithFirstOrLastChar":
					p1.SelectFldWithFirstOrLastChar = p0.m000c94();
					continue;
				case "shapeLayoutLikeWW8":
					p1.p0002d1 = p0.m000c94();
					continue;
				case "showBreaksInFrames":
					p1.ShowBreaksInFrames = p0.m000c94();
					continue;
				case "spaceForUL":
					p1.SpaceForUL = p0.m000c94();
					continue;
				case "spacingInWholePoints":
					p1.SpacingInWholePoints = p0.m000c94();
					continue;
				case "splitPgBreakAndParaMark":
					p1.SplitPgBreakAndParaMark = p0.m000c94();
					continue;
				case "subFontBySize":
					p1.SubFontBySize = p0.m000c94();
					continue;
				case "suppressBottomSpacing":
					p1.SuppressBottomSpacing = p0.m000c94();
					continue;
				case "suppressSpacingAtTopOfPage":
					p1.SuppressSpacingAtTopOfPage = p0.m000c94();
					continue;
				case "suppressSpBfAfterPgBrk":
					p1.SuppressSpBfAfterPgBrk = p0.m000c94();
					continue;
				case "suppressTopSpacing":
					p1.SuppressTopSpacing = p0.m000c94();
					continue;
				case "suppressTopSpacingWP":
					p1.SuppressTopSpacingWP = p0.m000c94();
					continue;
				case "swapBordersFacingPages":
					p1.SwapBordersFacingPgs = p0.m000c94();
					continue;
				case "truncateFontHeightsLikeWP6":
					p1.p0002cf = p0.m000c94();
					continue;
				case "ulTrailSpace":
					p1.UlTrailSpace = p0.m000c94();
					continue;
				case "underlineTabInNumList":
					p1.UnderlineTabInNumList = p0.m000c94();
					continue;
				case "useAltKinsokuLineBreakRules":
					p1.UseAltKinsokuLineBreakRules = p0.m000c94();
					continue;
				case "useAnsiKerningPairs":
					p1.UseAnsiKerningPairs = p0.m000c94();
					continue;
				case "useFELayout":
					p1.UseFELayout = p0.m000c94();
					continue;
				case "useNormalStyleForList":
					p1.UseNormalStyleForList = p0.m000c94();
					continue;
				case "usePrinterMetrics":
					p1.UsePrinterMetrics = p0.m000c94();
					continue;
				case "useSingleBorderforContiguousCells":
					p1.UseSingleBorderforContiguousCells = p0.m000c94();
					continue;
				case "useWord2002TableStyleRules":
					p1.p0002d5 = p0.m000c94();
					continue;
				case "useWord97LineBreakRules":
					p1.p0002d4 = p0.m000c94();
					continue;
				case "wpJustification":
					p1.WPJustification = p0.m000c94();
					continue;
				case "wpSpaceWidth":
					p1.WPSpaceWidth = p0.m000c94();
					continue;
				case "wrapTrailSpaces":
					p1.WrapTrailSpaces = p0.m000c94();
					continue;
				}
				p0.m00087d();
			}
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x000957B8 File Offset: 0x000939B8
		private static void m000280(c0004c6 p0, VariableCollection p1)
		{
			while (p0.m000238("docVars"))
			{
				if (p0.p0001e3 == "docVar")
				{
					string text = null;
					string value = null;
					while (p0.m000881())
					{
						string p0001e;
						if ((p0001e = p0.p0001e3) != null)
						{
							if (!(p0001e == "name"))
							{
								if (p0001e == "val")
								{
									value = p0.p000158;
								}
							}
							else
							{
								text = p0.p000158;
							}
						}
					}
					if (text != null)
					{
						p1.Add(text, value);
					}
				}
				else
				{
					p0.m00087d();
				}
			}
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x00095844 File Offset: 0x00093A44
		private static void m000367(c0004c6 p0, c0001d1 p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "comments"))
					{
						if (!(p0001e == "formatting"))
						{
							if (!(p0001e == "inkAnnotations"))
							{
								if (!(p0001e == "insDel"))
								{
									if (p0001e == "markup")
									{
										p1.f0009b9 = c0001b6.m0005f1(p0.p000158);
									}
								}
								else
								{
									p1.f0009bb = c0001b6.m0005f1(p0.p000158);
								}
							}
							else
							{
								p1.f0009bd = c0001b6.m0005f1(p0.p000158);
							}
						}
						else
						{
							p1.f0009bc = c0001b6.m0005f1(p0.p000158);
						}
					}
					else
					{
						p1.f0009ba = c0001b6.m0005f1(p0.p000158);
					}
				}
			}
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x00095910 File Offset: 0x00093B10
		internal static void m000281(c0004c6 p0, string p1, c000212 p2)
		{
			int num = (p1 == "endnotePr") ? 100 : 0;
			while (p0.m000238(p1))
			{
				string p0001e;
				switch (p0001e = p0.p0001e3)
				{
				case "pos":
					p2.SetAttr(2500 + num, c000108.m000354(p0.m000c92()));
					continue;
				case "numFmt":
					p2.SetAttr(2530 + num, c0000f3.m0002eb(p0.m000c92()));
					continue;
				case "numStart":
					p2.SetAttr(2520 + num, p0.m000c93());
					continue;
				case "numRestart":
					p2.SetAttr(2510 + num, c000108.m000352(p0.m000c92()));
					continue;
				case "footnote":
				case "endnote":
					p0.m00087d();
					continue;
				}
				p0.m00087d();
			}
		}
	}
}
