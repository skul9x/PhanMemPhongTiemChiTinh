using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using GemBox.Spreadsheet;

// Token: 0x02000048 RID: 72
internal class d7
{
	// Token: 0x060002A7 RID: 679 RVA: 0x00016B2C File Offset: 0x00015B2C
	public d7(ExcelFile A_0, XlsOptions A_1, string A_2)
	{
		this.a = A_0;
		this.g = A_1;
		this.n = A_2;
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x00016BB0 File Offset: 0x00015BB0
	public void a(bx A_0)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		string[] array = null;
		bool flag = false;
		int a_ = -1;
		int num4 = -1;
		a1 a = null;
		if ((this.g & XlsOptions.PreserveGlobalRecords) != XlsOptions.None)
		{
			this.a.w = new du();
		}
		else
		{
			this.a.w = null;
		}
		d7.a(ref this.c);
		using (IEnumerator enumerator = A_0.b())
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				en en = (en)obj;
				string text = en.h();
				if (text != "Continue")
				{
					a_ = en.g();
				}
				string key;
				if ((key = text) != null)
				{
					if (ep.q == null)
					{
						ep.q = new Dictionary<string, int>(80)
						{
							{
								"BOF",
								0
							},
							{
								"EOF",
								1
							},
							{
								"BoundSheet",
								2
							},
							{
								"SST",
								3
							},
							{
								"Palette",
								4
							},
							{
								"Format",
								5
							},
							{
								"Font",
								6
							},
							{
								"XF",
								7
							},
							{
								"HASBASIC",
								8
							},
							{
								"DATEMODE",
								9
							},
							{
								"WRITEPROT",
								10
							},
							{
								"WRITEACCESS",
								11
							},
							{
								"FILESHARING",
								12
							},
							{
								"CODEPAGE",
								13
							},
							{
								"HIDEOBJ",
								14
							},
							{
								"PRECISION",
								15
							},
							{
								"REFRESHALL",
								16
							},
							{
								"BOOKBOOL",
								17
							},
							{
								"USESELFS",
								18
							},
							{
								"COUNTRY",
								19
							},
							{
								"SUPBOOK",
								20
							},
							{
								"NAME",
								21
							},
							{
								"EXTERNSHEET",
								22
							},
							{
								"WINDOWPROTECT",
								23
							},
							{
								"OBJECTPROTECT",
								24
							},
							{
								"NOTE",
								25
							},
							{
								"Continue",
								26
							},
							{
								"Protect",
								27
							},
							{
								"ColumnInfo",
								28
							},
							{
								"Row",
								29
							},
							{
								"MergedCells",
								30
							},
							{
								"WSBool",
								31
							},
							{
								"LabelSST",
								32
							},
							{
								"Label",
								33
							},
							{
								"RK",
								34
							},
							{
								"Number",
								35
							},
							{
								"Blank",
								36
							},
							{
								"Formula",
								37
							},
							{
								"BoolErr",
								38
							},
							{
								"MulRK",
								39
							},
							{
								"MulBlank",
								40
							},
							{
								"Window2",
								41
							},
							{
								"PANE",
								42
							},
							{
								"HORIZONTALPAGEBREAKS",
								43
							},
							{
								"VERTICALPAGEBREAKS",
								44
							},
							{
								"HEADER",
								45
							},
							{
								"FOOTER",
								46
							},
							{
								"SCL",
								47
							},
							{
								"SETUP",
								48
							},
							{
								"DefaultColumnWidth",
								49
							},
							{
								"STANDARDWIDTH",
								50
							},
							{
								"CALCCOUNT",
								51
							},
							{
								"CALCMODE",
								52
							},
							{
								"REFMODE",
								53
							},
							{
								"DELTA",
								54
							},
							{
								"ITERATION",
								55
							},
							{
								"SAVERECALC",
								56
							},
							{
								"PRINTHEADERS",
								57
							},
							{
								"PRINTGRIDLINES",
								58
							},
							{
								"GRIDSET",
								59
							},
							{
								"HCENTER",
								60
							},
							{
								"LEFTMARGIN",
								61
							},
							{
								"RIGHTMARGIN",
								62
							},
							{
								"TOPMARGIN",
								63
							},
							{
								"BOTTOMMARGIN",
								64
							},
							{
								"SORT",
								65
							},
							{
								"SELECTION",
								66
							},
							{
								"LABELRANGES",
								67
							},
							{
								"HLINK",
								68
							},
							{
								"QUICKTIP",
								69
							},
							{
								"DVAL",
								70
							},
							{
								"DV",
								71
							},
							{
								"SHEETLAYOUT",
								72
							},
							{
								"SHEETPROTECTION",
								73
							},
							{
								"RANGEPROTECTION",
								74
							},
							{
								"PASSWORD",
								75
							},
							{
								"CONDFMT",
								76
							},
							{
								"CF",
								77
							},
							{
								"SHRFMLA",
								78
							},
							{
								"STRING",
								79
							}
						};
					}
					int num5;
					if (ep.q.TryGetValue(key, out num5))
					{
						switch (num5)
						{
						case 0:
						{
							num++;
							if (num != 1 || num2 <= 0)
							{
								goto IL_1630;
							}
							ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
							if ((this.g & XlsOptions.PreserveWorksheetRecords) != XlsOptions.None)
							{
								excelWorksheet.t = new du();
								goto IL_1630;
							}
							excelWorksheet.t = null;
							goto IL_1630;
						}
						case 1:
							num--;
							if (num == 0)
							{
								if (num2 == 0)
								{
									this.b();
								}
								if ((this.g & XlsOptions.PreserveWorksheetRecords) != XlsOptions.None)
								{
									if (this.m)
									{
										this.l.Sort();
										for (int i = 0; i < this.l.Count; i++)
										{
											d7.a a2 = (d7.a)this.l[i];
											this.a.Worksheets[num2 - 1].Cells[a2.b, a2.c].Comment.Text = (string)this.k[i];
											this.a.Worksheets[num2 - 1].Cells[a2.b, a2.c].Comment.IsVisible = a2.d;
										}
									}
									this.l.Clear();
									this.k.Clear();
									this.m = true;
								}
								num2++;
								goto IL_1630;
							}
							goto IL_1630;
						case 2:
							this.k = new ArrayList();
							if (num == 1 && num2 == 0)
							{
								string worksheetName = ((eg)en).b.a;
								ExcelWorksheet excelWorksheet = this.a.Worksheets.Add(worksheetName);
								excelWorksheet.Visibility = ((eg)en).c;
								goto IL_1630;
							}
							goto IL_1630;
						case 3:
							if (num == 1 && num2 == 0)
							{
								bc bc = (bc)en;
								array = new string[bc.b];
								this.b = bc.a;
								int j;
								for (j = 0; j < this.b.a.Count; j++)
								{
									array[j] = ((ExcelLongString)this.b.a[j]).a;
								}
								if ((long)(this.b.b + (int)this.b.c) + (long)((ulong)this.b.d) > 0L)
								{
									flag = true;
								}
								num3 = j;
								goto IL_1630;
							}
							goto IL_1630;
						case 4:
							if (num == 1 && num2 == 0)
							{
								this.f(en);
								goto IL_1630;
							}
							goto IL_1630;
						case 5:
							if (num == 1 && num2 == 0)
							{
								this.e(en);
								goto IL_1630;
							}
							goto IL_1630;
						case 6:
						{
							if (num != 1 || num2 != 0)
							{
								goto IL_1630;
							}
							c7 value = this.b(en);
							this.e.Add(value);
							if (this.e.Count == 4)
							{
								this.e.Add(null);
								goto IL_1630;
							}
							goto IL_1630;
						}
						case 7:
							if (num == 1 && num2 == 0)
							{
								this.f.Add(this.a(en));
								goto IL_1630;
							}
							goto IL_1630;
						case 8:
							this.a.x = true;
							goto IL_1630;
						case 9:
						{
							if (num != 1 || num2 != 0)
							{
								goto IL_1630;
							}
							ushort num6 = (ushort)((d3)en).y()[0];
							if (num6 == 1)
							{
								this.a.Use1904DateSystem = true;
								goto IL_1630;
							}
							goto IL_1630;
						}
						case 10:
						case 11:
						case 12:
						case 13:
						case 14:
						case 15:
						case 16:
						case 17:
						case 18:
						case 19:
						case 20:
							if ((this.g & XlsOptions.PreserveGlobalRecords) != XlsOptions.None && num == 1 && num2 == 0)
							{
								this.a.w.a((d3)en);
								goto IL_1630;
							}
							goto IL_1630;
						case 21:
							try
							{
								this.c(en);
								goto IL_1630;
							}
							catch (Exception)
							{
								goto IL_1630;
							}
							break;
						case 22:
							break;
						case 23:
						case 24:
							if (num != 1)
							{
								goto IL_1630;
							}
							if (num2 == 0)
							{
								if ((this.g & XlsOptions.PreserveGlobalRecords) != XlsOptions.None)
								{
									this.a.w.a((d3)en);
									goto IL_1630;
								}
								goto IL_1630;
							}
							else
							{
								if ((this.g & XlsOptions.PreserveWorksheetRecords) != XlsOptions.None)
								{
									ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
									excelWorksheet.t.a((d3)en);
									goto IL_1630;
								}
								goto IL_1630;
							}
							break;
						case 25:
							if (num == 1 && num2 > 0)
							{
								this.a(en, this.a.Worksheets[num2 - 1]);
								goto IL_1630;
							}
							goto IL_1630;
						case 26:
						{
							if (num != 1)
							{
								goto IL_1630;
							}
							co co = (co)en;
							this.b = co.a;
							if (this.b != null)
							{
								int j;
								if (flag)
								{
									num3--;
									string[] array2;
									IntPtr intPtr;
									(array2 = array)[(int)(intPtr = (IntPtr)num3)] = array2[(int)intPtr] + ((ExcelLongString)this.b.a[0]).a;
									j = 1;
								}
								else
								{
									j = 0;
								}
								while (j < this.b.a.Count)
								{
									array[j + num3] = ((ExcelLongString)this.b.a[j]).a;
									j++;
								}
								flag = ((long)(this.b.b + (int)this.b.c) + (long)((ulong)this.b.d) > 0L);
								num3 += j;
								goto IL_1630;
							}
							if (num2 == 0)
							{
								if ((this.g & XlsOptions.PreserveGlobalRecords) != XlsOptions.None)
								{
									this.a.w.a((d3)en, a_);
									goto IL_1630;
								}
								goto IL_1630;
							}
							else
							{
								if ((this.g & XlsOptions.PreserveWorksheetRecords) != XlsOptions.None && num4 == eq.a("TXO").f)
								{
									this.b(en, this.a.Worksheets[num2 - 1]);
									goto IL_1630;
								}
								goto IL_1630;
							}
							break;
						}
						case 27:
						{
							if (num != 1)
							{
								goto IL_1630;
							}
							object[] array3 = ((d3)en).y();
							bool @protected = (ushort)array3[0] == 1;
							if (num2 == 0)
							{
								this.a.Protected = @protected;
								goto IL_1630;
							}
							ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
							excelWorksheet.Protected = @protected;
							goto IL_1630;
						}
						case 28:
							if (num == 1 && num2 > 0)
							{
								this.f(en, this.a.Worksheets[num2 - 1]);
								goto IL_1630;
							}
							goto IL_1630;
						case 29:
							if (num == 1 && num2 > 0)
							{
								this.e(en, this.a.Worksheets[num2 - 1]);
								goto IL_1630;
							}
							goto IL_1630;
						case 30:
							if (num == 1 && num2 > 0)
							{
								this.d(en, this.a.Worksheets[num2 - 1]);
								goto IL_1630;
							}
							goto IL_1630;
						case 31:
							if (num == 1 && num2 > 0)
							{
								this.c(en, this.a.Worksheets[num2 - 1]);
								goto IL_1630;
							}
							goto IL_1630;
						case 32:
						case 33:
						case 34:
						case 35:
						case 36:
						case 37:
						case 38:
							if (num == 1 && num2 > 0)
							{
								ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
								string key2;
								if ((key2 = text) != null)
								{
									if (ep.r == null)
									{
										ep.r = new Dictionary<string, int>(7)
										{
											{
												"LabelSST",
												0
											},
											{
												"Label",
												1
											},
											{
												"RK",
												2
											},
											{
												"Number",
												3
											},
											{
												"Blank",
												4
											},
											{
												"Formula",
												5
											},
											{
												"BoolErr",
												6
											}
										};
									}
									int num7;
									if (ep.r.TryGetValue(key2, out num7))
									{
										CellRecordHeader cellRecordHeader;
										object a_2;
										switch (num7)
										{
										case 0:
										{
											bs bs = (bs)en;
											cellRecordHeader = bs.c();
											a_2 = array[(int)((UIntPtr)bs.f())];
											break;
										}
										case 1:
										{
											object[] array3 = ((d3)en).y();
											cellRecordHeader = (CellRecordHeader)array3[0];
											a_2 = ((ExcelLongString)array3[1]).a;
											break;
										}
										case 2:
										{
											c6 c = (c6)en;
											cellRecordHeader = c.b;
											a_2 = bd.a(c.c);
											break;
										}
										case 3:
										{
											object[] array3 = ((d3)en).y();
											cellRecordHeader = (CellRecordHeader)array3[0];
											a_2 = array3[1];
											break;
										}
										case 4:
										{
											object[] array3 = ((d3)en).y();
											cellRecordHeader = (CellRecordHeader)array3[0];
											a_2 = null;
											break;
										}
										case 5:
										{
											object[] array3 = ((d3)en).y();
											cellRecordHeader = (CellRecordHeader)array3[0];
											if ((this.g & XlsOptions.PreserveWorksheetRecords) != XlsOptions.None)
											{
												a = new a1(this.a.Worksheets[num2 - 1], (object[])array3[1], (fo)array3[2], (object[])array3[4]);
												a_2 = a;
											}
											else
											{
												a_2 = null;
											}
											break;
										}
										case 6:
										{
											object[] array3 = ((d3)en).y();
											cellRecordHeader = (CellRecordHeader)array3[0];
											if ((byte)array3[2] == 0)
											{
												a_2 = a1.a((byte)array3[1]);
											}
											else
											{
												a_2 = a1.b((byte)array3[1]);
											}
											break;
										}
										default:
											goto IL_EE8;
										}
										if ((int)cellRecordHeader.a < this.a.y - this.a.z && num2 - 1 < 5)
										{
											this.a(excelWorksheet, (int)cellRecordHeader.a, (int)cellRecordHeader.b, (int)cellRecordHeader.c, a_2);
											goto IL_1630;
										}
										goto IL_1630;
									}
								}
								IL_EE8:
								throw new Exception("Internal: missing case in reading code.");
							}
							goto IL_1630;
						case 39:
						{
							if (num != 1 || num2 <= 0)
							{
								goto IL_1630;
							}
							ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
							object[] array3 = ((d3)en).y();
							int num8 = (int)((ushort)array3[0]);
							int num9 = (int)((ushort)array3[1]);
							object[] array4 = (object[])array3[2];
							int num10 = (int)((ushort)array3[3]);
							if (num8 < this.a.y - this.a.z && num2 - 1 < 5)
							{
								int k = num9;
								int j = 0;
								while (k <= num10)
								{
									object a_2 = bd.a((uint)array4[j * 2 + 1]);
									this.a(excelWorksheet, num8, k, (int)((ushort)array4[j * 2]), a_2);
									j++;
									k++;
								}
								goto IL_1630;
							}
							goto IL_1630;
						}
						case 40:
						{
							if (num != 1 || num2 <= 0)
							{
								goto IL_1630;
							}
							ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
							object[] array3 = ((d3)en).y();
							ushort num11 = (ushort)array3[0];
							ushort num12 = (ushort)array3[1];
							object[] array5 = (object[])array3[2];
							ushort num13 = (ushort)array3[3];
							if ((int)num11 < this.a.y - this.a.z && num2 - 1 < 5)
							{
								int j = 0;
								while (num12 <= num13)
								{
									excelWorksheet.Cells[(int)num11, (int)num12].Style = (CellStyle)this.f[(int)((ushort)array5[j])];
									j++;
									num12 += 1;
								}
								goto IL_1630;
							}
							goto IL_1630;
						}
						case 41:
						{
							if (num != 1 || num2 <= 0)
							{
								goto IL_1630;
							}
							ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
							c c2 = (c)en;
							excelWorksheet.u = c2.c;
							excelWorksheet.j = c2.d;
							excelWorksheet.k = c2.e;
							int num14 = c2.f;
							int num15 = c2.g;
							if (num14 != 0)
							{
								excelWorksheet.l = num14;
							}
							if (num15 != 0)
							{
								excelWorksheet.m = num15;
							}
							if ((ushort)(excelWorksheet.u & WorksheetWindowOptions.SheetSelected) != 0)
							{
								this.a.Worksheets.ActiveWorksheet = this.a.Worksheets[num2 - 1];
								goto IL_1630;
							}
							goto IL_1630;
						}
						case 42:
							if (num == 1 && num2 > 0)
							{
								ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
								object[] array3 = ((d3)en).y();
								string topLeftCell = CellRange.RowColumnToPosition((int)((ushort)array3[2]), (int)((ushort)array3[3]));
								PanesState state = PanesState.Split;
								bool flag2 = excelWorksheet.a(WorksheetWindowOptions.FrozenPanes);
								bool flag3 = excelWorksheet.a(WorksheetWindowOptions.FrozenNoSplit);
								if (flag2)
								{
									if (flag3)
									{
										state = PanesState.Frozen;
									}
									else
									{
										state = PanesState.FrozenSplit;
									}
								}
								excelWorksheet.Panes = new WorksheetPanes(state, (float)((ushort)array3[0]), (float)((ushort)array3[1]), topLeftCell, (PanePosition)((ushort)array3[4]));
								goto IL_1630;
							}
							goto IL_1630;
						case 43:
						case 44:
						{
							if (num != 1 || num2 <= 0)
							{
								goto IL_1630;
							}
							ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
							object[] array3 = ((d3)en).y();
							string text2;
							if ((text2 = text) == null)
							{
								goto IL_1630;
							}
							if (text2 == "HORIZONTALPAGEBREAKS")
							{
								excelWorksheet.HorizontalPageBreaks.a(array3);
								goto IL_1630;
							}
							if (!(text2 == "VERTICALPAGEBREAKS"))
							{
								goto IL_1630;
							}
							excelWorksheet.VerticalPageBreaks.a(array3);
							goto IL_1630;
						}
						case 45:
						{
							if (num != 1 || num2 <= 0)
							{
								goto IL_1630;
							}
							ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
							ExcelLongString excelLongString = ((e4)en).b;
							if (excelLongString != null)
							{
								excelWorksheet.HeadersFooters.Header = excelLongString.a;
								goto IL_1630;
							}
							goto IL_1630;
						}
						case 46:
						{
							if (num != 1 || num2 <= 0)
							{
								goto IL_1630;
							}
							ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
							ExcelLongString excelLongString2 = ((fb)en).b;
							if (excelLongString2 != null)
							{
								excelWorksheet.HeadersFooters.Footer = excelLongString2.a;
								goto IL_1630;
							}
							goto IL_1630;
						}
						case 47:
						{
							if (num != 1 || num2 <= 0)
							{
								goto IL_1630;
							}
							ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
							object[] array3 = ((d3)en).y();
							int num16 = (int)(100 * (ushort)array3[0] / (ushort)array3[1]);
							if (excelWorksheet.ViewOptions.ShowInPageBreakPreview)
							{
								excelWorksheet.l = num16;
								goto IL_1630;
							}
							excelWorksheet.m = num16;
							goto IL_1630;
						}
						case 48:
						{
							if (num != 1 || num2 <= 0)
							{
								goto IL_1630;
							}
							ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
							object[] array3 = ((d3)en).y();
							ExcelPrintOptions printOptions = excelWorksheet.PrintOptions;
							printOptions.c = (int)((ushort)array3[1]);
							printOptions.d = (ushort)array3[2];
							printOptions.e = (ushort)array3[3];
							printOptions.f = (ushort)array3[4];
							printOptions.a = (dd)array3[5];
							printOptions.i = (double)array3[8];
							printOptions.j = (double)array3[9];
							if ((ushort)(printOptions.a & dd.c) == 0)
							{
								printOptions.b = (ushort)array3[0];
								printOptions.g = (ushort)array3[6];
								printOptions.h = (ushort)array3[7];
								printOptions.k = (ushort)array3[10];
								goto IL_1630;
							}
							goto IL_1630;
						}
						case 49:
							if (num == 1 && num2 > 0)
							{
								ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
								ushort num17 = (ushort)((d3)en).y()[0];
								excelWorksheet.DefaultColumnWidth = (int)(num17 * 256);
								goto IL_1630;
							}
							goto IL_1630;
						case 50:
							if (num == 1 && num2 > 0)
							{
								ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
								ushort defaultColumnWidth = (ushort)((d3)en).y()[0];
								excelWorksheet.DefaultColumnWidth = (int)defaultColumnWidth;
								goto IL_1630;
							}
							goto IL_1630;
						case 51:
						case 52:
						case 53:
						case 54:
						case 55:
						case 56:
						case 57:
						case 58:
						case 59:
						case 60:
						case 61:
						case 62:
						case 63:
						case 64:
						case 65:
						case 66:
						case 67:
						case 68:
						case 69:
						case 70:
						case 71:
						case 72:
						case 73:
						case 74:
						case 75:
							if ((this.g & XlsOptions.PreserveWorksheetRecords) != XlsOptions.None && num == 1 && num2 > 0)
							{
								ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
								excelWorksheet.t.a((d3)en);
								goto IL_1630;
							}
							goto IL_1630;
						case 76:
						case 77:
							if ((this.g & XlsOptions.PreserveWorksheetRecords) != XlsOptions.None && num == 1 && num2 > 0)
							{
								ExcelWorksheet excelWorksheet = this.a.Worksheets[num2 - 1];
								excelWorksheet.t.a((d3)en, -11);
								goto IL_1630;
							}
							goto IL_1630;
						case 78:
						case 79:
							if ((this.g & XlsOptions.PreserveWorksheetRecords) != XlsOptions.None && num == 1 && num2 > 0)
							{
								if (a.d == null)
								{
									a.d = new ArrayList();
								}
								a.d.Add((d3)en);
								a.d();
								goto IL_1630;
							}
							goto IL_1630;
						default:
							goto IL_1630;
						}
						this.d(en);
					}
				}
				IL_1630:
				num4 = en.g();
			}
		}
		if (this.e.Count >= 1)
		{
			c7 c3 = (c7)this.e[0];
			this.a.DefaultFontName = c3.b;
			this.a.DefaultFontSize = c3.c;
		}
		this.a();
		this.a.CellStyleCache.a();
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x000182A8 File Offset: 0x000172A8
	private void a(ExcelWorksheet A_0, int A_1, int A_2, int A_3, object A_4)
	{
		ExcelCell excelCell = A_0.Cells[A_1, A_2];
		if (A_3 != 0)
		{
			CellStyle cellStyle = (CellStyle)this.f[A_3];
			excelCell.Style = cellStyle;
			if (!(A_4 is a1))
			{
				A_4 = CellStyle.a(A_4, cellStyle, this.a.Use1904DateSystem);
			}
		}
		excelCell.ValueInternal = A_4;
	}

	// Token: 0x060002AA RID: 682 RVA: 0x00018308 File Offset: 0x00017308
	internal static bool b(string A_0)
	{
		if (A_0.Length == 0)
		{
			return false;
		}
		bool flag = false;
		int num = 0;
		bool flag2 = false;
		StringBuilder stringBuilder = null;
		ArrayList arrayList = new ArrayList();
		foreach (char c in A_0)
		{
			char c2 = c;
			if (c2 != '"')
			{
				switch (c2)
				{
				case '[':
					num++;
					flag2 = false;
					goto IL_A7;
				case ']':
					num--;
					flag2 = false;
					goto IL_A7;
				}
				if (!flag && num == 0)
				{
					if (char.IsLetter(c))
					{
						if (!flag2)
						{
							flag2 = true;
							if (stringBuilder != null)
							{
								arrayList.Add(stringBuilder.ToString().ToLower());
							}
							stringBuilder = new StringBuilder();
						}
						stringBuilder.Append(c);
					}
					else
					{
						flag2 = false;
					}
				}
			}
			else
			{
				flag = !flag;
				flag2 = false;
			}
			IL_A7:;
		}
		if (stringBuilder != null)
		{
			arrayList.Add(stringBuilder.ToString());
		}
		foreach (object obj in arrayList)
		{
			string text = (string)obj;
			string key;
			switch (key = text)
			{
			case "m":
			case "mm":
			case "mmm":
			case "mmmm":
			case "mmmmm":
			case "d":
			case "dd":
			case "ddd":
			case "dddd":
			case "yy":
			case "yyyy":
			case "h":
			case "hh":
			case "s":
			case "ss":
				return true;
			}
		}
		return false;
	}

	// Token: 0x060002AB RID: 683 RVA: 0x0001857C File Offset: 0x0001757C
	private void f(en A_0, ExcelWorksheet A_1)
	{
		object[] array = ((d3)A_0).y();
		ushort a_ = (ushort)array[0];
		ushort a_2 = (ushort)array[1];
		ushort a_3 = (ushort)array[2];
		ushort index = (ushort)array[3];
		b2 b = (b2)array[4];
		int a_4 = (int)(b >> 8 & (b2.a | b2.b | b2.c));
		bool a_5 = (ushort)(b & b2.d) != 0;
		bool a_6 = (ushort)(b & b2.a) != 0;
		bool a_7 = true;
		CellStyle a_8 = (CellStyle)this.f[(int)index];
		A_1.Columns.a((int)a_, (int)a_2, 255, a_7, (int)a_3, a_4, a_5, a_6, a_8);
	}

	// Token: 0x060002AC RID: 684 RVA: 0x00018620 File Offset: 0x00017620
	private void e(en A_0, ExcelWorksheet A_1)
	{
		ax ax = (ax)A_0;
		al al = ax.f();
		int a_ = (int)(al & (al)7);
		bool a_2 = (ushort)(al & al.b) != 0;
		bool a_3 = (ushort)(al & al.c) != 0;
		CellStyle a_4 = null;
		if ((ushort)(al & al.e) != 0)
		{
			a_4 = (CellStyle)this.f[ax.l()];
		}
		ushort a_5 = ax.j() & 32767;
		A_1.Rows[(int)ax.k()].a(true, (int)a_5, a_, a_2, a_3, a_4);
	}

	// Token: 0x060002AD RID: 685 RVA: 0x000186AC File Offset: 0x000176AC
	private void d(en A_0, ExcelWorksheet A_1)
	{
		object[] array = ((cn)A_0).y();
		ushort num = (ushort)array[0];
		object[] array2 = (object[])array[1];
		for (int i = 0; i < (int)num; i++)
		{
			ushort firstRow = (ushort)array2[i * 4];
			ushort lastRow = (ushort)array2[i * 4 + 1];
			ushort firstColumn = (ushort)array2[i * 4 + 2];
			ushort lastColumn = (ushort)array2[i * 4 + 3];
			A_1.Cells.GetSubrangeAbsolute((int)firstRow, (int)firstColumn, (int)lastRow, (int)lastColumn).Merged = true;
		}
	}

	// Token: 0x060002AE RID: 686 RVA: 0x00018734 File Offset: 0x00017734
	private void c(en A_0, ExcelWorksheet A_1)
	{
		object[] array = ((d3)A_0).y();
		A_1.WSBoolOpt = (fa)array[0];
	}

	// Token: 0x060002AF RID: 687 RVA: 0x0001875C File Offset: 0x0001775C
	private void f(en A_0)
	{
		object[] array = ((fk)A_0).y();
		int num = (int)((ushort)array[0]);
		object[] array2 = (object[])array[1];
		for (int i = 0; i < num; i++)
		{
			int num2 = i * 4;
			byte red = (byte)array2[num2];
			byte green = (byte)array2[num2 + 1];
			byte blue = (byte)array2[num2 + 2];
			this.c[8 + i] = Color.FromArgb((int)red, (int)green, (int)blue);
		}
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x000187DC File Offset: 0x000177DC
	internal static void a(ref Color[] A_0)
	{
		int length = d7.o.GetLength(0);
		A_0 = new Color[length];
		for (int i = 0; i < length; i++)
		{
			int num = (int)d7.o[i, 0];
			int red = (int)d7.o[i, 1];
			int green = (int)d7.o[i, 2];
			int blue = (int)d7.o[i, 3];
			A_0[num] = Color.FromArgb(red, green, blue);
		}
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x0001886C File Offset: 0x0001786C
	private void e(en A_0)
	{
		object[] array = ((d3)A_0).y();
		int a_ = (int)((ushort)array[0]);
		string a_2 = ((ExcelLongString)array[1]).a;
		this.d.a(a_, a_2);
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x000188AC File Offset: 0x000178AC
	private void d(en A_0)
	{
		object[] array = ((d3)A_0).y();
		object[] array2 = (object[])array[1];
		for (int i = 0; i < array2.Length; i++)
		{
			ushort item = ((SheetIndexes)array2[i]).SheetIndex;
			this.a.Worksheets.SheetIndexes.Add(item);
		}
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x00018900 File Offset: 0x00017900
	private void b(en A_0, ExcelWorksheet A_1)
	{
		d3 d = (d3)A_0;
		if (d.m().Length - 1 > 0)
		{
			string @string = Encoding.ASCII.GetString(d.m(), 1, d.m().Length - 1);
			this.k.Add(@string);
		}
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x0001894C File Offset: 0x0001794C
	private void a(en A_0, ExcelWorksheet A_1)
	{
		object[] array = ((d3)A_0).y();
		this.l.Add(new d7.a((ushort)array[0], (ushort)array[1], (ushort)array[2] == 2, (ushort)array[3]));
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x000189A0 File Offset: 0x000179A0
	private void c(en A_0)
	{
		object[] array = ((d3)A_0).y();
		object[] array2 = (object[])array[0];
		byte[] array3 = cj.a((object[])array[5]);
		if (array3.Length == 0)
		{
			return;
		}
		byte a_ = array3[0];
		ExcelWorksheet excelWorksheet = null;
		if (!global::f.a(a_) && !aa.a(a_))
		{
			this.a(null);
			this.c();
			return;
		}
		c8 c = cp.a(excelWorksheet, array3, 0);
		f f = c as f;
		ushort index;
		ushort a_3;
		ushort a_2;
		ushort a_5;
		ushort a_4;
		if (f != null)
		{
			index = f.c();
			a_2 = (a_3 = f.h());
			a_4 = (a_5 = (ushort)f.d());
		}
		else
		{
			aa aa = c as aa;
			if (aa == null)
			{
				this.c();
				return;
			}
			index = aa.c();
			a_2 = aa.f();
			a_4 = (ushort)aa.d();
			a_3 = aa.i();
			a_5 = (ushort)aa.l();
		}
		ushort num = this.a.Worksheets.SheetIndexes[(int)index];
		if (num == 65535 || (int)num >= this.a.Worksheets.Count)
		{
			this.c();
			return;
		}
		excelWorksheet = this.a.Worksheets[(int)num];
		CellRange a_6 = new CellRange(excelWorksheet, (int)a_2, (int)a_4, (int)a_3, (int)a_5);
		bool a_7 = false;
		if ((ushort)array[3] == 0)
		{
			a_7 = true;
		}
		string text = ((ExcelStringWithoutLength)array[4]).a;
		if (((byte)array2[0] & 32) != 0)
		{
			if (text == '\u0006'.ToString())
			{
				text = "_xlnm.Print_Area";
			}
			else
			{
				if (!(text == '\a'.ToString()))
				{
					return;
				}
				text = "_xlnm.Print_Titles";
			}
		}
		this.a(text);
		excelWorksheet.NamedRanges.a(array2, text, a_6, a_7);
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x00018B60 File Offset: 0x00017B60
	private void a(string A_0)
	{
		ExcelWorksheetCollection worksheets = this.a.Worksheets;
		if (worksheets.f == null)
		{
			worksheets.f = new List<string>();
		}
		worksheets.f.Add(A_0);
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x00018B98 File Offset: 0x00017B98
	private void c()
	{
		ExcelFile.a(this.a, this.n, IoOperation.XlsReading, "Can't read named range. Maybe file contains area intersection which GemBox.Spreadsheet doesn't support");
	}

	// Token: 0x060002B8 RID: 696 RVA: 0x00018BB4 File Offset: 0x00017BB4
	private c7 b(en A_0)
	{
		object[] array = ((d3)A_0).y();
		c7 c = new c7(null, -1);
		c.c = (int)((ushort)array[0]);
		ex ex = (ex)array[1];
		if ((ushort)(ex & ex.a) != 0)
		{
			c.f = true;
		}
		if ((ushort)(ex & ex.b) != 0)
		{
			c.g = true;
		}
		c.a = (int)((ushort)array[2]);
		c.e = (int)((ushort)array[3]);
		c.h = (ScriptPosition)((ushort)array[4]);
		c.i = (UnderlineStyle)((byte)array[5]);
		c.b = ((ExcelShortString)array[6]).a;
		return c;
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x00018C54 File Offset: 0x00017C54
	private CellStyle a(en A_0)
	{
		if (this.e.Count == 0 || this.d.Count == 0)
		{
			throw new Exception("Internal: fontsTable or numberFormats is empty.");
		}
		object[] array = ((d3)A_0).y();
		CellStyle cellStyle = new CellStyle(this.a);
		d0 d = cellStyle.Element;
		d.a = new fi();
		int index = (int)((ushort)array[0]);
		d.n = (c7)this.e[index];
		d.a.f = (int)((ushort)array[1]);
		d.m = (string)this.d[d.a.f];
		fd fd = (fd)array[2];
		if ((ushort)(fd & fd.a) != 0)
		{
			d.i = true;
		}
		else
		{
			d.i = false;
		}
		if ((ushort)(fd & fd.b) != 0)
		{
			d.j = true;
		}
		byte b = (byte)array[3];
		d.c = (VerticalAlignmentStyle)(b >> 4);
		if ((b & 8) != 0)
		{
			d.k = true;
		}
		d.b = (HorizontalAlignmentStyle)(b & 7);
		int num = (int)((byte)array[4]);
		if (num > 90 && num <= 180)
		{
			d.h = 90 - num;
		}
		else
		{
			d.h = num;
		}
		e1 e = (e1)array[5];
		d.g = (int)((ushort)(e & e1.a));
		if ((ushort)(e & e1.b) != 0)
		{
			d.l = true;
		}
		ushort num2 = (ushort)array[6];
		cellStyle.Borders[IndividualBorder.Left].LineStyle = (LineStyle)(num2 & 15);
		num2 = (ushort)(num2 >> 4);
		cellStyle.Borders[IndividualBorder.Right].LineStyle = (LineStyle)(num2 & 15);
		num2 = (ushort)(num2 >> 4);
		cellStyle.Borders[IndividualBorder.Top].LineStyle = (LineStyle)(num2 & 15);
		num2 = (ushort)(num2 >> 4);
		cellStyle.Borders[IndividualBorder.Bottom].LineStyle = (LineStyle)(num2 & 15);
		ushort num3 = (ushort)array[7];
		if ((num3 & 32768) != 0)
		{
			d.q |= MultipleBorders.DiagonalUp;
		}
		if ((num3 & 16384) != 0)
		{
			d.q |= MultipleBorders.DiagonalDown;
		}
		d.a.e[2] = (int)(num3 & 63);
		num3 = (ushort)(num3 >> 7);
		d.a.e[3] = (int)(num3 & 63);
		uint num4 = (uint)array[8];
		d.a.e[0] = (int)(num4 & 127U);
		num4 >>= 7;
		d.a.e[1] = (int)(num4 & 127U);
		num4 >>= 7;
		d.a.e[4] = (int)(num4 & 127U);
		num4 >>= 7;
		d.p[4] = (LineStyle)(num4 & 15U);
		num4 >>= 5;
		d.d = (FillPatternStyle)(num4 & 63U);
		ushort num5 = (ushort)array[9];
		d.a.d = (int)(num5 & 127);
		num5 = (ushort)(num5 >> 7);
		d.a.c = (int)(num5 & 127);
		d.q |= MultipleBorders.Outside;
		cellStyle.b = d0.a.y;
		return cellStyle;
	}

	// Token: 0x060002BA RID: 698 RVA: 0x00018F4C File Offset: 0x00017F4C
	private void b()
	{
		if (this.e.Count == 0 || this.f.Count == 0)
		{
			throw new Exception("Internal: fontsTable or cellStylesTable is empty.");
		}
		foreach (object obj in this.e)
		{
			c7 c = (c7)obj;
			if (c != null)
			{
				c.d = this.a(c.a);
			}
		}
		foreach (object obj2 in this.f)
		{
			CellStyle cellStyle = (CellStyle)obj2;
			d0 d = cellStyle.Element;
			cellStyle.Borders[IndividualBorder.Right].LineColor = this.a(d.a.e[3]);
			cellStyle.Borders[IndividualBorder.Left].LineColor = this.a(d.a.e[2]);
			cellStyle.Borders[IndividualBorder.Bottom].LineColor = this.a(d.a.e[1]);
			cellStyle.Borders[IndividualBorder.Top].LineColor = this.a(d.a.e[0]);
			d.o[4] = this.a(d.a.e[4]);
			d.e = this.a(d.a.c);
			d.f = this.a(d.a.d);
		}
	}

	// Token: 0x060002BB RID: 699 RVA: 0x0001912C File Offset: 0x0001812C
	private Color a(int A_0)
	{
		if (A_0 > this.c.Length - 1)
		{
			A_0 = 0;
		}
		return this.c[A_0];
	}

	// Token: 0x060002BC RID: 700 RVA: 0x00019150 File Offset: 0x00018150
	private void a()
	{
		foreach (object obj in this.e)
		{
			c7 c = (c7)obj;
			if (c != null)
			{
				c.a = -1;
			}
		}
		foreach (object obj2 in this.f)
		{
			CellStyle cellStyle = (CellStyle)obj2;
			cellStyle.Element.a = null;
		}
	}

	// Token: 0x060002BD RID: 701 RVA: 0x00019200 File Offset: 0x00018200
	// Note: this type is marked as 'beforefieldinit'.
	static d7()
	{
		object[,] array = new object[66, 4];
		array[0, 0] = 0;
		array[0, 1] = 0;
		array[0, 2] = 0;
		array[0, 3] = 0;
		array[1, 0] = 1;
		array[1, 1] = 255;
		array[1, 2] = 255;
		array[1, 3] = 255;
		array[2, 0] = 2;
		array[2, 1] = 255;
		array[2, 2] = 0;
		array[2, 3] = 0;
		array[3, 0] = 3;
		array[3, 1] = 0;
		array[3, 2] = 255;
		array[3, 3] = 0;
		array[4, 0] = 4;
		array[4, 1] = 0;
		array[4, 2] = 0;
		array[4, 3] = 255;
		array[5, 0] = 5;
		array[5, 1] = 255;
		array[5, 2] = 255;
		array[5, 3] = 0;
		array[6, 0] = 6;
		array[6, 1] = 255;
		array[6, 2] = 0;
		array[6, 3] = 255;
		array[7, 0] = 7;
		array[7, 1] = 0;
		array[7, 2] = 255;
		array[7, 3] = 255;
		array[8, 0] = 8;
		array[8, 1] = 0;
		array[8, 2] = 0;
		array[8, 3] = 0;
		array[9, 0] = 9;
		array[9, 1] = 255;
		array[9, 2] = 255;
		array[9, 3] = 255;
		array[10, 0] = 10;
		array[10, 1] = 255;
		array[10, 2] = 0;
		array[10, 3] = 0;
		array[11, 0] = 11;
		array[11, 1] = 0;
		array[11, 2] = 255;
		array[11, 3] = 0;
		array[12, 0] = 12;
		array[12, 1] = 0;
		array[12, 2] = 0;
		array[12, 3] = 255;
		array[13, 0] = 13;
		array[13, 1] = 255;
		array[13, 2] = 255;
		array[13, 3] = 0;
		array[14, 0] = 14;
		array[14, 1] = 255;
		array[14, 2] = 0;
		array[14, 3] = 255;
		array[15, 0] = 15;
		array[15, 1] = 0;
		array[15, 2] = 255;
		array[15, 3] = 255;
		array[16, 0] = 16;
		array[16, 1] = 128;
		array[16, 2] = 0;
		array[16, 3] = 0;
		array[17, 0] = 17;
		array[17, 1] = 0;
		array[17, 2] = 128;
		array[17, 3] = 0;
		array[18, 0] = 18;
		array[18, 1] = 0;
		array[18, 2] = 0;
		array[18, 3] = 128;
		array[19, 0] = 19;
		array[19, 1] = 128;
		array[19, 2] = 128;
		array[19, 3] = 0;
		array[20, 0] = 20;
		array[20, 1] = 128;
		array[20, 2] = 0;
		array[20, 3] = 128;
		array[21, 0] = 21;
		array[21, 1] = 0;
		array[21, 2] = 128;
		array[21, 3] = 128;
		array[22, 0] = 22;
		array[22, 1] = 192;
		array[22, 2] = 192;
		array[22, 3] = 192;
		array[23, 0] = 23;
		array[23, 1] = 128;
		array[23, 2] = 128;
		array[23, 3] = 128;
		array[24, 0] = 24;
		array[24, 1] = 153;
		array[24, 2] = 153;
		array[24, 3] = 255;
		array[25, 0] = 25;
		array[25, 1] = 153;
		array[25, 2] = 51;
		array[25, 3] = 102;
		array[26, 0] = 26;
		array[26, 1] = 255;
		array[26, 2] = 255;
		array[26, 3] = 204;
		array[27, 0] = 27;
		array[27, 1] = 204;
		array[27, 2] = 255;
		array[27, 3] = 255;
		array[28, 0] = 28;
		array[28, 1] = 102;
		array[28, 2] = 0;
		array[28, 3] = 102;
		array[29, 0] = 29;
		array[29, 1] = 255;
		array[29, 2] = 128;
		array[29, 3] = 128;
		array[30, 0] = 30;
		array[30, 1] = 0;
		array[30, 2] = 102;
		array[30, 3] = 204;
		array[31, 0] = 31;
		array[31, 1] = 204;
		array[31, 2] = 204;
		array[31, 3] = 255;
		array[32, 0] = 32;
		array[32, 1] = 0;
		array[32, 2] = 0;
		array[32, 3] = 128;
		array[33, 0] = 33;
		array[33, 1] = 255;
		array[33, 2] = 0;
		array[33, 3] = 255;
		array[34, 0] = 34;
		array[34, 1] = 255;
		array[34, 2] = 255;
		array[34, 3] = 0;
		array[35, 0] = 35;
		array[35, 1] = 0;
		array[35, 2] = 255;
		array[35, 3] = 255;
		array[36, 0] = 36;
		array[36, 1] = 128;
		array[36, 2] = 0;
		array[36, 3] = 128;
		array[37, 0] = 37;
		array[37, 1] = 128;
		array[37, 2] = 0;
		array[37, 3] = 0;
		array[38, 0] = 38;
		array[38, 1] = 0;
		array[38, 2] = 128;
		array[38, 3] = 128;
		array[39, 0] = 39;
		array[39, 1] = 0;
		array[39, 2] = 0;
		array[39, 3] = 255;
		array[40, 0] = 40;
		array[40, 1] = 0;
		array[40, 2] = 204;
		array[40, 3] = 255;
		array[41, 0] = 41;
		array[41, 1] = 204;
		array[41, 2] = 255;
		array[41, 3] = 255;
		array[42, 0] = 42;
		array[42, 1] = 204;
		array[42, 2] = 255;
		array[42, 3] = 204;
		array[43, 0] = 43;
		array[43, 1] = 255;
		array[43, 2] = 255;
		array[43, 3] = 153;
		array[44, 0] = 44;
		array[44, 1] = 153;
		array[44, 2] = 204;
		array[44, 3] = 255;
		array[45, 0] = 45;
		array[45, 1] = 255;
		array[45, 2] = 153;
		array[45, 3] = 204;
		array[46, 0] = 46;
		array[46, 1] = 204;
		array[46, 2] = 153;
		array[46, 3] = 255;
		array[47, 0] = 47;
		array[47, 1] = 255;
		array[47, 2] = 204;
		array[47, 3] = 153;
		array[48, 0] = 48;
		array[48, 1] = 51;
		array[48, 2] = 102;
		array[48, 3] = 255;
		array[49, 0] = 49;
		array[49, 1] = 51;
		array[49, 2] = 204;
		array[49, 3] = 204;
		array[50, 0] = 50;
		array[50, 1] = 153;
		array[50, 2] = 204;
		array[50, 3] = 0;
		array[51, 0] = 51;
		array[51, 1] = 255;
		array[51, 2] = 204;
		array[51, 3] = 0;
		array[52, 0] = 52;
		array[52, 1] = 255;
		array[52, 2] = 153;
		array[52, 3] = 0;
		array[53, 0] = 53;
		array[53, 1] = 255;
		array[53, 2] = 102;
		array[53, 3] = 0;
		array[54, 0] = 54;
		array[54, 1] = 102;
		array[54, 2] = 102;
		array[54, 3] = 153;
		array[55, 0] = 55;
		array[55, 1] = 150;
		array[55, 2] = 150;
		array[55, 3] = 150;
		array[56, 0] = 56;
		array[56, 1] = 0;
		array[56, 2] = 51;
		array[56, 3] = 102;
		array[57, 0] = 57;
		array[57, 1] = 51;
		array[57, 2] = 153;
		array[57, 3] = 102;
		array[58, 0] = 58;
		array[58, 1] = 0;
		array[58, 2] = 51;
		array[58, 3] = 0;
		array[59, 0] = 59;
		array[59, 1] = 51;
		array[59, 2] = 51;
		array[59, 3] = 0;
		array[60, 0] = 60;
		array[60, 1] = 153;
		array[60, 2] = 51;
		array[60, 3] = 0;
		array[61, 0] = 61;
		array[61, 1] = 153;
		array[61, 2] = 51;
		array[61, 3] = 102;
		array[62, 0] = 62;
		array[62, 1] = 51;
		array[62, 2] = 51;
		array[62, 3] = 153;
		array[63, 0] = 63;
		array[63, 1] = 51;
		array[63, 2] = 51;
		array[63, 3] = 51;
		array[64, 0] = 64;
		array[64, 1] = 0;
		array[64, 2] = 0;
		array[64, 3] = 0;
		array[65, 0] = 65;
		array[65, 1] = 255;
		array[65, 2] = 255;
		array[65, 3] = 255;
		d7.o = array;
	}

	// Token: 0x04000202 RID: 514
	private ExcelFile a;

	// Token: 0x04000203 RID: 515
	private ExcelLongStrings b;

	// Token: 0x04000204 RID: 516
	private Color[] c;

	// Token: 0x04000205 RID: 517
	private dw d = new dw(true);

	// Token: 0x04000206 RID: 518
	private ArrayList e = new ArrayList();

	// Token: 0x04000207 RID: 519
	private ArrayList f = new ArrayList();

	// Token: 0x04000208 RID: 520
	private XlsOptions g;

	// Token: 0x04000209 RID: 521
	private ArrayList h = new ArrayList();

	// Token: 0x0400020A RID: 522
	private ArrayList i = new ArrayList();

	// Token: 0x0400020B RID: 523
	private ArrayList j = new ArrayList();

	// Token: 0x0400020C RID: 524
	private ArrayList k = new ArrayList();

	// Token: 0x0400020D RID: 525
	private ArrayList l = new ArrayList();

	// Token: 0x0400020E RID: 526
	private bool m;

	// Token: 0x0400020F RID: 527
	private string n;

	// Token: 0x04000210 RID: 528
	internal static object[,] o;

	// Token: 0x02000049 RID: 73
	private struct a : IComparable
	{
		// Token: 0x060002BE RID: 702 RVA: 0x0001A387 File Offset: 0x00019387
		public a(ushort A_0, ushort A_1, bool A_2, ushort A_3)
		{
			this.a = (int)A_3;
			this.b = (int)A_0;
			this.c = (int)A_1;
			this.d = A_2;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0001A3A8 File Offset: 0x000193A8
		public int a(object A_0)
		{
			return this.a.CompareTo(((d7.a)A_0).a);
		}

		// Token: 0x04000211 RID: 529
		internal int a;

		// Token: 0x04000212 RID: 530
		internal int b;

		// Token: 0x04000213 RID: 531
		internal int c;

		// Token: 0x04000214 RID: 532
		internal bool d;
	}
}
