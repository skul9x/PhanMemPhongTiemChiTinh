using System;
using System.Collections.Generic;
using Aspose.Words.NS012;
using Aspose.Words.NS048;

namespace Aspose.Words.NS046
{
	// Token: 0x020003D3 RID: 979
	internal class c00037a : c0003a0
	{
		// Token: 0x060022DB RID: 8923 RVA: 0x000BC624 File Offset: 0x000BA824
		internal c00037a(c000395 context) : base(context)
		{
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x000BC630 File Offset: 0x000BA830
		protected override bool ParseSingleToken(c000389 token)
		{
			c0001d1 p = base.p000275.p00001f.p000619;
			return c00037a.m00132b(p, token) || c00037a.m00132c(p, token) || c00037a.m00132d(p.f0009f1, token) || c00037a.m00132e(p, token) || this.m00132f(token) || c00037a.m001330(p, token) || c00037a.m001331(p, token) || c00037a.m00027e(p, token) || c00037a.m000365(p, token) || c00037a.m001332(p, token) || c00037a.m001333(p, token) || c00037a.m001334(p, token) || c00037a.m001335(p, token) || this.m00132f(token);
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x000BC6F0 File Offset: 0x000BA8F0
		private static bool m00132b(c0001d1 p0, c000389 p1)
		{
			object obj = c0003c3.m000b61(p1.m000a76());
			if (obj != null)
			{
				p0.f0009d7 = (enum00007c)obj;
				return true;
			}
			string key;
			if ((key = p1.m000a76()) != null)
			{
				if (c000341.f001346 == null)
				{
					c000341.f001346 = new Dictionary<string, int>(15)
					{
						{
							"\\deftab",
							0
						},
						{
							"\\hyphauto",
							1
						},
						{
							"\\hyphhotz",
							2
						},
						{
							"\\hyphconsec",
							3
						},
						{
							"\\hyphcaps",
							4
						},
						{
							"\\fracwidth",
							5
						},
						{
							"\\psover",
							6
						},
						{
							"\\doctemp",
							7
						},
						{
							"\\doctype",
							8
						},
						{
							"\\showplaceholdtext",
							9
						},
						{
							"\\showxmlerrors",
							10
						},
						{
							"\\stylelockqfset",
							11
						},
						{
							"\\stylelocktheme",
							12
						},
						{
							"\\stylesortmethod",
							13
						},
						{
							"\\nouicompat",
							14
						}
					};
				}
				int num;
				if (c000341.f001346.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						p0.f0009c0 = p1.m000a81();
						break;
					case 1:
						p0.f0009c1 = p1.m000a78();
						break;
					case 2:
						p0.f0009c3 = p1.m000a81();
						break;
					case 3:
						p0.f0009c2 = p1.m000a81();
						break;
					case 4:
						p0.f0009c4 = !p1.m000a78();
						break;
					case 5:
						p0.f0009a0 = true;
						break;
					case 6:
						p0.f00099f = true;
						break;
					case 7:
						p0.f000a01 = true;
						break;
					case 8:
						p0.f0009b6 = (enum0001d0)p1.m000a81();
						break;
					case 9:
						p0.f0009e9 = p1.m000a78();
						break;
					case 10:
						p0.f0009ea = !p1.m000a78();
						break;
					case 11:
						p0.f0009b0 = true;
						break;
					case 12:
						p0.f0009b1 = true;
						break;
					case 13:
						p0.f0009b3 = p1.m000a81();
						break;
					case 14:
						p0.f0009f2.p0002d6 = false;
						break;
					default:
						return false;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x000BC92C File Offset: 0x000BAB2C
		private static bool m00132c(c0001d1 p0, c000389 p1)
		{
			string a;
			if ((a = p1.m000a76()) != null)
			{
				if (!(a == "\\viewkind"))
				{
					if (!(a == "\\viewscale"))
					{
						if (!(a == "\\viewzk"))
						{
							if (!(a == "\\viewbksp"))
							{
								if (!(a == "\\viewnobound"))
								{
									return false;
								}
								p0.f0009f3.DoNotDisplayPageBoundaries = p1.m000a78();
							}
							else
							{
								p0.f0009f3.DisplayBackgroundShape = p1.m000a78();
							}
						}
						else
						{
							p0.f0009f3.ZoomType = (ZoomType)p1.m000a81();
						}
					}
					else
					{
						p0.f0009f3.ZoomPercent = p1.m000a81();
					}
				}
				else
				{
					p0.f0009f3.ViewType = (ViewType)p1.m000a81();
				}
				return true;
			}
			return false;
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x000BC9EC File Offset: 0x000BABEC
		private static bool m00132d(c000212 p0, c000389 p1)
		{
			object obj = c0003c3.m000b55(p1.m000a76());
			if (obj != null)
			{
				p0.SetAttr(2500, (FootnoteLocation)obj);
				return true;
			}
			obj = c0003c3.m000b57(p1.m000a76());
			if (obj != null)
			{
				p0.SetAttr(2600, (FootnoteLocation)obj);
				return true;
			}
			obj = c0003c3.m000b59(p1.m000a76());
			if (obj != null)
			{
				p0.SetAttr(2510, (FootnoteNumberingRule)obj);
				return true;
			}
			obj = c0003c3.m000b5b(p1.m000a76());
			if (obj != null)
			{
				p0.SetAttr(2610, (FootnoteNumberingRule)obj);
				return true;
			}
			obj = c0003c3.m000b5d(p1.m000a76());
			if (obj != null)
			{
				p0.SetAttr(2530, (NumberStyle)obj);
				return true;
			}
			obj = c0003c3.m000b5f(p1.m000a76());
			if (obj != null)
			{
				p0.SetAttr(2630, (NumberStyle)obj);
				return true;
			}
			string a;
			if ((a = p1.m000a76()) != null)
			{
				if (!(a == "\\ftnstart"))
				{
					if (!(a == "\\aftnstart"))
					{
						return false;
					}
					p0.SetAttr(2620, p1.m000a81());
				}
				else
				{
					p0.SetAttr(2520, p1.m000a81());
				}
				return true;
			}
			return false;
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x000BCB3C File Offset: 0x000BAD3C
		private static bool m00132e(c0001d1 p0, c000389 p1)
		{
			string a;
			if ((a = p1.m000a76()) != null && a == "\\linkstyles")
			{
				p0.f0009af = true;
				return true;
			}
			return false;
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x000BCB6C File Offset: 0x000BAD6C
		private bool m00132f(c000389 p0)
		{
			c0001d1 p = base.p000275.p00001f.p000619;
			string key;
			if ((key = p0.m000a76()) != null)
			{
				if (c000341.f001347 == null)
				{
					c000341.f001347 = new Dictionary<string, int>(14)
					{
						{
							"\\facingp",
							0
						},
						{
							"\\margmirror",
							1
						},
						{
							"\\gutterprl",
							2
						},
						{
							"\\widowctrl",
							3
						},
						{
							"\\twoonone",
							4
						},
						{
							"\\bookfold",
							5
						},
						{
							"\\bookfoldrev",
							6
						},
						{
							"\\bookfoldsheets",
							7
						},
						{
							"\\paperw",
							8
						},
						{
							"\\paperh",
							9
						},
						{
							"\\margl",
							10
						},
						{
							"\\margr",
							11
						},
						{
							"\\margt",
							12
						},
						{
							"\\margb",
							13
						}
					};
				}
				int num;
				if (c000341.f001347.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						p.f0009ca = true;
						break;
					case 1:
						p.f0009a6 = true;
						break;
					case 2:
						p.f0009aa = true;
						break;
					case 3:
						p.f0009fa = true;
						break;
					case 4:
						p.f0009d8 = true;
						break;
					case 5:
						p.f0009cc = true;
						break;
					case 6:
						p.f0009cb = true;
						break;
					case 7:
						p.f0009cd = p0.m000a81();
						break;
					case 8:
						base.p000275.p000444 = p0.m000a81();
						base.p000275.p000287.p000261.p0000ae.SetAttr(2260, p0.m000a81());
						break;
					case 9:
						base.p000275.p000445 = p0.m000a81();
						base.p000275.p000287.p000261.p0000ae.SetAttr(2270, p0.m000a81());
						break;
					case 10:
						base.p000275.p000605 = p0.m000a81();
						base.p000275.p000287.p000261.p0000ae.SetAttr(2280, p0.m000a81());
						break;
					case 11:
						base.p000275.p000606 = p0.m000a81();
						base.p000275.p000287.p000261.p0000ae.SetAttr(2290, p0.m000a81());
						break;
					case 12:
						base.p000275.p000607 = p0.m000a81();
						base.p000275.p000287.p000261.p0000ae.SetAttr(2300, p0.m000a81());
						break;
					case 13:
						base.p000275.p000608 = p0.m000a81();
						base.p000275.p000287.p000261.p0000ae.SetAttr(2310, p0.m000a81());
						break;
					default:
						return false;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x000BCEB8 File Offset: 0x000BB0B8
		private static bool m001330(c0001d1 p0, c000389 p1)
		{
			CompatibilityOptions f0009f = p0.f0009f2;
			string key;
			if ((key = p1.m000a76()) != null)
			{
				if (c000341.f001348 == null)
				{
					c000341.f001348 = new Dictionary<string, int>(50)
					{
						{
							"\\nospaceforul",
							0
						},
						{
							"\\nolnhtadjtbl",
							1
						},
						{
							"\\alntblind",
							2
						},
						{
							"\\lyttblrtgr",
							3
						},
						{
							"\\nogrowautofit",
							4
						},
						{
							"\\oldas",
							5
						},
						{
							"\\dntblnsbdb",
							6
						},
						{
							"\\otblrul",
							7
						},
						{
							"\\noxlattoyen",
							8
						},
						{
							"\\wpjst",
							9
						},
						{
							"\\notabind",
							10
						},
						{
							"\\noextrasprl",
							11
						},
						{
							"\\nolead",
							12
						},
						{
							"\\wrppunct",
							13
						},
						{
							"\\nocolbal",
							14
						},
						{
							"\\transmf",
							15
						},
						{
							"\\nobrkwrptbl",
							16
						},
						{
							"\\lytexcttp",
							17
						},
						{
							"\\expshrtn",
							18
						},
						{
							"\\snaptogridincell",
							19
						},
						{
							"\\asianbrkrule",
							20
						},
						{
							"\\htmautsp",
							21
						},
						{
							"\\noultrlspc",
							22
						},
						{
							"\\truncex",
							23
						},
						{
							"\\useltbaln",
							24
						},
						{
							"\\splytwnine",
							25
						},
						{
							"\\ftnlytwnine",
							26
						},
						{
							"\\lytcalctblwd",
							27
						},
						{
							"\\oldlinewrap",
							28
						},
						{
							"\\bdbfhdr",
							29
						},
						{
							"\\prcolbl",
							30
						},
						{
							"\\allowfieldendsel",
							31
						},
						{
							"\\wpsp",
							32
						},
						{
							"\\brkfrm",
							33
						},
						{
							"\\subfontbysize",
							34
						},
						{
							"\\sprsbsp",
							35
						},
						{
							"\\sprstsp",
							36
						},
						{
							"\\sprstsm",
							37
						},
						{
							"\\sprslnsp",
							38
						},
						{
							"\\sprsspbf",
							39
						},
						{
							"\\swpbdr",
							40
						},
						{
							"\\cvmme",
							41
						},
						{
							"\\truncatefontheight",
							42
						},
						{
							"\\msmcap",
							43
						},
						{
							"\\ApplyBrkRules",
							44
						},
						{
							"\\lytprtmet",
							45
						},
						{
							"\\newtblstyruls",
							46
						},
						{
							"\\bdrrlswsix",
							47
						},
						{
							"\\lnbrkrule",
							48
						},
						{
							"\\wraptrsp",
							49
						}
					};
				}
				int num;
				if (c000341.f001348.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						f0009f.SpaceForUL = false;
						break;
					case 1:
						f0009f.AdjustLineHeightInTable = false;
						break;
					case 2:
						f0009f.AlignTablesRowByRow = false;
						break;
					case 3:
						f0009f.LayoutTableRowsApart = false;
						break;
					case 4:
						f0009f.GrowAutofit = false;
						break;
					case 5:
						f0009f.p0002d3 = true;
						break;
					case 6:
						f0009f.BalanceSingleByteDoubleByteWidth = false;
						break;
					case 7:
						f0009f.UseSingleBorderforContiguousCells = true;
						break;
					case 8:
						f0009f.DoNotLeaveBackslashAlone = false;
						break;
					case 9:
						f0009f.WPJustification = true;
						break;
					case 10:
						f0009f.NoTabHangInd = true;
						break;
					case 11:
						f0009f.NoSpaceRaiseLower = true;
						break;
					case 12:
						f0009f.NoLeading = true;
						break;
					case 13:
						f0009f.DoNotWrapTextWithPunct = false;
						break;
					case 14:
						f0009f.NoColumnBalance = true;
						break;
					case 15:
						f0009f.TransparentMetafiles = true;
						break;
					case 16:
						f0009f.DoNotBreakWrappedTables = false;
						break;
					case 17:
						f0009f.NoExtraLineSpacing = true;
						break;
					case 18:
						f0009f.DoNotExpandShiftReturn = false;
						break;
					case 19:
						f0009f.DoNotSnapToGridInCell = false;
						break;
					case 20:
						f0009f.DoNotUseEastAsianBreakRules = false;
						break;
					case 21:
						f0009f.DoNotUseHTMLParagraphAutoSpacing = false;
						break;
					case 22:
						f0009f.UlTrailSpace = false;
						break;
					case 23:
						f0009f.SpacingInWholePoints = true;
						break;
					case 24:
						f0009f.ForgetLastTabAlignment = false;
						break;
					case 25:
						f0009f.p0002d1 = false;
						break;
					case 26:
						f0009f.p0002d2 = false;
						break;
					case 27:
						f0009f.LayoutRawTableWidth = false;
						break;
					case 28:
						f0009f.p0002d0 = true;
						break;
					case 29:
						f0009f.BrintBodyTextBeforeHeader = true;
						break;
					case 30:
						f0009f.PrintColBlack = true;
						break;
					case 31:
						f0009f.SelectFldWithFirstOrLastChar = false;
						break;
					case 32:
						f0009f.WPSpaceWidth = true;
						break;
					case 33:
						f0009f.ShowBreaksInFrames = true;
						break;
					case 34:
						f0009f.SubFontBySize = true;
						break;
					case 35:
						f0009f.SuppressBottomSpacing = true;
						break;
					case 36:
						f0009f.SuppressTopSpacing = true;
						break;
					case 37:
						f0009f.SuppressSpacingAtTopOfPage = true;
						break;
					case 38:
						f0009f.SuppressTopSpacingWP = true;
						break;
					case 39:
						f0009f.SuppressSpBfAfterPgBrk = true;
						break;
					case 40:
						f0009f.SwapBordersFacingPgs = true;
						break;
					case 41:
						f0009f.ConvMailMergeEsc = true;
						break;
					case 42:
						f0009f.p0002cf = true;
						break;
					case 43:
						f0009f.MWSmallCaps = true;
						break;
					case 44:
						f0009f.ApplyBreakingRules = true;
						break;
					case 45:
						f0009f.UsePrinterMetrics = true;
						break;
					case 46:
						f0009f.p0002d5 = false;
						break;
					case 47:
						f0009f.DoNotSuppressParagraphBorders = true;
						break;
					case 48:
						f0009f.p0002d4 = false;
						break;
					case 49:
						f0009f.WrapTrailSpaces = true;
						break;
					default:
						return false;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x060022E3 RID: 8931 RVA: 0x000BD498 File Offset: 0x000BB698
		private static bool m001331(c0001d1 p0, c000389 p1)
		{
			string a;
			if ((a = p1.m000a76()) != null)
			{
				if (!(a == "\\formshade"))
				{
					if (!(a == "\\printdata"))
					{
						return false;
					}
					p0.f0009a1 = true;
				}
				else
				{
					p0.f0009d5 = false;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060022E4 RID: 8932 RVA: 0x000BD4E0 File Offset: 0x000BB6E0
		private static bool m00027e(c0001d1 p0, c000389 p1)
		{
			c0001e4 f0009be = p0.f0009be;
			string key;
			if ((key = p1.m000a76()) != null)
			{
				if (c000341.f001349 == null)
				{
					c000341.f001349 = new Dictionary<string, int>(8)
					{
						{
							"\\revprot",
							0
						},
						{
							"\\annotprot",
							1
						},
						{
							"\\formprot",
							2
						},
						{
							"\\readprot",
							3
						},
						{
							"\\protlevel",
							4
						},
						{
							"\\enforceprot",
							5
						},
						{
							"\\stylelock",
							6
						},
						{
							"\\autofmtoverride",
							7
						}
					};
				}
				int num;
				if (c000341.f001349.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						f0009be.p000152 = ProtectionType.AllowOnlyRevisions;
						break;
					case 1:
						f0009be.p000152 = ProtectionType.AllowOnlyComments;
						break;
					case 2:
						f0009be.p000152 = ProtectionType.AllowOnlyFormFields;
						break;
					case 3:
						f0009be.p000152 = ProtectionType.ReadOnly;
						break;
					case 4:
						f0009be.p000152 = (ProtectionType)p1.m000a81();
						break;
					case 5:
						f0009be.p000151 = p1.m000a78();
						break;
					case 6:
						f0009be.p000153 = true;
						break;
					case 7:
						p0.f0009be.p000155 = true;
						break;
					default:
						return false;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x060022E5 RID: 8933 RVA: 0x000BD610 File Offset: 0x000BB810
		private static bool m000365(c0001d1 p0, c000389 p1)
		{
			string a;
			if ((a = p1.m000a76()) != null && a == "\\readonlyrecommended")
			{
				p0.f0009bf.ReadOnlyRecommended = true;
				return true;
			}
			return false;
		}

		// Token: 0x060022E6 RID: 8934 RVA: 0x000BD648 File Offset: 0x000BB848
		private static bool m001332(c0001d1 p0, c000389 p1)
		{
			string a;
			if ((a = p1.m000a76()) != null && a == "\\revisions")
			{
				p0.f0009b8 = true;
				return true;
			}
			return false;
		}

		// Token: 0x060022E7 RID: 8935 RVA: 0x000BD678 File Offset: 0x000BB878
		private static bool m001333(c0001d1 p0, c000389 p1)
		{
			string a;
			if ((a = p1.m000a76()) != null && a == "\\nojkernpunct")
			{
				p0.f0009d6 = false;
				return true;
			}
			return false;
		}

		// Token: 0x060022E8 RID: 8936 RVA: 0x000BD6A8 File Offset: 0x000BB8A8
		private static bool m001334(c0001d1 p0, c000389 p1)
		{
			string key;
			if ((key = p1.m000a76()) != null)
			{
				if (c000341.f00134a == null)
				{
					c000341.f00134a = new Dictionary<string, int>(7)
					{
						{
							"\\dghspace",
							0
						},
						{
							"\\dgvspace",
							1
						},
						{
							"\\dghorigin",
							2
						},
						{
							"\\dgvorigin",
							3
						},
						{
							"\\dghshow",
							4
						},
						{
							"\\dgvshow",
							5
						},
						{
							"\\dgmargin",
							6
						}
					};
				}
				int num;
				if (c000341.f00134a.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						p0.f0009ce = p1.m000a81();
						break;
					case 1:
						p0.f0009cf = p1.m000a81();
						break;
					case 2:
						p0.f0009d3 = p1.m000a81();
						break;
					case 3:
						p0.f0009d4 = p1.m000a81();
						break;
					case 4:
						p0.f0009d0 = p1.m000a81();
						break;
					case 5:
						p0.f0009d1 = p1.m000a81();
						break;
					case 6:
						p0.f0009d2 = true;
						break;
					default:
						return false;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x000BD7C4 File Offset: 0x000BB9C4
		private static bool m001335(c0001d1 p0, c000389 p1)
		{
			string a;
			if ((a = p1.m000a76()) != null)
			{
				if (!(a == "\\pgbrdrhead"))
				{
					if (!(a == "\\pgbrdrfoot"))
					{
						if (!(a == "\\pgbrdrsnap"))
						{
							return false;
						}
						p0.f0009a7 = true;
					}
					else
					{
						p0.f0009a9 = false;
					}
				}
				else
				{
					p0.f0009a8 = false;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x000BD824 File Offset: 0x000BBA24
		protected override bool SearchInEnums(c000389 token)
		{
			return false;
		}
	}
}
