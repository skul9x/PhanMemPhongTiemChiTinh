using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200004A RID: 74
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class ReportDefinition : EngineObjectBase
	{
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000DD2C File Offset: 0x0000CD2C
		public virtual Areas Areas
		{
			get
			{
				if (this.m_Areas == null)
				{
					ISCRAreas iscrareas = new AreasClass();
					ISCRArea iscrarea = null;
					ISCRAreas areas = this.RasRptDef.Areas;
					for (int i = 0; i < areas.Count; i++)
					{
						if (areas[i].Kind == 7)
						{
							iscrarea = areas[i];
						}
						else
						{
							iscrareas.Add(areas[i]);
						}
					}
					if (iscrarea != null)
					{
						iscrareas.Add(iscrarea);
					}
					this.m_Areas = (Areas)base.EngineObjectFactory.GetEngineObject(typeof(Areas), iscrareas);
				}
				return this.m_Areas;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000DE04 File Offset: 0x0000CE04
		public virtual ReportObjects ReportObjects
		{
			get
			{
				return (ReportObjects)base.EngineObjectFactory.GetEngineObject(typeof(ReportObjects), base.RasDocument.ReportDefController.ReportObjectController.GetAllReportObjects());
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000DE48 File Offset: 0x0000CE48
		public virtual Sections Sections
		{
			get
			{
				if (this.m_Sections == null)
				{
					Sections sections = new SectionsClass();
					this.m_Sections = (Sections)base.EngineObjectFactory.GetEngineObject(typeof(Sections), sections);
					ISCRAreas iscrareas = this.RasRptDef.Areas;
					ISCRArea iscrarea = null;
					ISCRArea iscrarea2 = null;
					try
					{
						int count = iscrareas.Count;
						for (int i = 0; i < count; i++)
						{
							iscrarea = iscrareas[i];
							if (iscrarea.Kind == 7)
							{
								iscrarea2 = iscrarea;
							}
							else
							{
								Sections sections2 = iscrarea.Sections;
								int count2 = sections2.Count;
								for (int j = 0; j < count2; j++)
								{
									Section section = sections2[j];
									sections.Add(section);
								}
							}
						}
						if (iscrarea2 != null)
						{
							Sections sections2 = iscrarea2.Sections;
							int count2 = sections2.Count;
							for (int j = 0; j < count2; j++)
							{
								Section section = sections2[j];
								sections.Add(section);
							}
						}
					}
					finally
					{
						if (iscrareas != null && Marshal.IsComObject(iscrareas))
						{
							Marshal.ReleaseComObject(iscrareas);
							iscrareas = null;
						}
						if (iscrarea != null && Marshal.IsComObject(iscrarea))
						{
							Marshal.ReleaseComObject(iscrarea);
							iscrarea = null;
						}
					}
				}
				return this.m_Sections;
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000DFF0 File Offset: 0x0000CFF0
		internal ReportDefinition()
		{
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0000E00C File Offset: 0x0000D00C
		protected ReportDefinition RasRptDef
		{
			get
			{
				return (ReportDefinition)base.RasObject;
			}
		}

		// Token: 0x040000DE RID: 222
		private Sections m_Sections = null;

		// Token: 0x040000DF RID: 223
		private Areas m_Areas = null;
	}
}
