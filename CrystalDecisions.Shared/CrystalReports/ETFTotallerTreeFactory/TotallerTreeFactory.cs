using System;
using System.IO;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.CrystalReports.ETFTotallerTreeFactory
{
	// Token: 0x020001D2 RID: 466
	public class TotallerTreeFactory
	{
		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x0002508C File Offset: 0x0002408C
		// (set) Token: 0x06000A24 RID: 2596 RVA: 0x000250A4 File Offset: 0x000240A4
		private int NumberOfLevelsOfLoadedGrouping
		{
			get
			{
				return this.m_NumberOfLevels;
			}
			set
			{
				if (this.m_NumberOfLevels < value)
				{
					this.m_NumberOfLevels = value;
				}
			}
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x000250C9 File Offset: 0x000240C9
		private void setNthGroupLevelVisible(int levelN, bool visible)
		{
			this.m_GroupLevelVisible[levelN] = visible;
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x000250D8 File Offset: 0x000240D8
		private void setNumberOfGroups(int newNLevel)
		{
			this.m_NumberOfGroups = newNLevel;
			this.m_GroupLevelVisible = new bool[newNLevel + 1];
			for (int i = 0; i <= this.m_NumberOfGroups; i++)
			{
				this.m_GroupLevelVisible[i] = true;
			}
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0002511C File Offset: 0x0002411C
		public TotallerTree GetTotallerTree(Stream stream)
		{
			return this.buildTotallerTree(stream);
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x00025138 File Offset: 0x00024138
		private TotallerTree buildTotallerTree(Stream fileStream)
		{
			TSLVReader tslvreader = new TSLVReader();
			tslvreader.InitRead(fileStream);
			TotallerTree result;
			if (this.loadETF(tslvreader))
			{
				result = new TotallerTree
				{
					TreeRoot = this.getTreeRoot(),
					IsHierarchicalTree = this.m_isHierarchicalTree
				};
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0002518C File Offset: 0x0002418C
		private bool loadETF(TSLVReader tslvReader)
		{
			bool flag = false;
			bool flag2 = true;
			for (;;)
			{
				TSLVHeaderData tslvheaderData = tslvReader.ReadHeader(ref flag, true);
				if (flag)
				{
					break;
				}
				short recordType = tslvheaderData.recordType;
				if (recordType == 0)
				{
					goto IL_4F;
				}
				switch (recordType)
				{
				case 400:
					flag2 = this.loadTotaller(tslvReader, ref flag);
					break;
				case 401:
					flag2 = this.loadTotallerGroupNode(tslvReader, ref flag);
					break;
				case 402:
					flag2 = this.loadTotallerLevelStart(tslvReader, ref flag);
					break;
				case 403:
					this.resetLevelProperties();
					break;
				default:
					continue;
				}
				if (flag || !flag2)
				{
					goto Block_5;
				}
			}
			return false;
			IL_4F:
			return true;
			Block_5:
			return false;
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00025238 File Offset: 0x00024238
		private bool loadTotaller(TSLVReader tslvReader, ref bool isEnd)
		{
			int numberOfGroups = (int)tslvReader.Read8_16(ref isEnd);
			bool result;
			if (isEnd)
			{
				result = false;
			}
			else
			{
				this.setNumberOfGroups(numberOfGroups);
				uint num = tslvReader.ReadUInt32(ref isEnd);
				if (isEnd)
				{
					result = false;
				}
				else
				{
					num |= 1U;
					int num2 = 1;
					for (int i = 0; i <= this.m_NumberOfGroups; i++)
					{
						this.setNthGroupLevelVisible(i, ((ulong)num & (ulong)((long)num2)) != 0UL);
						num2 <<= 1;
					}
					int numberOfChildren = tslvReader.Read16_32(ref isEnd);
					if (isEnd)
					{
						result = false;
					}
					else if (this.m_TreeRoot != null)
					{
						result = true;
					}
					else
					{
						this.m_TreeRoot = new TotallerTreeNode();
						if (this.m_TreeRoot == null)
						{
							result = false;
						}
						else
						{
							this.m_TreeRoot.GroupName = "Crystal Report Group Root";
							this.m_TreeRoot.GroupPath = null;
							this.m_TreeRoot.GroupLevel = 0;
							this.m_TreeRoot.Visible = true;
							this.m_TreeRoot.NumberOfChildren = numberOfChildren;
							this.m_TreeRoot.NewQueryNeededForChildren = false;
							this.m_TreeRoot.IsHierarchicalGroup = false;
							this.m_TreeRoot.LevelInHierarchy = 0;
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x00025388 File Offset: 0x00024388
		private bool loadTotallerLevelStart(TSLVReader tslvReader, ref bool isEnd)
		{
			this.m_NumberOfLevels = (int)tslvReader.Read8_16(ref isEnd);
			bool result;
			if (isEnd)
			{
				result = false;
			}
			else
			{
				if (tslvReader.UnreadBytesForCurRec() > 0)
				{
					byte b = tslvReader.ReadByte(ref isEnd);
					if (isEnd)
					{
						return false;
					}
					this.m_NewQueryNeededForChildren = ((b & 1) == 0);
					this.m_LevelIsHierarchical = ((b & 2) != 0);
				}
				if (!this.m_isHierarchicalTree && this.m_LevelIsHierarchical)
				{
					this.m_isHierarchicalTree = true;
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00025418 File Offset: 0x00024418
		private bool loadTotallerGroupNode(TSLVReader tslvReader, ref bool isEnd)
		{
			TotallerTreeNode totallerTreeNode = new TotallerTreeNode();
			bool result;
			if (totallerTreeNode == null)
			{
				result = false;
			}
			else
			{
				totallerTreeNode.GroupLevel = (int)tslvReader.Read8_16(ref isEnd);
				if (isEnd)
				{
					result = false;
				}
				else
				{
					totallerTreeNode.GroupName = tslvReader.ReadString(ref isEnd);
					if (isEnd)
					{
						result = false;
					}
					else
					{
						totallerTreeNode.GroupPath = new int[totallerTreeNode.GroupLevel];
						if (totallerTreeNode.GroupPath == null)
						{
							result = false;
						}
						else
						{
							for (int i = 0; i < totallerTreeNode.GroupLevel; i++)
							{
								totallerTreeNode.GroupPath[i] = tslvReader.Read16_32(ref isEnd);
								if (isEnd)
								{
									return false;
								}
							}
							totallerTreeNode.NumberOfChildren = tslvReader.Read16_32(ref isEnd);
							if (isEnd)
							{
								result = false;
							}
							else
							{
								if (tslvReader.UnreadBytesForCurRec() > 0)
								{
									totallerTreeNode.LevelInHierarchy = (int)tslvReader.Read8_16(ref isEnd);
									if (isEnd)
									{
										return false;
									}
									tslvReader.Read16_32(ref isEnd);
									if (isEnd)
									{
										return false;
									}
								}
								totallerTreeNode.Visible = this.m_GroupLevelVisible[totallerTreeNode.GroupLevel];
								totallerTreeNode.NewQueryNeededForChildren = this.m_NewQueryNeededForChildren;
								totallerTreeNode.IsHierarchicalGroup = this.m_LevelIsHierarchical;
								this.addGroup(totallerTreeNode);
								result = true;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00025571 File Offset: 0x00024571
		private void resetLevelProperties()
		{
			this.m_NumberOfLevels = 0;
			this.m_NewQueryNeededForChildren = false;
			this.m_LevelIsHierarchical = false;
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x0002558C File Offset: 0x0002458C
		private void addGroup(TotallerTreeNode node)
		{
			TotallerTreeNode totallerTreeNode = this.findParentInTempTree(node);
			int groupLevel = node.GroupLevel;
			int[] groupPath = node.GroupPath;
			int i = groupPath[groupLevel - 1];
			while (i > totallerTreeNode.getNumberOfLoadedSubgroups())
			{
				totallerTreeNode.addSubgroup(null);
			}
			totallerTreeNode.addSubgroup(node);
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x000255D8 File Offset: 0x000245D8
		private TotallerTreeNode findParentInTempTree(TotallerTreeNode node)
		{
			TotallerTreeNode totallerTreeNode = this.m_TreeRoot;
			int groupLevel = node.GroupLevel;
			int[] groupPath = node.GroupPath;
			for (int i = 0; i < groupLevel - 1; i++)
			{
				if (totallerTreeNode != null)
				{
					totallerTreeNode = totallerTreeNode.getNthSubgroup(groupPath[i]);
				}
			}
			return totallerTreeNode;
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0002562C File Offset: 0x0002462C
		private TotallerTreeNode getTreeRoot()
		{
			this.updateTreeStructure(this.m_TreeRoot);
			return this.m_TreeRoot;
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00025654 File Offset: 0x00024654
		private void updateTreeStructure(TotallerTreeNode startNode)
		{
			TotallerTreeNodes subGroupNodes = startNode.SubGroupNodes;
			int num = startNode.getNumberOfLoadedSubgroups();
			for (int i = 0; i < num; i++)
			{
				TotallerTreeNode totallerTreeNode = subGroupNodes[i];
				if (totallerTreeNode != null)
				{
					int levelInHierarchy = totallerTreeNode.LevelInHierarchy;
					if (levelInHierarchy > 0)
					{
						if (i > 0)
						{
							TotallerTreeNode totallerTreeNode2 = subGroupNodes[i - 1];
							while (levelInHierarchy - totallerTreeNode2.LevelInHierarchy > 1)
							{
								totallerTreeNode2 = totallerTreeNode2.getLastSubgroup();
							}
							totallerTreeNode2.addSubgroup(totallerTreeNode);
							subGroupNodes.Remove(i);
							num--;
							i--;
						}
					}
					this.updateTreeStructure(totallerTreeNode);
				}
				else
				{
					subGroupNodes.Remove(i);
					num--;
					i--;
				}
			}
		}

		// Token: 0x040010FF RID: 4351
		private TotallerTreeNode m_TreeRoot = null;

		// Token: 0x04001100 RID: 4352
		private bool m_isHierarchicalTree = false;

		// Token: 0x04001101 RID: 4353
		private int m_NumberOfGroups = 0;

		// Token: 0x04001102 RID: 4354
		private bool[] m_GroupLevelVisible = null;

		// Token: 0x04001103 RID: 4355
		private int m_NumberOfLevels = 0;

		// Token: 0x04001104 RID: 4356
		private bool m_NewQueryNeededForChildren = false;

		// Token: 0x04001105 RID: 4357
		private bool m_LevelIsHierarchical = false;
	}
}
