using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x02000013 RID: 19
	public class DrillEventArgs : ViewerEventArgs
	{
		// Token: 0x0600008F RID: 143 RVA: 0x000041A4 File Offset: 0x000031A4
		public DrillEventArgs()
		{
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000041F4 File Offset: 0x000031F4
		internal DrillEventArgs(TotallerNodeID oldNode, TotallerNodeID newNode)
		{
			if (oldNode != null)
			{
				this.m_curGroupLevel = oldNode.GroupLevel;
				this.m_curGroupName = oldNode.GroupName;
				this.m_curGroupPath = SharedUtils.ConvertIntArrayToString(oldNode.GroupPath);
				this.m_curGroupNamePath = oldNode.GroupNamePath;
			}
			if (newNode != null)
			{
				this.m_newGroupLevel = newNode.GroupLevel;
				this.m_newGroupName = newNode.GroupName;
				this.m_newGroupPath = SharedUtils.ConvertIntArrayToString(newNode.GroupPath);
				this.m_newGroupNamePath = newNode.GroupNamePath;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000091 RID: 145 RVA: 0x000042C0 File Offset: 0x000032C0
		public short NewGroupLevel
		{
			get
			{
				return this.m_newGroupLevel;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000042D8 File Offset: 0x000032D8
		public string NewGroupName
		{
			get
			{
				return this.m_newGroupName;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000042F0 File Offset: 0x000032F0
		public string NewGroupPath
		{
			get
			{
				return this.m_newGroupPath;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004308 File Offset: 0x00003308
		public string NewGroupNamePath
		{
			get
			{
				return this.m_newGroupNamePath;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00004320 File Offset: 0x00003320
		public short CurrentGroupLevel
		{
			get
			{
				return this.m_curGroupLevel;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00004338 File Offset: 0x00003338
		public string CurrentGroupName
		{
			get
			{
				return this.m_curGroupName;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00004350 File Offset: 0x00003350
		public string CurrentGroupPath
		{
			get
			{
				return this.m_curGroupPath;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00004368 File Offset: 0x00003368
		public string CurrentGroupNamePath
		{
			get
			{
				return this.m_curGroupNamePath;
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004380 File Offset: 0x00003380
		public bool IsDrillDown()
		{
			return this.NewGroupLevel >= this.CurrentGroupLevel;
		}

		// Token: 0x04000099 RID: 153
		private short m_curGroupLevel = 0;

		// Token: 0x0400009A RID: 154
		private string m_curGroupName = null;

		// Token: 0x0400009B RID: 155
		private string m_curGroupPath = null;

		// Token: 0x0400009C RID: 156
		private string m_curGroupNamePath = null;

		// Token: 0x0400009D RID: 157
		private short m_newGroupLevel = 0;

		// Token: 0x0400009E RID: 158
		private string m_newGroupName = null;

		// Token: 0x0400009F RID: 159
		private string m_newGroupPath = null;

		// Token: 0x040000A0 RID: 160
		private string m_newGroupNamePath = null;
	}
}
