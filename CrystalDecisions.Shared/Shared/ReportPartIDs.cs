using System;
using System.Collections;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200015F RID: 351
	[CLSCompliant(true)]
	[XmlRoot]
	public class ReportPartIDs : ArrayList
	{
		// Token: 0x06000605 RID: 1541 RVA: 0x00017FBA File Offset: 0x00016FBA
		public ReportPartIDs()
		{
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00017FC5 File Offset: 0x00016FC5
		public ReportPartIDs(ICollection reportPartIDs) : base(reportPartIDs)
		{
		}

		// Token: 0x1700014D RID: 333
		public ReportPartID this[int index]
		{
			get
			{
				object obj = base[index];
				return (ReportPartID)obj;
			}
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00017FF4 File Offset: 0x00016FF4
		public override int Add(object reportPartID)
		{
			if (reportPartID is ReportPartID)
			{
				return base.Add(reportPartID);
			}
			throw new ArgumentException(SharedSys.GetString("IDS_INVALID_OBJECT_TYPE"));
		}

		// Token: 0x1700014E RID: 334
		public ReportPartID this[string name]
		{
			get
			{
				return this[name, null];
			}
		}

		// Token: 0x1700014F RID: 335
		public ReportPartID this[string name, string dataContext]
		{
			get
			{
				if (name == null)
				{
					name = string.Empty;
				}
				if (dataContext == null)
				{
					dataContext = string.Empty;
				}
				for (int i = 0; i < this.Count; i++)
				{
					ReportPartID reportPartID = (ReportPartID)base[i];
					if (string.Compare(name, reportPartID.ObjectName, false) == 0)
					{
						return reportPartID;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x000180C8 File Offset: 0x000170C8
		public void CompleteDataContext(string fullContext)
		{
			for (int i = 0; i < this.Count; i++)
			{
				ReportPartID reportPartID = (ReportPartID)base[i];
				reportPartID.DataContext = fullContext;
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00018104 File Offset: 0x00017104
		public override object Clone()
		{
			return new ReportPartIDs(this);
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0001811C File Offset: 0x0001711C
		public static ReportPartIDs LoadFromHashtable(Hashtable stateTable)
		{
			ReportPartIDs reportPartIDs = new ReportPartIDs();
			for (int i = 0; i < stateTable.Count; i++)
			{
				string key = "PartID" + i.ToString();
				Hashtable hashtable = (Hashtable)stateTable[key];
				if (hashtable != null)
				{
					ReportPartID value = ReportPartID.LoadFromHashtable(hashtable);
					reportPartIDs.Add(value);
				}
			}
			return reportPartIDs;
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0001818C File Offset: 0x0001718C
		public Hashtable SaveToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			for (int i = 0; i < this.Count; i++)
			{
				ReportPartID reportPartID = this[i];
				Hashtable value = reportPartID.SaveToHashtable();
				string key = "PartID" + i.ToString();
				hashtable[key] = value;
			}
			return hashtable;
		}
	}
}
