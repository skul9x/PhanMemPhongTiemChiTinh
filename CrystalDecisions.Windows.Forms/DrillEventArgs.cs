using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200001B RID: 27
	public class DrillEventArgs : ViewerEventArgs
	{
		// Token: 0x06000180 RID: 384 RVA: 0x00008A1C File Offset: 0x00007A1C
		public DrillEventArgs()
		{
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00008A6C File Offset: 0x00007A6C
		internal DrillEventArgs(TotallerNodeID currentNode, TotallerNodeID newNode)
		{
			if (currentNode != null)
			{
				this.m_curGroupLevel = currentNode.GroupLevel;
				this.m_curGroupName = currentNode.GroupName;
				this.m_curGroupPath = currentNode.GroupPath;
				this.m_curGroupNamePath = currentNode.GroupNamePath;
			}
			if (newNode != null)
			{
				this.m_newGroupLevel = newNode.GroupLevel;
				this.m_newGroupName = newNode.GroupName;
				this.m_newGroupPath = newNode.GroupPath;
				this.m_newGroupNamePath = newNode.GroupNamePath;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00008B30 File Offset: 0x00007B30
		public short NewGroupLevel
		{
			get
			{
				return this.m_newGroupLevel;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00008B48 File Offset: 0x00007B48
		public string NewGroupName
		{
			get
			{
				return this.m_newGroupName;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00008B60 File Offset: 0x00007B60
		public string NewGroupPath
		{
			get
			{
				return SharedUtils.ConvertIntArrayToString(this.m_newGroupPath);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00008B80 File Offset: 0x00007B80
		public string NewGroupNamePath
		{
			get
			{
				return this.m_newGroupNamePath;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00008B98 File Offset: 0x00007B98
		public short CurrentGroupLevel
		{
			get
			{
				return this.m_curGroupLevel;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00008BB0 File Offset: 0x00007BB0
		public string CurrentGroupName
		{
			get
			{
				return this.m_curGroupName;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00008BC8 File Offset: 0x00007BC8
		public string CurrentGroupPath
		{
			get
			{
				return SharedUtils.ConvertIntArrayToString(this.m_curGroupPath);
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00008BE8 File Offset: 0x00007BE8
		public string CurrentGroupNamePath
		{
			get
			{
				return this.m_curGroupNamePath;
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00008C00 File Offset: 0x00007C00
		public bool IsDrillDown()
		{
			return this.NewGroupLevel >= this.CurrentGroupLevel;
		}

		// Token: 0x0400005F RID: 95
		private short m_curGroupLevel = 0;

		// Token: 0x04000060 RID: 96
		private string m_curGroupName = null;

		// Token: 0x04000061 RID: 97
		private int[] m_curGroupPath = null;

		// Token: 0x04000062 RID: 98
		private string m_curGroupNamePath = null;

		// Token: 0x04000063 RID: 99
		private short m_newGroupLevel = 0;

		// Token: 0x04000064 RID: 100
		private string m_newGroupName = null;

		// Token: 0x04000065 RID: 101
		private int[] m_newGroupPath = null;

		// Token: 0x04000066 RID: 102
		private string m_newGroupNamePath = null;
	}
}
