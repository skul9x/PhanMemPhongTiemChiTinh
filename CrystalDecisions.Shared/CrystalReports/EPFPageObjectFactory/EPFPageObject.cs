using System;
using System.Collections;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001E8 RID: 488
	internal class EPFPageObject
	{
		// Token: 0x06000A8C RID: 2700 RVA: 0x00027774 File Offset: 0x00026774
		internal EPFPageObject()
		{
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x000277DC File Offset: 0x000267DC
		internal EPFSectionInstances SectionInstances
		{
			get
			{
				return this.m_Sections;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x000277F4 File Offset: 0x000267F4
		// (set) Token: 0x06000A8F RID: 2703 RVA: 0x0002780C File Offset: 0x0002680C
		internal bool IsForSubreport
		{
			get
			{
				return this.m_ForSubreport;
			}
			set
			{
				this.m_ForSubreport = value;
			}
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00027816 File Offset: 0x00026816
		internal void addLineInstance(EPFLineObjectInstance lineInstance)
		{
			this.m_LineObjectInstanes.Add(lineInstance);
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00027826 File Offset: 0x00026826
		internal void addBoxInstance(EPFBoxObjectInstance boxInstance)
		{
			this.m_BoxObjectInstanes.Add(boxInstance);
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00027838 File Offset: 0x00026838
		internal void getPageObjectProperties(PageObject page)
		{
			page.ForSubreport = this.m_ForSubreport;
			page.Size = this.m_Size;
			page.Margins = this.m_Margins;
			page.PhysSize = this.m_PhysSize;
			page.LastPage = this.m_LastPage;
			page.LastPageKnown = this.m_LastPageKnown;
			page.MissingTotalPageCount = this.m_MissingTotalPageCount;
			page.ContainPlaceHolders = this.m_ContainPlaceHolders;
			page.PageNumber = this.m_PageNumber;
			page.LastPageNumber = this.m_LastPageNumber;
			for (int i = 0; i < this.m_LineObjectInstanes.Count; i++)
			{
				EPFLineObjectInstance epflineObjectInstance = (EPFLineObjectInstance)this.m_LineObjectInstanes[i];
				LineObjectInstance lineInstance = epflineObjectInstance.getLineInstance();
				if (lineInstance != null)
				{
					page.addLineObjectInstance(lineInstance);
				}
			}
			for (int i = 0; i < this.m_BoxObjectInstanes.Count; i++)
			{
				EPFBoxObjectInstance epfboxObjectInstance = (EPFBoxObjectInstance)this.m_BoxObjectInstanes[i];
				BoxObjectInstance boxInstance = epfboxObjectInstance.getBoxInstance();
				if (boxInstance != null)
				{
					page.addBoxObjectInstance(boxInstance);
				}
			}
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00027960 File Offset: 0x00026960
		internal bool load(TSLVReader tslvReader)
		{
			bool flag = false;
			this.m_Size = tslvReader.ReadTwipSize(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				this.m_Margins.leftMargin = tslvReader.ReadTwip(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.m_Margins.topMargin = tslvReader.ReadTwip(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						this.m_Margins.rightMargin = tslvReader.ReadTwip(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							this.m_Margins.bottomMargin = tslvReader.ReadTwip(ref flag);
							if (flag)
							{
								result = flag;
							}
							else
							{
								this.m_PageNumber = tslvReader.Read16_32(ref flag);
								if (flag)
								{
									result = flag;
								}
								else
								{
									this.m_LastPageNumber = tslvReader.Read16_32(ref flag);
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
											this.m_LastPage = ((b & 1) != 0);
											this.m_LastPageKnown = ((b & 2) != 0);
											this.m_MissingTotalPageCount = ((b & 4) != 0);
											this.m_ContainPlaceHolders = ((b & 8) != 0);
											tslvReader.Read8_16(ref flag);
											if (flag)
											{
												result = flag;
											}
											else
											{
												if (tslvReader.UnreadBytesForCurRec() > 0)
												{
													this.m_PhysSize = tslvReader.ReadTwipSize(ref flag);
													if (flag)
													{
														return flag;
													}
												}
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
			return result;
		}

		// Token: 0x0400115E RID: 4446
		private EPFSectionInstances m_Sections = new EPFSectionInstances();

		// Token: 0x0400115F RID: 4447
		private ArrayList m_LineObjectInstanes = new ArrayList();

		// Token: 0x04001160 RID: 4448
		private ArrayList m_BoxObjectInstanes = new ArrayList();

		// Token: 0x04001161 RID: 4449
		private bool m_ForSubreport = false;

		// Token: 0x04001162 RID: 4450
		private TwipSize m_Size;

		// Token: 0x04001163 RID: 4451
		private PageMargins m_Margins;

		// Token: 0x04001164 RID: 4452
		private TwipSize m_PhysSize;

		// Token: 0x04001165 RID: 4453
		private bool m_LastPage = false;

		// Token: 0x04001166 RID: 4454
		private bool m_LastPageKnown = false;

		// Token: 0x04001167 RID: 4455
		private bool m_MissingTotalPageCount = true;

		// Token: 0x04001168 RID: 4456
		private bool m_ContainPlaceHolders = false;

		// Token: 0x04001169 RID: 4457
		private int m_PageNumber = 0;

		// Token: 0x0400116A RID: 4458
		private int m_LastPageNumber = 0;
	}
}
