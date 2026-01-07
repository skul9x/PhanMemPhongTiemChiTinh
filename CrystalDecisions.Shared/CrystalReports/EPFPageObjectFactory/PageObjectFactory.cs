using System;
using System.Collections;
using System.Drawing;
using System.IO;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001CF RID: 463
	public class PageObjectFactory
	{
		// Token: 0x060009EB RID: 2539 RVA: 0x00021A60 File Offset: 0x00020A60
		private FieldValueType ConvertFieldValueType(PageObjectFactory.InternalFieldValueType valueType)
		{
			switch (valueType)
			{
			case PageObjectFactory.InternalFieldValueType.Int8sField:
				return FieldValueType.Int8sField;
			case PageObjectFactory.InternalFieldValueType.Int8uField:
				return FieldValueType.Int8uField;
			case PageObjectFactory.InternalFieldValueType.Int16sField:
				return FieldValueType.Int16sField;
			case PageObjectFactory.InternalFieldValueType.Int16uField:
				return FieldValueType.Int16uField;
			case PageObjectFactory.InternalFieldValueType.Int32sField:
				return FieldValueType.Int32sField;
			case PageObjectFactory.InternalFieldValueType.Int32uField:
				return FieldValueType.Int32uField;
			case PageObjectFactory.InternalFieldValueType.NumberField:
				return FieldValueType.NumberField;
			case PageObjectFactory.InternalFieldValueType.CurrencyField:
				return FieldValueType.CurrencyField;
			case PageObjectFactory.InternalFieldValueType.BooleanField:
				return FieldValueType.BooleanField;
			case PageObjectFactory.InternalFieldValueType.DateField:
				return FieldValueType.DateField;
			case PageObjectFactory.InternalFieldValueType.TimeField:
				return FieldValueType.TimeField;
			case PageObjectFactory.InternalFieldValueType.StringField:
				return FieldValueType.StringField;
			case PageObjectFactory.InternalFieldValueType.TransientMemoField:
				return FieldValueType.TransientMemoField;
			case PageObjectFactory.InternalFieldValueType.PersistentMemoField:
				return FieldValueType.PersistentMemoField;
			case PageObjectFactory.InternalFieldValueType.BlobField:
				return FieldValueType.BlobField;
			case PageObjectFactory.InternalFieldValueType.DateTimeField:
				return FieldValueType.DateTimeField;
			case (PageObjectFactory.InternalFieldValueType)16:
			case (PageObjectFactory.InternalFieldValueType)17:
			case (PageObjectFactory.InternalFieldValueType)18:
			case (PageObjectFactory.InternalFieldValueType)19:
				break;
			case PageObjectFactory.InternalFieldValueType.BitmapField:
				return FieldValueType.BitmapField;
			case PageObjectFactory.InternalFieldValueType.IconField:
				return FieldValueType.IconField;
			case PageObjectFactory.InternalFieldValueType.PictureField:
				return FieldValueType.PictureField;
			case PageObjectFactory.InternalFieldValueType.OleField:
				return FieldValueType.OleField;
			case PageObjectFactory.InternalFieldValueType.ChartField:
				return FieldValueType.ChartField;
			default:
				if (valueType == PageObjectFactory.InternalFieldValueType.SameAsInputField)
				{
					return FieldValueType.SameAsInputField;
				}
				break;
			}
			return FieldValueType.UnknownField;
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00021B58 File Offset: 0x00020B58
		private ChartDataType ConvertChartDataType(PageObjectFactory.InternalChartDataType dataType)
		{
			switch (dataType)
			{
			case PageObjectFactory.InternalChartDataType.GroupChart:
				return ChartDataType.GroupChart;
			case PageObjectFactory.InternalChartDataType.DetailChart:
				return ChartDataType.DetailChart;
			case (PageObjectFactory.InternalChartDataType)3:
				break;
			case PageObjectFactory.InternalChartDataType.CrossTabChart:
				return ChartDataType.CrossTabChart;
			default:
				if (dataType == PageObjectFactory.InternalChartDataType.OlapChart)
				{
					return ChartDataType.OlapChart;
				}
				break;
			}
			return ChartDataType.GroupChart;
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00021B9C File Offset: 0x00020B9C
		private void UpdateDataContext(SectionInstance section)
		{
			string text = string.Empty;
			if (section.Kind == AreaSectionKind.GroupHeader || section.Kind == AreaSectionKind.GroupFooter)
			{
				TotallerNodeID totallerNodeID = section.TotallerNodeID;
				if (totallerNodeID != null)
				{
					int[] groupPath = totallerNodeID.GroupPath;
					for (int i = 0; i < groupPath.Length; i++)
					{
						text += groupPath[i].ToString();
						if (i < groupPath.Length - 1)
						{
							text += "-";
						}
					}
				}
			}
			this.m_CurrentDataContext = text;
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00021D10 File Offset: 0x00020D10
		public PageObject GetPage(Stream epfStream)
		{
			try
			{
				if (this.buildEPFPageObject(epfStream))
				{
					EPFPageObject epfpageObject = (EPFPageObject)this.m_Pages[0];
					if (epfpageObject == null)
					{
						return null;
					}
					return this.buildPageObject(epfpageObject);
				}
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00021D7C File Offset: 0x00020D7C
		private PageObject buildPageObject(EPFPageObject EPFPage)
		{
			PageObject pageObject = new PageObject();
			EPFPage.getPageObjectProperties(pageObject);
			if (this.m_PrinterInfo != null)
			{
				pageObject.PrinterName = this.m_PrinterInfo.PrinterName;
				pageObject.DriverName = this.m_PrinterInfo.DriverName;
				pageObject.PortName = this.m_PrinterInfo.PortName;
				pageObject.PaperSize = this.m_PrinterInfo.PaperSize;
				pageObject.PaperLength = this.m_PrinterInfo.PaperLength;
				pageObject.PaperWidth = this.m_PrinterInfo.PaperWidth;
				pageObject.PaperOrientation = this.m_PrinterInfo.Orientation;
				pageObject.UseDefaultPrinter = this.m_PrinterInfo.UseDefaultPrinter;
				pageObject.UseDefaultPrinterSettings = this.m_PrinterInfo.UseDefaultPrinterSettings;
			}
			if (this.m_ReportOptions != null)
			{
				pageObject.ZoomFactor = this.m_ReportOptions.ZoomFactor;
				pageObject.ShowGroupTree = this.m_ReportOptions.ShowGroupTree;
			}
			for (int i = 0; i < EPFPage.SectionInstances.Count; i++)
			{
				SectionInstance sectionInstance = new SectionInstance();
				EPFSectionInstance epfsectionInstance = EPFPage.SectionInstances[i];
				epfsectionInstance.getSectionProperties(sectionInstance);
				this.UpdateDataContext(sectionInstance);
				for (int j = 0; j < epfsectionInstance.ReportObjectInstances.Count; j++)
				{
					EPFReportObjectInstance epfreportObjectInstance = epfsectionInstance.ReportObjectInstances[j];
					ReportObjectInstance reportObjectInstance;
					if (epfreportObjectInstance.Kind == ReportObjectInstanceKind.GridObjectInstance)
					{
						EPFGridObjectInstance epfgridInstance = (EPFGridObjectInstance)epfreportObjectInstance;
						reportObjectInstance = this.buildGridObjectInstance(epfgridInstance, epfsectionInstance);
						if (reportObjectInstance != null)
						{
							this.m_CurrentGridInstanceIndex = sectionInstance.ReportObjectInstances.Count;
							this.m_CurrentGridInstance = (GridObjectInstance)reportObjectInstance;
						}
					}
					else if (epfreportObjectInstance.Kind == ReportObjectInstanceKind.OlapGridSectionHeadInstance)
					{
						reportObjectInstance = this.buildOlapGridObjectInstance(this.m_CurrentGridInstance, (EPFOlapGridSectionHeadInstance)epfreportObjectInstance, epfsectionInstance);
						if (reportObjectInstance != null)
						{
							sectionInstance.ReportObjectInstances.Remove(this.m_CurrentGridInstanceIndex);
							this.m_CurrentGridInstance = null;
						}
					}
					else
					{
						reportObjectInstance = epfreportObjectInstance.getObjectInstance();
					}
					if (reportObjectInstance != null)
					{
						reportObjectInstance.DataContext = this.m_CurrentDataContext;
						reportObjectInstance.GroupNamePath = sectionInstance.GroupNamePath;
						sectionInstance.ReportObjectInstances.Add(reportObjectInstance);
					}
				}
				pageObject.SectionInstances.Add(sectionInstance);
			}
			return pageObject;
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00022008 File Offset: 0x00021008
		private ReportObjectInstance buildGridObjectInstance(EPFGridObjectInstance EPFGridInstance, EPFSectionInstance EPFSection)
		{
			if (EPFSection == null)
			{
			}
			GridObjectInstance gridObjectInstance = new GridObjectInstance();
			EPFGridInstance.getInstanceProperties(gridObjectInstance);
			for (int i = 0; i < EPFGridInstance.RowColumnAreas.Count; i++)
			{
				GridRowColumnArea gridArea = EPFGridInstance.RowColumnAreas[i].getGridArea(EPFGridInstance);
				if (gridArea != null)
				{
					gridObjectInstance.RowColumnAreas.Add(gridArea);
				}
			}
			for (int i = 0; i < EPFGridInstance.GridLineInstances.Count; i++)
			{
				LineObjectInstance gridLine = EPFGridInstance.GridLineInstances[i].getGridLine(EPFGridInstance);
				if (gridLine != null)
				{
					gridObjectInstance.GridLineInstances.Add(gridLine);
				}
			}
			ReportObjectInstance reportObjectInstance = null;
			int count = EPFGridInstance.InGridReportObjectInstances.Count;
			for (int i = 0; i < count; i++)
			{
				EPFReportObjectInstance epfreportObjectInstance = EPFGridInstance.InGridReportObjectInstances[i];
				if (epfreportObjectInstance.Kind == ReportObjectInstanceKind.TextInstanceInGridObject)
				{
					reportObjectInstance = ((EPFTextInstanceInGridObject)epfreportObjectInstance).getTextInstanceInGrid(EPFGridInstance);
				}
				else if (epfreportObjectInstance.Kind == ReportObjectInstanceKind.FieldInstanceInGridObject)
				{
					reportObjectInstance = ((EPFFieldInstanceInGridObject)epfreportObjectInstance).getFieldInstanceInGrid(EPFGridInstance);
				}
				if (reportObjectInstance != null)
				{
					gridObjectInstance.ReportObjectInstances.Add(reportObjectInstance);
				}
			}
			return gridObjectInstance;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00022168 File Offset: 0x00021168
		private void adjustGridInstanceInOlap(GridObjectInstance gridInstance, OlapGridSectionHeadInstance sectionHeadInstance)
		{
			gridInstance.Adornment = null;
			int x = gridInstance.Offset.X;
			int y = gridInstance.Offset.Y;
			GridRowColumnAreas rowColumnAreas = gridInstance.RowColumnAreas;
			for (int i = 0; i < rowColumnAreas.Count; i++)
			{
				GridRowColumnArea gridRowColumnArea = rowColumnAreas[i];
				if (gridRowColumnArea is GridRowColumnLabel)
				{
					GridRowColumnLabel gridRowColumnLabel = (GridRowColumnLabel)gridRowColumnArea;
					if (gridRowColumnLabel.StartRowN == 0 && gridRowColumnLabel.EndRowN == 0)
					{
						y = gridRowColumnLabel.Offset.Y;
					}
					if (gridRowColumnLabel.StartColumnN == 0 && gridRowColumnLabel.EndColumnN == 0)
					{
						x = gridRowColumnLabel.Offset.X;
					}
				}
			}
			TwipPoint offset = new TwipPoint(0, 0);
			TwipSize size = new TwipSize(gridInstance.Size);
			if (sectionHeadInstance.Offset.X == x)
			{
				offset.Y = sectionHeadInstance.Size.Height;
				size.Height -= sectionHeadInstance.Size.Height;
			}
			if (sectionHeadInstance.Offset.Y == y)
			{
				offset.X = sectionHeadInstance.Size.Width;
				size.Width -= sectionHeadInstance.Size.Width;
			}
			gridInstance.Offset = offset;
			gridInstance.Size = size;
			for (int i = 0; i < rowColumnAreas.Count; i++)
			{
				GridRowColumnArea gridRowColumnArea = rowColumnAreas[i];
				TwipPoint offset2 = gridRowColumnArea.Offset;
				offset2.X -= gridInstance.Offset.X;
				offset2.Y -= gridInstance.Offset.Y;
				gridRowColumnArea.Offset = offset2;
			}
			ReportObjectInstances reportObjectInstances = gridInstance.ReportObjectInstances;
			for (int i = 0; i < reportObjectInstances.Count; i++)
			{
				ReportObjectInstance reportObjectInstance = reportObjectInstances[i];
				TwipPoint offset2 = reportObjectInstance.Offset;
				offset2.X -= gridInstance.Offset.X;
				offset2.Y -= gridInstance.Offset.Y;
				reportObjectInstance.Offset = offset2;
			}
			LineObjectInstances gridLineInstances = gridInstance.GridLineInstances;
			for (int i = 0; i < gridLineInstances.Count; i++)
			{
				LineObjectInstance lineObjectInstance = gridLineInstances[i];
				TwipPoint topLeft = lineObjectInstance.TopLeft;
				TwipPoint bottomRight = lineObjectInstance.BottomRight;
				topLeft.X -= gridInstance.Offset.X;
				topLeft.Y -= gridInstance.Offset.Y;
				bottomRight.X -= gridInstance.Offset.X;
				bottomRight.Y -= gridInstance.Offset.Y;
				lineObjectInstance.TopLeft = topLeft;
				lineObjectInstance.BottomRight = bottomRight;
			}
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00022484 File Offset: 0x00021484
		private ReportObjectInstance buildOlapGridObjectInstance(GridObjectInstance gridInstance, EPFOlapGridSectionHeadInstance EPFOlapHeadInstance, EPFSectionInstance EPFSection)
		{
			if (EPFSection == null)
			{
			}
			OlapGridObjectInstance olapGridObjectInstance = new OlapGridObjectInstance();
			olapGridObjectInstance.SplitAtTop = gridInstance.SplitAtTop;
			olapGridObjectInstance.SplitAtBottom = gridInstance.SplitAtBottom;
			olapGridObjectInstance.Visible = gridInstance.Visible;
			olapGridObjectInstance.Offset = gridInstance.Offset;
			olapGridObjectInstance.Size = gridInstance.Size;
			olapGridObjectInstance.ToolTip = gridInstance.ToolTip;
			olapGridObjectInstance.HyperLink = gridInstance.HyperLink;
			olapGridObjectInstance.Adornment = gridInstance.Adornment;
			olapGridObjectInstance.ObjectFormat = gridInstance.ObjectFormat;
			olapGridObjectInstance.ReportObject = gridInstance.ReportObject;
			OlapGridSectionHeadInstance olapGridSectionHeadInstance = new OlapGridSectionHeadInstance();
			EPFOlapHeadInstance.getInstanceProperties(olapGridSectionHeadInstance);
			TwipPoint offset;
			offset.X = olapGridSectionHeadInstance.Offset.X - olapGridObjectInstance.Offset.X;
			offset.Y = olapGridSectionHeadInstance.Offset.Y - olapGridObjectInstance.Offset.Y;
			olapGridSectionHeadInstance.Offset = offset;
			ReportObjectInstance reportObjectInstance = null;
			int count = EPFOlapHeadInstance.InGridReportObjectInstances.Count;
			for (int i = 0; i < count; i++)
			{
				EPFReportObjectInstance epfreportObjectInstance = EPFOlapHeadInstance.InGridReportObjectInstances[i];
				if (epfreportObjectInstance.Kind == ReportObjectInstanceKind.TextInstanceInGridObject)
				{
					reportObjectInstance = ((EPFTextInstanceInGridObject)epfreportObjectInstance).getTextInstanceInGrid(EPFOlapHeadInstance);
				}
				else if (epfreportObjectInstance.Kind == ReportObjectInstanceKind.FieldInstanceInGridObject)
				{
					reportObjectInstance = ((EPFFieldInstanceInGridObject)epfreportObjectInstance).getFieldInstanceInGrid(EPFOlapHeadInstance);
				}
				if (reportObjectInstance != null)
				{
					olapGridSectionHeadInstance.ReportObjectInstances.Add(reportObjectInstance);
				}
			}
			olapGridObjectInstance.OlapSectionHead = olapGridSectionHeadInstance;
			this.adjustGridInstanceInOlap(gridInstance, olapGridSectionHeadInstance);
			olapGridObjectInstance.GridObjectInstance = gridInstance;
			return olapGridObjectInstance;
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00022634 File Offset: 0x00021634
		private bool buildEPFPageObject(Stream fileStream)
		{
			TSLVReader tslvreader = new TSLVReader();
			tslvreader.InitRead(fileStream);
			return this.loadEPF(tslvreader);
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0002265C File Offset: 0x0002165C
		private EPFPageObject getCurPageObject()
		{
			return (EPFPageObject)this.m_Pages[this.m_Pages.Count - 1];
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x0002268C File Offset: 0x0002168C
		internal EPFReport getCurReport()
		{
			return (EPFReport)this.m_Reports[this.m_Reports.Count - 1];
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x000226BC File Offset: 0x000216BC
		private EPFReport getNthReport(int index)
		{
			EPFReport result;
			if (index >= 0 && index < this.m_Reports.Count)
			{
				result = (EPFReport)this.m_Reports[index];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00022700 File Offset: 0x00021700
		private FieldFormat getCurFieldFormat()
		{
			return (FieldFormat)this.m_FieldFormats[this.m_FieldFormats.Count - 1];
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00022730 File Offset: 0x00021730
		internal EPFSectionInstance getCurSectionInstance()
		{
			return this.m_CurrentSection;
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00022748 File Offset: 0x00021748
		internal ObjectFormat getNthObjectFormat(int index)
		{
			ObjectFormat result;
			if (index >= 0 && index < this.m_ObjectFormats.Count)
			{
				result = (ObjectFormat)this.m_ObjectFormats[index];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x0002278C File Offset: 0x0002178C
		internal EPFStyleSheetName getNthStyleSheetName(int index)
		{
			EPFStyleSheetName result;
			if (index >= 0 && index < this.m_StyleSheetNames.Count)
			{
				result = (EPFStyleSheetName)this.m_StyleSheetNames[index];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x000227D0 File Offset: 0x000217D0
		internal SectionOptionsInstance getNthSectionOptionsInstance(int index)
		{
			SectionOptionsInstance result;
			if (index >= 0 && index < this.m_SectionOptionsInstances.Count)
			{
				result = (SectionOptionsInstance)this.m_SectionOptionsInstances[index];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00022814 File Offset: 0x00021814
		internal Adornment getNthAdornment(int index)
		{
			Adornment result;
			if (index >= 0 && index < this.m_Adornments.Count)
			{
				result = (Adornment)this.m_Adornments[index];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00022858 File Offset: 0x00021858
		internal FontColor getNthFontColour(int index)
		{
			FontColor result;
			if (index >= 0 && index < this.m_FontColours.Count)
			{
				result = (FontColor)this.m_FontColours[index];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x0002289C File Offset: 0x0002189C
		internal FieldFormat getNthFieldFormat(int index)
		{
			FieldFormat result;
			if (index >= 0 && index < this.m_FieldFormats.Count)
			{
				result = (FieldFormat)this.m_FieldFormats[index];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x000228E0 File Offset: 0x000218E0
		internal GridLine getNthGridLine(int index)
		{
			GridLine result;
			if (index >= 0 && index < this.m_GridLines.Count)
			{
				result = (GridLine)this.m_GridLines[index];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00022924 File Offset: 0x00021924
		internal int getOnDemandSubreportIndex()
		{
			return this.m_OnDemandSubreportIndex++;
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00022948 File Offset: 0x00021948
		internal PageObject getNthPage(int index)
		{
			PageObject result;
			if (index >= 0 && index < this.m_Pages.Count)
			{
				EPFPageObject epfpage = (EPFPageObject)this.m_Pages[index];
				result = this.buildPageObject(epfpage);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00022998 File Offset: 0x00021998
		private bool loadFontColour(TSLVReader tslvReader)
		{
			bool flag = false;
			FontColor fontColor = new FontColor();
			tslvReader.ReadUInt32(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				fontColor.FaceName = tslvReader.ReadString(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					fontColor.FaceScript = tslvReader.ReadString(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						fontColor.CharSet = tslvReader.ReadByte(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							fontColor.PitchAndFamily = tslvReader.ReadByte(ref flag);
							if (flag)
							{
								result = flag;
							}
							else
							{
								fontColor.FontType = (int)tslvReader.ReadUInt32(ref flag);
								if (flag)
								{
									result = flag;
								}
								else
								{
									fontColor.FontSize = tslvReader.ReadTwip(ref flag);
									if (flag)
									{
										result = flag;
									}
									else
									{
										fontColor.ServerPrinterMetricsHeight = tslvReader.ReadTwip(ref flag);
										if (flag)
										{
											result = flag;
										}
										else
										{
											int num = (int)tslvReader.ReadUInt32(ref flag);
											if (flag)
											{
												result = flag;
											}
											else
											{
												if ((num & 2) != 0)
												{
													fontColor.Italic = true;
												}
												else
												{
													fontColor.Italic = false;
												}
												if ((num & 4) != 0)
												{
													fontColor.Underlined = true;
												}
												else
												{
													fontColor.Underlined = false;
												}
												if ((num & 8) != 0)
												{
													fontColor.StrikeOut = true;
												}
												else
												{
													fontColor.StrikeOut = false;
												}
												fontColor.Weight = (int)tslvReader.ReadUInt32(ref flag);
												if (flag)
												{
													result = flag;
												}
												else
												{
													uint num2 = tslvReader.ReadUInt32(ref flag);
													if (flag)
													{
														result = flag;
													}
													else
													{
														if ((num2 ^ 4294967295U) == 0U)
														{
															fontColor.ForeColor = Color.Transparent;
														}
														else
														{
															byte red = (byte)(num2 & 255U);
															num2 >>= 8;
															byte green = (byte)(num2 & 255U);
															num2 >>= 8;
															byte blue = (byte)(num2 & 255U);
															fontColor.ForeColor = Color.FromArgb((int)red, (int)green, (int)blue);
														}
														if (tslvReader.UnreadBytesForCurRec() > 0)
														{
															byte b = tslvReader.ReadByte(ref flag);
															if ((b & 1) != 0)
															{
																fontColor.RotatedFont = true;
															}
															else
															{
																fontColor.RotatedFont = false;
															}
															if (flag)
															{
																return flag;
															}
														}
														if (tslvReader.UnreadBytesForCurRec() > 0)
														{
															fontColor.DefaultVector = tslvReader.ReadUInt32(ref flag);
															if (flag)
															{
																return flag;
															}
														}
														this.m_FontColours.Add(fontColor);
														result = flag;
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x00022C50 File Offset: 0x00021C50
		private bool loadSectionOptionsInstance(TSLVReader tslvReader)
		{
			bool flag = false;
			SectionOptionsInstance sectionOptionsInstance = new SectionOptionsInstance();
			short num = tslvReader.ReadInt16(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				if (num > -1)
				{
					EPFStyleSheetName nthStyleSheetName = this.getNthStyleSheetName((int)num);
					if (nthStyleSheetName != null)
					{
						sectionOptionsInstance.StyleSheetName = nthStyleSheetName.Name;
					}
				}
				else
				{
					sectionOptionsInstance.StyleSheetName = null;
				}
				sectionOptionsInstance.DefaultVector = tslvReader.ReadUInt32(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.m_SectionOptionsInstances.Add(sectionOptionsInstance);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x00022CE8 File Offset: 0x00021CE8
		private bool loadObjectFormat(TSLVReader tslvReader)
		{
			bool flag = false;
			ObjectFormat objectFormat = new ObjectFormat();
			byte b = tslvReader.ReadByte(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				objectFormat.Visible = ((b & 1) != 0);
				objectFormat.SplitAdornment = ((b & 2) != 0);
				objectFormat.CanGrow = ((b & 4) != 0);
				objectFormat.HorizontalAlignment = (Alignment)tslvReader.ReadEnum(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					if (tslvReader.UnreadBytesForCurRec() > 0)
					{
						objectFormat.Rotation = tslvReader.Read8_16(ref flag);
						if (flag)
						{
							return flag;
						}
					}
					if (tslvReader.UnreadBytesForCurRec() > 0)
					{
						short num = tslvReader.ReadInt16(ref flag);
						if (flag)
						{
							return flag;
						}
						if (num > -1)
						{
							EPFStyleSheetName nthStyleSheetName = this.getNthStyleSheetName((int)num);
							if (nthStyleSheetName != null)
							{
								objectFormat.StyleSheetName = nthStyleSheetName.Name;
							}
						}
						else
						{
							objectFormat.StyleSheetName = null;
						}
					}
					if (tslvReader.UnreadBytesForCurRec() > 0)
					{
						objectFormat.DefaultVector = tslvReader.ReadUInt32(ref flag);
						if (flag)
						{
							return flag;
						}
					}
					this.m_ObjectFormats.Add(objectFormat);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00022E50 File Offset: 0x00021E50
		private bool loadAdornment(TSLVReader tslvReader)
		{
			bool flag = false;
			Adornment adornment = new Adornment();
			adornment.LeftEdgeStyle = (LineStyle)tslvReader.ReadEnum(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				adornment.RightEdgeStyle = (LineStyle)tslvReader.ReadEnum(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					adornment.TopEdgeStyle = (LineStyle)tslvReader.ReadEnum(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						adornment.BottomEdgeStyle = (LineStyle)tslvReader.ReadEnum(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							byte b = tslvReader.ReadByte(ref flag);
							if (flag)
							{
								result = flag;
							}
							else
							{
								adornment.TightHorizontal = ((b & 1) != 0);
								adornment.TightVertical = ((b & 2) != 0);
								adornment.DropShadow = ((b & 4) != 0);
								adornment.PadContentRect = ((b & 8) != 0);
								uint num = tslvReader.ReadUInt32(ref flag);
								if (flag)
								{
									result = flag;
								}
								else
								{
									if ((num ^ 4294967295U) == 0U)
									{
										adornment.ForeColor = Color.Transparent;
									}
									else
									{
										byte red = (byte)(num & 255U);
										num >>= 8;
										byte green = (byte)(num & 255U);
										num >>= 8;
										byte blue = (byte)(num & 255U);
										adornment.ForeColor = Color.FromArgb((int)red, (int)green, (int)blue);
									}
									num = tslvReader.ReadUInt32(ref flag);
									if (flag)
									{
										result = flag;
									}
									else
									{
										if ((num ^ 4294967295U) == 0U)
										{
											adornment.BackColor = Color.Transparent;
										}
										else
										{
											byte red = (byte)(num & 255U);
											num >>= 8;
											byte green = (byte)(num & 255U);
											num >>= 8;
											byte blue = (byte)(num & 255U);
											adornment.BackColor = Color.FromArgb((int)red, (int)green, (int)blue);
										}
										adornment.LineWidth = tslvReader.ReadTwip(ref flag);
										if (flag)
										{
											result = flag;
										}
										else
										{
											adornment.FillStyle = (FillStyle)tslvReader.ReadEnum(ref flag);
											if (flag)
											{
												result = flag;
											}
											else
											{
												adornment.DrawingType = (AdornmentDrawingType)tslvReader.ReadEnum(ref flag);
												if (flag)
												{
													result = flag;
												}
												else
												{
													adornment.LineGap = tslvReader.ReadTwip(ref flag);
													if (flag)
													{
														result = flag;
													}
													else
													{
														adornment.ThinPenWidth = tslvReader.ReadTwip(ref flag);
														if (flag)
														{
															result = flag;
														}
														else
														{
															adornment.SingleLineBreadth = tslvReader.ReadTwip(ref flag);
															if (flag)
															{
																result = flag;
															}
															else
															{
																adornment.DoubleLineSpacing = tslvReader.ReadTwip(ref flag);
																if (flag)
																{
																	result = flag;
																}
																else
																{
																	adornment.DoubleLineBreadth = tslvReader.ReadTwip(ref flag);
																	if (flag)
																	{
																		result = flag;
																	}
																	else
																	{
																		if (tslvReader.UnreadBytesForCurRec() > 0)
																		{
																			adornment.CornerEllipse = tslvReader.ReadTwipSize(ref flag);
																			if (flag)
																			{
																				return flag;
																			}
																		}
																		if (tslvReader.UnreadBytesForCurRec() > 0)
																		{
																			adornment.DefaultVector = tslvReader.ReadUInt32(ref flag);
																			if (flag)
																			{
																				return flag;
																			}
																		}
																		this.m_Adornments.Add(adornment);
																		result = flag;
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x000231A8 File Offset: 0x000221A8
		private bool loadReportObject(TSLVReader tslvReader, ReportObject reportObj)
		{
			bool flag = false;
			reportObj.OffsetInSection = tslvReader.ReadTwipPoint(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				reportObj.Size = tslvReader.ReadTwipSize(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					PageMargins margins;
					margins.leftMargin = tslvReader.ReadTwip(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						margins.topMargin = tslvReader.ReadTwip(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							margins.rightMargin = tslvReader.ReadTwip(ref flag);
							if (flag)
							{
								result = flag;
							}
							else
							{
								margins.bottomMargin = tslvReader.ReadTwip(ref flag);
								if (flag)
								{
									result = flag;
								}
								else
								{
									reportObj.Margins = margins;
									result = flag;
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x0002326C File Offset: 0x0002226C
		private bool loadToolTipAndName(TSLVReader tslvReader, ReportObject reportObj)
		{
			bool result = false;
			if (tslvReader.UnreadBytesForCurRec() > 0)
			{
				reportObj.ToolTip = tslvReader.ReadString(ref result);
			}
			if (tslvReader.UnreadBytesForCurRec() > 0)
			{
				reportObj.ObjectName = tslvReader.ReadString(ref result);
			}
			return result;
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x000232C4 File Offset: 0x000222C4
		private bool loadFieldObject(TSLVReader tslvReader)
		{
			bool flag = false;
			FieldObject fieldObject = new FieldObject();
			flag = this.loadReportObject(tslvReader, fieldObject);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				fieldObject.FieldName = tslvReader.ReadString(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					fieldObject.ValueType = this.ConvertFieldValueType((PageObjectFactory.InternalFieldValueType)tslvReader.ReadEnum(ref flag));
					if (flag)
					{
						result = flag;
					}
					else
					{
						byte b = tslvReader.ReadByte(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							fieldObject.DefinitionType = (FieldDefinitionType)(b & 15);
							fieldObject.ConstantField = ((b & 16) != 0);
							fieldObject.PrintTimeField = ((b & 32) != 0);
							flag = this.loadToolTipAndName(tslvReader, fieldObject);
							if (flag)
							{
								result = flag;
							}
							else
							{
								this.getCurReport().addReportObject(fieldObject);
								result = flag;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x000233A4 File Offset: 0x000223A4
		private bool loadTextObject(TSLVReader tslvReader)
		{
			TextObject textObject = new TextObject();
			bool flag = this.loadReportObject(tslvReader, textObject);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				flag = this.loadToolTipAndName(tslvReader, textObject);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.getCurReport().addReportObject(textObject);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x000233F8 File Offset: 0x000223F8
		private bool loadStaticText(TSLVReader tslvReader)
		{
			TextObject textObject = new TextObject();
			bool flag = this.loadReportObject(tslvReader, textObject);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				flag = this.loadToolTipAndName(tslvReader, textObject);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.getCurReport().addReportObject(textObject);
					this.m_CurrentParagraphs = textObject.Paragraphs;
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00023458 File Offset: 0x00022458
		private bool loadParagraph(TSLVReader tslvReader)
		{
			bool result;
			if (this.m_CurrentParagraphs == null)
			{
				result = false;
			}
			else
			{
				bool flag = false;
				Paragraph paragraph = new Paragraph();
				paragraph.Alignment = (Alignment)tslvReader.ReadEnum(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					paragraph.FirstLineIndent = tslvReader.ReadTwip(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						paragraph.LeftIndent = tslvReader.ReadTwip(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							paragraph.RightIndent = tslvReader.ReadTwip(ref flag);
							if (flag)
							{
								result = flag;
							}
							else
							{
								if (tslvReader.UnreadBytesForCurRec() > 0)
								{
									paragraph.SpacingType = (LineSpacingType)tslvReader.ReadEnum(ref flag);
									if (flag)
									{
										return flag;
									}
								}
								if (tslvReader.UnreadBytesForCurRec() > 0)
								{
									paragraph.LineSpacing = tslvReader.ReadInt32(ref flag);
									if (flag)
									{
										return flag;
									}
								}
								if (tslvReader.UnreadBytesForCurRec() > 0)
								{
									paragraph.FirstLineIndent = tslvReader.ReadInt32(ref flag);
									if (flag)
									{
										return flag;
									}
								}
								if (tslvReader.UnreadBytesForCurRec() > 0)
								{
									byte b = tslvReader.ReadByte(ref flag);
									if (flag)
									{
										return flag;
									}
									paragraph.RightToLeftReading = ((b & 1) != 0);
								}
								this.m_CurrentParagraphs.Add(paragraph);
								result = flag;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x000235EC File Offset: 0x000225EC
		private bool loadTextLine(TSLVReader tslvReader)
		{
			bool result;
			if (this.m_CurrentParagraphs == null)
			{
				result = false;
			}
			else
			{
				bool flag = false;
				TextLine textLine = new TextLine();
				if (tslvReader.UnreadBytesForCurRec() > 0)
				{
					textLine.BaseLine = tslvReader.ReadTwip(ref flag);
					if (flag)
					{
						return flag;
					}
				}
				this.m_CurrentParagraphs[this.m_CurrentParagraphs.Count - 1].TextLines.Add(textLine);
				result = flag;
			}
			return result;
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0002366C File Offset: 0x0002266C
		private bool loadTabStop(TSLVReader tslvReader)
		{
			bool result;
			if (this.m_CurrentParagraphs == null)
			{
				result = false;
			}
			else
			{
				bool flag = false;
				TabStop tabStop = new TabStop();
				tabStop.XOffset = tslvReader.Read16_32(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					tabStop.Alignment = (Alignment)tslvReader.ReadEnum(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						this.m_CurrentParagraphs[this.m_CurrentParagraphs.Count - 1].TabStops.Add(tabStop);
						result = flag;
					}
				}
			}
			return result;
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x000236F8 File Offset: 0x000226F8
		private bool loadTabUnit(TSLVReader tslvReader)
		{
			bool result;
			if (this.m_CurrentParagraphs == null)
			{
				result = false;
			}
			else
			{
				bool flag = false;
				TabUnit tabUnit = new TabUnit();
				tabUnit.Alignment = (Alignment)tslvReader.ReadEnum(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					tabUnit.Position = tslvReader.Read16_32(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						tabUnit.AlignRunIndex = tslvReader.Read8_16(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							tabUnit.AlignCharIndex = tslvReader.Read16_32(ref flag);
							if (flag)
							{
								result = flag;
							}
							else
							{
								tabUnit.RunCount = tslvReader.Read8_16(ref flag);
								if (flag)
								{
									result = flag;
								}
								else
								{
									short[] array = new short[(int)tabUnit.RunCount];
									for (int i = 0; i < (int)tabUnit.RunCount; i++)
									{
										array[i] = tslvReader.Read8_16(ref flag);
										if (flag)
										{
											return flag;
										}
									}
									tabUnit.VisualToLogical = array;
									this.m_CurrentParagraphs[this.m_CurrentParagraphs.Count - 1].getLastLine().TabUnits.Add(tabUnit);
									result = flag;
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00023844 File Offset: 0x00022844
		private bool loadTabElement(TSLVReader tslvReader)
		{
			bool result;
			if (this.m_CurrentParagraphs == null)
			{
				result = false;
			}
			else
			{
				bool flag = false;
				short index = tslvReader.Read8_16(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					TabElement tabElement = new TabElement();
					tabElement.FontColor = (FontColor)this.m_FontColours[(int)index];
					TextLine lastLine = this.m_CurrentParagraphs[this.m_CurrentParagraphs.Count - 1].getLastLine();
					if (lastLine.TabUnits.Count > 0)
					{
						lastLine.TabUnits[lastLine.TabUnits.Count - 1].ParagraphElements.Add(tabElement);
					}
					else
					{
						lastLine.ParagraphElements.Add(tabElement);
					}
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x00023918 File Offset: 0x00022918
		private bool loadTextElement(TSLVReader tslvReader)
		{
			bool result;
			if (this.m_CurrentParagraphs == null)
			{
				result = false;
			}
			else
			{
				bool flag = false;
				short index = tslvReader.Read8_16(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					TextElement textElement = new TextElement();
					textElement.FontColor = (FontColor)this.m_FontColours[(int)index];
					textElement.Text = tslvReader.ReadString(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						textElement.CharacterSpacing = 0;
						if (tslvReader.UnreadBytesForCurRec() > 0)
						{
							textElement.CharacterSpacing = tslvReader.Read16_32(ref flag);
							if (flag)
							{
								return flag;
							}
						}
						if (tslvReader.UnreadBytesForCurRec() > 0)
						{
							byte b = tslvReader.ReadByte(ref flag);
							if (flag)
							{
								return flag;
							}
							textElement.RightToLeftReading = ((b & 1) != 0);
						}
						if (tslvReader.UnreadBytesForCurRec() > 0)
						{
							short num = tslvReader.Read8_16(ref flag);
							if (flag)
							{
								return flag;
							}
							int num2 = (int)((num + 7) / 8);
							bool[] array = new bool[(int)num];
							for (int i = 0; i < num2; i++)
							{
								byte b2 = tslvReader.ReadByte(ref flag);
								if (flag)
								{
									return flag;
								}
								int num3 = i * 8;
								int num4 = (num3 + 8 <= (int)num) ? (num3 + 8) : ((int)num);
								for (int j = num3; j < num4; j++)
								{
									array[j] = ((b2 & (byte)Math.Pow(2.0, (double)(j - num3))) == 0);
								}
							}
							textElement.NeedsToJoinTheNext = array;
							bool[] array2 = new bool[(int)num];
							for (int i = 0; i < num2; i++)
							{
								byte b3 = tslvReader.ReadByte(ref flag);
								if (flag)
								{
									return flag;
								}
								int num3 = i * 8;
								int num4 = (num3 + 8 <= (int)num) ? (num3 + 8) : ((int)num);
								for (int j = num3; j < num4; j++)
								{
									array2[j] = ((b3 & (byte)Math.Pow(2.0, (double)(j - num3))) != 0);
								}
							}
							textElement.IsWhiteSpace = array2;
						}
						TextLine lastLine = this.m_CurrentParagraphs[this.m_CurrentParagraphs.Count - 1].getLastLine();
						if (lastLine.TabUnits.Count > 0)
						{
							lastLine.TabUnits[lastLine.TabUnits.Count - 1].ParagraphElements.Add(textElement);
						}
						else
						{
							lastLine.ParagraphElements.Add(textElement);
						}
						result = flag;
					}
				}
			}
			return result;
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00023C04 File Offset: 0x00022C04
		private bool loadGridObject(TSLVReader tslvReader)
		{
			bool flag = false;
			GridObject gridObject = new GridObject();
			flag = this.loadReportObject(tslvReader, gridObject);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				byte b = tslvReader.ReadByte(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					gridObject.DrawLabelGrid = ((b & 1) != 0);
					gridObject.DrawCellGrid = ((b & 2) != 0);
					gridObject.DrawGridLineInstances = ((b & 4) != 0);
					gridObject.UseOLAPGridTooltip = ((b & 8) != 0);
					uint num = tslvReader.ReadUInt32(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						if ((num ^ 4294967295U) == 0U)
						{
							gridObject.GridColour = Color.Transparent;
						}
						else
						{
							byte red = (byte)(num & 255U);
							num >>= 8;
							byte green = (byte)(num & 255U);
							num >>= 8;
							byte blue = (byte)(num & 255U);
							gridObject.GridColour = Color.FromArgb((int)red, (int)green, (int)blue);
						}
						gridObject.NRowGroups = (int)tslvReader.Read8_16(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							gridObject.NColumnGroups = (int)tslvReader.Read8_16(ref flag);
							if (flag)
							{
								result = flag;
							}
							else
							{
								flag = this.loadToolTipAndName(tslvReader, gridObject);
								if (flag)
								{
									result = flag;
								}
								else
								{
									if (tslvReader.UnreadBytesForCurRec() > 0)
									{
										gridObject.XOffset = tslvReader.Read16_32(ref flag);
										if (flag)
										{
											return flag;
										}
										gridObject.YOffset = tslvReader.Read16_32(ref flag);
										if (flag)
										{
											return flag;
										}
										gridObject.Width = tslvReader.Read16_32(ref flag);
										if (flag)
										{
											return flag;
										}
										gridObject.Height = tslvReader.Read16_32(ref flag);
										if (flag)
										{
											return flag;
										}
									}
									this.getCurReport().addReportObject(gridObject);
									result = flag;
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x00023E00 File Offset: 0x00022E00
		private bool loadGraphicObject(TSLVReader tslvReader)
		{
			GraphicObject graphicObject = new GraphicObject();
			bool flag = this.loadReportObject(tslvReader, graphicObject);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				flag = this.loadToolTipAndName(tslvReader, graphicObject);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.getCurReport().addReportObject(graphicObject);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x00023E54 File Offset: 0x00022E54
		private bool loadChartObject(TSLVReader tslvReader)
		{
			bool flag = false;
			ChartObject chartObject = new ChartObject();
			flag = this.loadReportObject(tslvReader, chartObject);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				byte b = tslvReader.ReadByte(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					chartObject.GraphType = this.ConvertChartDataType((PageObjectFactory.InternalChartDataType)(b & 15));
					flag = this.loadToolTipAndName(tslvReader, chartObject);
					if (flag)
					{
						result = flag;
					}
					else
					{
						this.getCurReport().addReportObject(chartObject);
						result = flag;
					}
				}
			}
			return result;
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x00023ED4 File Offset: 0x00022ED4
		private bool loadBlobFieldObject(TSLVReader tslvReader)
		{
			bool flag = false;
			BlobFieldObject blobFieldObject = new BlobFieldObject();
			flag = this.loadReportObject(tslvReader, blobFieldObject);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				blobFieldObject.FieldName = tslvReader.ReadString(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					flag = this.loadToolTipAndName(tslvReader, blobFieldObject);
					if (flag)
					{
						result = flag;
					}
					else
					{
						this.getCurReport().addReportObject(blobFieldObject);
						result = flag;
					}
				}
			}
			return result;
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x00023F44 File Offset: 0x00022F44
		private bool loadOleObject(TSLVReader tslvReader)
		{
			OleObject oleObject = new OleObject();
			bool flag = this.loadReportObject(tslvReader, oleObject);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				flag = this.loadToolTipAndName(tslvReader, oleObject);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.getCurReport().addReportObject(oleObject);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x00023F98 File Offset: 0x00022F98
		private bool loadMapObject(TSLVReader tslvReader)
		{
			bool flag = false;
			MapObject mapObject = new MapObject();
			flag = this.loadReportObject(tslvReader, mapObject);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				byte b = tslvReader.ReadByte(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					mapObject.GraphType = this.ConvertChartDataType((PageObjectFactory.InternalChartDataType)(b & 15));
					flag = this.loadToolTipAndName(tslvReader, mapObject);
					if (flag)
					{
						result = flag;
					}
					else
					{
						this.getCurReport().addReportObject(mapObject);
						result = flag;
					}
				}
			}
			return result;
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00024018 File Offset: 0x00023018
		private bool loadSubReportObject(TSLVReader tslvReader)
		{
			bool flag = false;
			SubReportObject subReportObject = new SubReportObject();
			flag = this.loadReportObject(tslvReader, subReportObject);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				subReportObject.ReportName = tslvReader.ReadString(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					flag = this.loadToolTipAndName(tslvReader, subReportObject);
					if (flag)
					{
						result = flag;
					}
					else
					{
						this.getCurReport().addReportObject(subReportObject);
						result = flag;
					}
				}
			}
			return result;
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00024088 File Offset: 0x00023088
		private bool loadLineObject(TSLVReader tslvReader)
		{
			bool flag = false;
			LineObject lineObject = new LineObject();
			flag = this.loadReportObject(tslvReader, lineObject);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				byte b = tslvReader.ReadByte(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					lineObject.IsHoriz = ((b & 1) != 0);
					if (tslvReader.UnreadBytesForCurRec() > 0)
					{
						lineObject.ObjectName = tslvReader.ReadString(ref flag);
						if (flag)
						{
							return flag;
						}
					}
					this.getCurReport().addReportObject(lineObject);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x00024120 File Offset: 0x00023120
		private bool loadBoxObject(TSLVReader tslvReader)
		{
			bool flag = false;
			BoxObject boxObject = new BoxObject();
			flag = this.loadReportObject(tslvReader, boxObject);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				byte b = tslvReader.ReadByte(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					boxObject.TopBotClosed = ((b & 1) != 0);
					if (tslvReader.UnreadBytesForCurRec() > 0)
					{
						boxObject.ObjectName = tslvReader.ReadString(ref flag);
						if (flag)
						{
							return flag;
						}
					}
					this.getCurReport().addReportObject(boxObject);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x000241B8 File Offset: 0x000231B8
		private bool loadOlapSectionHeadObject(TSLVReader tslvReader)
		{
			OlapSectHead olapSectHead = new OlapSectHead();
			bool flag = this.loadReportObject(tslvReader, olapSectHead);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				flag = this.loadToolTipAndName(tslvReader, olapSectHead);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.getCurReport().addReportObject(olapSectHead);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0002420C File Offset: 0x0002320C
		private bool loadTotallerNodeID(TSLVReader tslvReader)
		{
			bool flag = false;
			TotallerNodeID totallerNodeID = new TotallerNodeID();
			totallerNodeID.GroupLevel = tslvReader.Read8_16(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				totallerNodeID.GroupPath = new int[(int)totallerNodeID.GroupLevel];
				for (int i = 0; i < (int)totallerNodeID.GroupLevel; i++)
				{
					totallerNodeID.GroupPath[i] = tslvReader.Read16_32(ref flag);
					if (flag)
					{
						return flag;
					}
				}
				totallerNodeID.GroupName = tslvReader.ReadString(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					if (tslvReader.UnreadBytesForCurRec() > 0)
					{
						totallerNodeID.GroupNamePath = tslvReader.ReadString(ref flag);
						if (flag)
						{
							return flag;
						}
					}
					this.getCurReport().TotallerNodeIDs.Add(totallerNodeID);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x000242F0 File Offset: 0x000232F0
		private bool loadStringFieldFormat(TSLVReader tslvReader)
		{
			bool flag = false;
			StringFieldFormat stringFieldFormat = new StringFieldFormat();
			stringFieldFormat.FirstLineIndent = tslvReader.ReadTwip(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				stringFieldFormat.LeftLineIndent = tslvReader.ReadTwip(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					stringFieldFormat.RightLineIndent = tslvReader.ReadTwip(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						if (tslvReader.UnreadBytesForCurRec() > 0)
						{
							stringFieldFormat.FirstLineIndent = tslvReader.ReadInt32(ref flag);
							if (flag)
							{
								return flag;
							}
						}
						this.getCurFieldFormat().StringFieldFormat = stringFieldFormat;
						result = flag;
					}
				}
			}
			return result;
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x00024398 File Offset: 0x00023398
		private bool loadGridLine(TSLVReader tslvReader)
		{
			bool flag = false;
			GridLine gridLine = new GridLine();
			gridLine.LineStyle = (LineStyle)tslvReader.ReadEnum(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				uint num = tslvReader.ReadUInt32(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					if ((num ^ 4294967295U) == 0U)
					{
						gridLine.GridColor = Color.Transparent;
					}
					else
					{
						byte red = (byte)(num & 255U);
						num >>= 8;
						byte green = (byte)(num & 255U);
						num >>= 8;
						byte blue = (byte)(num & 255U);
						gridLine.GridColor = Color.FromArgb((int)red, (int)green, (int)blue);
					}
					this.m_GridLines.Add(gridLine);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x00024450 File Offset: 0x00023450
		internal bool loadReportPartBookmark(TSLVReader tslvReader, EPFReportObjectInstance reportObjInstance, out ReportPartBookmark rptPartBookmark)
		{
			rptPartBookmark = null;
			bool flag = false;
			if (tslvReader.UnreadBytesForCurRec() > 0)
			{
				TSLVHeaderData tslvheaderData;
				try
				{
					tslvheaderData = tslvReader.ReadNestedHeader(ref flag);
					if (flag)
					{
						return flag;
					}
				}
				catch
				{
					return flag;
				}
				if (tslvReader.UnreadBytesForCurRec() > 0 && tslvheaderData.recordType == 107)
				{
					rptPartBookmark = new ReportPartBookmark();
					flag = rptPartBookmark.load(tslvReader, reportObjInstance.HasReportPartBookmark, reportObjInstance.HasReportPartDrillDown);
					if (flag)
					{
						return flag;
					}
				}
			}
			return flag;
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x000244F8 File Offset: 0x000234F8
		private bool loadEPF(TSLVReader tslvReader)
		{
			bool flag = false;
			for (;;)
			{
				TSLVHeaderData tslvheaderData = tslvReader.ReadHeader(ref flag, true);
				if (flag)
				{
					break;
				}
				short recordType = tslvheaderData.recordType;
				switch (recordType)
				{
				case 0:
					goto IL_20E;
				case 1:
					goto IL_B1F;
				case 2:
					goto IL_B1F;
				case 3:
				{
					EPFReport epfreport = new EPFReport();
					flag = epfreport.load(tslvReader);
					this.m_Reports.Add(epfreport);
					goto IL_B1F;
				}
				case 4:
					goto IL_B1F;
				case 5:
				{
					EPFReport epfreport2 = new EPFReport();
					epfreport2.IsSubreport = true;
					flag = epfreport2.load(tslvReader);
					this.m_Reports.Add(epfreport2);
					goto IL_B1F;
				}
				case 6:
					goto IL_B1F;
				case 7:
					goto IL_B1F;
				case 8:
					goto IL_B1F;
				case 9:
				{
					EPFPageObject epfpageObject = new EPFPageObject();
					flag = epfpageObject.load(tslvReader);
					this.m_Pages.Add(epfpageObject);
					goto IL_B1F;
				}
				case 10:
					goto IL_B1F;
				case 11:
				{
					EPFPageObject epfpageObject = new EPFPageObject();
					epfpageObject.IsForSubreport = true;
					this.m_Pages.Add(epfpageObject);
					goto IL_B1F;
				}
				case 12:
					goto IL_B1F;
				case 13:
					flag = this.loadFontColour(tslvReader);
					goto IL_B1F;
				case 14:
					flag = this.loadObjectFormat(tslvReader);
					goto IL_B1F;
				case 15:
					flag = this.loadAdornment(tslvReader);
					goto IL_B1F;
				case 16:
				{
					FieldFormat value = new FieldFormat();
					this.m_FieldFormats.Add(value);
					goto IL_B1F;
				}
				case 17:
					goto IL_B1F;
				case 18:
					goto IL_B1F;
				case 19:
					goto IL_B1F;
				case 20:
					goto IL_B1F;
				case 21:
					flag = this.loadStringFieldFormat(tslvReader);
					goto IL_B1F;
				case 22:
					goto IL_B1F;
				case 23:
					goto IL_B1F;
				case 24:
					goto IL_B1F;
				case 25:
					goto IL_B1F;
				case 26:
					flag = this.loadFieldObject(tslvReader);
					goto IL_B1F;
				case 27:
					flag = this.loadTextObject(tslvReader);
					goto IL_B1F;
				case 28:
					flag = this.loadStaticText(tslvReader);
					goto IL_B1F;
				case 29:
					this.m_CurrentParagraphs = null;
					goto IL_B1F;
				case 30:
					flag = this.loadParagraph(tslvReader);
					goto IL_B1F;
				case 31:
					goto IL_B1F;
				case 32:
					flag = this.loadTextLine(tslvReader);
					goto IL_B1F;
				case 33:
					goto IL_B1F;
				case 34:
					flag = this.loadTabStop(tslvReader);
					goto IL_B1F;
				case 35:
					flag = this.loadTextElement(tslvReader);
					goto IL_B1F;
				case 36:
					flag = this.loadTabElement(tslvReader);
					goto IL_B1F;
				case 37:
					goto IL_B1F;
				case 38:
					flag = this.loadGridObject(tslvReader);
					goto IL_B1F;
				case 39:
					flag = this.loadGraphicObject(tslvReader);
					goto IL_B1F;
				case 40:
					flag = this.loadChartObject(tslvReader);
					goto IL_B1F;
				case 41:
					flag = this.loadBlobFieldObject(tslvReader);
					goto IL_B1F;
				case 42:
					flag = this.loadSubReportObject(tslvReader);
					goto IL_B1F;
				case 43:
					flag = this.loadLineObject(tslvReader);
					goto IL_B1F;
				case 44:
					flag = this.loadBoxObject(tslvReader);
					goto IL_B1F;
				case 45:
					flag = this.loadOleObject(tslvReader);
					goto IL_B1F;
				case 46:
				{
					EPFSectionInstance epfsectionInstance = new EPFSectionInstance();
					flag = epfsectionInstance.load(tslvReader, this);
					this.getCurPageObject().SectionInstances.Add(epfsectionInstance);
					this.m_CurrentSection = epfsectionInstance;
					goto IL_B1F;
				}
				case 47:
					this.m_CurrentSection = null;
					goto IL_B1F;
				case 48:
				{
					EPFFieldObjectInstance epffieldObjectInstance = new EPFFieldObjectInstance();
					flag = epffieldObjectInstance.loadFieldInstance(tslvReader, this);
					EPFReportObjectInstances reportObjectInstances = this.m_CurrentSection.ReportObjectInstances;
					reportObjectInstances.Add(epffieldObjectInstance);
					goto IL_B1F;
				}
				case 49:
				{
					EPFTextObjectInstance epftextObjectInstance = new EPFTextObjectInstance();
					flag = epftextObjectInstance.loadTextInstance(tslvReader, this);
					EPFReportObjectInstances reportObjectInstances = this.m_CurrentSection.ReportObjectInstances;
					reportObjectInstances.Add(epftextObjectInstance);
					this.m_CurrentParagraphs = epftextObjectInstance.Paragraphs;
					goto IL_B1F;
				}
				case 50:
					this.m_CurrentParagraphs = null;
					goto IL_B1F;
				case 51:
				{
					EPFTextObjectInstance epftextObjectInstance = new EPFTextObjectInstance();
					flag = epftextObjectInstance.loadTextInstance(tslvReader, this);
					EPFReportObjectInstances reportObjectInstances = this.m_CurrentSection.ReportObjectInstances;
					reportObjectInstances.Add(epftextObjectInstance);
					goto IL_B1F;
				}
				case 52:
				{
					EPFGridObjectInstance epfgridObjectInstance = new EPFGridObjectInstance();
					flag = epfgridObjectInstance.load(tslvReader, this);
					EPFReportObjectInstances reportObjectInstances = this.m_CurrentSection.ReportObjectInstances;
					reportObjectInstances.Add(epfgridObjectInstance);
					this.m_CurrentGridObjectInstance = epfgridObjectInstance;
					goto IL_B1F;
				}
				case 53:
					this.m_CurrentGridObjectInstance = null;
					goto IL_B1F;
				case 54:
				{
					EPFGridRowColumnArea epfgridRowColumnArea = new EPFGridRowColumnArea();
					flag = epfgridRowColumnArea.loadGridRowColumnArea(tslvReader, true);
					this.m_CurrentGridObjectInstance.RowColumnAreas.Add(epfgridRowColumnArea);
					goto IL_B1F;
				}
				case 55:
				{
					EPFGridRowColumnArea epfgridRowColumnArea2 = new EPFGridRowColumnArea();
					flag = epfgridRowColumnArea2.loadGridRowColumnArea(tslvReader, false);
					this.m_CurrentGridObjectInstance.RowColumnAreas.Add(epfgridRowColumnArea2);
					goto IL_B1F;
				}
				case 56:
				{
					EPFGridRowColumnLabel epfgridRowColumnLabel = new EPFGridRowColumnLabel();
					flag = epfgridRowColumnLabel.loadGridLabelArea(tslvReader);
					this.m_CurrentGridObjectInstance.RowColumnAreas.Add(epfgridRowColumnLabel);
					goto IL_B1F;
				}
				case 57:
					goto IL_B1F;
				case 58:
				{
					EPFFieldInstanceInGridObject epffieldInstanceInGridObject = new EPFFieldInstanceInGridObject();
					flag = epffieldInstanceInGridObject.loadFieldinGrid(tslvReader, this);
					FieldObjectInstance fieldObjectInstance = (FieldObjectInstance)epffieldInstanceInGridObject.getObjectInstance();
					if (fieldObjectInstance.TextLines.Count > 0)
					{
						if (this.m_CurrentGridObjectInstance != null)
						{
							this.m_CurrentGridObjectInstance.InGridReportObjectInstances.Add(epffieldInstanceInGridObject);
						}
						else if (this.m_CurrentOlapGridSectionHeadInstance != null)
						{
							this.m_CurrentOlapGridSectionHeadInstance.InGridReportObjectInstances.Add(epffieldInstanceInGridObject);
						}
					}
					goto IL_B1F;
				}
				case 59:
				{
					EPFTextInstanceInGridObject epftextInstanceInGridObject = new EPFTextInstanceInGridObject();
					flag = epftextInstanceInGridObject.loadTextinGrid(tslvReader, this);
					if (this.m_CurrentGridObjectInstance != null)
					{
						this.m_CurrentGridObjectInstance.InGridReportObjectInstances.Add(epftextInstanceInGridObject);
					}
					else if (this.m_CurrentOlapGridSectionHeadInstance != null)
					{
						this.m_CurrentOlapGridSectionHeadInstance.InGridReportObjectInstances.Add(epftextInstanceInGridObject);
					}
					this.m_CurrentParagraphs = epftextInstanceInGridObject.Paragraphs;
					goto IL_B1F;
				}
				case 60:
					this.m_CurrentParagraphs = null;
					goto IL_B1F;
				case 61:
				{
					EPFTextInstanceInGridObject epftextInstanceInGridObject = new EPFTextInstanceInGridObject();
					flag = epftextInstanceInGridObject.loadTextinGrid(tslvReader, this);
					if (this.m_CurrentGridObjectInstance != null)
					{
						this.m_CurrentGridObjectInstance.InGridReportObjectInstances.Add(epftextInstanceInGridObject);
					}
					else if (this.m_CurrentOlapGridSectionHeadInstance != null)
					{
						this.m_CurrentOlapGridSectionHeadInstance.InGridReportObjectInstances.Add(epftextInstanceInGridObject);
					}
					goto IL_B1F;
				}
				case 62:
				{
					EPFGraphicInstance epfgraphicInstance = new EPFGraphicInstance();
					flag = epfgraphicInstance.load(tslvReader, this);
					EPFReportObjectInstances reportObjectInstances = this.m_CurrentSection.ReportObjectInstances;
					reportObjectInstances.Add(epfgraphicInstance);
					goto IL_B1F;
				}
				case 63:
				{
					EPFChartObjectInstance epfchartObjectInstance = new EPFChartObjectInstance();
					flag = epfchartObjectInstance.loadImageInstance(tslvReader, this);
					EPFReportObjectInstances reportObjectInstances = this.m_CurrentSection.ReportObjectInstances;
					reportObjectInstances.Add(epfchartObjectInstance);
					goto IL_B1F;
				}
				case 64:
				{
					EPFBlobFieldObjectInstance epfblobFieldObjectInstance = new EPFBlobFieldObjectInstance();
					flag = epfblobFieldObjectInstance.loadImageInstance(tslvReader, this);
					EPFReportObjectInstances reportObjectInstances = this.m_CurrentSection.ReportObjectInstances;
					reportObjectInstances.Add(epfblobFieldObjectInstance);
					goto IL_B1F;
				}
				case 65:
				{
					EPFBlobFieldObjectInstance epfblobFieldObjectInstance2 = new EPFBlobFieldObjectInstance();
					flag = epfblobFieldObjectInstance2.loadImageInstance(tslvReader, this);
					EPFReportObjectInstances reportObjectInstances = this.m_CurrentSection.ReportObjectInstances;
					reportObjectInstances.Add(epfblobFieldObjectInstance2);
					goto IL_B1F;
				}
				case 66:
				{
					EPFSubreportObjectInstance epfsubreportObjectInstance = new EPFSubreportObjectInstance();
					flag = epfsubreportObjectInstance.loadSubreportInstance(tslvReader, this, false);
					EPFReportObjectInstances reportObjectInstances = this.m_CurrentSection.ReportObjectInstances;
					reportObjectInstances.Add(epfsubreportObjectInstance);
					goto IL_B1F;
				}
				case 67:
				{
					EPFLineObjectInstance epflineObjectInstance = new EPFLineObjectInstance();
					flag = epflineObjectInstance.load(tslvReader, this);
					this.getCurPageObject().addLineInstance(epflineObjectInstance);
					goto IL_B1F;
				}
				case 68:
				{
					EPFBoxObjectInstance epfboxObjectInstance = new EPFBoxObjectInstance();
					flag = epfboxObjectInstance.load(tslvReader, this);
					this.getCurPageObject().addBoxInstance(epfboxObjectInstance);
					goto IL_B1F;
				}
				case 69:
				{
					EPFOleObjectInstance epfoleObjectInstance = new EPFOleObjectInstance();
					flag = epfoleObjectInstance.loadImageInstance(tslvReader, this);
					EPFReportObjectInstances reportObjectInstances = this.m_CurrentSection.ReportObjectInstances;
					reportObjectInstances.Add(epfoleObjectInstance);
					goto IL_B1F;
				}
				case 70:
					tslvReader.Read8_16(ref flag);
					goto IL_B1F;
				case 71:
					this.m_CurrentImageReportIndex++;
					goto IL_B1F;
				case 72:
				{
					EPFImage epfimage = new EPFImage();
					flag = epfimage.load(tslvReader, tslvheaderData, ImageFormat.DIBImage);
					if (!flag)
					{
						this.getNthReport(this.m_CurrentImageReportIndex).addImage(epfimage.Index, epfimage);
					}
					goto IL_B1F;
				}
				case 73:
				{
					EPFImage epfimage = new EPFImage();
					flag = epfimage.load(tslvReader, tslvheaderData, ImageFormat.JPEGImage);
					goto IL_B1F;
				}
				case 74:
					goto IL_B1F;
				case 75:
					goto IL_B1F;
				case 76:
					flag = this.loadTotallerNodeID(tslvReader);
					goto IL_B1F;
				case 77:
					break;
				case 78:
					flag = this.loadMapObject(tslvReader);
					goto IL_B1F;
				case 79:
				{
					EPFMapObjectInstance epfmapObjectInstance = new EPFMapObjectInstance();
					flag = epfmapObjectInstance.loadImageInstance(tslvReader, this);
					EPFReportObjectInstances reportObjectInstances = this.m_CurrentSection.ReportObjectInstances;
					reportObjectInstances.Add(epfmapObjectInstance);
					goto IL_B1F;
				}
				case 80:
				{
					EPFSubreportObjectInstance epfsubreportObjectInstance2 = new EPFSubreportObjectInstance();
					flag = epfsubreportObjectInstance2.loadSubreportInstance(tslvReader, this, true);
					EPFReportObjectInstances reportObjectInstances = this.m_CurrentSection.ReportObjectInstances;
					reportObjectInstances.Add(epfsubreportObjectInstance2);
					goto IL_B1F;
				}
				case 81:
					this.m_PrinterInfo = new EPFPrinterInfo();
					flag = this.m_PrinterInfo.load(tslvReader);
					goto IL_B1F;
				case 82:
					this.m_ReportOptions = new EPFReportOptions();
					flag = this.m_ReportOptions.load(tslvReader);
					goto IL_B1F;
				case 83:
				{
					EPFPlaceHolderObjectInstance epfplaceHolderObjectInstance = new EPFPlaceHolderObjectInstance();
					flag = epfplaceHolderObjectInstance.loadPlaceHolder(tslvReader);
					EPFReportObjectInstances reportObjectInstances = this.m_CurrentSection.ReportObjectInstances;
					reportObjectInstances.Add(epfplaceHolderObjectInstance);
					goto IL_B1F;
				}
				case 84:
					flag = this.loadOlapSectionHeadObject(tslvReader);
					goto IL_B1F;
				case 85:
				{
					EPFOlapGridSectionHeadInstance epfolapGridSectionHeadInstance = new EPFOlapGridSectionHeadInstance();
					flag = epfolapGridSectionHeadInstance.load(tslvReader, this);
					EPFReportObjectInstances reportObjectInstances = this.m_CurrentSection.ReportObjectInstances;
					reportObjectInstances.Add(epfolapGridSectionHeadInstance);
					this.m_CurrentOlapGridSectionHeadInstance = epfolapGridSectionHeadInstance;
					goto IL_B1F;
				}
				case 86:
					this.m_CurrentOlapGridSectionHeadInstance = null;
					goto IL_B1F;
				case 87:
					flag = this.loadGridLine(tslvReader);
					goto IL_B1F;
				case 88:
				{
					EPFGridLineInstance epfgridLineInstance = new EPFGridLineInstance();
					flag = epfgridLineInstance.load(tslvReader, this);
					this.m_CurrentGridObjectInstance.GridLineInstances.Add(epfgridLineInstance);
					goto IL_B1F;
				}
				case 89:
					goto IL_B1F;
				case 90:
					goto IL_B1F;
				case 91:
				{
					EPFSectionObject epfsectionObject = new EPFSectionObject();
					flag = epfsectionObject.load(tslvReader);
					this.getCurReport().addSectionObject(epfsectionObject);
					goto IL_B1F;
				}
				case 92:
					flag = this.loadSectionOptionsInstance(tslvReader);
					goto IL_B1F;
				case 93:
				{
					EPFStyleSheetName epfstyleSheetName = new EPFStyleSheetName();
					flag = epfstyleSheetName.load(tslvReader);
					this.m_StyleSheetNames.Add(epfstyleSheetName);
					goto IL_B1F;
				}
				case 94:
					goto IL_B1F;
				case 95:
					this.m_textObjectsUsingTabUnits = true;
					flag = this.loadTabUnit(tslvReader);
					goto IL_B1F;
				case 96:
				case 97:
				case 98:
				case 99:
				case 100:
				case 101:
				case 102:
				case 103:
				case 104:
				case 105:
				case 107:
					goto IL_B1F;
				case 106:
				{
					EPFEmfImage epfemfImage = new EPFEmfImage();
					flag = epfemfImage.load(tslvReader, tslvheaderData, ImageFormat.EmfImage);
					if (!flag)
					{
						this.getNthReport(this.m_CurrentImageReportIndex).addEmfImage(epfemfImage.Index, epfemfImage);
					}
					goto IL_B1F;
				}
				default:
					switch (recordType)
					{
					case 510:
						goto IL_B1F;
					case 511:
						goto IL_B1F;
					case 512:
						goto IL_B1F;
					default:
						if (recordType == 517)
						{
							goto IL_B1F;
						}
						break;
					}
					break;
				}
				continue;
				IL_B1F:
				if (flag)
				{
					goto Block_14;
				}
			}
			return false;
			IL_20E:
			return true;
			Block_14:
			return false;
		}

		// Token: 0x040010CB RID: 4299
		public static readonly int FLAGS_RPTPARTBOOKMARK_SAVED = 16;

		// Token: 0x040010CC RID: 4300
		public static readonly int FLAGS_RPTPARTDRILLDOWN_SAVED = 32;

		// Token: 0x040010CD RID: 4301
		private ArrayList m_FontColours = new ArrayList();

		// Token: 0x040010CE RID: 4302
		private ArrayList m_Adornments = new ArrayList();

		// Token: 0x040010CF RID: 4303
		private ArrayList m_ObjectFormats = new ArrayList();

		// Token: 0x040010D0 RID: 4304
		private ArrayList m_FieldFormats = new ArrayList();

		// Token: 0x040010D1 RID: 4305
		private ArrayList m_SectionOptionsInstances = new ArrayList();

		// Token: 0x040010D2 RID: 4306
		private ArrayList m_StyleSheetNames = new ArrayList();

		// Token: 0x040010D3 RID: 4307
		private ArrayList m_Pages = new ArrayList();

		// Token: 0x040010D4 RID: 4308
		private ArrayList m_Reports = new ArrayList();

		// Token: 0x040010D5 RID: 4309
		private ArrayList m_GridLines = new ArrayList();

		// Token: 0x040010D6 RID: 4310
		private EPFReportOptions m_ReportOptions = null;

		// Token: 0x040010D7 RID: 4311
		private EPFPrinterInfo m_PrinterInfo = null;

		// Token: 0x040010D8 RID: 4312
		private Paragraphs m_CurrentParagraphs = null;

		// Token: 0x040010D9 RID: 4313
		private EPFSectionInstance m_CurrentSection = null;

		// Token: 0x040010DA RID: 4314
		private EPFGridObjectInstance m_CurrentGridObjectInstance = null;

		// Token: 0x040010DB RID: 4315
		private EPFOlapGridSectionHeadInstance m_CurrentOlapGridSectionHeadInstance = null;

		// Token: 0x040010DC RID: 4316
		private int m_CurrentImageReportIndex = 0;

		// Token: 0x040010DD RID: 4317
		private int m_OnDemandSubreportIndex = 0;

		// Token: 0x040010DE RID: 4318
		internal bool m_textObjectsUsingTabUnits = false;

		// Token: 0x040010DF RID: 4319
		private int m_CurrentGridInstanceIndex = 0;

		// Token: 0x040010E0 RID: 4320
		private GridObjectInstance m_CurrentGridInstance = null;

		// Token: 0x040010E1 RID: 4321
		private string m_CurrentDataContext = string.Empty;

		// Token: 0x020001D0 RID: 464
		private enum InternalFieldValueType
		{
			// Token: 0x040010E3 RID: 4323
			Int8sField,
			// Token: 0x040010E4 RID: 4324
			Int8uField,
			// Token: 0x040010E5 RID: 4325
			Int16sField,
			// Token: 0x040010E6 RID: 4326
			Int16uField,
			// Token: 0x040010E7 RID: 4327
			Int32sField,
			// Token: 0x040010E8 RID: 4328
			Int32uField,
			// Token: 0x040010E9 RID: 4329
			NumberField,
			// Token: 0x040010EA RID: 4330
			CurrencyField,
			// Token: 0x040010EB RID: 4331
			BooleanField,
			// Token: 0x040010EC RID: 4332
			DateField,
			// Token: 0x040010ED RID: 4333
			TimeField,
			// Token: 0x040010EE RID: 4334
			StringField,
			// Token: 0x040010EF RID: 4335
			TransientMemoField,
			// Token: 0x040010F0 RID: 4336
			PersistentMemoField,
			// Token: 0x040010F1 RID: 4337
			BlobField,
			// Token: 0x040010F2 RID: 4338
			DateTimeField,
			// Token: 0x040010F3 RID: 4339
			BitmapField = 20,
			// Token: 0x040010F4 RID: 4340
			IconField,
			// Token: 0x040010F5 RID: 4341
			PictureField,
			// Token: 0x040010F6 RID: 4342
			OleField,
			// Token: 0x040010F7 RID: 4343
			ChartField,
			// Token: 0x040010F8 RID: 4344
			SameAsInputField = 250,
			// Token: 0x040010F9 RID: 4345
			UnknownField = 255
		}

		// Token: 0x020001D1 RID: 465
		private enum InternalChartDataType
		{
			// Token: 0x040010FB RID: 4347
			GroupChart = 1,
			// Token: 0x040010FC RID: 4348
			DetailChart,
			// Token: 0x040010FD RID: 4349
			CrossTabChart = 4,
			// Token: 0x040010FE RID: 4350
			OlapChart = 8
		}
	}
}
