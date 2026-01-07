using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001C9 RID: 457
	public class TotallerTreeNode
	{
		// Token: 0x060009A0 RID: 2464 RVA: 0x00021224 File Offset: 0x00020224
		public TotallerNodeID GetGroupInfo()
		{
			return new TotallerNodeID
			{
				GroupLevel = (short)this.m_GroupLevel,
				GroupName = this.m_GroupName,
				GroupPath = this.m_GroupPath
			};
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x00021268 File Offset: 0x00020268
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x00021280 File Offset: 0x00020280
		public bool NodeExpanded
		{
			get
			{
				return this.m_NodeExpanded;
			}
			set
			{
				this.m_NodeExpanded = value;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x0002128C File Offset: 0x0002028C
		// (set) Token: 0x060009A4 RID: 2468 RVA: 0x000212A4 File Offset: 0x000202A4
		public string GroupName
		{
			get
			{
				return this.m_GroupName;
			}
			set
			{
				this.m_GroupName = value;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x000212B0 File Offset: 0x000202B0
		// (set) Token: 0x060009A6 RID: 2470 RVA: 0x000212C8 File Offset: 0x000202C8
		public bool IsDrillDownNode
		{
			get
			{
				return this.m_DrillDownNode;
			}
			set
			{
				this.m_DrillDownNode = value;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x000212D4 File Offset: 0x000202D4
		// (set) Token: 0x060009A8 RID: 2472 RVA: 0x000212EC File Offset: 0x000202EC
		public int[] GroupPath
		{
			get
			{
				return this.m_GroupPath;
			}
			set
			{
				this.m_GroupPath = value;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x000212F8 File Offset: 0x000202F8
		// (set) Token: 0x060009AA RID: 2474 RVA: 0x00021310 File Offset: 0x00020310
		public int GroupLevel
		{
			get
			{
				return this.m_GroupLevel;
			}
			set
			{
				this.m_GroupLevel = value;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x0002131C File Offset: 0x0002031C
		// (set) Token: 0x060009AC RID: 2476 RVA: 0x00021334 File Offset: 0x00020334
		public bool Visible
		{
			get
			{
				return this.m_Visible;
			}
			set
			{
				this.m_Visible = value;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x00021340 File Offset: 0x00020340
		// (set) Token: 0x060009AE RID: 2478 RVA: 0x00021358 File Offset: 0x00020358
		public int NumberOfChildren
		{
			get
			{
				return this.m_NumberOfChildren;
			}
			set
			{
				this.m_NumberOfChildren = value;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060009AF RID: 2479 RVA: 0x00021364 File Offset: 0x00020364
		// (set) Token: 0x060009B0 RID: 2480 RVA: 0x0002137C File Offset: 0x0002037C
		public TotallerTreeNodes SubGroupNodes
		{
			get
			{
				return this.m_SubGroupNodes;
			}
			set
			{
				this.m_SubGroupNodes = value;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x00021388 File Offset: 0x00020388
		// (set) Token: 0x060009B2 RID: 2482 RVA: 0x000213A0 File Offset: 0x000203A0
		public bool IsHierarchicalGroup
		{
			get
			{
				return this.m_IsHierarchicalGroup;
			}
			set
			{
				this.m_IsHierarchicalGroup = value;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x000213AC File Offset: 0x000203AC
		// (set) Token: 0x060009B4 RID: 2484 RVA: 0x000213C4 File Offset: 0x000203C4
		public bool NewQueryNeededForChildren
		{
			get
			{
				return this.m_NewQueryNeededForChildren;
			}
			set
			{
				this.m_NewQueryNeededForChildren = value;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060009B5 RID: 2485 RVA: 0x000213D0 File Offset: 0x000203D0
		// (set) Token: 0x060009B6 RID: 2486 RVA: 0x000213E8 File Offset: 0x000203E8
		public int LevelInHierarchy
		{
			get
			{
				return this.m_LevelInHierarchy;
			}
			set
			{
				this.m_LevelInHierarchy = value;
			}
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x000213F4 File Offset: 0x000203F4
		public int getNumberOfLoadedSubgroups()
		{
			return this.m_SubGroupNodes.Count;
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00021414 File Offset: 0x00020414
		public TotallerTreeNode getNthSubgroup(int index)
		{
			return this.m_SubGroupNodes[index];
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00021434 File Offset: 0x00020434
		public TotallerTreeNode getLastSubgroup()
		{
			return this.m_SubGroupNodes[this.m_SubGroupNodes.Count - 1];
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x00021460 File Offset: 0x00020460
		public bool addSubgroup(TotallerTreeNode group)
		{
			this.m_SubGroupNodes.Add(group);
			return true;
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00021480 File Offset: 0x00020480
		public bool isEqual(int[] path)
		{
			bool result;
			if (this.GroupPath == null || path == null)
			{
				result = false;
			}
			else
			{
				int num = this.GroupPath.Length;
				int num2 = path.Length;
				if (num != num2)
				{
					result = false;
				}
				else
				{
					for (int i = 0; i < num; i++)
					{
						if (this.GroupPath[i] != path[i])
						{
							return false;
						}
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x000214F8 File Offset: 0x000204F8
		public bool isEqual(string groupName)
		{
			return this.GroupName != null && groupName != null && this.GroupName == groupName;
		}

		// Token: 0x040010AF RID: 4271
		private string m_GroupName = null;

		// Token: 0x040010B0 RID: 4272
		private int[] m_GroupPath = null;

		// Token: 0x040010B1 RID: 4273
		private int m_GroupLevel = 0;

		// Token: 0x040010B2 RID: 4274
		private bool m_Visible = true;

		// Token: 0x040010B3 RID: 4275
		private int m_NumberOfChildren = 0;

		// Token: 0x040010B4 RID: 4276
		private TotallerTreeNodes m_SubGroupNodes = new TotallerTreeNodes();

		// Token: 0x040010B5 RID: 4277
		private bool m_IsHierarchicalGroup = false;

		// Token: 0x040010B6 RID: 4278
		private bool m_NewQueryNeededForChildren = false;

		// Token: 0x040010B7 RID: 4279
		private int m_LevelInHierarchy = 0;

		// Token: 0x040010B8 RID: 4280
		private bool m_NodeExpanded = false;

		// Token: 0x040010B9 RID: 4281
		private bool m_DrillDownNode = false;
	}
}
