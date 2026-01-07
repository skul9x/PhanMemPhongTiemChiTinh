using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.ReportAppServer.CommLayer;
using CrystalDecisions.ReportAppServer.Controllers;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x02000091 RID: 145
	[CLSCompliant(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class SubreportWrapper : ISCDReportClientDocument, ISCDClientDocument, IDisposable
	{
		// Token: 0x060006BE RID: 1726 RVA: 0x00020846 File Offset: 0x0001F846
		internal SubreportWrapper(ISCRSubreport subreport)
		{
			this.m_Subreport = subreport;
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00020858 File Offset: 0x0001F858
		~SubreportWrapper()
		{
			try
			{
				this.Dispose();
			}
			catch
			{
			}
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x000208A0 File Offset: 0x0001F8A0
		public virtual void Dispose()
		{
			if (this.m_Subreport != null)
			{
				Marshal.ReleaseComObject(this.m_Subreport);
				this.m_Subreport = null;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x000208D0 File Offset: 0x0001F8D0
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x000208ED File Offset: 0x0001F8ED
		public virtual bool AutoClose
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x00020900 File Offset: 0x0001F900
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x0002091D File Offset: 0x0001F91D
		public virtual int CubeBuilderType
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00020930 File Offset: 0x0001F930
		public virtual object CubeDefController
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00020950 File Offset: 0x0001F950
		public virtual CustomFunctionController CustomFunctionController
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x00020970 File Offset: 0x0001F970
		public virtual Database Database
		{
			get
			{
				return this.m_Subreport.DatabaseController.Database;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00020994 File Offset: 0x0001F994
		public virtual DatabaseController DatabaseController
		{
			get
			{
				return this.m_Subreport.DatabaseController;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x000209B4 File Offset: 0x0001F9B4
		public virtual DataDefController DataDefController
		{
			get
			{
				return this.m_Subreport.DataDefController;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x000209D4 File Offset: 0x0001F9D4
		public virtual DataDefinition DataDefinition
		{
			get
			{
				return this.m_Subreport.DataDefController.DataDefinition;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x000209F8 File Offset: 0x0001F9F8
		public virtual string DisplayName
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x00020A18 File Offset: 0x0001FA18
		// (set) Token: 0x060006CD RID: 1741 RVA: 0x00020A35 File Offset: 0x0001FA35
		public virtual int DocumentWindow
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x00020A48 File Offset: 0x0001FA48
		// (set) Token: 0x060006CF RID: 1743 RVA: 0x00020A65 File Offset: 0x0001FA65
		public virtual object EnterpriseSession
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x00020A78 File Offset: 0x0001FA78
		// (set) Token: 0x060006D1 RID: 1745 RVA: 0x00020A95 File Offset: 0x0001FA95
		public virtual ErrorReporter ErrorReporter
		{
			get
			{
				return this.m_Subreport.ErrorReporter;
			}
			set
			{
				this.m_Subreport.ErrorReporter = value;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x00020AA8 File Offset: 0x0001FAA8
		// (set) Token: 0x060006D3 RID: 1747 RVA: 0x00020AC5 File Offset: 0x0001FAC5
		public virtual bool HasUI
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x00020AD8 File Offset: 0x0001FAD8
		// (set) Token: 0x060006D5 RID: 1749 RVA: 0x00020AF5 File Offset: 0x0001FAF5
		public virtual bool IsModified
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x00020B08 File Offset: 0x0001FB08
		public virtual bool IsOpen
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x00020B28 File Offset: 0x0001FB28
		public virtual bool IsReadOnly
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x00020B48 File Offset: 0x0001FB48
		// (set) Token: 0x060006D9 RID: 1753 RVA: 0x00020B65 File Offset: 0x0001FB65
		public virtual CeLocale LocaleID
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x00020B78 File Offset: 0x0001FB78
		public virtual int MajorVersion
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00020B98 File Offset: 0x0001FB98
		public virtual int MinorVersion
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x00020BB8 File Offset: 0x0001FBB8
		public virtual string Name
		{
			get
			{
				return this.m_Subreport.Name;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x00020BD8 File Offset: 0x0001FBD8
		public virtual string Path
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x00020BF8 File Offset: 0x0001FBF8
		public virtual PrintOutputController PrintOutputController
		{
			get
			{
				return this.m_Subreport.PrintOutputController;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x00020C18 File Offset: 0x0001FC18
		public virtual CdProcessingStateEnum ProcessingState
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x00020C38 File Offset: 0x0001FC38
		// (set) Token: 0x060006E1 RID: 1761 RVA: 0x00020C55 File Offset: 0x0001FC55
		public virtual ISTextWriter RecordingOutputFile
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x00020C68 File Offset: 0x0001FC68
		// (set) Token: 0x060006E3 RID: 1763 RVA: 0x00020C85 File Offset: 0x0001FC85
		public virtual string ReportAppServer
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x00020C98 File Offset: 0x0001FC98
		// (set) Token: 0x060006E5 RID: 1765 RVA: 0x00020CB5 File Offset: 0x0001FCB5
		public virtual ReportAppSession ReportAppSession
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00020CC8 File Offset: 0x0001FCC8
		public virtual ReportDefController2 ReportDefController
		{
			get
			{
				return this.m_Subreport.ReportDefController;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00020CE8 File Offset: 0x0001FCE8
		public virtual ReportDefinition ReportDefinition
		{
			get
			{
				return this.m_Subreport.ReportDefController.ReportDefinition;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x00020D0C File Offset: 0x0001FD0C
		public virtual ReportDocument ReportDocument
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00020D2C File Offset: 0x0001FD2C
		// (set) Token: 0x060006EA RID: 1770 RVA: 0x00020D49 File Offset: 0x0001FD49
		public virtual ReportOptions ReportOptions
		{
			get
			{
				return this.m_Subreport.ReportOptions;
			}
			set
			{
				this.m_Subreport.ModifyReportOptions(value);
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00020D5C File Offset: 0x0001FD5C
		public virtual ReportSource ReportSource
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x00020D7C File Offset: 0x0001FD7C
		// (set) Token: 0x060006ED RID: 1773 RVA: 0x00020D99 File Offset: 0x0001FD99
		public virtual RepositoryLogonInfo RepositoryLogonInfo
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x00020DAC File Offset: 0x0001FDAC
		public virtual RowsetController RowsetController
		{
			get
			{
				return this.m_Subreport.RowsetController;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x00020DCC File Offset: 0x0001FDCC
		public virtual SearchController SearchController
		{
			get
			{
				return this.m_Subreport.SearchController;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x00020DEC File Offset: 0x0001FDEC
		public virtual SubreportController SubreportController
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x00020E0C File Offset: 0x0001FE0C
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x00020E29 File Offset: 0x0001FE29
		public virtual SummaryInfo SummaryInfo
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
			set
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x00020E3C File Offset: 0x0001FE3C
		public virtual PropertyBag UID
		{
			get
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x00020E5C File Offset: 0x0001FE5C
		public virtual object UndoManager
		{
			get
			{
				return this.m_Subreport.UndoManager;
			}
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00020E79 File Offset: 0x0001FE79
		public virtual void BuildCube()
		{
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00020E7C File Offset: 0x0001FE7C
		public virtual void CancelProcessing()
		{
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00020E7F File Offset: 0x0001FE7F
		public virtual void Close()
		{
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00020E82 File Offset: 0x0001FE82
		public virtual void FlushRequests()
		{
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00020E88 File Offset: 0x0001FE88
		public virtual FormulaFunctionCatalog GetFormulaFunctionCatalog()
		{
			throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00020EA8 File Offset: 0x0001FEA8
		public virtual Subreport get_Subreport(string name)
		{
			throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00020EC8 File Offset: 0x0001FEC8
		public virtual SQLFunctionCatalog GetSQLFunctionCatalog()
		{
			throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00020EE5 File Offset: 0x0001FEE5
		public virtual void ModifyReportOptions(ReportOptions newVal)
		{
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00020EE8 File Offset: 0x0001FEE8
		public virtual void ModifySummaryInfo(SummaryInfo newVal)
		{
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00020EEB File Offset: 0x0001FEEB
		public virtual void New()
		{
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00020EEE File Offset: 0x0001FEEE
		public virtual void Open(ref object DocumentPath, int Options)
		{
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00020EF1 File Offset: 0x0001FEF1
		public virtual void PlayBackRequests(string bsFilePath, string bsLogFilePath)
		{
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00020EF4 File Offset: 0x0001FEF4
		public virtual Strings QuerySubreportNames()
		{
			throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00020F11 File Offset: 0x0001FF11
		public virtual void Redo()
		{
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00020F14 File Offset: 0x0001FF14
		public virtual void RefreshReportDocument()
		{
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00020F17 File Offset: 0x0001FF17
		public virtual void Save()
		{
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00020F1A File Offset: 0x0001FF1A
		public virtual void SaveAs(string DisplayName, ref object ParentFolderPath, int Options)
		{
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00020F1D File Offset: 0x0001FF1D
		public virtual void Undo()
		{
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00020F20 File Offset: 0x0001FF20
		public virtual void VerifyDatabase()
		{
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00020F23 File Offset: 0x0001FF23
		public virtual void reserved1()
		{
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00020F26 File Offset: 0x0001FF26
		public virtual void reserved2()
		{
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00020F29 File Offset: 0x0001FF29
		public virtual void reserved3()
		{
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00020F2C File Offset: 0x0001FF2C
		public virtual void reserved4()
		{
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x00020F2F File Offset: 0x0001FF2F
		public virtual void reserved5()
		{
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x00020F32 File Offset: 0x0001FF32
		public virtual void reserved6()
		{
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00020F35 File Offset: 0x0001FF35
		public virtual void reserved7()
		{
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00020F38 File Offset: 0x0001FF38
		public virtual void reserved8()
		{
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00020F3B File Offset: 0x0001FF3B
		public virtual void reserved9()
		{
		}

		// Token: 0x0400046C RID: 1132
		private ISCRSubreport m_Subreport;
	}
}
